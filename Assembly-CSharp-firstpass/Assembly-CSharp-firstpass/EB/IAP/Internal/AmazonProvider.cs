using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020000C4 RID: 196
	public class AmazonProvider : MonoBehaviour, Provider
	{
		// Token: 0x060005E9 RID: 1513 RVA: 0x0001E510 File Offset: 0x0001C710
		public static AmazonProvider Create(Config config)
		{
			AmazonProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_kindle");
			gameObject.AddComponent<AmazonIAPManager>();
			return gameObject.AddComponent<IAPAmazonProvider>();
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001E53C File Offset: 0x0001C73C
		private void Awake()
		{
			Debug.Log("AmazonProvider.Awake : DontDestroyOnLoad", new object[0]);
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001E554 File Offset: 0x0001C754
		private IEnumerator RetryPendingPurchases()
		{
			Debug.Log("Retrying Amazon pending PURCHASES", new object[0]);
			int retryCount = 0;
			float waitSeconds = 1f;
			while (retryCount < this.kMaxRetryCount)
			{
				if (AmazonProvider._config.ReceiptPersistance == null)
				{
					Debug.Log("NO RECEIPT PERSISTANCE", new object[0]);
					break;
				}
				Hashtable pendingPurchases = AmazonProvider._config.ReceiptPersistance.GetPendingPurchaseReceipts();
				if (pendingPurchases.Count <= 0)
				{
					Debug.Log("No Pending Purchases! Done!", new object[0]);
					break;
				}
				Hashtable pendingPurchasesCopy = new Hashtable(pendingPurchases);
				IDictionaryEnumerator iter = pendingPurchasesCopy.GetEnumerator();
				while (iter.MoveNext())
				{
					string receiptString = (string)iter.Key;
					string sku = (string)iter.Value;
					Debug.Log("Retrying Amazon pending purchase token " + receiptString + " - " + sku, new object[0]);
					Hashtable ht = new Hashtable();
					ht["token"] = receiptString;
					ht["sku"] = sku;
					ht["type"] = "CONSUMABLE";
					AmazonReceipt amazonReceipt = new AmazonReceipt(ht);
					this.purchaseSuccessfulEvent(amazonReceipt);
				}
				yield return new WaitForSeconds(waitSeconds);
				waitSeconds *= 2f;
				retryCount++;
			}
			Debug.Log("Retrying Amazon pending PURCHASES DONE", new object[0]);
			yield break;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001E570 File Offset: 0x0001C770
		private IEnumerator RequestAmazonUserId()
		{
			Debug.Log("Getting Amazon User ID", new object[0]);
			int retryCount = 0;
			float waitSeconds = 1f;
			while (retryCount < this.kMaxRetryCount && string.IsNullOrEmpty(this._userId))
			{
				AmazonIAP.initiateGetUserIdRequest();
				yield return new WaitForSeconds(waitSeconds);
				waitSeconds *= 2f;
				retryCount++;
			}
			if (!string.IsNullOrEmpty(this._userId))
			{
				Coroutines.Run(this.RetryPendingPurchases());
			}
			Debug.Log("RequestAmazonUserId Finished - Result: {0}", new object[] { (!string.IsNullOrEmpty(this._userId)) ? this._userId : "failed." });
			yield break;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001E58C File Offset: 0x0001C78C
		public void PurchaseItem(Item item)
		{
			AmazonIAP.initiatePurchaseRequest(item.productId);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001E59C File Offset: 0x0001C79C
		public void Enumerate(List<Item> items)
		{
			this._items = items;
			List<string> list = ArrayUtils.Map<Item, string>(items, (Item item) => item.productId);
			string[] array = list.ToArray();
			AmazonIAP.initiateItemDataRequest(array);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001E5E4 File Offset: 0x0001C7E4
		public void Complete(Transaction transaction)
		{
			Debug.Log("AmazonProvider.Complete.", new object[0]);
			if (AmazonProvider._config.ReceiptPersistance != null)
			{
				AmazonProvider._config.ReceiptPersistance.RemovePendingPurchaseReceipt(transaction.transactionId);
				Debug.Log("+++++++++++++ REMOVAL SUCCESSFUL", new object[0]);
			}
			else
			{
				Debug.Log("++++++++ NO RECEIPT PERSISTANCE!!", new object[0]);
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001E64C File Offset: 0x0001C84C
		private void OnEnable()
		{
			Debug.Log("AmazonIAPOnEnable", new object[0]);
			AmazonIAPManager.itemDataRequestFailedEvent += this.itemDataRequestFailedEvent;
			AmazonIAPManager.itemDataRequestFinishedEvent += this.itemDataRequestFinishedEvent;
			AmazonIAPManager.purchaseFailedEvent += this.purchaseFailedEvent;
			AmazonIAPManager.purchaseSuccessfulEvent += this.purchaseSuccessfulEvent;
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent += this.purchaseUpdatesRequestFailedEvent;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent += this.purchaseUpdatesRequestSuccessfulEvent;
			AmazonIAPManager.onSdkAvailableEvent += this.onSdkAvailableEvent;
			AmazonIAPManager.onGetUserIdResponseEvent += this.onGetUserIdResponseEvent;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001E6F4 File Offset: 0x0001C8F4
		private void OnDisable()
		{
			Debug.Log("AmazonIAPOnDisable", new object[0]);
			AmazonIAPManager.itemDataRequestFailedEvent -= this.itemDataRequestFailedEvent;
			AmazonIAPManager.itemDataRequestFinishedEvent -= this.itemDataRequestFinishedEvent;
			AmazonIAPManager.purchaseFailedEvent -= this.purchaseFailedEvent;
			AmazonIAPManager.purchaseSuccessfulEvent -= this.purchaseSuccessfulEvent;
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent -= this.purchaseUpdatesRequestFailedEvent;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent -= this.purchaseUpdatesRequestSuccessfulEvent;
			AmazonIAPManager.onSdkAvailableEvent -= this.onSdkAvailableEvent;
			AmazonIAPManager.onGetUserIdResponseEvent -= this.onGetUserIdResponseEvent;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001E79C File Offset: 0x0001C99C
		private void itemDataRequestFailedEvent()
		{
			Debug.Log("itemDataRequestFailedEvent", new object[0]);
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = false;
				}
				if (AmazonProvider._config.OnEnumerate != null)
				{
					AmazonProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001E83C File Offset: 0x0001CA3C
		private void itemDataRequestFinishedEvent(List<string> unavailableSkus, List<AmazonItem> availableItems)
		{
			Debug.Log(string.Concat(new object[] { "itemDataRequestFinishedEvent. unavailable skus: ", unavailableSkus.Count, ", available items: ", availableItems.Count }), new object[0]);
			if (this._items != null && availableItems != null)
			{
				Debug.Log("AmazonItems:", new object[0]);
				foreach (AmazonItem amazonItem in availableItems)
				{
					Debug.Log(amazonItem.ToString(), new object[0]);
				}
				foreach (Item item in this._items)
				{
					item.valid = false;
					foreach (AmazonItem amazonItem2 in availableItems)
					{
						if (amazonItem2.sku == item.productId)
						{
							item.valid = true;
							item.localizedCost = amazonItem2.price;
							item.localizedTitle = amazonItem2.title;
							item.localizedDesc = amazonItem2.description;
							Debug.Log("parsing cents: {0}", new object[] { amazonItem2.price });
							float num = 0f;
							string price = amazonItem2.price;
							bool flag = float.TryParse(price, out num);
							if (flag)
							{
								item.cents = (int)(num * 100f);
								Debug.Log("cents: {0}", new object[] { item.cents });
								break;
							}
							item.cents = (int)item.cost * 100;
							Debug.Log("Cost {0}", new object[] { item.cost });
							Debug.Log("item currency code {0}", new object[] { item.currencyCode });
							break;
						}
					}
				}
				if (AmazonProvider._config.OnEnumerate != null)
				{
					AmazonProvider._config.OnEnumerate();
				}
				Coroutines.Run(this.RequestAmazonUserId());
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
		private void purchaseFailedEvent(string reason)
		{
			Debug.Log("purchaseFailedEvent: " + reason, new object[0]);
			if (AmazonProvider._config.OnPurchaseFailed != null)
			{
				if (reason == "Unknown Reason")
				{
					Debug.Log("purchaseFailedEvent: Unknown Reason -- assuming this means a closed window.", new object[0]);
					AmazonProvider._config.OnPurchaseCanceled();
				}
				else
				{
					Debug.LogError("Purchase failed: {0}", new object[] { reason });
					AmazonProvider._config.OnPurchaseFailed(reason);
				}
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001EB60 File Offset: 0x0001CD60
		private void purchaseSuccessfulEvent(AmazonReceipt receipt)
		{
			Debug.Log("purchaseSuccessfulEvent: " + receipt, new object[0]);
			Transaction transaction = new Transaction();
			transaction.transactionId = receipt.token;
			transaction.signature = string.Empty;
			Hashtable hashtable = new Hashtable();
			hashtable["token"] = receipt.token;
			hashtable["sku"] = receipt.sku;
			hashtable["userId"] = this._userId;
			transaction.payload = JSON.Stringify(hashtable);
			transaction.productId = receipt.sku;
			if (AmazonProvider._config.ReceiptPersistance != null)
			{
				AmazonProvider._config.ReceiptPersistance.AddPendingPurchaseReceipt(receipt.token, receipt.sku);
			}
			else
			{
				Debug.Log("++++++++ NO RECEIPT PERSISTANCE!!", new object[0]);
			}
			if (AmazonProvider._config.Verify != null)
			{
				AmazonProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001EC5C File Offset: 0x0001CE5C
		private void purchaseUpdatesRequestFailedEvent()
		{
			Debug.LogWarning("purchaseUpdatesRequestFailedEvent", new object[0]);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001EC70 File Offset: 0x0001CE70
		private void purchaseUpdatesRequestSuccessfulEvent(List<string> revokedSkus, List<AmazonReceipt> receipts)
		{
			Debug.Log("purchaseUpdatesRequestSuccessfulEvent. revoked skus count: {0} - receipts count: {1}", new object[] { revokedSkus.Count, receipts.Count });
			foreach (AmazonReceipt amazonReceipt in receipts)
			{
				Debug.Log("Purchase Update Receipt: {0}", new object[] { amazonReceipt });
				this.purchaseSuccessfulEvent(amazonReceipt);
			}
			foreach (string text in revokedSkus)
			{
				Debug.LogError("Purchase Update Revoked SKU: {0}", new object[] { text });
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001ED70 File Offset: 0x0001CF70
		private void onSdkAvailableEvent(bool isTestMode)
		{
			Debug.Log("onSdkAvailableEvent. isTestMode: " + isTestMode, new object[0]);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001ED90 File Offset: 0x0001CF90
		private void onGetUserIdResponseEvent(string userId)
		{
			if (string.IsNullOrEmpty(userId))
			{
				Debug.Log("onGetUserIdResponseEvent: failed - re-requesting!", new object[0]);
			}
			else
			{
				Debug.Log("onGetUserIdResponseEvent: " + userId, new object[0]);
				this._userId = userId;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		public string Name
		{
			get
			{
				return "amazonapp";
			}
		}

		// Token: 0x0400039C RID: 924
		private static Config _config;

		// Token: 0x0400039D RID: 925
		private AndroidJavaClass _class;

		// Token: 0x0400039E RID: 926
		private List<Item> _items;

		// Token: 0x0400039F RID: 927
		private string _userId;

		// Token: 0x040003A0 RID: 928
		private int kMaxRetryCount = 3;
	}
}
