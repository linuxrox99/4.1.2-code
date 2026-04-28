using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001F3 RID: 499
public class FlashSaleManager : SubSystem, Updatable, IRaceReporingClient
{
	// Token: 0x06000C4E RID: 3150 RVA: 0x0004A4A4 File Offset: 0x000486A4
	public FlashSaleManager()
	{
		FlashSaleManager.Instance = this;
		this.ActiveSale = new FlashSaleManager.FlashSale(null);
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0004A4C0 File Offset: 0x000486C0
	// (set) Token: 0x06000C50 RID: 3152 RVA: 0x0004A4C8 File Offset: 0x000486C8
	public static FlashSaleManager Instance { get; private set; }

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0004A4D0 File Offset: 0x000486D0
	// (set) Token: 0x06000C52 RID: 3154 RVA: 0x0004A4D8 File Offset: 0x000486D8
	public FlashSaleManager.FlashSale ActiveSale { get; private set; }

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000C53 RID: 3155 RVA: 0x0004A4E4 File Offset: 0x000486E4
	public string DataLookup
	{
		get
		{
			return "flashsale";
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0004A4EC File Offset: 0x000486EC
	public bool IsReportingComplete
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0004A4F0 File Offset: 0x000486F0
	public void OnReportingData(string error, Hashtable data)
	{
		this.ActiveSale = new FlashSaleManager.FlashSale(data);
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x0004A500 File Offset: 0x00048700
	public void ExpireFlashSale(string saleId)
	{
		this.Api.Expire(saleId, delegate(string error, Hashtable DataLookup)
		{
			this.ActiveSale = new FlashSaleManager.FlashSale(null);
		});
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x0004A51C File Offset: 0x0004871C
	public override void Initialize(Config config)
	{
		this.Api = new FlashSaleAPI(base.Hub.ApiEndPoint);
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0004A534 File Offset: 0x00048734
	public bool UpdateOffline
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x0004A538 File Offset: 0x00048738
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000C5A RID: 3162 RVA: 0x0004A544 File Offset: 0x00048744
	public void Update()
	{
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x0004A548 File Offset: 0x00048748
	public override void Disconnect(bool isLogout)
	{
	}

	// Token: 0x04000B8F RID: 2959
	private FlashSaleAPI Api;

	// Token: 0x020001F4 RID: 500
	public class FlashSale
	{
		// Token: 0x06000C5D RID: 3165 RVA: 0x0004A55C File Offset: 0x0004875C
		public FlashSale(Hashtable data = null)
		{
			this.SaleId = string.Empty;
			List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
			if (data != null)
			{
				this.SaleId = Dot.String("id", data, string.Empty);
				ArrayList arrayList = Dot.Array("discounts", data, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = obj as Hashtable;
					if (hashtable != null)
					{
						string text = Dot.String("car", hashtable, string.Empty);
						int num = Dot.Integer("discount", hashtable, 0);
						if (!string.IsNullOrEmpty(text) && num > 0)
						{
							list.Add(new KeyValuePair<string, int>(text, num));
						}
					}
				}
			}
			this.Discounts = list.ToArray();
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0004A664 File Offset: 0x00048864
		public override string ToString()
		{
			return string.Format("Active:{0} Id:{1} Count:{2}", this.IsActive, this.SaleId, this.Discounts.Length);
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x0004A69C File Offset: 0x0004889C
		public bool IsActive
		{
			get
			{
				return !string.IsNullOrEmpty(this.SaleId) && this.Discounts.Length > 0;
			}
		}

		// Token: 0x04000B92 RID: 2962
		public readonly string SaleId;

		// Token: 0x04000B93 RID: 2963
		public readonly KeyValuePair<string, int>[] Discounts;
	}
}
