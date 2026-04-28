using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000192 RID: 402
	public class SodaManager : SubSystem
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0003577C File Offset: 0x0003397C
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x00035784 File Offset: 0x00033984
		public bool ShouldShowBomb { get; private set; }

		// Token: 0x06000C2D RID: 3117 RVA: 0x00035790 File Offset: 0x00033990
		public override void Initialize(Config config)
		{
			this._api = new SodaAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000357A8 File Offset: 0x000339A8
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("wske", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				if (this._plugin == null)
				{
					this._plugin = new GameObject("wske_sdk", new Type[] { typeof(KabamSODAPlugin) }).GetComponent<KabamSODAPlugin>();
					global::UnityEngine.Object.DontDestroyOnLoad(this._plugin.gameObject);
					this._plugin.WskeUrl = Dot.String("wskeUrl", hashtable, string.Empty);
					this._plugin.ClientId = Dot.String("clientId", hashtable, string.Empty);
					this._plugin.MobileKey = Dot.String("mobileKey", hashtable, string.Empty);
					this._plugin.Parser = new SodaManager.JSONParserImpl();
					this._plugin.OnCertificateExpired = new Action(this.OnCertificateExpired);
					this._plugin.OnRewardRedeemed = new Action<KabamSODAPlugin.Reward>(this.OnRewardRedeemed);
					this._plugin.OnVisibilityChanged = new Action<bool>(this.OnVisibilityChanged);
					this._plugin.Initialize();
				}
				this._playerId = Dot.String("playerId", hashtable, string.Empty);
				string text = Dot.String("playerCertificate", hashtable, string.Empty);
				this._plugin.SODALogin(this._playerId, text, null, null);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00035914 File Offset: 0x00033B14
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00035918 File Offset: 0x00033B18
		public void ShowUI()
		{
			this._plugin.SODAStartGUI();
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00035928 File Offset: 0x00033B28
		private void OnRewardRedeemed(KabamSODAPlugin.Reward reward)
		{
			KabamSODAPlugin.Receipt receiptInfo = reward.ReceiptInfo;
			Debug.Log("WSKE Reward Redeem. Player {0} redeemed {1} for {2} loyalty points at {3} with transaction {4}", new object[] { receiptInfo.PlayerId, receiptInfo.ProductId, receiptInfo.Price, receiptInfo.PurchaseTime, receiptInfo.TransactionId });
			this._api.RedeemLoyaltyReward(reward, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("WSKE Reward Redeem Failed. Error:{0}", new object[] { err });
				}
				else
				{
					SodaManager.RedeemReport redeemReport = new SodaManager.RedeemReport(data);
					if (redeemReport.Success)
					{
						if (this._plugin != null)
						{
							this._plugin.SODAFulfillReward(redeemReport.TransactionID);
						}
					}
					else
					{
						Debug.LogError("WSKE Not reporting an error, but wasn't successful.", new object[0]);
					}
				}
			});
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0003599C File Offset: 0x00033B9C
		private void OnVisibilityChanged(bool showBomb)
		{
			this.ShouldShowBomb = showBomb;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000359A8 File Offset: 0x00033BA8
		private void OnCertificateExpired()
		{
			this._api.GenerateCertificate(delegate(string err, string certificate)
			{
				if (!string.IsNullOrEmpty(certificate) && this._plugin != null)
				{
					this._plugin.SODALogin(this._playerId, certificate, null, null);
				}
			});
		}

		// Token: 0x040006F2 RID: 1778
		private SodaAPI _api;

		// Token: 0x040006F3 RID: 1779
		private KabamSODAPlugin _plugin;

		// Token: 0x040006F4 RID: 1780
		private string _playerId = string.Empty;

		// Token: 0x02000193 RID: 403
		public class RedeemReport
		{
			// Token: 0x06000C36 RID: 3126 RVA: 0x00035A80 File Offset: 0x00033C80
			public RedeemReport(Hashtable data = null)
			{
				this.TransactionID = string.Empty;
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (data != null)
				{
					this.TransactionID = Dot.String("transactionId", data, string.Empty);
					ArrayList arrayList = Dot.Array("rewards", data, new ArrayList());
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							RedeemerItem redeemerItem = new RedeemerItem(hashtable);
							if (redeemerItem.IsValid)
							{
								list.Add(redeemerItem);
							}
						}
					}
				}
				this.Rewards = list.ToArray();
			}

			// Token: 0x06000C37 RID: 3127 RVA: 0x00035B60 File Offset: 0x00033D60
			public override string ToString()
			{
				return string.Format("TransactionID:{0} Rewards:{1}", this.TransactionID, this.Rewards.Length);
			}

			// Token: 0x170001BA RID: 442
			// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00035B80 File Offset: 0x00033D80
			public bool Success
			{
				get
				{
					return !string.IsNullOrEmpty(this.TransactionID);
				}
			}

			// Token: 0x040006F6 RID: 1782
			public readonly string TransactionID;

			// Token: 0x040006F7 RID: 1783
			public readonly RedeemerItem[] Rewards;
		}

		// Token: 0x02000194 RID: 404
		private class JSONParserImpl : KabamSODAPlugin.JSONParser
		{
			// Token: 0x06000C3A RID: 3130 RVA: 0x00035B98 File Offset: 0x00033D98
			public object Parse(string str)
			{
				return JSON.Parse(str);
			}
		}
	}
}
