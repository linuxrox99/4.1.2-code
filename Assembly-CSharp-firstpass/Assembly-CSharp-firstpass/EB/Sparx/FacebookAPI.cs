using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000129 RID: 297
	public class FacebookAPI
	{
		// Token: 0x0600083A RID: 2106 RVA: 0x00028924 File Offset: 0x00026B24
		public FacebookAPI(string access_token)
		{
			this._accessToken = access_token;
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00028940 File Offset: 0x00026B40
		public Coroutine Post(string uri, Hashtable parameters, Action<string, object> callback)
		{
			return Coroutines.Run(this._Graph("POST", uri, parameters, callback));
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00028958 File Offset: 0x00026B58
		public Coroutine Get(string uri, Hashtable parameters, Action<string, object> callback)
		{
			return Coroutines.Run(this._Graph("GET", uri, parameters, callback));
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00028970 File Offset: 0x00026B70
		private int GetStatusCode(WWW www)
		{
			string text;
			if (www.responseHeaders.TryGetValue("STATUS", out text))
			{
				string[] array = text.Split(new char[] { ' ' });
				if (array.Length > 2)
				{
					int num = 0;
					int.TryParse(array[1], out num);
					return num;
				}
			}
			return 0;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000289C0 File Offset: 0x00026BC0
		private static WWWForm BuildForm(Hashtable options)
		{
			WWWForm wwwform = new WWWForm();
			options.Remove("access_token");
			foreach (object obj in options)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				object key = dictionaryEntry.Key;
				object value = dictionaryEntry.Value;
				string text = value.ToString();
				if (value is byte[])
				{
					wwwform.AddBinaryData(key.ToString(), (byte[])value);
				}
				else
				{
					if (value is ICollection)
					{
						text = JSON.Stringify(value);
					}
					wwwform.AddField(key.ToString(), text);
				}
			}
			return wwwform;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00028A9C File Offset: 0x00026C9C
		private IEnumerator _Graph(string method, string uri, Hashtable parameters, Action<string, object> callback)
		{
			string url = "https://graph.facebook.com" + uri;
			if (parameters == null)
			{
				parameters = new Hashtable();
			}
			string fullUrl = url;
			if (method == "POST")
			{
				fullUrl = url + "?access_token=" + this._accessToken;
			}
			else
			{
				parameters["access_token"] = this._accessToken;
				fullUrl = url + "?" + QueryString.Stringify(parameters);
				if (this._cache.ContainsKey(fullUrl))
				{
					Debug.Log("FromCache: " + fullUrl, new object[0]);
					callback(null, this._cache[fullUrl]);
					yield break;
				}
			}
			string lastError = string.Empty;
			for (int i = 0; i < 5; i++)
			{
				WWW www = null;
				if (method == "POST")
				{
					WWWForm form = FacebookAPI.BuildForm(parameters);
					www = new WWW(fullUrl, form);
				}
				else
				{
					www = new WWW(fullUrl);
				}
				Debug.Log("url: " + www.url, new object[0]);
				yield return www;
				int status = this.GetStatusCode(www);
				if (string.IsNullOrEmpty(www.error))
				{
					string text = www.text;
					try
					{
						Debug.Log("FbResult: " + text, new object[0]);
						object result = JSON.Parse(text);
						if (method == "GET" && result != null)
						{
							this._cache[fullUrl] = result;
						}
						callback(null, result);
						yield break;
					}
					catch
					{
					}
				}
				else
				{
					if (status >= 400 && status <= 499)
					{
						lastError = www.error;
						break;
					}
					Debug.Log("Error headers: {0} - {1}", new object[] { www.responseHeaders, www.error });
					lastError = www.error;
					yield return new WaitForSeconds(0.5f);
				}
			}
			callback(lastError, null);
			yield break;
		}

		// Token: 0x0400053D RID: 1341
		private const int _numRetries = 5;

		// Token: 0x0400053E RID: 1342
		private string _accessToken;

		// Token: 0x0400053F RID: 1343
		private Hashtable _cache = new Hashtable();
	}
}
