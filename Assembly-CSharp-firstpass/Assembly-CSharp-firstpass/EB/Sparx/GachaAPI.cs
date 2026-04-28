using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000130 RID: 304
	public class GachaAPI
	{
		// Token: 0x060008A2 RID: 2210 RVA: 0x00029D44 File Offset: 0x00027F44
		public GachaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00029D5C File Offset: 0x00027F5C
		public void Refresh(string checkHash, Action<string, List<GachaGroup>, string> cb)
		{
			Request request = this._api.Get("/gacha/refresh");
			request.AddData("api", this.GachaAPIVersion);
			request.AddData("hash", checkHash);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					this.OnGachaData(result.hashtable, delegate(List<GachaGroup> groups, string updatedCheckHash)
					{
						cb(null, groups, updatedCheckHash);
					});
				}
				else
				{
					cb(result.localizedError, new List<GachaGroup>(), checkHash);
				}
			});
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00029DD8 File Offset: 0x00027FD8
		public void PickFromBox(string group, string version, string set, string box, string payment, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/gacha/pick");
			request.AddData("group", group);
			request.AddData("api", this.GachaAPIVersion);
			request.AddData("version", version);
			request.AddData("set", set);
			request.AddData("box", box);
			request.AddData("payment", payment);
			request.AddData("nonce", Nonce.Generate());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					Debug.Log("PickFromBox Error: {0}", new object[] { result.localizedError });
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00029E84 File Offset: 0x00028084
		public void SyncTokens(Action<string, List<GachaTokenCount>> cb)
		{
			Request request = this._api.Get("/gacha/getTokens");
			request.AddData("api", this.GachaAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					Hashtable hashtable;
					if (result.arrayList != null)
					{
						hashtable = new Hashtable();
						hashtable["tokens"] = result.arrayList;
					}
					else
					{
						hashtable = result.hashtable;
					}
					List<GachaTokenCount> list = this.OnTokens(hashtable);
					cb(null, list);
				}
				else
				{
					cb(result.localizedError, new List<GachaTokenCount>());
				}
			});
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00029EE8 File Offset: 0x000280E8
		public void OnGachaData(Hashtable data, Action<List<GachaGroup>, string> cb)
		{
			List<GachaGroup> list = null;
			string text = Dot.String("check", data, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				list = Dot.List<GachaGroup>("groups", data, null);
			}
			if (list == null)
			{
				list = new List<GachaGroup>();
			}
			cb(list, text);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00029F34 File Offset: 0x00028134
		private List<GachaTokenCount> OnTokens(Hashtable data)
		{
			List<GachaTokenCount> list = null;
			if (data != null)
			{
				list = Dot.List<GachaTokenCount>("tokens", data, null);
			}
			if (list == null)
			{
				list = new List<GachaTokenCount>();
			}
			return list;
		}

		// Token: 0x04000568 RID: 1384
		private readonly int GachaAPIVersion = 6;

		// Token: 0x04000569 RID: 1385
		private EndPoint _api;
	}
}
