using System;

namespace EB.Sparx
{
	// Token: 0x02000131 RID: 305
	public class GameCenterAPI
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x00029F64 File Offset: 0x00028164
		public GameCenterAPI(EndPoint ep)
		{
			this._ep = ep;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00029F74 File Offset: 0x00028174
		public void SetGameCenterId(string gameCenterId, string gameCenterName, Action<string> callback)
		{
			Request request = this._ep.Post("/gamecenter/id");
			request.AddData("gcid", gameCenterId);
			request.AddData("gcname", gameCenterName);
			this._ep.Service(request, delegate(Response result)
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

		// Token: 0x0400056A RID: 1386
		private EndPoint _ep;
	}
}
