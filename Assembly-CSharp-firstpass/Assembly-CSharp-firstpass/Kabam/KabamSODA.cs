using System;
using Kabam.SimpleJSON;
using Kabam.Soda.PlatformStrategies;
using UnityEngine;

namespace Kabam
{
	// Token: 0x020001E3 RID: 483
	public class KabamSODA : MonoBehaviour
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x0003E30C File Offset: 0x0003C50C
		private IStrategy Strategy
		{
			get
			{
				if (this._strategy == null)
				{
					this._strategy = new Android();
				}
				return this._strategy;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x0003E32C File Offset: 0x0003C52C
		public string Version
		{
			get
			{
				return this.Strategy.Version ?? "Unknown";
			}
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0003E348 File Offset: 0x0003C548
		protected void SODAConfig(string clientId, string mobileKey, string wskeUrl)
		{
			string unityVersion = Application.unityVersion;
			this.Strategy.Configure(clientId, mobileKey, wskeUrl, unityVersion);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0003E36C File Offset: 0x0003C56C
		protected void SODAInit()
		{
			Debug.Log("Initializing Kabam SODA");
			this.Strategy.Init(base.gameObject.name);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0003E39C File Offset: 0x0003C59C
		public void SODAStartGUI()
		{
			Debug.Log("Calling KabamSODA GUI");
			this.Strategy.ShowUI();
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0003E3B4 File Offset: 0x0003C5B4
		public void SODALogin(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
			Debug.Log(string.Concat(new string[] { "Logging Player In To Kabam SODA.  Player Id: ", playerId, ", Player Certificate: ", playerCertificate, ", Locale: ", languageCode, "_", countryCode }));
			this.Strategy.Login(playerId, playerCertificate, languageCode, countryCode);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0003E414 File Offset: 0x0003C614
		public void SODALogRevenue(KabamTransactionData data)
		{
			this.Strategy.LogRevenue(data);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0003E424 File Offset: 0x0003C624
		public void SODAFulfillReward(string transactionId)
		{
			this.Strategy.FulfillReward(transactionId);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0003E434 File Offset: 0x0003C634
		public void SODASetRewardPayload(string payload)
		{
			this.Strategy.SetRewardPayload(payload);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0003E444 File Offset: 0x0003C644
		protected virtual void SODAOnReward(string message)
		{
			Debug.Log("Kabam SODA Reward Redeemed: " + message);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0003E458 File Offset: 0x0003C658
		protected virtual void SODAOnVisibilityChange(string message)
		{
			Debug.Log("Kabam SODA Visibility Changed: " + message);
			JSONNode jsonnode = JSON.Parse(message);
			bool asBool = jsonnode["visible"].AsBool;
			KabamSODABomb[] componentsInChildren = base.GetComponentsInChildren<KabamSODABomb>();
			foreach (KabamSODABomb kabamSODABomb in componentsInChildren)
			{
				kabamSODABomb.SODAOnVisibilityChange(asBool);
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0003E4C0 File Offset: 0x0003C6C0
		protected virtual void SODAOnCertificateExpired(string message)
		{
			Debug.Log("Kabam SODA Player Certificate Expired: " + message);
		}

		// Token: 0x04000821 RID: 2081
		private IStrategy _strategy;
	}
}
