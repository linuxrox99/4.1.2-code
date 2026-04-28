using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000138 RID: 312
	public class ObjectivesAPI
	{
		// Token: 0x060008DE RID: 2270 RVA: 0x0002B34C File Offset: 0x0002954C
		public ObjectivesAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0002B364 File Offset: 0x00029564
		public void FetchObjectives(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/objectives/fetch");
			request.AddData("api", this.ObjectivesAPIVersion);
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

		// Token: 0x060008E0 RID: 2272 RVA: 0x0002B3C0 File Offset: 0x000295C0
		public void ReportObjectives(List<ObjectiveReport> updates, Action<string, Hashtable> callback)
		{
			Hashtable hashtable = new Hashtable();
			foreach (ObjectiveReport objectiveReport in updates)
			{
				if (objectiveReport.IsValid)
				{
					Hashtable hashtable2 = new Hashtable();
					hashtable2["_id"] = objectiveReport.Id;
					hashtable2["n"] = objectiveReport.Increment;
					hashtable[objectiveReport.Category] = hashtable2;
				}
			}
			Request request = this._api.Post("/objectives/report");
			request.AddData("api", this.ObjectivesAPIVersion);
			request.AddData("updates", hashtable);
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

		// Token: 0x060008E1 RID: 2273 RVA: 0x0002B4C8 File Offset: 0x000296C8
		public void ResetObjectives(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/objectives/reset");
			request.AddData("api", this.ObjectivesAPIVersion);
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

		// Token: 0x0400057C RID: 1404
		private readonly int ObjectivesAPIVersion = 1;

		// Token: 0x0400057D RID: 1405
		private EndPoint _api;
	}
}
