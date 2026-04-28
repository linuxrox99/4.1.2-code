using System;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x02000213 RID: 531
	public interface IStrategy
	{
		// Token: 0x06001084 RID: 4228
		void Init(string gameObjectName);

		// Token: 0x06001085 RID: 4229
		void ShowUI();

		// Token: 0x06001086 RID: 4230
		void Configure(string clientId, string mobileKey, string wskeUrl, string unityVersion);

		// Token: 0x06001087 RID: 4231
		void Login(string playerId, string playerCertificate, string languageCode, string countryCode);

		// Token: 0x06001088 RID: 4232
		void LogRevenue(KabamTransactionData data);

		// Token: 0x06001089 RID: 4233
		void FulfillReward(string transactionId);

		// Token: 0x0600108A RID: 4234
		void SetRewardPayload(string payload);

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600108B RID: 4235
		string Version { get; }
	}
}
