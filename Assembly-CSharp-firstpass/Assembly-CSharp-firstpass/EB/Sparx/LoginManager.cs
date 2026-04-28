using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000171 RID: 369
	public abstract class LoginManager : SubSystem
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00031FC4 File Offset: 0x000301C4
		public User LocalUser
		{
			get
			{
				return this._onlineUser ?? this._offlineUser;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00031FDC File Offset: 0x000301DC
		public Id LocalUserId
		{
			get
			{
				if (this.LocalUser != null)
				{
					return this.LocalUser.Id;
				}
				return Id.Null;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00031FFC File Offset: 0x000301FC
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00032004 File Offset: 0x00030204
		public LoginState LoginState { get; private set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00032010 File Offset: 0x00030210
		public Hashtable LoginData
		{
			get
			{
				return this._loginData;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00032018 File Offset: 0x00030218
		// (set) Token: 0x06000ACD RID: 2765 RVA: 0x00032020 File Offset: 0x00030220
		public bool IsSilentLoginFlow { get; protected set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x0003202C File Offset: 0x0003022C
		public bool IsGuestAccount
		{
			get
			{
				return this._onlineUser == null || !this._onlineUser.HasEmail;
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0003204C File Offset: 0x0003024C
		public override void Initialize(Config config)
		{
			this._config = config.LoginConfig;
			this.LoginState = LoginState.Disconnected;
			if (this._config.Listener == null)
			{
				throw new ApplicationException("Missing Login Listener");
			}
			this._offlineUser = base.Hub.UserManager.GetUser(new Hashtable { 
			{
				"uid",
				Id.Offline
			} });
			this._loginData = new Hashtable();
		}

		// Token: 0x06000AD0 RID: 2768
		public abstract void Login(bool silent);

		// Token: 0x06000AD1 RID: 2769
		public abstract void LoginEmail(string email, string password);

		// Token: 0x06000AD2 RID: 2770
		public abstract void LoginGuest();

		// Token: 0x06000AD3 RID: 2771
		public abstract void LoginFacebook();

		// Token: 0x06000AD4 RID: 2772
		public abstract void Logout();

		// Token: 0x06000AD5 RID: 2773
		public abstract void ForgotPassword(string email);

		// Token: 0x06000AD6 RID: 2774
		public abstract void MergeAccount(string email, string password, Hashtable data);

		// Token: 0x06000AD7 RID: 2775
		public abstract void CreateAccount(string email, string password, string password2, Hashtable data);

		// Token: 0x06000AD8 RID: 2776
		public abstract void SelectName(string name, Action<string> callback);

		// Token: 0x06000AD9 RID: 2777 RVA: 0x000320C0 File Offset: 0x000302C0
		public virtual void ChangeName()
		{
			this._loginData = null;
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.NameSelect;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000320F0 File Offset: 0x000302F0
		public virtual void Upgrade()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.None, null, string.Empty);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00032110 File Offset: 0x00030310
		public virtual void UpgradeWithGuestBtn()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.ShowGuestSignin, null, string.Empty);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00032134 File Offset: 0x00030334
		public virtual void UpgradeWithBackout()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.AllowBackout, null, string.Empty);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00032158 File Offset: 0x00030358
		protected Action<string, Hashtable> GetLoginHandler()
		{
			if (this.IsSilentLoginFlow)
			{
				return new Action<string, Hashtable>(this.OnSilentLoginResult);
			}
			return new Action<string, Hashtable>(this.OnLoginResult);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0003218C File Offset: 0x0003038C
		protected void ClearLoginData()
		{
			this._loginData = new Hashtable();
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0003219C File Offset: 0x0003039C
		protected void SetState(LoginState state)
		{
			LoginState loginState = this.LoginState;
			this.LoginState = state;
			if (loginState != state || state == LoginState.LoggedIn)
			{
				base.Hub.SendMessage("OnLoginStateChanged", state);
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x000321DC File Offset: 0x000303DC
		protected void ShowLoginScreen()
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.AllowSkip;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0003220C File Offset: 0x0003040C
		protected void ShowNameSelect()
		{
			this.SetState(LoginState.NameSelect);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.NameSelect;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0003223C File Offset: 0x0003043C
		protected void ShowAccountMerge(Hashtable data)
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.AccountMerge;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, data, string.Empty);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0003226C File Offset: 0x0003046C
		protected void ShowCreateAccount(Hashtable data)
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.CreateAccount;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, data, string.Empty);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0003229C File Offset: 0x0003049C
		protected void OnSilentLoginResult(string error, Hashtable data)
		{
			this._config.Listener.EnableInput(true);
			Hashtable hashtable = Dot.Object("user", data, null);
			if (!string.IsNullOrEmpty(error) || hashtable == null)
			{
				this._config.Listener.OnLoginFailed(string.Empty, true, false);
			}
			else
			{
				this.OnLoginResult(null, data);
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000322FC File Offset: 0x000304FC
		protected void OnLoginResult(string error, Hashtable data)
		{
			this._config.Listener.EnableInput(true);
			if (string.IsNullOrEmpty(error))
			{
				Hashtable hashtable = Dot.Object("user", data, null);
				this._onlineUser = base.Hub.UserManager.GetUser(hashtable);
				this._loginData = Dot.Object("data", data, this._loginData);
				string text = string.Empty;
				text = Dot.String("naid", data, text);
				OtherLevelsPlugin.Instance.naid = text;
				this._offlineUser.Update(hashtable);
				this._offlineUser.Save("user");
				BugReport.AddData("uid", this._onlineUser.Id.ToString());
				if (this._config.RequireName && (!this.LocalUser.HasName || !ProfanityFilter.IsOk(this.LocalUser.Name)) && !this.IsSilentLoginFlow)
				{
					this.SetState(LoginState.NameSelect);
					this.ShowNameSelect();
				}
				else
				{
					SecurePrefs.SetInt("guestlogin", (!this.LocalUser.IsGuest) ? 0 : 1);
					if (this._fbInitialized)
					{
						SecurePrefs.SetInt("facebooklogin", (!this.LocalUser.HasFacebookId || !base.Hub.FacebookManager.IsLoggedIn) ? 0 : 1);
					}
					this.SetState(LoginState.LoggedIn);
				}
				return;
			}
			if (Dot.Bool("merge", data, false))
			{
				this.ShowAccountMerge(data);
				return;
			}
			if (Dot.Bool("create", data, false))
			{
				this.ShowCreateAccount(data);
				return;
			}
			if (Dot.Bool("invalid_credentials", data, false))
			{
				LoginScreenFlags loginScreenFlags = LoginScreenFlags.InvalidCredential;
				this._config.Listener.ShowLoginScreen(loginScreenFlags, data, error);
				return;
			}
			string text2 = Dot.String("url", data, null);
			if (!string.IsNullOrEmpty(text2))
			{
				if (this.IsSilentLoginFlow)
				{
					this._config.Listener.OnLoginFailed(error, this.IsSilentLoginFlow, Dot.Bool("fatal", data, false));
				}
				else
				{
					this._config.Listener.OnNewVersionRequired(text2);
				}
				return;
			}
			bool flag = Dot.Bool("fatal", data, false);
			if (flag || this._onlineUser == null)
			{
				SecurePrefs.DeleteKey(new string[] { "credentials" });
				SecurePrefs.DeleteKey(new string[] { "guestlogin" });
				SecurePrefs.DeleteKey(new string[] { "facebooklogin" });
			}
			if (this._onlineUser != null && flag)
			{
				base.FatalError(error);
			}
			else
			{
				this._config.Listener.OnLoginFailed(error, this.IsSilentLoginFlow, flag);
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000325B8 File Offset: 0x000307B8
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginManager.<>f__switch$map4 == null)
				{
					LoginManager.<>f__switch$map4 = new Dictionary<string, int>(1) { { "logout", 0 } };
				}
				int num;
				if (LoginManager.<>f__switch$map4.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.LogError("Got forced logout from the server {0}", new object[] { payload });
						string text2 = "ID_SPARX_ERROR_UNKNOWN";
						if (payload != null)
						{
							string text3 = payload.ToString();
							if (Localizer.HasString(text3))
							{
								text2 = text3;
							}
						}
						base.FatalError(Localizer.GetString(text2));
					}
				}
			}
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00032658 File Offset: 0x00030858
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00032664 File Offset: 0x00030864
		public override void Disconnect(bool isLogout)
		{
			this._onlineUser = null;
			this.LoginState = LoginState.Disconnected;
		}

		// Token: 0x04000665 RID: 1637
		public const string kCachedUserKey = "user";

		// Token: 0x04000666 RID: 1638
		public const string kIsGuestLogin = "guestlogin";

		// Token: 0x04000667 RID: 1639
		public const string kUserCredentials = "credentials";

		// Token: 0x04000668 RID: 1640
		public const string kIsFacebookLogin = "facebooklogin";

		// Token: 0x04000669 RID: 1641
		protected LoginConfig _config;

		// Token: 0x0400066A RID: 1642
		protected User _offlineUser;

		// Token: 0x0400066B RID: 1643
		protected User _onlineUser;

		// Token: 0x0400066C RID: 1644
		protected Hashtable _loginData;

		// Token: 0x0400066D RID: 1645
		protected bool _fbInitialized;
	}
}
