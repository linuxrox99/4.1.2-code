using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000243 RID: 579
public class LoginListener : MonoBehaviour, global::EB.Sparx.LoginListener
{
	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06000F76 RID: 3958 RVA: 0x0005AA94 File Offset: 0x00058C94
	// (set) Token: 0x06000F77 RID: 3959 RVA: 0x0005AA9C File Offset: 0x00058C9C
	public global::LoginListener.LoginSelect LoginType { get; set; }

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0005AAA8 File Offset: 0x00058CA8
	public bool IsLoggedIn
	{
		get
		{
			return Hub.Instance.State == HubState.Connected;
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0005AAB8 File Offset: 0x00058CB8
	// (set) Token: 0x06000F7A RID: 3962 RVA: 0x0005AAC0 File Offset: 0x00058CC0
	public bool IsLoggingIn
	{
		get
		{
			return this._isLoggingIn;
		}
		set
		{
			if (this._isLoggingIn != value)
			{
				this._isLoggingIn = value;
				ScreenManager.Instance.DisplayLoadingScreen(value, "Login");
			}
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0005AAE8 File Offset: 0x00058CE8
	// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0005AB04 File Offset: 0x00058D04
	public bool JustLoggedIn
	{
		get
		{
			bool justLoggedIn = this._justLoggedIn;
			this._justLoggedIn = false;
			return justLoggedIn;
		}
		private set
		{
			this._justLoggedIn = value;
		}
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x0005AB10 File Offset: 0x00058D10
	private void Awake()
	{
		this.LoginType = global::LoginListener.LoginSelect.Existing;
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x0005AB1C File Offset: 0x00058D1C
	public void Login(bool silent)
	{
		this.IsLoggingIn = true;
		Hub.Instance.LoginManager.Login(false);
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x0005AB38 File Offset: 0x00058D38
	public void Logout()
	{
		this.IsLoggingIn = true;
		Hub.Instance.LoginManager.Logout();
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0005AB50 File Offset: 0x00058D50
	public void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error)
	{
		global::EB.Debug.Log("Show LoginScreen with flags: " + flags.ToString(), new object[0]);
		this._flags = flags;
		this._data = data;
		switch (flags)
		{
		case LoginScreenFlags.NameSelect:
			ScreenManager.Instance.OpenScreen("LoginNameUI", false);
			break;
		default:
			if (flags != LoginScreenFlags.CreateAccount)
			{
				if (flags != LoginScreenFlags.InvalidCredential)
				{
					if (flags != LoginScreenFlags.TermsOfService)
					{
						if (flags == LoginScreenFlags.AllowSkip)
						{
							Hub.Instance.LoginManager.LoginGuest();
						}
						else
						{
							global::EB.Debug.Log("Showing login screen for type: " + this.LoginType.ToString(), new object[0]);
							global::LoginListener.LoginSelect loginType = this.LoginType;
							if (loginType != global::LoginListener.LoginSelect.Create)
							{
								if (loginType != global::LoginListener.LoginSelect.Existing)
								{
									global::EB.Debug.LogWarning("NOT IMPLEMENTED", new object[0]);
									Hub.Instance.LoginManager.LoginGuest();
								}
								else
								{
									LoginExistingUI component = ScreenManager.Instance.OpenPopup("LoginExistingUI", true).GetComponent<LoginExistingUI>();
									if ((flags & LoginScreenFlags.ShowGuestSignin) != LoginScreenFlags.None)
									{
										component.ShowGuestLoginButton();
									}
								}
							}
							else
							{
								LoginCreateUI component2 = ScreenManager.Instance.OpenPopup("LoginCreateUI", true).GetComponent<LoginCreateUI>();
								if ((flags & LoginScreenFlags.AllowBackout) != LoginScreenFlags.None)
								{
									component2.SetAllowBackout(true);
								}
							}
							List<GameObject> loginScreens = this.GetLoginScreens();
							foreach (GameObject gameObject in loginScreens)
							{
								gameObject.SendMessage("SetEmail", PlayerPrefs.GetString("sparx-email", string.Empty), SendMessageOptions.DontRequireReceiver);
								gameObject.SendMessage("SetPassword", PlayerPrefs.GetString("sparx-password", string.Empty), SendMessageOptions.DontRequireReceiver);
							}
						}
					}
					else
					{
						GameObject gameObject2 = ScreenManager.Instance.GetPopup("LoginTosUI");
						if (gameObject2 == null)
						{
							gameObject2 = ScreenManager.Instance.OpenPopup("LoginTosUI", true);
						}
						gameObject2.GetComponent<LoginTosUI>().SetData(data, false);
					}
				}
				else if (!string.IsNullOrEmpty(error))
				{
					ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
					{
						this.InvalidCredentialLogin();
					}), true, 1f);
				}
				else
				{
					this.InvalidCredentialLogin();
				}
			}
			else
			{
				GameObject gameObject3 = ScreenManager.Instance.GetPopup("LoginCreateUI");
				if (gameObject3 == null)
				{
					gameObject3 = ScreenManager.Instance.OpenPopup("LoginCreateUI", true);
				}
				LoginCreateUI component3 = gameObject3.GetComponent<LoginCreateUI>();
				component3.SetData(data);
			}
			break;
		case LoginScreenFlags.AccountMerge:
			if (ScreenManager.Instance.GetPopup("LoginMergeUI") == null)
			{
				GameObject gameObject4 = ScreenManager.Instance.OpenPopup("LoginMergeUI", true);
				gameObject4.GetComponent<LoginMergeUI>().SetData(data);
			}
			break;
		}
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0005AE44 File Offset: 0x00059044
	private void InvalidCredentialLogin()
	{
		if (ScreenManager.Instance.FindScreen("LoginMergeUI", false) == null && !ScreenManager.Instance.IsPopupOpen("LoginExistingUI"))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("LoginExistingUI", true);
			LoginExistingUI component = gameObject.GetComponent<LoginExistingUI>();
			component.onCloseCallback = SafeAction.Wrap(this, delegate
			{
				Hub.Instance.LoginManager.LoginGuest();
			});
		}
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x0005AEC4 File Offset: 0x000590C4
	public void CloseLoginScreen()
	{
		global::EB.Debug.Log("CloseLoginScreen", new object[0]);
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x0005AED8 File Offset: 0x000590D8
	public void EnableInput(bool enabled)
	{
		global::EB.Debug.Log("Enable Input: " + enabled, new object[0]);
		if (!enabled)
		{
			List<GameObject> loginScreens = this.GetLoginScreens();
			if (loginScreens.Count > 0)
			{
				global::EB.Debug.Log("This is a login screen, disabling input!", new object[0]);
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			}
			else
			{
				GameObject activeScreen = ScreenManager.Instance.GetActiveScreen();
				string text = ((!(activeScreen != null)) ? "no screen" : activeScreen.name);
				global::EB.Debug.Log("Not a login screen: " + text, new object[0]);
			}
		}
		else
		{
			ScreenManager.Instance.HideBlockingOperationUI();
		}
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0005AF94 File Offset: 0x00059194
	public void OnLoggedIn()
	{
		global::EB.Debug.Log("Logged In", new object[0]);
		Setup.Instance.LoadTuningData();
		ScreenManager.Instance.gameObject.BroadcastMessage("OnLoggedIn", SendMessageOptions.DontRequireReceiver);
		AchievementManager.OnLoggedInToKabam();
		this.IsLoggingIn = false;
		this.JustLoggedIn = true;
		Setup.Instance.OnLoggedIn();
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x0005AFF0 File Offset: 0x000591F0
	private IEnumerator HandleNameError()
	{
		if (ScreenManager.Instance.GetScreen("LoginNameUI") != null)
		{
			ScreenManager.Instance.CloseScreen("LoginNameUI");
		}
		yield return new WaitForFixedUpdate();
		Hub.Instance.LoginManager.ChangeName();
		yield break;
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x0005B004 File Offset: 0x00059204
	public void OnLoginFailed(string error, bool silent, bool fatal)
	{
		this.IsLoggingIn = false;
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"[",
			global::UnityEngine.Time.frameCount,
			"] Login failed ",
			error,
			" flags is ",
			this._flags.ToString()
		}), new object[0]);
		if (global::UnityEngine.Time.timeScale == 0f)
		{
			global::UnityEngine.Time.timeScale = 1f;
		}
		ScreenManager.Instance.DisplayLoadingScreen(true, "LoginFail");
		base.StartCoroutine("HandleLoginFailed", error);
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x0005B0A0 File Offset: 0x000592A0
	private IEnumerator HandleLoginFailed(string error)
	{
		yield return new WaitForFixedUpdate();
		if (string.IsNullOrEmpty(error))
		{
			global::EB.Debug.Log("Login as guest", new object[0]);
			this.IsLoggingIn = true;
			Hub.Instance.LoginManager.LoginGuest();
		}
		else
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			bool showOops = !error.Contains("email");
			ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (Hub.Instance.LoginManager.LoginState == LoginState.Disconnected)
				{
					global::EB.Debug.Log("Attempt to relogin", new object[0]);
					this.Login(false);
				}
			}), showOops, 1f);
		}
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoginFail");
		yield break;
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x0005B0CC File Offset: 0x000592CC
	public void OnDisconnected(string error)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "OnDisconnected: ", error, ", IsLoggingIn = ", this.IsLoggingIn }), new object[0]);
		if (!this.IsLoggingIn)
		{
			if (!string.IsNullOrEmpty(error))
			{
				if (global::UnityEngine.Time.timeScale == 0f)
				{
					global::UnityEngine.Time.timeScale = 1f;
				}
				ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					base.StartCoroutine(this.HandleDisconnect());
				}));
			}
		}
		else
		{
			ScreenManager.Instance.BroadcastMessage("OnLoggedOut", SendMessageOptions.DontRequireReceiver);
		}
		this.IsLoggingIn = false;
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x0005B17C File Offset: 0x0005937C
	private IEnumerator HandleDisconnect()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_ERROR_DISCONNECT_TITLE", "ID_UI_ERROR_DISCONNECT_DESC", true, true);
		ScreenManager.Instance.DisplayLoadingScreen(true, "Disconnect");
		ScreenManager.Instance.BroadcastMessage("OnDisconnect", SendMessageOptions.DontRequireReceiver);
		Setup.Instance.DestroyAllSequences();
		ScreenManager.Instance.CloseAllScreens();
		ScreenManager.Instance.CloseAllPopups();
		yield return new WaitForFixedUpdate();
		Setup.Instance.LoadMainSceneOnLogin = true;
		this.Login(false);
		ScreenManager.Instance.DisplayLoadingScreen(false, "Disconnect");
		yield break;
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x0005B198 File Offset: 0x00059398
	public void OnOfflineDataLoaded()
	{
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0005B19C File Offset: 0x0005939C
	public void OnNewVersionRequired(string storeUrl)
	{
		ScreenManager.Instance.ShowConfirmation("ID_UI_NEW_BUILD_TITLE", "ID_UI_NEW_BUILD_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			Application.OpenURL(storeUrl);
			this.Login(false);
		});
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x0005B1E0 File Offset: 0x000593E0
	private List<GameObject> GetLoginScreens()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (string text in this.loginScreenNames)
		{
			GameObject gameObject = ScreenManager.Instance.GetPopup(text);
			if (gameObject != null)
			{
				list.Add(gameObject);
			}
			else
			{
				gameObject = ScreenManager.Instance.GetScreen(text);
				if (gameObject != null)
				{
					list.Add(gameObject);
				}
			}
		}
		return list;
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0005B25C File Offset: 0x0005945C
	private GameObject GetTopLoginScreen()
	{
		foreach (string text in this.loginScreenNames)
		{
			GameObject popup = ScreenManager.Instance.GetPopup(text);
			if (popup != null)
			{
				return popup;
			}
		}
		return null;
	}

	// Token: 0x04000E33 RID: 3635
	private LoginScreenFlags _flags;

	// Token: 0x04000E34 RID: 3636
	private Hashtable _data;

	// Token: 0x04000E35 RID: 3637
	private string[] loginScreenNames = new string[] { "ChangeNameUI", "LoginCreateUI", "LoginExistingUI", "LoginMergeUI", "LoginSelectUI", "CameraUI", "ConfirmationUI", "OptionsUI", "MotdPopupUI" };

	// Token: 0x04000E36 RID: 3638
	private bool _isLoggingIn;

	// Token: 0x04000E37 RID: 3639
	private bool _justLoggedIn;

	// Token: 0x02000244 RID: 580
	public enum LoginSelect
	{
		// Token: 0x04000E3B RID: 3643
		Create,
		// Token: 0x04000E3C RID: 3644
		Existing,
		// Token: 0x04000E3D RID: 3645
		Facebook
	}
}
