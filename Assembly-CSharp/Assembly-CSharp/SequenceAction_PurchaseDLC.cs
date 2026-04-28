using System;
using EB;
using EB.IAP;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000162 RID: 354
[MenuItem(Path = "Actions/Purchase DLC")]
public class SequenceAction_PurchaseDLC : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600075E RID: 1886 RVA: 0x0002C3B8 File Offset: 0x0002A5B8
	[Entry]
	public void Purchase()
	{
		if (Profile.DlcItemOwned((Profile.DLC_TYPE)this.DlcItem))
		{
			this.AlreadyOwned.Invoke();
			return;
		}
		this._purchaseRequested = true;
		this.Fetch();
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0002C3E4 File Offset: 0x0002A5E4
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x0002C438 File Offset: 0x0002A638
	[Entry]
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
			this.Failed.Invoke();
			return;
		}
		foreach (Item item in payouts)
		{
			if (item.productId == this.ProductId)
			{
				Hub.Instance.WalletManager.PurchaseOffer(item);
				return;
			}
		}
		this.Failed.Invoke();
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0002C510 File Offset: 0x0002A710
	[Entry]
	public void OnOfferPurchaseFailed()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Failed.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x0002C548 File Offset: 0x0002A748
	[Entry]
	public void OnOfferPurchaseSucceeded()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Succeeded.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x0002C580 File Offset: 0x0002A780
	[Entry]
	public void OnOfferPurchaseCanceled()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Canceled.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x0400074D RID: 1869
	[Property]
	public string ProductId = string.Empty;

	// Token: 0x0400074E RID: 1870
	[Property(MapTo = typeof(Profile.DLC_TYPE))]
	public int DlcItem;

	// Token: 0x0400074F RID: 1871
	[Trigger]
	public Trigger Failed = new Trigger();

	// Token: 0x04000750 RID: 1872
	[Trigger]
	public Trigger Succeeded = new Trigger();

	// Token: 0x04000751 RID: 1873
	[Trigger]
	public Trigger Canceled = new Trigger();

	// Token: 0x04000752 RID: 1874
	[Trigger]
	public Trigger AlreadyOwned = new Trigger();

	// Token: 0x04000753 RID: 1875
	private bool _purchaseRequested;
}
