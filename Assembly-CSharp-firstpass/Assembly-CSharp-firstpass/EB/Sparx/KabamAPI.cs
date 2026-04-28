using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000134 RID: 308
	public class KabamAPI
	{
		// Token: 0x060008C2 RID: 2242 RVA: 0x0002A644 File Offset: 0x00028844
		public KabamAPI(EndPoint endpoint, Language locale)
		{
			this._endPoint = endpoint;
			this._deviceInfo = Version.GetDeviceInfo();
			this._udid = Device.UniqueIdentifier;
			this._lang = Localizer.GetOldLanguageCode(locale);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0002A6A4 File Offset: 0x000288A4
		private void HandleLoginResult(Response result, Action<string, Hashtable> callback)
		{
			if (result.sucessful)
			{
				string text = Dot.String("stoken", result.hashtable, null);
				if (!string.IsNullOrEmpty(text))
				{
					this._endPoint.AddData("stoken", text);
					BugReport.AddData("stoken", text);
				}
				string text2 = Dot.String("legacy_udid", result.hashtable, null);
				if (!string.IsNullOrEmpty(text2))
				{
					Debug.Log("Got legacy UDID!:" + text2, new object[0]);
					this._udid = text2;
				}
				callback(null, result.hashtable);
			}
			else
			{
				callback(result.localizedError, result.hashtable);
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002A754 File Offset: 0x00028954
		public static void AddRequestData(Request request)
		{
			request.AddData("platform", Device.MobilePlatform);
			request.AddData("device", Device.DeviceModel);
			request.AddData("version", Version.GetVersion());
			request.AddData("locale", Version.GetLocale());
			request.AddData("cellular", (Application.internetReachability != NetworkReachability.ReachableViaCarrierDataNetwork) ? 0 : 1);
			request.AddData("tz", Version.GetTimeZoneOffset());
			request.AddData("width", Screen.width);
			request.AddData("height", Screen.height);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002A804 File Offset: 0x00028A04
		private void AddData(Request request)
		{
			KabamAPI.AddRequestData(request);
			request.AddData("udid", this._udid);
			request.AddData("info", this._deviceInfo);
			request.AddData("lang", this._lang);
			if (!string.IsNullOrEmpty(this._sha1))
			{
				request.AddData("sha1", this._sha1);
			}
			if (!string.IsNullOrEmpty(this._salt))
			{
				request.AddData("salt", this._salt);
			}
			if (!string.IsNullOrEmpty(this._chal))
			{
				request.AddData("chal", this._chal);
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002A8B0 File Offset: 0x00028AB0
		public void GetSupportUrl(Action<string, object> callback)
		{
			Request request = this._endPoint.Post("/kabam/support");
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.result);
				}
				else
				{
					callback(result.localizedError, result.result);
				}
			});
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0002A8FC File Offset: 0x00028AFC
		public void ForgotPassword(string email, Action<string, object> callback)
		{
			Request request = this._endPoint.Post("/kabam/forgot");
			request.AddData("email", email);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.result);
				}
				else
				{
					callback(result.localizedError, result.result);
				}
			});
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0002A954 File Offset: 0x00028B54
		public void Exists(string fbId, string email, Action<string, Hashtable> callback)
		{
			this._udid = Device.UniqueIdentifier;
			Request request = this._endPoint.Post("/kabam/exists");
			request.AddData("fbId", fbId);
			request.AddData("email", email);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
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

		// Token: 0x060008C9 RID: 2249 RVA: 0x0002A9C4 File Offset: 0x00028BC4
		public void Login(string naid, string email, string password, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/login");
			request.AddData("email", email);
			request.AddData("naid", naid);
			request.AddData("password", password);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002AAB8 File Offset: 0x00028CB8
		public void LoginGuest(string naid, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/guest");
			request.AddData("naid", naid);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002AB90 File Offset: 0x00028D90
		public void Upgrade(string naid, string email, string password, string password2, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/upgrade");
			request.AddData("email", email);
			request.AddData("naid", naid);
			request.AddData("password", password);
			request.AddData("password2", password2);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002AC90 File Offset: 0x00028E90
		public void Register(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/register");
			request.numRetries = 2;
			request.AddData("legacy", 1);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002ACFC File Offset: 0x00028EFC
		public void LoginFacebook(string naid, string accessToken, string email, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/facebook");
			request.AddData("naid", naid);
			request.AddData("access_token", accessToken);
			if (!string.IsNullOrEmpty(email))
			{
				request.AddData("email", email);
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (!result.sucessful)
				{
					string text = ((result.error != null) ? result.error.ToString() : string.Empty);
					text = ((!string.IsNullOrEmpty(text)) ? result.error.ToString() : "ID_SPARX_ERROR_FACEBOOK");
					FacebookManager.CreateErrorPostRequest(text, result.ToString(), null);
				}
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0002AD80 File Offset: 0x00028F80
		public void SelectName(string name, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x04000570 RID: 1392
		private EndPoint _endPoint;

		// Token: 0x04000571 RID: 1393
		private Hashtable _deviceInfo;

		// Token: 0x04000572 RID: 1394
		private string _udid;

		// Token: 0x04000573 RID: 1395
		private string _lang;

		// Token: 0x04000574 RID: 1396
		public string _sha1 = string.Empty;

		// Token: 0x04000575 RID: 1397
		public string _salt = string.Empty;

		// Token: 0x04000576 RID: 1398
		public string _chal = string.Empty;
	}
}
