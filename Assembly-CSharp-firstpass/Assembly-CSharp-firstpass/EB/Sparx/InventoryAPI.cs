using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000133 RID: 307
	public class InventoryAPI
	{
		// Token: 0x060008B8 RID: 2232 RVA: 0x0002A4C0 File Offset: 0x000286C0
		public InventoryAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002A4D0 File Offset: 0x000286D0
		public int Sync(Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Sync(callback));
			return next;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0002A4F4 File Offset: 0x000286F4
		public int Add(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("add", items, -1, callback));
			return next;
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0002A520 File Offset: 0x00028720
		public int Use(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("use", items, -1, callback));
			return next;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0002A54C File Offset: 0x0002874C
		public int Purchase(Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("purchase", items, cost, callback));
			return next;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0002A578 File Offset: 0x00028778
		public bool IsDone(int id)
		{
			return id < this._done;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002A584 File Offset: 0x00028784
		public Coroutine Wait(int id)
		{
			return Coroutines.Run(this._Wait(id));
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0002A594 File Offset: 0x00028794
		private IEnumerator _Wait(int id)
		{
			while (!this.IsDone(id))
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0002A5C0 File Offset: 0x000287C0
		private IEnumerator _Sync(Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/inventory");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(result.id, null, result.hashtable);
				}
				else
				{
					callback(result.id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002A5EC File Offset: 0x000287EC
		private IEnumerator _Call(string type, Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/inventory/" + type);
			if (cost >= 0)
			{
				request.AddData("cost", cost);
			}
			if (items != null)
			{
				request.AddData("items", items);
			}
			request.AddData("nonce", nonce);
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(id, null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback(id, "nsf", null);
				}
				else
				{
					callback(id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x0400056D RID: 1389
		private EndPoint _api;

		// Token: 0x0400056E RID: 1390
		private int _next;

		// Token: 0x0400056F RID: 1391
		private int _done;
	}
}
