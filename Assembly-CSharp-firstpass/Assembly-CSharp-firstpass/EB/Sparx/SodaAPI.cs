using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200013C RID: 316
	public class SodaAPI
	{
		// Token: 0x060008FC RID: 2300 RVA: 0x0002BB10 File Offset: 0x00029D10
		public SodaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0002BB28 File Offset: 0x00029D28
		public void GenerateCertificate(Action<string, string> cb)
		{
			Request request = this._api.Post("/wske/cert");
			request.AddData("api", this.SodaAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.str);
				}
				else
				{
					Debug.LogError("GenerateCertificate Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0002BB84 File Offset: 0x00029D84
		public void RedeemLoyaltyReward(KabamSODAPlugin.Reward reward, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/wske/redeem");
			request.AddData("api", this.SodaAPIVersion);
			request.AddData("signature", reward.Signature);
			request.AddData("receipt", reward.Receipt);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.LogError("RedeemLoyaltyReward Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04000588 RID: 1416
		private readonly int SodaAPIVersion = 1;

		// Token: 0x04000589 RID: 1417
		private EndPoint _api;
	}
}
