using System;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x02000214 RID: 532
	public class Null : IStrategy
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x00044D74 File Offset: 0x00042F74
		public string Version
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x00044D78 File Offset: 0x00042F78
		public void Init(string gameObjectName)
		{
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00044D7C File Offset: 0x00042F7C
		public void ShowUI()
		{
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00044D80 File Offset: 0x00042F80
		public void Configure(string clientId, string mobileKey, string wskeUrl, string unityVersion)
		{
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00044D84 File Offset: 0x00042F84
		public void Login(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00044D88 File Offset: 0x00042F88
		public void LogRevenue(KabamTransactionData data)
		{
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00044D8C File Offset: 0x00042F8C
		public void FulfillReward(string transactionId)
		{
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00044D90 File Offset: 0x00042F90
		public void SetRewardPayload(string payload)
		{
		}
	}
}
