using System;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D4 RID: 468
public class SaleManager : MonoBehaviour, FastWalletListener
{
	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00046350 File Offset: 0x00044550
	public static SaleManager Instance
	{
		get
		{
			return SaleManager._this;
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00046358 File Offset: 0x00044558
	// (set) Token: 0x06000B65 RID: 2917 RVA: 0x00046360 File Offset: 0x00044560
	public bool IsSaleAvailable { get; private set; }

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0004636C File Offset: 0x0004456C
	public PayoutSale SaleData
	{
		get
		{
			return this._wm.Sale;
		}
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x0004637C File Offset: 0x0004457C
	private void Awake()
	{
		SaleManager._this = this;
		this._hub = Hub.Instance;
		this._wm = Hub.Instance.WalletManager;
		Setup.Instance.WalletListener.RegisterListener(this);
		this.Reset();
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x000463C0 File Offset: 0x000445C0
	private void Reset()
	{
		this.IsSaleAvailable = false;
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x000463CC File Offset: 0x000445CC
	private void EndSale()
	{
		this.RemoveSaleLocalNotification();
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x000463D4 File Offset: 0x000445D4
	private void UpdateSaleLocalNotification(PayoutSale sale)
	{
		string notification = sale.Notification;
		if (!string.IsNullOrEmpty(notification))
		{
			DateTime dateTime = DateTime.Now.AddSeconds((double)sale.SecondsRemaining);
			LocalNotificationManager.Instance.AddUniqueNotification(notification, dateTime, LocalNotificationManager.NotificationType.SaleExpiryWarning);
		}
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x00046418 File Offset: 0x00044618
	private void RemoveSaleLocalNotification()
	{
		LocalNotificationManager.Instance.RemoveNotifications(LocalNotificationManager.NotificationType.SaleExpiryWarning);
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00046428 File Offset: 0x00044628
	public void OnOffersFetched()
	{
		global::EB.Debug.LogWarning("OnOffersFetched", new object[0]);
		bool isSaleAvailable = this.IsSaleAvailable;
		this.Reset();
		WalletManager walletManager = Hub.Instance.WalletManager;
		this.IsSaleAvailable = walletManager.Sale != null;
		global::EB.Debug.LogWarning("IsSaleAvailable? " + this.IsSaleAvailable, new object[0]);
		if (this.IsSaleAvailable)
		{
			global::EB.Debug.LogWarning("Sale: " + walletManager.Sale.ToString(), new object[0]);
		}
		if (isSaleAvailable && !this.IsSaleAvailable)
		{
			this.EndSale();
		}
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x000464D4 File Offset: 0x000446D4
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x000464D8 File Offset: 0x000446D8
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x000464DC File Offset: 0x000446DC
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04000B02 RID: 2818
	private static SaleManager _this;

	// Token: 0x04000B03 RID: 2819
	private Hub _hub;

	// Token: 0x04000B04 RID: 2820
	private WalletManager _wm;
}
