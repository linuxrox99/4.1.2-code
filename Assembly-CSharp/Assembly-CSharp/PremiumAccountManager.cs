using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000200 RID: 512
public class PremiumAccountManager : MonoBehaviour, FastWalletListener
{
	// Token: 0x17000215 RID: 533
	// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0004CA40 File Offset: 0x0004AC40
	// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x0004CA48 File Offset: 0x0004AC48
	public static PremiumAccountManager Instance { get; private set; }

	// Token: 0x06000CC4 RID: 3268 RVA: 0x0004CA50 File Offset: 0x0004AC50
	private void Awake()
	{
		PremiumAccountManager.Instance = this;
		TelemetryManager.getPremiumAccountType = () => this.GetAccountStatus().ToString();
		Setup.Instance.WalletListener.RegisterListener(this);
		this._callback = null;
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0004CA8C File Offset: 0x0004AC8C
	public PremiumAccountManager.AccountStatus GetAccountStatus()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int num = count + Tuning.Instance.PremimumAccountOfferDuration;
		if (count == 0)
		{
			return PremiumAccountManager.AccountStatus.Virgin;
		}
		if (count - global::EB.Time.Now > 0)
		{
			return PremiumAccountManager.AccountStatus.Member;
		}
		if (num - global::EB.Time.Now > 0 && !Tuning.Instance.PremiumAccountUseOffer)
		{
			return PremiumAccountManager.AccountStatus.Offer;
		}
		return PremiumAccountManager.AccountStatus.Lapsed;
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0004CAF4 File Offset: 0x0004ACF4
	public int GetTimeRemaining()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int num = count - global::EB.Time.Now;
		return (num <= 0) ? 0 : num;
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0004CB30 File Offset: 0x0004AD30
	public int GetOfferTimeRemaining()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int premimumAccountOfferDuration = Tuning.Instance.PremimumAccountOfferDuration;
		int num = count + premimumAccountOfferDuration - global::EB.Time.Now;
		return (num <= 0) ? 0 : num;
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0004CB78 File Offset: 0x0004AD78
	public bool IsMember()
	{
		return Tuning.Instance.PremiumAccountOn && this.GetAccountStatus() == PremiumAccountManager.AccountStatus.Member;
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x0004CB94 File Offset: 0x0004AD94
	public bool IsOffer()
	{
		return Tuning.Instance.PremiumAccountOn && this.GetAccountStatus() == PremiumAccountManager.AccountStatus.Offer;
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0004CBB0 File Offset: 0x0004ADB0
	public bool UseRealMoney()
	{
		Item premiumAccountOffer = this.PremiumAccountOffer;
		return premiumAccountOffer != null && Tuning.Instance.PremiumAccountUseOffer;
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x0004CBD8 File Offset: 0x0004ADD8
	public string GetLocalizedCost()
	{
		if (string.IsNullOrEmpty(this._localizedCost))
		{
			Item premiumAccountOffer = this.PremiumAccountOffer;
			if (premiumAccountOffer != null)
			{
				this._localizedCost = premiumAccountOffer.localizedCost;
				return this._localizedCost;
			}
		}
		return this._localizedCost;
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0004CC1C File Offset: 0x0004AE1C
	public Item PremiumAccountOffer
	{
		get
		{
			WalletManager walletManager = Hub.Instance.WalletManager;
			Item[] payouts = walletManager.Payouts;
			if (payouts != null)
			{
				foreach (Item item in payouts)
				{
					if (item.productId == this.premiumAccountProductId)
					{
						return item;
					}
				}
			}
			return null;
		}
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x0004CC7C File Offset: 0x0004AE7C
	public void BuyMembership(global::EB.Action<global::InventoryListener.PurchaseResult> cb)
	{
		if (!this.IsMember())
		{
			Hashtable hashtable = new Hashtable();
			int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
			hashtable[this.premiumAccountToken] = num;
			if (Tuning.Instance.PremiumAccountUseOffer)
			{
				Item premiumAccountOffer = this.PremiumAccountOffer;
				if (premiumAccountOffer != null)
				{
					this._callback = cb;
					this.state = PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN;
					Hub.Instance.WalletManager.PurchaseOffer(premiumAccountOffer);
					return;
				}
			}
			int cost = ((!this.IsOffer()) ? Tuning.Instance.PremiumAccountCost : Tuning.Instance.PremiumAccountOfferCost);
			global::InventoryListener.PurchaseHard(hashtable, this.premiumAccountToken, cost, 0, SafeAction.Wrap<global::InventoryListener.PurchaseResult>(this, delegate(global::InventoryListener.PurchaseResult result)
			{
				if (result == global::InventoryListener.PurchaseResult.Ok)
				{
					this.OnMembershipPurchased(cost);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				if (cb != null)
				{
					cb(result);
				}
			}));
		}
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x0004CD9C File Offset: 0x0004AF9C
	private void OnMembershipPurchased(int cost)
	{
		int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
		int now = global::EB.Time.Now;
		int num2 = num;
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE);
		if (this.IsOffer())
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_OFFER_PURCHASE);
		}
		if (Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			Profile.Instance.RefillEnergy();
		}
		this.SendTelemetryForMembershipPurchase(now, num2, cost);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x0004CE38 File Offset: 0x0004B038
	public void ResetMembership()
	{
		int num = Mathf.Min(Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
		Hub.Instance.InventoryManager.UseItem(this.premiumAccountToken, num);
		StatManager.Instance.ResetStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE, true);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x0004CE9C File Offset: 0x0004B09C
	public int GetPurchaseCount()
	{
		return (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE);
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x0004CEAC File Offset: 0x0004B0AC
	private void SendTelemetryForMembershipPurchase(int startTimestamp, int endTimestamp, int hardPaid)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["start"] = startTimestamp;
		hashtable["end"] = endTimestamp;
		hashtable["hardPaid"] = hardPaid;
		Telemetry.Event("custom/membership_purchase", 1, hashtable);
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x0004CF00 File Offset: 0x0004B100
	private void OnTransactionFailed()
	{
		this.state = PremiumAccountManager.TRANSACTION_STATE.NONE;
		if (this._callback != null)
		{
			this._callback(global::InventoryListener.PurchaseResult.Failed);
			this._callback = null;
		}
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0004CF28 File Offset: 0x0004B128
	public void OnInventoryUpdated()
	{
		switch (this.state)
		{
		case PremiumAccountManager.TRANSACTION_STATE.NONE:
		case PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN:
		{
			int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountCatalogItem);
			if (count > 0)
			{
				this.state = PremiumAccountManager.TRANSACTION_STATE.CONSUME_TOKEN;
				Hub.Instance.InventoryManager.UseItem(this.premiumAccountCatalogItem, 1);
				int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
				Hub.Instance.InventoryManager.AddItem(this.premiumAccountToken, num);
			}
			else if (this.state == PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN)
			{
				this.OnTransactionFailed();
			}
			break;
		}
		case PremiumAccountManager.TRANSACTION_STATE.CONSUME_TOKEN:
			this.state = PremiumAccountManager.TRANSACTION_STATE.NONE;
			this.OnMembershipPurchased(-1);
			if (this._callback != null)
			{
				this._callback(global::InventoryListener.PurchaseResult.Ok);
				this._callback = null;
			}
			break;
		}
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0004D024 File Offset: 0x0004B224
	public void OnOffersFetched()
	{
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0004D028 File Offset: 0x0004B228
	public void OnOfferPurchaseFailed(string error)
	{
		if (this.state != PremiumAccountManager.TRANSACTION_STATE.NONE)
		{
			this.OnTransactionFailed();
		}
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x0004D03C File Offset: 0x0004B23C
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x0004D040 File Offset: 0x0004B240
	public void OnOfferPurchaseCanceled()
	{
		if (this.state != PremiumAccountManager.TRANSACTION_STATE.NONE)
		{
			this.OnTransactionFailed();
		}
	}

	// Token: 0x04000BD2 RID: 3026
	private string premiumAccountToken = "premium_account";

	// Token: 0x04000BD3 RID: 3027
	private string premiumAccountProductId = "com.kabam.fast.vip.199";

	// Token: 0x04000BD4 RID: 3028
	private string premiumAccountCatalogItem = "vipclub";

	// Token: 0x04000BD5 RID: 3029
	private global::EB.Action<global::InventoryListener.PurchaseResult> _callback;

	// Token: 0x04000BD6 RID: 3030
	private string _localizedCost = string.Empty;

	// Token: 0x04000BD7 RID: 3031
	private PremiumAccountManager.TRANSACTION_STATE state;

	// Token: 0x02000201 RID: 513
	private enum TRANSACTION_STATE
	{
		// Token: 0x04000BDA RID: 3034
		NONE,
		// Token: 0x04000BDB RID: 3035
		PURCHASE_TOKEN,
		// Token: 0x04000BDC RID: 3036
		CONSUME_TOKEN
	}

	// Token: 0x02000202 RID: 514
	public enum AccountStatus
	{
		// Token: 0x04000BDE RID: 3038
		Virgin,
		// Token: 0x04000BDF RID: 3039
		Member,
		// Token: 0x04000BE0 RID: 3040
		Offer,
		// Token: 0x04000BE1 RID: 3041
		Lapsed
	}
}
