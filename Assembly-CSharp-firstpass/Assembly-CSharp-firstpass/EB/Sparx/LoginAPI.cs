using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000135 RID: 309
	public class LoginAPI
	{
		// Token: 0x060008CF RID: 2255 RVA: 0x0002ADD8 File Offset: 0x00028FD8
		public LoginAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0002ADE8 File Offset: 0x00028FE8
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
				callback(null, result.hashtable);
			}
			else
			{
				callback(result.localizedError, null);
			}
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002AE58 File Offset: 0x00029058
		public void LoginEmail(string email, string password, Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: LoginEmail " + email, new object[0]);
			Request request = this._endPoint.Post("/login/email");
			request.AddData("email", email);
			request.AddData("password", password);
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0002AEE4 File Offset: 0x000290E4
		public void CreateAccount(string email, string password, string password2, Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: Create Account" + email, new object[0]);
			Request request = this._endPoint.Post("/login/new");
			request.AddData("email", email);
			request.AddData("password", password);
			request.AddData("password2", password2);
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0002AF7C File Offset: 0x0002917C
		public void CreateTempAccount(Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: CreateTempAccount ", new object[0]);
			Request request = this._endPoint.Post("/login/temp");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0002AFE8 File Offset: 0x000291E8
		public void SelectName(string name, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/login/name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0002B040 File Offset: 0x00029240
		public void LoginUDID(Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: LoginUDID ", new object[0]);
			Request request = this._endPoint.Post("/login/udid");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002B0AC File Offset: 0x000292AC
		public void LoginFacebook(string access_token, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/login/facebook");
			request.AddData("udid", Device.UniqueIdentifier);
			request.AddData("access_token", access_token);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0002B114 File Offset: 0x00029314
		public void LoginFacebookEditor(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/facebook/editor");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0002B170 File Offset: 0x00029370
		public void GetFacebookAccessToken(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Get("/facebook/editor");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x04000577 RID: 1399
		private EndPoint _endPoint;
	}
}
