using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using EB.Collections;
using EB.Net;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001A3 RID: 419
	public class HttpEndPoint : EndPoint
	{
		// Token: 0x06000CB6 RID: 3254 RVA: 0x00037628 File Offset: 0x00035828
		public HttpEndPoint(string endPoint, EndPointOptions options)
			: base(endPoint, options)
		{
			if (options.Key != null)
			{
				this._hmac = Hmac.Sha1(options.Key);
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0003768C File Offset: 0x0003588C
		public override void Dispose()
		{
			this.StopKeepAlive();
			base.Dispose();
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0003769C File Offset: 0x0003589C
		public override void StartKeepAlive()
		{
			this.StopKeepAlive();
			if (base.Options.KeepAlive && base.Options.KeepAliveInterval > 0 && !string.IsNullOrEmpty(base.Options.KeepAliveUrl))
			{
				this._interval = Coroutines.SetInterval(new Action(this.OnInterval), base.Options.KeepAliveInterval * 1000 / 4);
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0003771C File Offset: 0x0003591C
		public override void StopKeepAlive()
		{
			Coroutines.ClearInterval(this._interval);
			this._interval = null;
			this._lastActivity = -1;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00037738 File Offset: 0x00035938
		private void OnInterval()
		{
			if (this._lastActivity > 0 && Time.Now - this._lastActivity > base.Options.KeepAliveInterval)
			{
				Request request = this.Post(base.Options.KeepAliveUrl);
				this.Service(request, delegate(Response r)
				{
					if (!r.sucessful && r.fatal)
					{
						Hub.Instance.FatalError(r.localizedError);
					}
				});
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000377AC File Offset: 0x000359AC
		public override void AddData(string name, string value)
		{
			this._data[name] = value;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x000377BC File Offset: 0x000359BC
		public override string GetData(string key)
		{
			object obj = this._data[key];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000377E8 File Offset: 0x000359E8
		private Request Prepare(Request r)
		{
			foreach (object obj in this._data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				r.AddQuery(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
			return r;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0003786C File Offset: 0x00035A6C
		public override int Service(Request request, Action<Response> callback)
		{
			request.userData = callback;
			request.id = this._nextId++;
			this._queue.Enqueue(request);
			this.ServiceNext();
			return request.id;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x000378B0 File Offset: 0x00035AB0
		public override bool IsDone(int requestId)
		{
			return this._doneId >= requestId;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x000378C0 File Offset: 0x00035AC0
		private void ServiceNext()
		{
			if (this._current != null)
			{
				return;
			}
			if (this._queue.Count > 0)
			{
				this._current = this._queue.Dequeue();
				this.Prepare(this._current);
				Coroutines.Run(this.Fetch(this._current));
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0003791C File Offset: 0x00035B1C
		private string Sign(Request r, string method, string data)
		{
			if (base.Options.Key != null)
			{
				StringBuilder stringBuilder = new StringBuilder(2048);
				stringBuilder.Append(method);
				stringBuilder.Append("\n");
				stringBuilder.Append(r.uri.HostAndPort);
				stringBuilder.Append("\n");
				stringBuilder.Append(r.uri.Path);
				stringBuilder.Append("\n");
				stringBuilder.Append(data);
				stringBuilder.Append("\n");
				byte[] array = this._hmac.Hash(Encoding.GetBytes(stringBuilder.ToString()));
				return Encoding.ToBase64String(array);
			}
			return string.Empty;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x000379D0 File Offset: 0x00035BD0
		private WebRequest Generate(Request r, int retry)
		{
			if (Time.Valid)
			{
				r.AddQuery("ts", Time.Now);
			}
			if (retry > 0)
			{
				r.AddQuery("retry", retry);
			}
			WebRequest webRequest;
			if (r.isPost)
			{
				if (!r.data.ContainsKey("nonce"))
				{
					r.AddData("nonce", Nonce.Generate());
				}
				string text = JSON.Stringify(r.data);
				byte[] bytes = Encoding.GetBytes(text);
				string text2 = this.Sign(r, "POST", text);
				r.AddQuery("sig", text2);
				Hashtable hashtable = new Hashtable();
				hashtable["Content-Type"] = "application/json";
				Debug.Log("Post: " + r.url + "\n" + text, new object[0]);
				webRequest = new WebRequest(r.url, bytes, hashtable);
			}
			else
			{
				r.query.Remove("sig");
				string text3 = this.Sign(r, "GET", QueryString.StringifySorted(r.query));
				r.AddQuery("sig", text3);
				Debug.Log("Get: " + r.url, new object[0]);
				webRequest = new WebRequest(r.url);
			}
			webRequest.OnDataCallback = r.dataCallback;
			webRequest.OnHeaders = r.headersCallback;
			webRequest.Start();
			return webRequest;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00037B3C File Offset: 0x00035D3C
		private IEnumerator Fetch(Request req)
		{
			Response res = new Response(req);
			if ((DateTime.Now - HttpEndPoint._lastMemoryCheck).TotalSeconds > 2.0)
			{
				Memory.Update(10000);
				HttpEndPoint._lastMemoryCheck = DateTime.Now;
			}
			int kNumRetries = req.numRetries;
			for (int i = 0; i <= kNumRetries; i++)
			{
				if (!base.HasInternetConnectivity)
				{
					Debug.Log("No internet connectivity", new object[0]);
					res.error = "ID_SPARX_ERROR_NOT_CONNECTED";
					res.fatal = true;
					break;
				}
				if (i > 1)
				{
					yield return new WaitForSeconds(Mathf.Pow(2f, (float)i));
				}
				if (SafeValue.Breach || Memory.Breach)
				{
					res.fatal = true;
					res.error = "ID_SPARX_ERROR_UNKNOWN";
					break;
				}
				WebRequest www = this.Generate(req, i);
				while (!www.isDone)
				{
					yield return 1;
				}
				res.timeTaken = www.responseTime;
				if (www.failure == NetworkFailure.None)
				{
					NewRelicPlugin.LogHttpRequest(www.url, www.statusCode, www.NRTimer, www.bytesSent, www.bytesRecieved, www.text);
				}
				else
				{
					NewRelicPlugin.LogHttpFailure(www.url, www.NRTimer, www.failure);
				}
				if (string.IsNullOrEmpty(www.error) && req.dataCallback != null)
				{
					res.sucessful = true;
					res.fatal = false;
					res.sessionError = false;
					break;
				}
				if (string.IsNullOrEmpty(www.error) && !string.IsNullOrEmpty(www.text))
				{
					res.text = www.text ?? string.Empty;
					Debug.Log("Result: " + res.text, new object[0]);
					res.result = null;
					res.error = null;
					try
					{
						object obj = JSON.Parse(www.text);
						if (obj == null)
						{
							res.error = "Failed to decode json: " + www.text;
						}
						else if (obj is Hashtable)
						{
							Hashtable response = obj as Hashtable;
							res.result = response["result"];
							res.error = response["err"];
							Time.Now = Dot.Integer("ts", response, Time.Now);
							this._lastActivity = Time.Now;
						}
						else
						{
							res.error = "Obj is " + obj.ToString();
						}
					}
					catch (Exception ex2)
					{
						Exception ex = ex2;
						Debug.LogWarning("failed to decode www " + ex, new object[0]);
						res.error = ex;
					}
					if (res.result != null)
					{
						if (res.result is Hashtable)
						{
							res.hashtable = (Hashtable)res.result;
						}
						else if (res.result is ArrayList)
						{
							res.arrayList = (ArrayList)res.result;
						}
						else if (res.result is double)
						{
							res.number = (double)res.result;
						}
						else if (res.result is string)
						{
							res.str = (string)res.result;
						}
					}
					if (res.error == null)
					{
						res.sucessful = true;
						res.fatal = false;
						res.sessionError = false;
						break;
					}
					res.fatal = Dot.Bool("fatal", res.hashtable, true);
					res.sessionError = Dot.Bool("invalid_session", res.hashtable, false);
					if (!Dot.Bool("retry", res.hashtable, true))
					{
						break;
					}
				}
				else
				{
					if (www.statusCode != 0)
					{
						this.PrintError(req, www);
					}
					res.error = www.error ?? "unknown";
					res.fatal = true;
					if (www.statusCode >= 400 && www.statusCode <= 499)
					{
						break;
					}
				}
			}
			this.OnComplete(res);
			yield break;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00037B68 File Offset: 0x00035D68
		private void PrintError(Request r, WebRequest www)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"Url: ",
				r.url,
				" Error: ",
				www.error ?? "null",
				" Status: ",
				www.statusCode
			}), new object[0]);
			if (www.responseHeaders != null && www.responseHeaders.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in www.responseHeaders)
				{
					Debug.LogError("Error Header: {0}:{1}", new object[]
					{
						keyValuePair.Key ?? string.Empty,
						keyValuePair.Value ?? string.Empty
					});
				}
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00037C80 File Offset: 0x00035E80
		private void OnComplete(Response result)
		{
			Request request = result.request;
			if (this._current != result.request)
			{
				Debug.LogError("Something went seriously wrong in the service queue", new object[0]);
			}
			if (request.userData != null && request.userData is Action<Response>)
			{
				Action<Response> action = (Action<Response>)request.userData;
				action(result);
			}
			this._doneId = this._current.id;
			this._current = null;
			this.ServiceNext();
		}

		// Token: 0x0400072A RID: 1834
		private const string SessionKey = "stoken";

		// Token: 0x0400072B RID: 1835
		private EB.Collections.Queue<Request> _queue = new EB.Collections.Queue<Request>();

		// Token: 0x0400072C RID: 1836
		private Hashtable _data = new Hashtable();

		// Token: 0x0400072D RID: 1837
		private Request _current;

		// Token: 0x0400072E RID: 1838
		private int _nextId = 1;

		// Token: 0x0400072F RID: 1839
		private int _doneId;

		// Token: 0x04000730 RID: 1840
		private object _interval;

		// Token: 0x04000731 RID: 1841
		private int _lastActivity = -1;

		// Token: 0x04000732 RID: 1842
		private Hmac _hmac;

		// Token: 0x04000733 RID: 1843
		private static DateTime _lastMemoryCheck = DateTime.Now;
	}
}
