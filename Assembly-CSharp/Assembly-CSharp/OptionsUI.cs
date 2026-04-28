using System;
using System.Collections;
using System.Collections.Specialized;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class OptionsUI : MonoBehaviour
{
	// Token: 0x06001584 RID: 5508 RVA: 0x0008ADC8 File Offset: 0x00088FC8
	private void Awake()
	{
		this.cr = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cr.DisableInput();
		this._title = Util.GetObjectExactMatch(base.gameObject, "Title");
		this._topBox = Util.GetObjectExactMatch(base.gameObject, "TopBox");
		this._gameBox = Util.GetObjectExactMatch(base.gameObject, "GamesBox");
		this._forumBox = Util.GetObjectExactMatch(base.gameObject, "ForumBox");
		this._supportBox = Util.GetObjectExactMatch(base.gameObject, "SupportBox");
		this._controls = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		this._username = Util.GetObjectExactMatch(base.gameObject, "KabamId");
		this._topBarUI = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.NONE)
		{
			NGUITools.SetActive(this._controls, false);
		}
		this._accountButtons = Util.GetObjectExactMatch(base.gameObject, "AccountButtons");
		this._login = Util.GetObjectExactMatch(this._accountButtons, "ButtonLogin");
		this._logout = Util.GetObjectExactMatch(this._accountButtons, "ButtonLogout");
		this._create = Util.GetObjectExactMatch(base.gameObject, "ButtonCreate");
		this._Legal = Util.GetObjectExactMatch(base.gameObject, "ButtonLegal");
		this._Privacy = Util.GetObjectExactMatch(base.gameObject, "ButtonPrivacy");
		this._fbLogin = Util.GetObjectExactMatch(base.gameObject, "ButtonFBLogout");
		this._termsOfService = Util.GetObjectExactMatch(base.gameObject, "ButtonTos");
		this._anchorFbLoginCreate = Util.GetObjectExactMatch(base.gameObject, "Anchor_FbLoginCreate");
		this._anchorLoginOnly = Util.GetObjectExactMatch(base.gameObject, "Anchor_LoginOnly");
		this._anchorLoginCreate = Util.GetObjectExactMatch(base.gameObject, "Anchor_LoginCreate");
		this._anchorFbLogin = Util.GetObjectExactMatch(base.gameObject, "Anchor_FbLogin");
		this._unitToggle = Util.GetObjectExactMatch(base.gameObject, "ToggleIcon");
		this._locatorMetric = Util.GetObjectExactMatch(base.gameObject, "LocatorMetric");
		this._locatorImperial = Util.GetObjectExactMatch(base.gameObject, "LocatorImperial");
		this._unitToggle.transform.localPosition = ((!Options.UseImperial) ? this._locatorMetric.transform.localPosition : this._locatorImperial.transform.localPosition);
		this._animBG = global::UnityEngine.Object.Instantiate(Resources.Load("UI/ClosingBG")) as GameObject;
		this._animBG.transform.parent = base.gameObject.transform;
		this._animBG.transform.localScale = Vector3.one;
		this._animBG.transform.localPosition = Vector3.zero;
		this.Refresh();
		this._originalPositions.Add(this._title, this._title.transform.localPosition);
		this._originalPositions.Add(this._topBox, this._topBox.transform.localPosition);
		this._originalPositions.Add(this._gameBox, this._gameBox.transform.localPosition);
		this._originalPositions.Add(this._forumBox, this._forumBox.transform.localPosition);
		this._originalPositions.Add(this._supportBox, this._supportBox.transform.localPosition);
		this._originalPositions.Add(this._Legal, this._Legal.transform.localPosition);
		this._originalPositions.Add(this._Privacy, this._Privacy.transform.localPosition);
		this._originalPositions.Add(this._fbLogin, this._fbLogin.transform.localPosition);
		this._originalPositions.Add(this._accountButtons, this._accountButtons.transform.localPosition);
		this._originalPositions.Add(this._create, this._create.transform.localPosition);
		this._originalPositions.Add(this._username, this._username.transform.localPosition);
		this._originalPositions.Add(this._termsOfService, this._termsOfService.transform.localPosition);
		if (EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			this._originalPositions.Add(this._controls, this._controls.transform.localPosition);
		}
		foreach (object obj in this._originalPositions.Keys)
		{
			GameObject gameObject = (GameObject)obj;
			gameObject.transform.localPosition = new Vector3(0f, 5000f, 0f);
		}
		this._playerId = Hub.Instance.LoginManager.LocalUserId;
		this._flagDoubleIcon1 = Util.GetObjectExactMatch(base.gameObject, "FlagDoubleIcon1").GetComponent<UITexture>();
		this._flagDoubleIcon2 = Util.GetObjectExactMatch(base.gameObject, "FlagDoubleIcon2").GetComponent<UITexture>();
		this._flagSingleIcon = Util.GetObjectExactMatch(base.gameObject, "FlagSingleIcon").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._gameBox, "Collider");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, false);
		}
		NGUITools.SetActive(this._flagSingleIcon.transform.parent.parent.gameObject, false);
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x0008B3D4 File Offset: 0x000895D4
	private void Start()
	{
		this._musicSlider = Util.FindComponent<UISlider>(Util.GetObjectExactMatch(base.gameObject, "MusicSlider"));
		this._sfxSlider = Util.FindComponent<UISlider>(Util.GetObjectExactMatch(base.gameObject, "SFXSlider"));
		this._musicSlider.sliderValue = AudioControl.MusicLevel;
		this._sfxSlider.sliderValue = AudioControl.SFXLevel;
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x0008B444 File Offset: 0x00089644
	private IEnumerator AnimateIn()
	{
		ClosingBG closingBG = this._animBG.GetComponent<ClosingBG>();
		while (!closingBG.AnimationFinished)
		{
			yield return new WaitForFixedUpdate();
		}
		float duration = 0.4f;
		float curDelay = 0f;
		float delaySpacer = duration * 0.2f;
		foreach (object obj2 in this._originalPositions.Keys)
		{
			GameObject obj = (GameObject)obj2;
			Vector3 origPos = (Vector3)this._originalPositions[obj];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(3000f, 0f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x0008B460 File Offset: 0x00089660
	private IEnumerator AnimateInButtons()
	{
		float duration = 0.4f;
		float curDelay = 0f;
		float delaySpacer = duration * 0.2f;
		foreach (object obj2 in this._buttonPositions.Keys)
		{
			GameObject obj = (GameObject)obj2;
			Vector3 origPos = (Vector3)this._buttonPositions[obj];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(3000f, 0f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x0008B47C File Offset: 0x0008967C
	private void OnTextureLoaded(Texture2D texture)
	{
		UITexture uitexture = ((Profile.Instance.Language != Language.English) ? this._flagSingleIcon : this._flagDoubleIcon1);
		if (texture != null)
		{
			uitexture.mainTexture = texture;
			uitexture.MakePixelPerfect();
			uitexture.GetComponent<TextureFade>().SetTexture(uitexture);
		}
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x0008B4D0 File Offset: 0x000896D0
	private void OnSecondaryTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._flagDoubleIcon2.mainTexture = texture;
			this._flagDoubleIcon2.MakePixelPerfect();
			this._flagDoubleIcon2.GetComponent<TextureFade>().SetTexture(this._flagDoubleIcon2);
		}
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x0008B518 File Offset: 0x00089718
	private void OnOpenScreen()
	{
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x0008B51C File Offset: 0x0008971C
	private void OnLoggedIn()
	{
		this.Refresh();
		this.AnimateInButtons();
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x0008B52C File Offset: 0x0008972C
	private void OnLoggedOut()
	{
		this.Refresh();
		this.AnimateInButtons();
		if (this._topBarUI != null)
		{
			this._topBarUI.DisableBanners();
		}
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x0008B558 File Offset: 0x00089758
	private void Refresh()
	{
		bool flag = Hub.Instance.State == HubState.Connected;
		global::EB.Debug.Log("loggedIn: " + flag, new object[0]);
		bool flag2 = flag;
		User localUser = Hub.Instance.LoginManager.LocalUser;
		string text = "ID_UI_OPTIONS_GUEST";
		if (flag)
		{
			flag2 = localUser.HasEmail;
			if (localUser.HasEmail)
			{
				text = localUser.Email;
				NGUITools.SetActive(this._create, false);
				NGUITools.SetActive(this._login, false);
				NGUITools.SetActive(this._logout, true);
			}
			else
			{
				NGUITools.SetActive(this._create, true);
				NGUITools.SetActive(this._login, true);
				NGUITools.SetActive(this._logout, false);
			}
		}
		else
		{
			NGUITools.SetActive(this._create, true);
			NGUITools.SetActive(this._login, true);
			NGUITools.SetActive(this._logout, false);
		}
		NGUITools.SetActive(this._termsOfService, Tuning.Instance.ToggleTermsOfServicesButton);
		UIUtils.SetLabelContents(this._username, "KabamId", text);
		if (!Hub.Instance.FacebookManager.IsLoggedIn && flag && localUser.HasEmail)
		{
			NGUITools.SetActive(this._fbLogin, true);
			if (flag2)
			{
				global::EB.Debug.Log("FbLogout", new object[0]);
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._anchorFbLogin, "Anchor_Fb");
				this._fbLogin.transform.position = objectExactMatch.transform.position;
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._anchorFbLogin, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch2.transform.position;
			}
			else
			{
				global::EB.Debug.Log("FbLoginCreate", new object[0]);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch3.transform.position;
				GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_Fb");
				this._fbLogin.transform.position = objectExactMatch4.transform.position;
				GameObject objectExactMatch5 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_Create");
				this._create.transform.position = objectExactMatch5.transform.position;
			}
		}
		else
		{
			NGUITools.SetActive(this._fbLogin, false);
			if (flag2)
			{
				global::EB.Debug.Log("LoginOnly", new object[0]);
				this._accountButtons.transform.position = this._anchorLoginOnly.transform.position;
			}
			else
			{
				global::EB.Debug.Log("LoginCreate", new object[0]);
				GameObject objectExactMatch6 = Util.GetObjectExactMatch(this._anchorLoginCreate, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch6.transform.position;
				GameObject objectExactMatch7 = Util.GetObjectExactMatch(this._anchorLoginCreate, "Anchor_Create");
				this._create.transform.position = objectExactMatch7.transform.position;
			}
		}
		this._buttonPositions.Clear();
		this._buttonPositions.Add(this._fbLogin, this._fbLogin.transform.localPosition);
		this._buttonPositions.Add(this._accountButtons, this._accountButtons.transform.position);
		this._buttonPositions.Add(this._create, this._fbLogin.transform.localPosition);
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0008B8DC File Offset: 0x00089ADC
	private void OnChangeLanguage()
	{
		ScreenManager.Instance.OpenScreen("SelectLanguageUI", false);
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x0008B8F0 File Offset: 0x00089AF0
	private void OnLogin()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Existing;
		Hub.Instance.LoginManager.Upgrade();
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0008B920 File Offset: 0x00089B20
	private void OnCreate()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Create;
		Hub.Instance.LoginManager.Upgrade();
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x0008B950 File Offset: 0x00089B50
	private void OnControlsClicked()
	{
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("ControlsUI", true);
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x0008B994 File Offset: 0x00089B94
	private void OnTermsOfServiceClicked()
	{
		GameObject tos = ScreenManager.Instance.GetPopup("LoginTosUI");
		if (tos == null)
		{
			tos = ScreenManager.Instance.OpenPopup("LoginTosUI", true);
		}
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.TosManager.GetToS(delegate(string obj, object obj1)
		{
			if (obj1 != null)
			{
				tos.GetComponent<LoginTosUI>().SetData((Hashtable)obj1, true);
			}
			else
			{
				ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", null);
				global::EB.Debug.LogError("Did not receive Terms of Service, closing Popup", new object[0]);
				ScreenManager.Instance.ClosePopup("LoginTosUI");
			}
			ScreenManager.Instance.HideBlockingOperationUI();
		});
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x0008BA14 File Offset: 0x00089C14
	private void OnBackClicked()
	{
		this.cr.EnableInput();
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
		if (Hub.Instance.LoginManager.LoginState != LoginState.LoggedIn)
		{
			Setup.Instance.LoadMainSceneOnLogin = true;
			Setup.Instance.Login(false);
		}
		else
		{
			ScreenManager.Instance.CloseScreen();
		}
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x0008BA80 File Offset: 0x00089C80
	private void OnLogout()
	{
		Setup.Instance.Logout();
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x0008BA8C File Offset: 0x00089C8C
	private void OnMusicSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._musicSlider.gameObject, "NoSoundIcon");
		if (this._musicSlider.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		float musicLevel = AudioControl.MusicLevel;
		AudioControl.MusicLevel = this._musicSlider.sliderValue;
		if (musicLevel == 0f && AudioControl.MusicLevel > 0f)
		{
			AudioControl.EnableJukebox(true);
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x0008BB18 File Offset: 0x00089D18
	private void OnSFXSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._sfxSlider.gameObject, "NoSoundIcon");
		if (this._sfxSlider.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.SFXLevel = this._sfxSlider.sliderValue;
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x0008BB80 File Offset: 0x00089D80
	private void OnSupport()
	{
		Hub.Instance.GetManager<LoginManagerKabam>().GetSupportUrl(delegate(string err, string url)
		{
			Application.OpenURL(url);
		});
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x0008BBBC File Offset: 0x00089DBC
	private void OnComingSoon()
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x0008BBCC File Offset: 0x00089DCC
	private void OnLegal()
	{
		ScreenManager.Instance.OpenScreen("LegalTextUI", true);
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x0008BBE0 File Offset: 0x00089DE0
	private void OnPrivacy()
	{
		string url_PRIVACY = Tuning.Instance.URL_PRIVACY;
		Application.OpenURL(url_PRIVACY);
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x0008BC00 File Offset: 0x00089E00
	private void OnMoreGames()
	{
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x0008BC04 File Offset: 0x00089E04
	private void OnForum()
	{
		string text = Tuning.Instance.ForumUrl;
		switch (Localizer.Current)
		{
		case Language.French:
			text = "http://community.kabam.com/forums/forumdisplay.php?944";
			break;
		case Language.Italian:
			text = "http://community.kabam.com/forums/forumdisplay.php?945";
			break;
		case Language.German:
			text = "http://community.kabam.com/forums/forumdisplay.php?986";
			break;
		case Language.Spanish:
			text = "http://community.kabam.com/forums/forumdisplay.php?946";
			break;
		case Language.Russian:
			text = "http://community.kabam.com/forums/forumdisplay.php?948";
			break;
		case Language.Korean:
			text = "http://community.kabam.com/forums/forumdisplay.php?949";
			break;
		}
		global::EB.Debug.Log("OnForum url = " + text, new object[0]);
		if (string.IsNullOrEmpty(text))
		{
			global::EB.Debug.LogError("url for " + Localizer.Current + " is null or empty!!!!", new object[0]);
			text = Tuning.Instance.ForumUrl;
		}
		Application.OpenURL(text);
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x0008BCE8 File Offset: 0x00089EE8
	private void OnToggleUnit()
	{
		Options.UseImperial = !Options.UseImperial;
		AnimatePosition.Do(this._unitToggle, EZAnimation.ANIM_MODE.To, (!Options.UseImperial) ? this._locatorMetric.transform.localPosition : this._locatorImperial.transform.localPosition, new EZAnimation.Interpolator(EZAnimation.sinusIn), Tuning.Instance.ToggleDuration, Tuning.Instance.ToggleDelay, null, null);
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x0008BD60 File Offset: 0x00089F60
	private void OnLoginFacebook(GameObject caller)
	{
		Hub.Instance.LoginManager.LoginFacebook();
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x0008BD74 File Offset: 0x00089F74
	private void OnFBLogout()
	{
		Hub.Instance.FacebookManager.Disconnect(true);
		this.Refresh();
		this.AnimateInButtons();
	}

	// Token: 0x04001587 RID: 5511
	public UIFontBase smallerFontSelector;

	// Token: 0x04001588 RID: 5512
	private GameObject _animBG;

	// Token: 0x04001589 RID: 5513
	private GameObject _title;

	// Token: 0x0400158A RID: 5514
	private GameObject _topBox;

	// Token: 0x0400158B RID: 5515
	private GameObject _gameBox;

	// Token: 0x0400158C RID: 5516
	private GameObject _forumBox;

	// Token: 0x0400158D RID: 5517
	private GameObject _supportBox;

	// Token: 0x0400158E RID: 5518
	private GameObject _controls;

	// Token: 0x0400158F RID: 5519
	private GameObject _accountButtons;

	// Token: 0x04001590 RID: 5520
	private GameObject _login;

	// Token: 0x04001591 RID: 5521
	private GameObject _logout;

	// Token: 0x04001592 RID: 5522
	private GameObject _create;

	// Token: 0x04001593 RID: 5523
	private GameObject _Legal;

	// Token: 0x04001594 RID: 5524
	private GameObject _Privacy;

	// Token: 0x04001595 RID: 5525
	private GameObject _fbLogin;

	// Token: 0x04001596 RID: 5526
	private GameObject _termsOfService;

	// Token: 0x04001597 RID: 5527
	private GameObject _username;

	// Token: 0x04001598 RID: 5528
	private TopBarUI _topBarUI;

	// Token: 0x04001599 RID: 5529
	private UITexture _flagDoubleIcon1;

	// Token: 0x0400159A RID: 5530
	private UITexture _flagDoubleIcon2;

	// Token: 0x0400159B RID: 5531
	private UITexture _flagSingleIcon;

	// Token: 0x0400159C RID: 5532
	private CameraRotation cr;

	// Token: 0x0400159D RID: 5533
	private UISlider _musicSlider;

	// Token: 0x0400159E RID: 5534
	private UISlider _sfxSlider;

	// Token: 0x0400159F RID: 5535
	private GameObject _unitToggle;

	// Token: 0x040015A0 RID: 5536
	private GameObject _locatorMetric;

	// Token: 0x040015A1 RID: 5537
	private GameObject _locatorImperial;

	// Token: 0x040015A2 RID: 5538
	private OrderedDictionary _originalPositions = new OrderedDictionary();

	// Token: 0x040015A3 RID: 5539
	private OrderedDictionary _buttonPositions = new OrderedDictionary();

	// Token: 0x040015A4 RID: 5540
	private Id _playerId;

	// Token: 0x040015A5 RID: 5541
	private GameObject _anchorFbLoginCreate;

	// Token: 0x040015A6 RID: 5542
	private GameObject _anchorLoginOnly;

	// Token: 0x040015A7 RID: 5543
	private GameObject _anchorLoginCreate;

	// Token: 0x040015A8 RID: 5544
	private GameObject _anchorFbLogin;
}
