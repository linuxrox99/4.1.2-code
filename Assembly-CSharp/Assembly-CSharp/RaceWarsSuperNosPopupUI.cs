using System;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002F4 RID: 756
public class RaceWarsSuperNosPopupUI : ConfirmationWithTexutreUI, FastWalletListener
{
	// Token: 0x060016DD RID: 5853 RVA: 0x000976AC File Offset: 0x000958AC
	protected override void OnAwake()
	{
		Setup.Instance.WalletListener.RegisterListener(this);
		base.OnAwake();
		base.SetParameters("ID_UI_DLC_SUPER_NOS_TITLE", "ID_UI_DLC_SUPER_NOS_SUB_TITLE", "Super Nitrous gives you the edge you need to assure victory.", "ui_performanceupgrade/special_nos", 0, false, PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_BUY", "ID_UI_COMMON_CANCEL", null);
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x000976F8 File Offset: 0x000958F8
	protected override void OnStart()
	{
		base.OnStart();
		if (Profile.DlcItemOwned((Profile.DLC_TYPE)this.DlcItem))
		{
			ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
			base.ClosePopup();
			return;
		}
		this._purchaseRequested = true;
		this.Fetch();
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x00097740 File Offset: 0x00095940
	private void PurchaseSuperNos()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		if (this.myOffer != null)
		{
			Hub.Instance.WalletManager.PurchaseOffer(this.myOffer);
		}
		else
		{
			this.OnOfferPurchaseFailed(string.Empty);
		}
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x00097794 File Offset: 0x00095994
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x060016E1 RID: 5857 RVA: 0x000977E8 File Offset: 0x000959E8
	protected override void OnBackClicked()
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		base.ClosePopup();
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x00097800 File Offset: 0x00095A00
	private new void OnDestroy()
	{
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x00097814 File Offset: 0x00095A14
	public void OnOffersFetched()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.Log(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		ScreenManager.Instance.HideBlockingOperationUI();
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			this.OnOfferPurchaseFailed(string.Empty);
			return;
		}
		foreach (Item item in payouts)
		{
			if (item.productId == this.superNosProductId)
			{
				global::EB.Debug.Log("Offer Found", new object[0]);
				this.myOffer = item;
				return;
			}
		}
		this.OnOfferPurchaseFailed(string.Empty);
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x000978F4 File Offset: 0x00095AF4
	public void OnOfferPurchaseFailed(string error)
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		this._purchaseRequested = false;
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x00097934 File Offset: 0x00095B34
	public void OnOfferPurchaseSucceeded(Item item)
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
		this._purchaseRequested = false;
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x00097974 File Offset: 0x00095B74
	public void OnOfferPurchaseCanceled()
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		global::EB.Debug.Log("Purchase Canceled!", new object[0]);
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		this._purchaseRequested = false;
	}

	// Token: 0x040016FB RID: 5883
	public int DlcItem;

	// Token: 0x040016FC RID: 5884
	public int itemID = 1370;

	// Token: 0x040016FD RID: 5885
	private bool _purchaseRequested;

	// Token: 0x040016FE RID: 5886
	private Item myOffer;

	// Token: 0x040016FF RID: 5887
	private string superNosProductId = "com.kabam.fast.supernos";
}
