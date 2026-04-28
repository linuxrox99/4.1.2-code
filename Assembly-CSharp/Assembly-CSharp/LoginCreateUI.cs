using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B5 RID: 693
public class LoginCreateUI : MonoBehaviour
{
	// Token: 0x060013A0 RID: 5024 RVA: 0x00079B90 File Offset: 0x00077D90
	public void SetEmail(string email)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		this.email = email;
		if (!string.IsNullOrEmpty(email))
		{
			uiinput.text = email;
		}
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x00079BD0 File Offset: 0x00077DD0
	public void SetPassword(string password)
	{
		this.password = password;
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00079BDC File Offset: 0x00077DDC
	public void SetCanSkip(bool canSkip)
	{
		global::EB.Debug.Log("> LoginCreateUI > canSkip > " + canSkip, new object[0]);
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x00079BFC File Offset: 0x00077DFC
	public void SetAllowBackout(bool allow)
	{
		this._canBackout = allow;
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x00079C08 File Offset: 0x00077E08
	public void SetData(Hashtable data)
	{
		this._loginData = data;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		string text = Dot.String("email", this._loginData, string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			this.email = text;
			uiinput.text = text;
			uiinput.enabled = false;
		}
		else
		{
			this.email = string.Empty;
			uiinput.text = this.email;
			uiinput.enabled = true;
		}
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x00079C90 File Offset: 0x00077E90
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		string text = Localizer.Format("ID_UI_LOGIN_INPUT", new object[0]);
		uiinput.defaultText = text;
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x00079CD0 File Offset: 0x00077ED0
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		this._loginButton = gameObject;
		this._initialLoginButtonPos = this._loginButton.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(objectExactMatch);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput2 = uiinput;
		uiinput2.onChanged = (UIInput.OnChanged)Delegate.Combine(uiinput2.onChanged, new UIInput.OnChanged(this.OnSubmitEmail));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForEmail);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput4 = uiinput;
		uiinput4.onChanged = (UIInput.OnChanged)Delegate.Combine(uiinput4.onChanged, new UIInput.OnChanged(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput5 = uiinput;
		uiinput5.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput5.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_PasswordRepeat");
		uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput6 = uiinput;
		uiinput6.onChanged = (UIInput.OnChanged)Delegate.Combine(uiinput6.onChanged, new UIInput.OnChanged(this.OnSubmitPasswordRepeat));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput7 = uiinput;
		uiinput7.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput7.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this.UpdateLoginButton();
		this._textInputFields = base.gameObject.GetComponentsInChildren<UIInput>();
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x00079F10 File Offset: 0x00078110
	private void OnLogin(GameObject caller)
	{
		this.enteredEmail = this.email;
		this.enteredPassword = this.password;
		this.enteredPasswordRepeat = this.passwordRepeat;
		global::EB.Debug.Log("> LoginCreateUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.CreateAccount(this.email, this.password, this.passwordRepeat, this._loginData);
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x00079F78 File Offset: 0x00078178
	private void Close(GameObject go)
	{
		global::EB.Debug.Log("> LoginCreateUI > OnBack", new object[0]);
		if (!this._canBackout)
		{
			Hub.Instance.LoginManager.LoginGuest();
		}
		else
		{
			ScreenManager.Instance.ClosePopup("LoginCreateUI");
		}
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x00079FC4 File Offset: 0x000781C4
	private bool HasValidData()
	{
		return (this.enteredEmail != this.email || (this.enteredPassword != this.password && this.passwordRepeat == this.password)) && (!string.IsNullOrEmpty(this.email) && !string.IsNullOrEmpty(this.password)) && !string.IsNullOrEmpty(this.passwordRepeat);
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x0007A048 File Offset: 0x00078248
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0007A058 File Offset: 0x00078258
	private void Update()
	{
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x0007A05C File Offset: 0x0007825C
	private void OnSubmitEmail(string text)
	{
		this.email = text;
		this.UpdateLoginButton();
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0007A06C File Offset: 0x0007826C
	private void OnSubmitPassword(string text)
	{
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x0007A07C File Offset: 0x0007827C
	private void OnSubmitPasswordRepeat(string text)
	{
		this.passwordRepeat = text;
		this.UpdateLoginButton();
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0007A08C File Offset: 0x0007828C
	private void OnKeyboardDisplay(bool show)
	{
		if (this._slider == null)
		{
			return;
		}
		if (show)
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos + Vector3.up * this.keyboardSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._loginButton, EZAnimation.ANIM_MODE.To, this._initialLoginButtonPos + Vector3.up * this.buttonSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._loginButton, EZAnimation.ANIM_MODE.To, this._initialLoginButtonPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x0007A18C File Offset: 0x0007838C
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled || flag)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x0007A1F8 File Offset: 0x000783F8
	private void OnLoggedIn()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x040013D1 RID: 5073
	public Color disabledButtonTint;

	// Token: 0x040013D2 RID: 5074
	private Color defaultLoginButtonTint;

	// Token: 0x040013D3 RID: 5075
	private UISlicedSprite loginButtonBackground;

	// Token: 0x040013D4 RID: 5076
	private bool loginButtonEnabled = true;

	// Token: 0x040013D5 RID: 5077
	private string email = string.Empty;

	// Token: 0x040013D6 RID: 5078
	private string password = string.Empty;

	// Token: 0x040013D7 RID: 5079
	private string passwordRepeat = string.Empty;

	// Token: 0x040013D8 RID: 5080
	private string enteredEmail = string.Empty;

	// Token: 0x040013D9 RID: 5081
	private string enteredPassword = string.Empty;

	// Token: 0x040013DA RID: 5082
	private string enteredPasswordRepeat = string.Empty;

	// Token: 0x040013DB RID: 5083
	private Hashtable _loginData;

	// Token: 0x040013DC RID: 5084
	private bool _canBackout;

	// Token: 0x040013DD RID: 5085
	private GameObject _slider;

	// Token: 0x040013DE RID: 5086
	private GameObject _loginButton;

	// Token: 0x040013DF RID: 5087
	public float keyboardSlideValue = 155f;

	// Token: 0x040013E0 RID: 5088
	public float buttonSlideValue = 45f;

	// Token: 0x040013E1 RID: 5089
	private Vector3 _initialSliderPos;

	// Token: 0x040013E2 RID: 5090
	private Vector3 _initialLoginButtonPos;

	// Token: 0x040013E3 RID: 5091
	private UIInput[] _textInputFields = new UIInput[0];
}
