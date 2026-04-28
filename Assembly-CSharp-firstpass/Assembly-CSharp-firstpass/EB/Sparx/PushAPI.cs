using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200013B RID: 315
	public class PushAPI
	{
		// Token: 0x060008F9 RID: 2297 RVA: 0x0002BA6C File Offset: 0x00029C6C
		public PushAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0002BA7C File Offset: 0x00029C7C
		public void GetPushToken(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/push/token");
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

		// Token: 0x060008FB RID: 2299 RVA: 0x0002BAC0 File Offset: 0x00029CC0
		public void SetApplePushToken(string token, Action<string> callback)
		{
			Request request = this._api.Post("/push/apple");
			request.AddData("token", token);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(result.localizedError);
				}
			});
		}

		// Token: 0x04000587 RID: 1415
		private EndPoint _api;
	}
}
