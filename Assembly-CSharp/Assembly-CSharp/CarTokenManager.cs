using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001C9 RID: 457
public class CarTokenManager : MonoBehaviour
{
	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00044900 File Offset: 0x00042B00
	// (set) Token: 0x06000B0A RID: 2826 RVA: 0x00044908 File Offset: 0x00042B08
	public static CarTokenManager Instance { get; private set; }

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00044910 File Offset: 0x00042B10
	public bool GotTokenInfo
	{
		get
		{
			return this._gotTokenInfo;
		}
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x00044918 File Offset: 0x00042B18
	private void Awake()
	{
		CarTokenManager.Instance = this;
		this._carTokenData = new Dictionary<string, CarTokenManager.TokenInfo>();
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0004492C File Offset: 0x00042B2C
	private void Update()
	{
		if (this._expiryTime > 0 && global::EB.Time.Now > this._expiryTime)
		{
			this.BuildTokenData();
			ScreenManager.Instance.BroadcastMessage("CarTokensUpdated", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x00044964 File Offset: 0x00042B64
	public void Initialize()
	{
		this.hub = Hub.Instance;
		this.GetCars();
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x00044978 File Offset: 0x00042B78
	public CarTokenManager.TokenInfo GetCarTokenInfo(string carName)
	{
		CarTokenManager.TokenInfo tokenInfo = null;
		return (!this._carTokenData.TryGetValue(carName, out tokenInfo)) ? CarTokenManager.TokenInfo.Empty : tokenInfo;
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x000449A8 File Offset: 0x00042BA8
	public void Refresh(global::EB.Action<bool> cb)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Get("/carinfo/check");
		request.AddData("hash", this._checkHash);
		instance.ApiEndPoint.Service(request, delegate(Response response)
		{
			if (response.sucessful)
			{
				string text = Dot.String("check", response.hashtable, null);
				if (text != null)
				{
					this._serverData = response.hashtable;
					this.BuildTokenData();
				}
				cb(true);
			}
			else
			{
				cb(false);
			}
		});
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x00044A0C File Offset: 0x00042C0C
	public void BuyCar(string carName, global::EB.Action<string, string> cb)
	{
		CarTokenManager.TokenInfo carTokenInfo = this.GetCarTokenInfo(carName);
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/cars/buyCarWithTokens2");
		string text = CarDB.TrimCarNamePrefix(carName);
		request.AddData("carName", text);
		request.AddData("hash", carTokenInfo.versionID);
		request.AddData("set", carTokenInfo.setID);
		instance.ApiEndPoint.Service(request, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
				string text2 = Dot.String("_id", response.hashtable, string.Empty);
				cb(null, text2);
			}
			else
			{
				cb(response.localizedError, null);
			}
		});
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x00044A98 File Offset: 0x00042C98
	public void SellCar(CarManager.CarRecord carRecord, global::EB.Action<string> cb)
	{
		Hub instance = Hub.Instance;
		CarTokenManager.TokenInfo tokenInfo = this.GetCarTokenInfo(carRecord.recipe.Name);
		if (!string.IsNullOrEmpty(carRecord.recipe.PrestigeCar))
		{
			tokenInfo = this.GetCarTokenInfo(carRecord.recipe.PrestigeCar);
		}
		Request request = instance.ApiEndPoint.Post("/cars/sellCarForTokens");
		request.AddData("carId", carRecord.carId);
		request.AddData("carClass", carRecord.recipe.CarClass);
		request.AddData("hash", tokenInfo.versionID);
		request.AddData("set", tokenInfo.setID);
		instance.ApiEndPoint.Service(request, delegate(Response response)
		{
			if (response.sucessful)
			{
				cb(null);
			}
			else
			{
				cb(response.localizedError);
			}
		});
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x00044B6C File Offset: 0x00042D6C
	private void GetCars()
	{
		global::EB.Debug.Log("GachaManager > GetTables > Do request ...", new object[0]);
		Request request = this.hub.ApiEndPoint.Get("/carinfo");
		this.hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this._serverData = response.hashtable;
				this._gotTokenInfo = this.BuildTokenData();
			}
			else
			{
				global::EB.Debug.LogError("Error: /carinfo/getCars '{0}'", new object[] { response.error.ToString() });
				Coroutines.SetTimeout(SafeAction.Wrap(this, delegate
				{
					this.GetCars();
				}), 5000);
			}
		}));
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x00044BC4 File Offset: 0x00042DC4
	private bool BuildTokenData()
	{
		bool flag = false;
		this._carTokenData.Clear();
		this._expiryTime = -1;
		if (this._serverData != null)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = Dot.Array("sets", this._serverData, arrayList);
			string text = Dot.String("hash", this._serverData, string.Empty);
			this._checkHash = Dot.String("check", this._serverData, string.Empty);
			int now = global::EB.Time.Now;
			foreach (object obj in arrayList2)
			{
				string text2 = Dot.String("_id", obj, string.Empty);
				ArrayList arrayList3 = Dot.Array("items", obj, arrayList);
				foreach (object obj2 in arrayList3)
				{
					string text3 = Dot.String("name", obj2, string.Empty);
					if (!string.IsNullOrEmpty(text3))
					{
						int num = Dot.Integer("ts", obj2, -1);
						if (num <= 0 || num >= now)
						{
							string text4 = "car_attribute_" + text3;
							if (!this._carTokenData.ContainsKey(text4))
							{
								if ((this._expiryTime == -1 || num < this._expiryTime) && num != -1)
								{
									this._expiryTime = num;
								}
								int num2 = Dot.Integer("buy", obj2, -1);
								int num3 = Dot.Integer("sell", obj2, -1);
								int num4 = Dot.Integer("sale", obj2, -1);
								CarTokenManager.TokenInfo tokenInfo = new CarTokenManager.TokenInfo(text, text2, num2, num3, num4, num);
								this._carTokenData[text4] = tokenInfo;
								flag = true;
							}
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x04000AD7 RID: 2775
	private const int RetryTime = 5000;

	// Token: 0x04000AD8 RID: 2776
	private Hub hub;

	// Token: 0x04000AD9 RID: 2777
	private bool _gotTokenInfo;

	// Token: 0x04000ADA RID: 2778
	private Dictionary<string, CarTokenManager.TokenInfo> _carTokenData;

	// Token: 0x04000ADB RID: 2779
	private Hashtable _serverData;

	// Token: 0x04000ADC RID: 2780
	private string _checkHash = string.Empty;

	// Token: 0x04000ADD RID: 2781
	private int _expiryTime = -1;

	// Token: 0x020001CA RID: 458
	public class TokenInfo
	{
		// Token: 0x06000B17 RID: 2839 RVA: 0x00044E74 File Offset: 0x00043074
		public TokenInfo(string version, string set, int buy, int sell, int onSale, int saleTime)
		{
			this.versionID = version;
			this.setID = set;
			this.buyPrice = buy;
			this.sellValue = sell;
			this.onSalePrice = onSale;
			this.saleExpiryTime = saleTime;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00044EC8 File Offset: 0x000430C8
		public int saleTimeRemaining
		{
			get
			{
				int num = this.saleExpiryTime - global::EB.Time.Now;
				return (num <= 0) ? (-1) : num;
			}
		}

		// Token: 0x04000ADF RID: 2783
		public static CarTokenManager.TokenInfo Empty = new CarTokenManager.TokenInfo(string.Empty, string.Empty, -1, -1, -1, -1);

		// Token: 0x04000AE0 RID: 2784
		public readonly string versionID;

		// Token: 0x04000AE1 RID: 2785
		public readonly string setID;

		// Token: 0x04000AE2 RID: 2786
		public readonly int buyPrice;

		// Token: 0x04000AE3 RID: 2787
		public readonly int sellValue;

		// Token: 0x04000AE4 RID: 2788
		public readonly int onSalePrice;

		// Token: 0x04000AE5 RID: 2789
		public readonly int saleExpiryTime;
	}
}
