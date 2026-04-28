using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000137 RID: 311
	public class MOTDAPI
	{
		// Token: 0x060008DC RID: 2268 RVA: 0x0002B2C8 File Offset: 0x000294C8
		public MOTDAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0002B2E0 File Offset: 0x000294E0
		public void FetchStatus(bool templates, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/motd/status");
			request.AddData("api", this.MOTDAPIVersion);
			request.AddData("templates", templates);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400057A RID: 1402
		private readonly int MOTDAPIVersion = 1;

		// Token: 0x0400057B RID: 1403
		private EndPoint _api;
	}
}
