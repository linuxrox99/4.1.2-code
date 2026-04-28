using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200011F RID: 287
	public class DataAPI
	{
		// Token: 0x060007D6 RID: 2006 RVA: 0x000279D0 File Offset: 0x00025BD0
		public DataAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000279E0 File Offset: 0x00025BE0
		public void Load(Id userId, string key, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get(string.Format("/ds/{0}/{1}", userId, key));
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback(result.localizedError, null);
			});
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00027A2C File Offset: 0x00025C2C
		public void Save(Id userId, Hashtable data, Action<string> callback)
		{
			Request request = this._api.Post(string.Format("/ds/{0}", userId));
			request.AddData("data", data);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
					return;
				}
				callback(result.localizedError);
			});
		}

		// Token: 0x0400050D RID: 1293
		private EndPoint _api;
	}
}
