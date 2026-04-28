using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200013D RID: 317
	public class WalletAPI
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x0002BC00 File Offset: 0x00029E00
		public WalletAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0002BC10 File Offset: 0x00029E10
		public void Fetch(Action<string, Hashtable> callback)
		{
			Coroutines.Run(this._Fetch(callback));
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0002BC20 File Offset: 0x00029E20
		public int Credit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("credit", value, reason, callback));
			return next;
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0002BC4C File Offset: 0x00029E4C
		public int Debit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("debit", value, reason, callback));
			return next;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0002BC78 File Offset: 0x00029E78
		public void FetchPayouts(string platform, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/store/payouts");
			request.AddData("platform", platform);
			request.AddData("version", Version.GetVersion());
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

		// Token: 0x06000904 RID: 2308 RVA: 0x0002BCD8 File Offset: 0x00029ED8
		public void FetchOfferUrl(string platform, string offerName, Action<string, string> callback)
		{
			Request request = this._api.Get("/store/offerurl");
			request.AddData("offer", offerName);
			request.AddData("platform", platform);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.str);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0002BD34 File Offset: 0x00029F34
		public void FetchOffers(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/store/offers");
			request.AddData("platform", Device.MobilePlatform);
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

		// Token: 0x06000906 RID: 2310 RVA: 0x0002BD88 File Offset: 0x00029F88
		public void VerifyPayout(string platform, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/store/verify-payout");
			request.AddData("data", data);
			request.AddData("platform", platform);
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

		// Token: 0x06000907 RID: 2311 RVA: 0x0002BDE4 File Offset: 0x00029FE4
		public void Verify(string receipt, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/store/verify/" + Device.MobilePlatform);
			request.AddData("receipt", receipt);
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

		// Token: 0x06000908 RID: 2312 RVA: 0x0002BE40 File Offset: 0x0002A040
		private IEnumerator _Fetch(Action<string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/wallet/balance");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback("nsf", null);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002BE6C File Offset: 0x0002A06C
		private IEnumerator _Call(string type, int value, string reason, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/wallet/" + type);
			if (value > 0)
			{
				request.AddData("value", value);
			}
			if (!string.IsNullOrEmpty(reason))
			{
				request.AddData("reason", reason);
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

		// Token: 0x0400058A RID: 1418
		private EndPoint _api;

		// Token: 0x0400058B RID: 1419
		private int _next;

		// Token: 0x0400058C RID: 1420
		private int _done;
	}
}
