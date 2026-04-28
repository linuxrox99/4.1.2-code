using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B7 RID: 695
public class LoginMergeUI : MonoBehaviour
{
	// Token: 0x060013CA RID: 5066 RVA: 0x0007AB10 File Offset: 0x00078D10
	public void SetData(Hashtable data)
	{
		this._data = data;
		this._email = Dot.String("email", data, string.Empty);
		UIUtils.SetLabelContents(base.gameObject, "LabelEmail", this._email);
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x0007AB54 File Offset: 0x00078D54
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		this._sliderButton = Util.GetObjectExactMatch(base.gameObject, "SliderButtons");
		this._initialButtonPos = this._sliderButton.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(objectExactMatch);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonForgotPassword");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnForgotPassword;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch2);
		UIInput uiinput2 = uiinput;
		uiinput2.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput2.onSubmit, new UIInput.OnSubmit(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this.UpdateLoginButton();
		this._textInputFields = base.gameObject.GetComponentsInChildren<UIInput>();
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x0007ACEC File Offset: 0x00078EEC
	private void OnLogin(GameObject caller)
	{
		global::EB.Debug.Log("> LoginExistingUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.MergeAccount(this._email, this.password, this._data);
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x0007AD2C File Offset: 0x00078F2C
	private void OnForgotPassword(GameObject caller)
	{
		if (!string.IsNullOrEmpty(this._email))
		{
			Hub.Instance.LoginManager.ForgotPassword(this._email);
		}
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x0007AD54 File Offset: 0x00078F54
	private void Close(GameObject go)
	{
		global::EB.Debug.Log("> LoginMergeUI > OnBack", new object[0]);
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x0007AD70 File Offset: 0x00078F70
	private void OnSubmitPassword(string text)
	{
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x0007AD80 File Offset: 0x00078F80
	private void Update()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		this.password = Util.FindComponent<UIInput>(objectExactMatch).text;
		this.UpdateLoginButton();
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x0007ADB8 File Offset: 0x00078FB8
	private bool HasValidData()
	{
		return !string.IsNullOrEmpty(this.password);
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x0007ADC8 File Offset: 0x00078FC8
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x0007AE2C File Offset: 0x0007902C
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x0007AE3C File Offset: 0x0007903C
	private void OnLoggedIn()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x0007AE48 File Offset: 0x00079048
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

	// Token: 0x040013FE RID: 5118
	public Color disabledButtonTint;

	// Token: 0x040013FF RID: 5119
	private string password = string.Empty;

	// Token: 0x04001400 RID: 5120
	private Color defaultLoginButtonTint;

	// Token: 0x04001401 RID: 5121
	private UISlicedSprite loginButtonBackground;

	// Token: 0x04001402 RID: 5122
	private bool loginButtonEnabled = true;

	// Token: 0x04001403 RID: 5123
	private string _email = string.Empty;

	// Token: 0x04001404 RID: 5124
	private Hashtable _data;

	// Token: 0x04001405 RID: 5125
	private GameObject _slider;

	// Token: 0x04001406 RID: 5126
	private GameObject _sliderButton;

	// Token: 0x04001407 RID: 5127
	public float keyboardSlideValue = 155f;

	// Token: 0x04001408 RID: 5128
	public float buttonSlideValue = 45f;

	// Token: 0x04001409 RID: 5129
	private Vector3 _initialSliderPos;

	// Token: 0x0400140A RID: 5130
	private Vector3 _initialButtonPos;

	// Token: 0x0400140B RID: 5131
	private UIInput[] _textInputFields = new UIInput[0];
}
