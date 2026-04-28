using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020001E5 RID: 485
public class KabamSODAPlugin : MonoBehaviour
{
	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06000F0C RID: 3852 RVA: 0x0003E6A4 File Offset: 0x0003C8A4
	private AndroidJavaObject PlayerActivity
	{
		get
		{
			if (KabamSODAPlugin._playerActivity == null)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					KabamSODAPlugin._playerActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				}
			}
			return KabamSODAPlugin._playerActivity;
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0003E710 File Offset: 0x0003C910
	private AndroidJavaClass ApiClass
	{
		get
		{
			if (KabamSODAPlugin._apiClass == null)
			{
				KabamSODAPlugin._apiClass = new AndroidJavaClass("com.kabam.soda.unity.UnityKabamSession");
			}
			return KabamSODAPlugin._apiClass;
		}
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x0003E744 File Offset: 0x0003C944
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x0003E754 File Offset: 0x0003C954
	public void Initialize()
	{
		if (!string.IsNullOrEmpty(this.WskeUrl) && !string.IsNullOrEmpty(this.ClientId) && !string.IsNullOrEmpty(this.MobileKey) && this.Parser != null && !this._initialized)
		{
			string unityVersion = Application.unityVersion;
			try
			{
				this.ApiClass.CallStatic("config", new object[] { this.ClientId, this.MobileKey, this.WskeUrl, unityVersion });
				this.ApiClass.CallStatic("init", new object[2]);
				this.ApiClass.CallStatic("setReceiverObjectName", new object[] { base.gameObject.name });
				this._initialized = true;
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogError("Failed to initialize SODA: " + ex.ToString(), new object[0]);
			}
		}
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x0003E868 File Offset: 0x0003CA68
	public void SODAStartGUI()
	{
		global::EB.Debug.Log("Calling KabamSODA GUI", new object[0]);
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

	// Token: 0x06000F11 RID: 3857 RVA: 0x0003E92C File Offset: 0x0003CB2C
	public void SODALogin(string playerId, string playerCertificate, string languageCode, string countryCode)
	{
		if (!this._initialized)
		{
			global::EB.Debug.Log("SODALogin not initialized", new object[0]);
			return;
		}
		global::EB.Debug.Log(string.Concat(new string[] { "Logging Player In To Kabam SODA.  Player Id: ", playerId, ", Player Certificate: ", playerCertificate, ", Locale: ", languageCode, "_", countryCode }), new object[0]);
		if (languageCode == null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale"))
			{
				using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]))
				{
					languageCode = androidJavaObject.Call<string>("getLanguage", new object[0]);
					countryCode = androidJavaObject.Call<string>("getCountry", new object[0]);
					global::EB.Debug.Log("Got locale from Android: " + languageCode + "_" + countryCode, new object[0]);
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

	// Token: 0x06000F12 RID: 3858 RVA: 0x0003EACC File Offset: 0x0003CCCC
	private void SODAOnReward(string message)
	{
		global::EB.Debug.Log("Kabam SODA Reward Redeemed: " + message, new object[0]);
		KabamSODAPlugin.Reward reward = null;
		try
		{
			reward = new KabamSODAPlugin.Reward(message, this.Parser);
		}
		catch (Exception ex)
		{
			global::EB.Debug.Log(string.Format("Failed to parse reward:\n{0}", ex.ToString()), new object[0]);
		}
		if (reward != null && this.OnRewardRedeemed != null)
		{
			this.OnRewardRedeemed(reward);
		}
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x0003EB60 File Offset: 0x0003CD60
	private void SODAOnVisibilityChange(string message)
	{
		global::EB.Debug.Log("Kabam SODA Visibility Changed: " + message, new object[0]);
		bool flag = false;
		try
		{
			IDictionary dictionary = this.Parser.Parse(message) as IDictionary;
			bool.TryParse(dictionary["visible"].ToString(), out flag);
		}
		catch
		{
		}
		if (this.OnVisibilityChanged != null)
		{
			this.OnVisibilityChanged(flag);
		}
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x0003EBF0 File Offset: 0x0003CDF0
	private void SODAOnCertificateExpired(string message)
	{
		global::EB.Debug.Log("Kabam SODA Player Certificate Expired: " + message, new object[0]);
		if (this.OnCertificateExpired != null)
		{
			this.OnCertificateExpired();
		}
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x0003EC2C File Offset: 0x0003CE2C
	public void SODAFulfillReward(string transactionId)
	{
		if (this.ApiClass != null)
		{
			this.ApiClass.CallStatic("fulfillReward", new object[] { transactionId });
		}
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x0003EC60 File Offset: 0x0003CE60
	public void SODASetRewardPayload(string payload)
	{
		if (this.ApiClass != null)
		{
			this.ApiClass.CallStatic("setRewardPayload", new object[] { payload });
		}
	}

	// Token: 0x04000822 RID: 2082
	private static volatile AndroidJavaObject _playerActivity;

	// Token: 0x04000823 RID: 2083
	private static volatile AndroidJavaClass _apiClass;

	// Token: 0x04000824 RID: 2084
	public string WskeUrl = "https://api.wske.kabam.com";

	// Token: 0x04000825 RID: 2085
	public string ClientId = string.Empty;

	// Token: 0x04000826 RID: 2086
	public string MobileKey = string.Empty;

	// Token: 0x04000827 RID: 2087
	public KabamSODAPlugin.JSONParser Parser;

	// Token: 0x04000828 RID: 2088
	public global::System.Action<bool> OnVisibilityChanged;

	// Token: 0x04000829 RID: 2089
	public global::System.Action<KabamSODAPlugin.Reward> OnRewardRedeemed;

	// Token: 0x0400082A RID: 2090
	public global::System.Action OnCertificateExpired;

	// Token: 0x0400082B RID: 2091
	private bool _initialized;

	// Token: 0x020001E6 RID: 486
	public interface JSONParser
	{
		// Token: 0x06000F17 RID: 3863
		object Parse(string str);
	}

	// Token: 0x020001E7 RID: 487
	public class Reward
	{
		// Token: 0x06000F18 RID: 3864 RVA: 0x0003EC94 File Offset: 0x0003CE94
		public Reward(string json, KabamSODAPlugin.JSONParser parser)
		{
			IDictionary dictionary = parser.Parse(json) as IDictionary;
			this.Signature = dictionary["signature"].ToString();
			this.Receipt = dictionary["receipt"].ToString();
			this.ReceiptInfo = new KabamSODAPlugin.Receipt(this.Receipt, parser);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0003ECF4 File Offset: 0x0003CEF4
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x0003ECFC File Offset: 0x0003CEFC
		public string Signature { get; private set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0003ED08 File Offset: 0x0003CF08
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0003ED10 File Offset: 0x0003CF10
		public string Receipt { get; private set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0003ED1C File Offset: 0x0003CF1C
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x0003ED24 File Offset: 0x0003CF24
		public KabamSODAPlugin.Receipt ReceiptInfo { get; private set; }
	}

	// Token: 0x020001E8 RID: 488
	public class Receipt
	{
		// Token: 0x06000F1F RID: 3871 RVA: 0x0003ED30 File Offset: 0x0003CF30
		public Receipt(string receipt, KabamSODAPlugin.JSONParser parser)
		{
			IDictionary dictionary = parser.Parse(receipt) as IDictionary;
			this.ClientId = dictionary["clientId"].ToString();
			this.PlayerId = dictionary["playerId"].ToString();
			this.ProductId = dictionary["productId"].ToString();
			this.Price = Convert.ToInt32(dictionary["price"]);
			this.Status = dictionary["status"].ToString();
			this.TransactionId = dictionary["transactionId"].ToString();
			this.PurchaseTime = DateTime.Parse(dictionary["purchaseTime"].ToString());
			this.DeveloperPayload = dictionary["developerPayload"].ToString();
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x0003EE08 File Offset: 0x0003D008
		// (set) Token: 0x06000F21 RID: 3873 RVA: 0x0003EE10 File Offset: 0x0003D010
		public string ClientId { get; private set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0003EE1C File Offset: 0x0003D01C
		// (set) Token: 0x06000F23 RID: 3875 RVA: 0x0003EE24 File Offset: 0x0003D024
		public string PlayerId { get; private set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x0003EE30 File Offset: 0x0003D030
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x0003EE38 File Offset: 0x0003D038
		public string ProductId { get; private set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x0003EE44 File Offset: 0x0003D044
		// (set) Token: 0x06000F27 RID: 3879 RVA: 0x0003EE4C File Offset: 0x0003D04C
		public int Price { get; private set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x0003EE58 File Offset: 0x0003D058
		// (set) Token: 0x06000F29 RID: 3881 RVA: 0x0003EE60 File Offset: 0x0003D060
		public string Status { get; private set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0003EE6C File Offset: 0x0003D06C
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x0003EE74 File Offset: 0x0003D074
		public string TransactionId { get; private set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x0003EE80 File Offset: 0x0003D080
		// (set) Token: 0x06000F2D RID: 3885 RVA: 0x0003EE88 File Offset: 0x0003D088
		public DateTime PurchaseTime { get; private set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0003EE94 File Offset: 0x0003D094
		// (set) Token: 0x06000F2F RID: 3887 RVA: 0x0003EE9C File Offset: 0x0003D09C
		public string DeveloperPayload { get; private set; }
	}
}
