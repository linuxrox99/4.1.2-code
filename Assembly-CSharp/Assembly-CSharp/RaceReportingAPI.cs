using System;
using System.Collections;
using EB;
using EB.Sparx;

// Token: 0x020001DC RID: 476
public class RaceReportingAPI
{
	// Token: 0x06000BA7 RID: 2983 RVA: 0x00046E20 File Offset: 0x00045020
	public RaceReportingAPI(EndPoint api)
	{
		this._api = api;
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x00046E38 File Offset: 0x00045038
	public void ReportRaceComplete(string id, bool won, bool quit, global::EB.Action<string, Hashtable> cb)
	{
		Request request = this._api.Post("/races/report");
		request.AddData("api", this.RaceReportingAPIVersion);
		request.AddData("id", id);
		request.AddData("won", won);
		request.AddData("quit", quit);
		this._api.Service(request, delegate(Response result)
		{
			if (result.sucessful)
			{
				cb(null, result.hashtable);
			}
			else
			{
				cb(result.localizedError, null);
			}
		});
	}

	// Token: 0x04000B37 RID: 2871
	private readonly int RaceReportingAPIVersion = 1;

	// Token: 0x04000B38 RID: 2872
	private EndPoint _api;
}
