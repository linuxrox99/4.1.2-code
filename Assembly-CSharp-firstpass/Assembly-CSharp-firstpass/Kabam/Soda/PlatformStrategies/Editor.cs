using System;
using UnityEngine;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x02000212 RID: 530
	public class Editor : IStrategy
	{
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x00044CA4 File Offset: 0x00042EA4
		public string Version
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00044CA8 File Offset: 0x00042EA8
		public void Init(string gameObjectName)
		{
			Debug.Log(string.Format("SODA Init: {0}", gameObjectName));
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00044CBC File Offset: 0x00042EBC
		public void ShowUI()
		{
			Debug.Log("SODA ShowUI");
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00044CC8 File Offset: 0x00042EC8
		public void Configure(string clientId, string mobileKey, string wskeUrl, string unityVersion)
		{
			Debug.Log(string.Format("SODA Configure:\n\tclientId: {0}\n\tmobileKey: {1}\n\twskeUrl: {2}\n\tunityVersion: {3}", new object[] { clientId, mobileKey, wskeUrl, unityVersion }));
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00044CFC File Offset: 0x00042EFC
		public void Login(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
			Debug.Log(string.Format("SODA Login:\n\tplayerId: {0}\n\tplayerCertificate: {1}\n\tlanguageCode: {2}\n\tcountryCode: {3}", new object[] { playerId, playerCertificate, languageCode, countryCode }));
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x00044D30 File Offset: 0x00042F30
		public void LogRevenue(KabamTransactionData data)
		{
			Debug.Log(string.Format("SODA LogRevenue: {0}", data));
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00044D44 File Offset: 0x00042F44
		public void FulfillReward(string transactionId)
		{
			Debug.Log(string.Format("SODA FulfillReward: {0}", transactionId));
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00044D58 File Offset: 0x00042F58
		public void SetRewardPayload(string payload)
		{
			Debug.Log(string.Format("SODA SetRewardPayload: {0}", payload));
		}
	}
}
