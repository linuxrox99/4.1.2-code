using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000136 RID: 310
	public class LoginRewardsAPI
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x0002B1CC File Offset: 0x000293CC
		public LoginRewardsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0002B1E4 File Offset: 0x000293E4
		public void ClaimReward(int x, int y, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/loginrewards/claim");
			request.AddData("api", this.LoginRewardsAPIVersion);
			request.AddData("x", this.LoginRewardsAPIVersion);
			request.AddData("y", this.LoginRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0002B26C File Offset: 0x0002946C
		public void FetchLoginRewardsStatus(Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/loginrewards/fetch");
			request.AddData("api", this.LoginRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04000578 RID: 1400
		private readonly int LoginRewardsAPIVersion = 1;

		// Token: 0x04000579 RID: 1401
		private EndPoint _api;
	}
}
