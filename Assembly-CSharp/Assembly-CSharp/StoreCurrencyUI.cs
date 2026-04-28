using System;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000308 RID: 776
public class StoreCurrencyUI : MonoBehaviour, FastWalletListener
{
	// Token: 0x060017AA RID: 6058 RVA: 0x000A146C File Offset: 0x0009F66C
	private void Awake()
	{
		this._grid = Util.FindComponent<UIGrid>(base.gameObject);
		Setup.Instance.WalletListener.RegisterListener(this);
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x000A149C File Offset: 0x0009F69C
	private void Start()
	{
		this._labelNoOffers = Util.GetObjectExactMatch(base.gameObject, "LabelNoOffers").GetComponent<UILabel>();
		this.Fetch();
		this._labelCoinsHard = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsHard").GetComponent<UILabel>();
		this._labelCoinsHard.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
		this._labelCoinsSoft = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsSoft").GetComponent<UILabel>();
		this._labelCoinsSoft.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.SOFT), true);
		if (Profile.Instance.Language == Language.Italian || Profile.Instance.Language == Language.Russian || Profile.Instance.Language == Language.Spanish || Profile.Instance.Language == Language.Turkish)
		{
			this._resizeForLoc = true;
		}
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x000A1580 File Offset: 0x0009F780
	private void Update()
	{
		if (this.reprocessResults)
		{
			this.reprocessResults = false;
			this.OnOffersFetched();
		}
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x000A159C File Offset: 0x0009F79C
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		this._labelNoOffers.text = string.Empty;
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x000A1600 File Offset: 0x0009F800
	private void OnClose(GameObject obj)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x000A160C File Offset: 0x0009F80C
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
		TexturePoolManager.Instance.ReleaseTexture("ui_store/sale_flag_white");
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x000A1648 File Offset: 0x0009F848
	public void OnItemSelected(GameObject selectedItem)
	{
		if (!this._ignoreInput)
		{
			global::EB.Debug.Log("OnItemSelected", new object[0]);
			StoreCurrencyItem storeCurrencyItem = Util.FindComponent<StoreCurrencyItem>(selectedItem);
			if (storeCurrencyItem != null)
			{
				this._ignoreInput = true;
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
				StoreCurrencyUI.PurchaseOption purchaseOption = storeCurrencyItem.purchaseOption;
				Item offer = purchaseOption.offer;
				this._chosenPurchaseOption = purchaseOption;
				global::EB.Debug.Log(purchaseOption.name, new object[0]);
				Hub.Instance.WalletManager.PurchaseOffer(offer);
			}
		}
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x000A16D8 File Offset: 0x0009F8D8
	public void OnOffersFetched()
	{
		if (this._grid == null)
		{
			this.reprocessResults = true;
			return;
		}
		bool flag = false;
		for (int i = 0; i < this._grid.transform.GetChildCount(); i++)
		{
			global::UnityEngine.Object.Destroy(this._grid.transform.GetChild(i).gameObject);
			flag = true;
		}
		if (flag)
		{
			this.reprocessResults = true;
			return;
		}
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.Log(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		ScreenManager.Instance.HideBlockingOperationUI();
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			this._labelNoOffers.text = "ID_SPARX_ERROR_MUST_BE_LOGGED_IN";
			return;
		}
		List<StoreCurrencyUI.PurchaseOption> list = new List<StoreCurrencyUI.PurchaseOption>();
		foreach (Item item in payouts)
		{
			if (!item.show)
			{
				global::EB.Debug.Log("offer.show is false, skipping " + item.ToString(), new object[0]);
			}
			else if (Dot.Integer("visible", item.metadata, 0) == 1)
			{
				StoreCurrencyUI.PurchaseOption purchaseOption = new StoreCurrencyUI.PurchaseOption();
				purchaseOption.price = item.localizedCost;
				purchaseOption.quantity = item.value;
				purchaseOption.name = item.longName;
				purchaseOption.name = "ID_UI_STORE_" + purchaseOption.name.Replace(" ", "_").ToUpper();
				purchaseOption.offer = item;
				purchaseOption.iconName = "ui_store/store_icon_00" + Dot.Integer("art", item.metadata, 1).ToString();
				int num = Dot.Integer("salebonus", item.metadata, 0);
				if (num != 0)
				{
					purchaseOption.saleBonus = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { num });
				}
				int num2 = Dot.Integer("saleoff", item.metadata, 0);
				if (num2 != 0)
				{
					purchaseOption.saleOff = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_OFF", new object[] { num2 });
					string text = Dot.String("saleoffref", item.metadata, string.Empty);
					foreach (Item item2 in payouts)
					{
						if (item2.productId.Equals(text))
						{
							purchaseOption.offerSaleRef = item2;
						}
					}
				}
				purchaseOption.saleBase = Dot.Integer("salebase", item.metadata, 0);
				bool flag2 = Dot.Integer("value", item.metadata, 0) == 1;
				purchaseOption.isBestOffer = flag2;
				bool flag3 = Dot.Integer("popular", item.metadata, 0) == 1;
				purchaseOption.isPopular = flag3;
				list.Add(purchaseOption);
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._itemPrefab);
				gameObject.name = string.Format("[{0}] {1} - {2} for '{3}'", new object[]
				{
					list.Count - 1,
					"CurrencyOffer",
					purchaseOption.quantity,
					purchaseOption.price
				});
				StoreCurrencyItem storeCurrencyItem = Util.FindComponent<StoreCurrencyItem>(gameObject);
				storeCurrencyItem.purchaseOption = purchaseOption;
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "GetMoreButton");
				UICallback uicallback = Util.FindComponent<UICallback>(gameObject);
				uicallback.Target = this;
				uicallback.Method = "OnItemSelected";
			}
		}
		this._grid.Reposition();
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x000A1AAC File Offset: 0x0009FCAC
	public void OnOfferPurchaseFailed(string error)
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		bool flag = false;
		if (error.Contains("-1005"))
		{
			flag = true;
		}
		if (!flag)
		{
			string text = error ?? "ID_UI_TRANSACTION_FAILED_UNKOWN";
			global::EB.Debug.LogWarning(text, new object[0]);
			ScreenManager.Instance.ShowError(text, null);
		}
		else
		{
			global::EB.Debug.LogWarning("silent error: " + error, new object[0]);
		}
		this._chosenPurchaseOption = null;
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x000A1B3C File Offset: 0x0009FD3C
	public void OnOfferPurchaseSucceeded(Item item)
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		Item offer = this._chosenPurchaseOption.offer;
		GameObject gameObject = ScreenManager.Instance.OpenPopup("PurchaseConfirmUI", true);
		if (gameObject != null)
		{
			PurchaseConfirmUI component = gameObject.GetComponent<PurchaseConfirmUI>();
			if (component != null)
			{
				component.SetParam("ID_UI_PURCHASE_CONFIRM_TITLE", "ID_UI_PURCHASE_CONFIRM_SUB", Localizer.Format("ID_UI_PURCHASE_CONFIRM_DESC", new object[] { this._chosenPurchaseOption.name }), this._chosenPurchaseOption.iconName, 0, 0, null);
				this._labelCoinsHard = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsHard").GetComponent<UILabel>();
				this._labelCoinsHard.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
			}
		}
		this._chosenPurchaseOption = null;
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x000A1C14 File Offset: 0x0009FE14
	public void OnOfferPurchaseCanceled()
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this._chosenPurchaseOption = null;
	}

	// Token: 0x040017F5 RID: 6133
	private const string TitlePrefix = "ID_UI_CURRENCY_STORE_TITLE_";

	// Token: 0x040017F6 RID: 6134
	public GameObject _itemPrefab;

	// Token: 0x040017F7 RID: 6135
	private StoreCurrencyUI.PurchaseOption _chosenPurchaseOption;

	// Token: 0x040017F8 RID: 6136
	private UIGrid _grid;

	// Token: 0x040017F9 RID: 6137
	private UILabel _labelCoinsHard;

	// Token: 0x040017FA RID: 6138
	private UILabel _labelCoinsSoft;

	// Token: 0x040017FB RID: 6139
	private UILabel _labelNoOffers;

	// Token: 0x040017FC RID: 6140
	private bool _resizeForLoc;

	// Token: 0x040017FD RID: 6141
	private UILabel _timerLabel;

	// Token: 0x040017FE RID: 6142
	private bool _ignoreInput;

	// Token: 0x040017FF RID: 6143
	private string _thumbnailName = string.Empty;

	// Token: 0x04001800 RID: 6144
	private bool reprocessResults;

	// Token: 0x02000309 RID: 777
	[global::System.Serializable]
	public class PurchaseOption
	{
		// Token: 0x04001801 RID: 6145
		public int quantity;

		// Token: 0x04001802 RID: 6146
		public string price;

		// Token: 0x04001803 RID: 6147
		public bool isBestOffer;

		// Token: 0x04001804 RID: 6148
		public bool isPopular;

		// Token: 0x04001805 RID: 6149
		public string saleOff;

		// Token: 0x04001806 RID: 6150
		public string saleBonus;

		// Token: 0x04001807 RID: 6151
		public int saleBase;

		// Token: 0x04001808 RID: 6152
		public string name;

		// Token: 0x04001809 RID: 6153
		public string iconName;

		// Token: 0x0400180A RID: 6154
		public Item offer;

		// Token: 0x0400180B RID: 6155
		public Item offerSaleRef;
	}
}
