using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000152 RID: 338
	public class LoginManagerKabam : LoginManager
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0002DB00 File Offset: 0x0002BD00
		public string Country
		{
			get
			{
				return this._country;
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0002DB08 File Offset: 0x0002BD08
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new KabamAPI(base.Hub.ApiEndPoint, config.Locale);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0002DB38 File Offset: 0x0002BD38
		private void OnSilentRegister(string error, Hashtable data)
		{
			this._naid = Dot.String("naid", data, string.Empty);
			this._country = Dot.String("country", data, string.Empty);
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0002DB74 File Offset: 0x0002BD74
		public void GetSupportUrl(Action<string, string> callback)
		{
			this._api.GetSupportUrl(delegate(string err, object res)
			{
				callback(err, Dot.String("url", res, null));
			});
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0002DBA8 File Offset: 0x0002BDA8
		public override void Login(bool silent)
		{
			Debug.Log("Login: " + silent, new object[0]);
			base.IsSilentLoginFlow = silent;
			Coroutines.Run(Protect.CalculateSha1(delegate(string sha1)
			{
				this._api._sha1 = sha1;
				this._api.Register(new Action<string, Hashtable>(this.OnRegister));
			}));
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
		public override void LoginFacebook()
		{
			base.IsSilentLoginFlow = false;
			this._config.Listener.EnableInput(false);
			base.Hub.FacebookManager.Authorize(base.IsSilentLoginFlow, new Action<string>(this.OnFacebookAuthorize));
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002DC2C File Offset: 0x0002BE2C
		public override void MergeAccount(string email, string password, Hashtable data)
		{
			this._config.Listener.EnableInput(false);
			this._api.Login(this._naid, email, password, data, base.GetLoginHandler());
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002DC64 File Offset: 0x0002BE64
		public override void ForgotPassword(string email)
		{
			this._config.Listener.EnableInput(false);
			this._api.ForgotPassword(email, delegate(string err, object obj1)
			{
				this._config.Listener.EnableInput(true);
				if (!string.IsNullOrEmpty(err))
				{
					this._config.Listener.OnLoginFailed(err, this.IsSilentLoginFlow, false);
				}
				else
				{
					this._config.Listener.OnLoginFailed(Localizer.Format("ID_SPARX_ERROR_EMAIL_RESET", new object[] { email }), this.IsSilentLoginFlow, false);
				}
			});
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002DCB4 File Offset: 0x0002BEB4
		public override void LoginEmail(string email, string password)
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			Hashtable hashtable = null;
			this.SaveCredentials(email, password);
			this._api.Login(this._naid, email, password, hashtable, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002DD04 File Offset: 0x0002BF04
		public override void CreateAccount(string email, string password, string password2, Hashtable data)
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this.SaveCredentials(email, password);
			this._api.Upgrade(this._naid, email, password, password2, data, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0002DD54 File Offset: 0x0002BF54
		public override void LoginGuest()
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			Hashtable hashtable = null;
			this._api.LoginGuest(this._naid, hashtable, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002DD98 File Offset: 0x0002BF98
		public override void SelectName(string name, Action<string> callback)
		{
			this._config.Listener.EnableInput(false);
			if (!ProfanityFilter.IsOk(name))
			{
				Coroutines.NextFrame(delegate
				{
					callback("ID_SPARX_ERROR_PROFANITY");
				});
			}
			else
			{
				this._api.SelectName(name, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						callback(err);
						return;
					}
					Hashtable hashtable = Dot.Object("user", data, null);
					if (hashtable != null && this._onlineUser != null)
					{
						this._onlineUser.Update(hashtable);
					}
					callback(string.Empty);
				});
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002DE04 File Offset: 0x0002C004
		private void SaveCredentials(string email, string password)
		{
			Hashtable hashtable = new Hashtable
			{
				{ "email", email },
				{ "password", password }
			};
			SecurePrefs.SetJSON("credentials", hashtable);
			SecurePrefs.Save();
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002DE44 File Offset: 0x0002C044
		private void OnFBInit()
		{
			this._fbInitialized = true;
			this.CalculateHmac();
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0002DE54 File Offset: 0x0002C054
		private void OnRegister(string error, Hashtable data)
		{
			Debug.Log("OnRegister: " + error, new object[0]);
			if (!string.IsNullOrEmpty(error))
			{
				string text = Dot.String("url", data, null);
				if (text != null && !base.IsSilentLoginFlow)
				{
					this._config.Listener.OnNewVersionRequired(text);
				}
				else
				{
					this._config.Listener.OnLoginFailed(error, base.IsSilentLoginFlow, Dot.Bool("fatal", data, false));
				}
				return;
			}
			NewRelicPlugin.Init(Dot.String("newrelic", data, string.Empty));
			this._naid = Dot.String("naid", data, this._naid);
			this._country = Dot.String("country", data, this._country);
			this._loginData = new Hashtable();
			if (string.IsNullOrEmpty(this._naid))
			{
				this._config.Listener.OnLoginFailed(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), base.IsSilentLoginFlow, true);
				return;
			}
			MobileAppTrackerPlugin.SetUserId(this._naid);
			Hashtable hashtable = Dot.Object("adx", data, null);
			if (hashtable != null)
			{
				AdXTracking.reportAppOpen(Dot.String("client_id", hashtable, string.Empty), Dot.String("store_id", hashtable, string.Empty));
			}
			this._salt = Dot.String("salt", data, string.Empty);
			string text2 = Dot.String("fbAppId", data, this._naid);
			string text3 = Dot.String("fbNamespace", data, "Kabam-EBG");
			if (!string.IsNullOrEmpty(text2))
			{
				base.Hub.FacebookManager.SDK.Init(text2, new Action(this.OnFBInit));
			}
			else
			{
				this.CalculateHmac();
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002E010 File Offset: 0x0002C210
		private void CalculateHmac()
		{
			Coroutines.Run(Protect.CalculateHmac(this._salt, delegate(string challenge)
			{
				this._api._salt = this._salt;
				this._api._chal = challenge;
				object json = SecurePrefs.GetJSON("credentials");
				string text = Dot.String("email", json, string.Empty);
				string text2 = Dot.String("password", json, string.Empty);
				Debug.Log("Checking stored user credentials - email:" + string.IsNullOrEmpty(text).ToString() + ", password:" + string.IsNullOrEmpty(text2).ToString(), new object[0]);
				int @int = SecurePrefs.GetInt("facebooklogin", 0);
				if (this._fbInitialized && @int != 0)
				{
					this.LoginFacebook();
				}
				else if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					this._api.Login(this._naid, text, text2, null, base.GetLoginHandler());
				}
				else if (base.IsSilentLoginFlow)
				{
					this._api.LoginGuest(this._naid, null, base.GetLoginHandler());
				}
				else
				{
					base.ShowLoginScreen();
				}
			}));
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0002E030 File Offset: 0x0002C230
		public override void Disconnect(bool isLogout)
		{
			base.Disconnect(isLogout);
			this._naid = string.Empty;
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0002E044 File Offset: 0x0002C244
		public override void Logout()
		{
			this._naid = string.Empty;
			SecurePrefs.DeleteKey(new string[] { "credentials" });
			SecurePrefs.DeleteKey(new string[] { "user" });
			SecurePrefs.DeleteKey(new string[] { "guestlogin" });
			SecurePrefs.DeleteKey(new string[] { "facebooklogin" });
			base.Hub.Disconnect(true);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002E0B4 File Offset: 0x0002C2B4
		private void OnFacebookAuthorize(string err)
		{
			Debug.Log("Kabam:OnFacebookAuthorize {0}", new object[] { err });
			if (!string.IsNullOrEmpty(err))
			{
				this._config.Listener.EnableInput(true);
				this._config.Listener.OnLoginFailed(err, base.IsSilentLoginFlow, false);
				return;
			}
			this._config.Listener.EnableInput(false);
			object json = SecurePrefs.GetJSON("credentials");
			string text = null;
			if (json != null)
			{
				text = Dot.String("email", json, string.Empty);
				Debug.Log("Have email! " + text, new object[0]);
			}
			this._api.LoginFacebook(this._naid, base.Hub.FacebookManager.AccessToken, text, base.GetLoginHandler());
		}

		// Token: 0x040005E0 RID: 1504
		private KabamAPI _api;

		// Token: 0x040005E1 RID: 1505
		private string _naid = string.Empty;

		// Token: 0x040005E2 RID: 1506
		private string _country = string.Empty;

		// Token: 0x040005E3 RID: 1507
		private string _salt = string.Empty;
	}
}
