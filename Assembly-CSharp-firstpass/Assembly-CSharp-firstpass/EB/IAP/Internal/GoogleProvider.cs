using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020000C7 RID: 199
	public class GoogleProvider : MonoBehaviour, Provider
	{
		// Token: 0x06000604 RID: 1540 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		public static GoogleProvider Create(Config config)
		{
			GoogleProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_android");
			return gameObject.AddComponent<IAPGoogleProvider>();
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001EEE4 File Offset: 0x0001D0E4
		private void Awake()
		{
			this._class = new AndroidJavaClass("com.explodingbarrel.iap.MainActivity");
			this._class.CallStatic("Setup", new object[]
			{
				GoogleProvider._config.PublicKey,
				true
			});
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001EF38 File Offset: 0x0001D138
		public void PurchaseItem(Item item)
		{
			this.Wait(delegate
			{
				string text = "inapp";
				if (item.type == ItemType.Subscription)
				{
					text = "subs";
				}
				Debug.Log("PurchaseItem: " + item.productId, new object[0]);
				this._inFlight = true;
				this._class.CallStatic("PurchaseItem", new object[] { item.productId, text, item.developerPayload });
			});
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001EF6C File Offset: 0x0001D16C
		public void Enumerate(List<Item> items)
		{
			this.Wait(delegate
			{
				this._items = items;
				List<string> list = ArrayUtils.Map<Item, string>(items, (Item item) => item.productId);
				string text = ArrayUtils.Join(list, ',');
				this._inFlight = true;
				this._class.CallStatic("Enumerate", new object[] { text });
			});
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001EFA0 File Offset: 0x0001D1A0
		private void Wait(Action callback)
		{
			Coroutines.Run(this.DoWait(callback));
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
		private IEnumerator DoWait(Action callback)
		{
			while (this._inFlight)
			{
				yield return 1;
			}
			callback();
			yield break;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001EFDC File Offset: 0x0001D1DC
		private void OnIAPUnsupported()
		{
			Debug.Log("OnIAPUnsupported", new object[0]);
			this._inFlight = false;
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = false;
				}
				if (GoogleProvider._config.OnEnumerate != null)
				{
					GoogleProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001F084 File Offset: 0x0001D284
		private void OnIAPSuppored(string skuDetails)
		{
			Debug.Log("OnIAPSuppored: " + skuDetails, new object[0]);
			this._inFlight = false;
			if (this._items != null && !string.IsNullOrEmpty(skuDetails))
			{
				ArrayList arrayList = JSON.Parse(skuDetails) as ArrayList;
				foreach (Item item in this._items)
				{
					item.valid = false;
					foreach (object obj in arrayList)
					{
						if (Dot.String("productId", obj, string.Empty) == item.productId)
						{
							item.valid = true;
							item.localizedCost = Dot.String("price", obj, string.Empty);
							item.localizedTitle = Dot.String("title", obj, string.Empty);
							item.localizedDesc = Dot.String("description", obj, string.Empty);
							item.currencyCode = Dot.String("price_currency_code", obj, string.Empty);
							item.cents = Dot.Integer("cents", obj, (int)(item.cost * 100f));
							break;
						}
					}
				}
				if (GoogleProvider._config.OnEnumerate != null)
				{
					GoogleProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001F240 File Offset: 0x0001D440
		private void OnIAPComplete(string details)
		{
			Debug.Log("OnIAPComplete: " + details, new object[0]);
			this._inFlight = false;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001F260 File Offset: 0x0001D460
		public void Complete(Transaction transaction)
		{
			this.Wait(delegate
			{
				this._inFlight = true;
				this._class.CallStatic("CompletePurchase", new object[] { transaction.payload, transaction.signature });
			});
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001F294 File Offset: 0x0001D494
		private void OnItemPurchaseCanceled(string ignore)
		{
			Debug.Log("OnItemPurchaseCanceled:", new object[0]);
			this._inFlight = false;
			if (GoogleProvider._config.OnPurchaseCanceled != null)
			{
				GoogleProvider._config.OnPurchaseCanceled();
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0001F2CC File Offset: 0x0001D4CC
		private void OnItemPurchaseFailed(string error)
		{
			Debug.Log("OnItemPurchaseFailed: " + error, new object[0]);
			this._inFlight = false;
			if (GoogleProvider._config.OnPurchaseFailed != null)
			{
				GoogleProvider._config.OnPurchaseFailed(error);
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0001F318 File Offset: 0x0001D518
		private void OnItemPurchased(string jsonParts)
		{
			Debug.Log("OnItemPurchased: " + jsonParts, new object[0]);
			this._inFlight = false;
			string[] array = jsonParts.Split(new char[] { '|' });
			string text = array[0];
			string text2 = array[1];
			object obj = JSON.Parse(text);
			Transaction transaction = new Transaction();
			transaction.transactionId = Dot.String("orderId", obj, string.Empty);
			transaction.signature = text2;
			transaction.payload = text;
			transaction.productId = Dot.String("productId", obj, string.Empty);
			if (GoogleProvider._config.Verify != null)
			{
				GoogleProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001F3D8 File Offset: 0x0001D5D8
		public string Name
		{
			get
			{
				return "googleapp";
			}
		}

		// Token: 0x040003A3 RID: 931
		private static Config _config;

		// Token: 0x040003A4 RID: 932
		private AndroidJavaClass _class;

		// Token: 0x040003A5 RID: 933
		private List<Item> _items;

		// Token: 0x040003A6 RID: 934
		private bool _inFlight;
	}
}
