using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B6 RID: 694
public class LoginExistingUI : MonoBehaviour
{
	// Token: 0x060013B3 RID: 5043 RVA: 0x0007A274 File Offset: 0x00078474
	public void SetEmail(string email)
	{
		this.email = email;
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x0007A280 File Offset: 0x00078480
	public void SetPassword(string password)
	{
		this.password = password;
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x0007A28C File Offset: 0x0007848C
	public void SetCanSkip(bool canSkip)
	{
		global::EB.Debug.Log("> LoginExistingUI > canSkip > " + canSkip, new object[0]);
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0007A2AC File Offset: 0x000784AC
	public void ShowGuestLoginButton()
	{
		NGUITools.SetActive(this._buttonPlayAsGuest, true);
		NGUITools.SetActive(this._noAccountLabel, true);
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x0007A2C8 File Offset: 0x000784C8
	private void Awake()
	{
		this._buttonPlayAsGuest = Util.GetObjectExactMatch(base.gameObject, "ButtonPlayAsGuest");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(this._buttonPlayAsGuest);
		buttonScript.onButtonClick += this.OnPlayAsGuest;
		NGUITools.SetActive(this._buttonPlayAsGuest, false);
		this._buttonCreateNew = Util.GetObjectExactMatch(base.gameObject, "ButtonCreateNew");
		ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(this._buttonCreateNew);
		buttonScript2.onButtonClick += this.OnCreateNew;
		this._noAccountLabel = Util.GetObjectExactMatch(base.gameObject, "NoAccountLabel");
		this._buttonFacebook = Util.GetObjectExactMatch(base.gameObject, "ButtonFacebook");
		if (this._buttonFacebook != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(this._buttonFacebook);
			buttonScript3.onButtonClick += this.OnLoginFacebook;
		}
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x0007A3A4 File Offset: 0x000785A4
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		this._sliderButton = Util.GetObjectExactMatch(base.gameObject, "SliderButtons");
		this._initialButtonPos = this._sliderButton.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		GameObject gameObject2 = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(gameObject2);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonForgotPassword");
		gameObject2 = Util.GetObjectExactMatch(gameObject, "Background");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		this.pwdButtonBackground = Util.FindComponent<UISlicedSprite>(gameObject2);
		this.pwdButtonQuestionMark = Util.GetObjectExactMatch(gameObject, "Label").GetComponent<UILabel>();
		buttonScript.onButtonClick += this.OnForgotPassword;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject gameObject3 = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(gameObject3);
		UIInput uiinput2 = uiinput;
		uiinput2.onChanged = (UIInput.OnChanged)Delegate.Combine(uiinput2.onChanged, new UIInput.OnChanged(this.OnSubmitEmail));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForEmail);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject3 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		uiinput = Util.FindComponent<UIInput>(gameObject3);
		UIInput uiinput4 = uiinput;
		uiinput4.onChanged = (UIInput.OnChanged)Delegate.Combine(uiinput4.onChanged, new UIInput.OnChanged(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput5 = uiinput;
		uiinput5.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput5.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this._closing = false;
		this.UpdateLoginButton();
		this.UpdatePasswordResetButton();
		this._textInputFields = base.gameObject.GetComponentsInChildren<UIInput>();
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x0007A5E8 File Offset: 0x000787E8
	private void OnLogin(GameObject caller)
	{
		this.enteredEmail = this.email;
		this.enteredPassword = this.password;
		global::EB.Debug.Log("> LoginExistingUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.LoginEmail(this.email, this.password);
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x0007A638 File Offset: 0x00078838
	private void OnLoginFacebook(GameObject caller)
	{
		Hub.Instance.LoginManager.LoginFacebook();
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x0007A64C File Offset: 0x0007884C
	private void OnForgotPassword(GameObject caller)
	{
		if (!string.IsNullOrEmpty(this.email))
		{
			Hub.Instance.LoginManager.ForgotPassword(this.email);
		}
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x0007A674 File Offset: 0x00078874
	private void OnPlayAsGuest(GameObject caller)
	{
		Setup.Instance.introDone = true;
		Setup.Instance.LoadMainSceneOnLogin = true;
		Setup.Instance.CarLoadComplete();
		Setup.Instance.LoadMainScene();
		Hub.Instance.LoginManager.Logout();
		Hub.Instance.LoginManager.LoginGuest();
		if (this.PlayAsGuestCallback != null)
		{
			this.PlayAsGuestCallback();
		}
		this.Close(base.gameObject);
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0007A6EC File Offset: 0x000788EC
	private void OnCreateNew(GameObject caller)
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Create;
		Hub.Instance.LoginManager.UpgradeWithBackout();
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x0007A71C File Offset: 0x0007891C
	private void Close(GameObject go)
	{
		if (this._closing)
		{
			return;
		}
		global::EB.Debug.Log("> LoginExistingUI > OnBack", new object[0]);
		this._closing = true;
		ScreenManager.Instance.ClosePopup("LoginExistingUI");
		if (this.onCloseCallback != null)
		{
			this.onCloseCallback();
		}
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x0007A774 File Offset: 0x00078974
	private void OnSubmitEmail(string text)
	{
		global::EB.Debug.Log("submitting email", new object[0]);
		this.email = text;
		this.UpdateLoginButton();
		this.UpdatePasswordResetButton();
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0007A79C File Offset: 0x0007899C
	private void OnSubmitPassword(string text)
	{
		global::EB.Debug.Log("submitting password", new object[0]);
		this.password = text;
		this.UpdateLoginButton();
		this.UpdatePasswordResetButton();
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x0007A7C4 File Offset: 0x000789C4
	private void Update()
	{
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x0007A7C8 File Offset: 0x000789C8
	private bool HasValidData()
	{
		return (this.enteredEmail != this.email || this.password != this.enteredPassword) && !string.IsNullOrEmpty(this.email) && !string.IsNullOrEmpty(this.password);
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x0007A824 File Offset: 0x00078A24
	private bool HasEmailData()
	{
		return this.enteredEmail != this.email && !string.IsNullOrEmpty(this.email);
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x0007A858 File Offset: 0x00078A58
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled || this.loginButtonEnabled)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x0007A8C8 File Offset: 0x00078AC8
	private void UpdatePasswordResetButton()
	{
		bool flag = this.HasEmailData() || this.HasValidData();
		if (flag != this.pwdResetButtonEnabled || this.pwdResetButtonEnabled)
		{
			this.pwdResetButtonEnabled = flag;
			this.pwdButtonBackground.color = ((!this.pwdResetButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.pwdButtonQuestionMark.color = ((!this.pwdResetButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.pwdButtonBackground.collider.enabled = this.pwdResetButtonEnabled;
		}
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0007A96C File Offset: 0x00078B6C
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x0007A97C File Offset: 0x00078B7C
	private void OnLoggedIn()
	{
		User localUser = Hub.Instance.LoginManager.LocalUser;
		bool hasEmail = localUser.HasEmail;
		if (this._closing || hasEmail)
		{
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x0007A9BC File Offset: 0x00078BBC
	private void OnKeyboardDisplay(bool show)
	{
		if (this._slider == null)
		{
			return;
		}
		if (show)
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos + Vector3.up * this.keyboardSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._sliderButton, EZAnimation.ANIM_MODE.To, this._initialButtonPos + Vector3.up * this.buttonSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._sliderButton, EZAnimation.ANIM_MODE.To, this._initialButtonPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
	}

	// Token: 0x040013E4 RID: 5092
	public Color disabledButtonTint;

	// Token: 0x040013E5 RID: 5093
	private string email = string.Empty;

	// Token: 0x040013E6 RID: 5094
	private string password = string.Empty;

	// Token: 0x040013E7 RID: 5095
	private string enteredEmail = string.Empty;

	// Token: 0x040013E8 RID: 5096
	private string enteredPassword = string.Empty;

	// Token: 0x040013E9 RID: 5097
	private Color defaultLoginButtonTint;

	// Token: 0x040013EA RID: 5098
	private UISlicedSprite loginButtonBackground;

	// Token: 0x040013EB RID: 5099
	private UISlicedSprite pwdButtonBackground;

	// Token: 0x040013EC RID: 5100
	private UILabel pwdButtonQuestionMark;

	// Token: 0x040013ED RID: 5101
	private bool loginButtonEnabled = true;

	// Token: 0x040013EE RID: 5102
	private bool pwdResetButtonEnabled = true;

	// Token: 0x040013EF RID: 5103
	private GameObject _slider;

	// Token: 0x040013F0 RID: 5104
	private GameObject _sliderButton;

	// Token: 0x040013F1 RID: 5105
	private GameObject _buttonPlayAsGuest;

	// Token: 0x040013F2 RID: 5106
	private GameObject _noAccountLabel;

	// Token: 0x040013F3 RID: 5107
	private GameObject _buttonFacebook;

	// Token: 0x040013F4 RID: 5108
	private GameObject _buttonCreateNew;

	// Token: 0x040013F5 RID: 5109
	public float keyboardSlideValue = 155f;

	// Token: 0x040013F6 RID: 5110
	public float buttonSlideValue = 45f;

	// Token: 0x040013F7 RID: 5111
	private Vector3 _initialSliderPos;

	// Token: 0x040013F8 RID: 5112
	private Vector3 _initialButtonPos;

	// Token: 0x040013F9 RID: 5113
	private bool _closing;

	// Token: 0x040013FA RID: 5114
	public global::EB.Action onCloseCallback;

	// Token: 0x040013FB RID: 5115
	public global::EB.Action PlayAsGuestCallback;

	// Token: 0x040013FC RID: 5116
	public bool ShouldShowGuestButton;

	// Token: 0x040013FD RID: 5117
	private UIInput[] _textInputFields = new UIInput[0];
}
