using System;
using System.Collections;
using EB;
using EB.Sparx;

// Token: 0x020001F2 RID: 498
public class FlashSaleAPI
{
	// Token: 0x06000C4C RID: 3148 RVA: 0x0004A424 File Offset: 0x00048624
	public FlashSaleAPI(EndPoint api)
	{
		this._api = api;
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x0004A43C File Offset: 0x0004863C
	public void Expire(string saleId, global::EB.Action<string, Hashtable> cb)
	{
		Request request = this._api.Post("/flashsale/expire");
		request.AddData("api", this.FlashSaleAPIVersion);
		request.AddData("id", saleId);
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

	// Token: 0x04000B8D RID: 2957
	private readonly int FlashSaleAPIVersion = 1;

	// Token: 0x04000B8E RID: 2958
	private EndPoint _api;
}
