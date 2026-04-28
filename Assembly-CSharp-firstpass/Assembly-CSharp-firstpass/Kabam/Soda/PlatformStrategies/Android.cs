using System;
using Kabam.SimpleJSON;
using UnityEngine;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x02000211 RID: 529
	public class Android : IStrategy
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x00044854 File Offset: 0x00042A54
		private AndroidJavaObject PlayerActivity
		{
			get
			{
				if (Android._playerActivity == null)
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						Android._playerActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					}
				}
				return Android._playerActivity;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x000448C0 File Offset: 0x00042AC0
		private AndroidJavaClass ApiClass
		{
			get
			{
				if (Android._apiClass == null)
				{
					Android._apiClass = new AndroidJavaClass("com.kabam.soda.unity.UnityKabamSession");
				}
				return Android._apiClass;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x000448F4 File Offset: 0x00042AF4
		public string Version
		{
			get
			{
				if (this.version == null)
				{
					this.version = "Android " + this.ApiClass.CallStatic<string>("getVersion", new object[0]);
				}
				return this.version;
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x00044930 File Offset: 0x00042B30
		public void Init(string gameObjectName)
		{
			this.ApiClass.CallStatic("init", new object[2]);
			this.ApiClass.CallStatic("setReceiverObjectName", new object[] { gameObjectName });
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x00044970 File Offset: 0x00042B70
		public void ShowUI()
		{
			if (this.PlayerActivity != null)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.kabam.soda.SodaActivity"))
				{
					using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", new object[] { this.PlayerActivity, androidJavaClass }))
					{
						this.PlayerActivity.Call("startActivity", new object[] { androidJavaObject });
					}
				}
			}
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x00044A24 File Offset: 0x00042C24
		public void Login(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
			if (string.IsNullOrEmpty(languageCode) || string.IsNullOrEmpty(countryCode))
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale"))
				{
					using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]))
					{
						languageCode = androidJavaObject.Call<string>("getLanguage", new object[0]);
						countryCode = androidJavaObject.Call<string>("getCountry", new object[0]);
						Debug.Log("Got locale from Android: " + languageCode + "_" + countryCode);
					}
				}
			}
			if (this.ApiClass != null)
			{
				using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.util.Locale", new object[] { languageCode, countryCode }))
				{
					this.ApiClass.CallStatic("login", new object[] { playerId, playerCertificate, androidJavaObject2 });
				}
			}
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x00044B6C File Offset: 0x00042D6C
		public void LogRevenue(KabamTransactionData data)
		{
			JSONNode jsonnode = new JSONClass();
			jsonnode["packageName"] = data.PackageName;
			jsonnode["orderId"] = data.OrderId;
			jsonnode["productId"] = data.ProductId;
			jsonnode["developerPayload"] = data.DeveloperPayload;
			jsonnode["purchaseTime"] = data.PurchaseTime;
			jsonnode["purchaseState"] = data.PurchaseState;
			jsonnode["purchaseToken"] = data.PurchaseToken;
			this.ApiClass.CallStatic("createRevenueEvent", new object[] { jsonnode.ToString() });
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00044C38 File Offset: 0x00042E38
		public void FulfillReward(string transactionId)
		{
			this.ApiClass.CallStatic("fulfillReward", new object[] { transactionId });
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00044C54 File Offset: 0x00042E54
		public void SetRewardPayload(string payload)
		{
			this.ApiClass.CallStatic("setRewardPayload", new object[] { payload });
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00044C70 File Offset: 0x00042E70
		public void Configure(string clientId, string mobileKey, string wskeUrl, string unityVersion)
		{
			this.ApiClass.CallStatic("config", new object[] { clientId, mobileKey, wskeUrl, unityVersion });
		}

		// Token: 0x040008BD RID: 2237
		private static volatile AndroidJavaObject _playerActivity;

		// Token: 0x040008BE RID: 2238
		private static volatile AndroidJavaClass _apiClass;

		// Token: 0x040008BF RID: 2239
		private string version;
	}
}
