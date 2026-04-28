using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B8 RID: 696
public class LoginNameUI : MonoBehaviour
{
	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0007AF5C File Offset: 0x0007915C
	// (set) Token: 0x060013D8 RID: 5080 RVA: 0x0007AF88 File Offset: 0x00079188
	private string Name
	{
		get
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			return uiinput.text;
		}
		set
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			uiinput.text = value;
		}
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x0007AFB4 File Offset: 0x000791B4
	private void Start()
	{
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -290f);
		this.origPosition = base.transform.localPosition;
		if (Hub.Instance.LoginManager.LocalUser != null && !string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
		{
			this.Name = Hub.Instance.LoginManager.LocalUser.Name;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		this.label = Util.FindComponent<UIInput>(objectExactMatch);
		this.label.validator = new UIInput.Validator(UIUtils.TextValidatorForName);
		if (Hub.Instance.LoginManager.LocalUser != null && !string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
		{
			this.Name = Hub.Instance.LoginManager.LocalUser.Name;
		}
		this.cameraRotation = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cameraRotation.DisableInput();
		this._textInputFields = base.gameObject.GetComponentsInChildren<UIInput>();
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x0007B10C File Offset: 0x0007930C
	public void OnSelect(GameObject caller)
	{
		string text = this.Name;
		string caratChar = this.label.caratChar;
		if (text.EndsWith(this.label.caratChar))
		{
			text = text.Remove(text.LastIndexOf(this.label.caratChar));
		}
		if (text.Equals(Localizer.GetString("ID_UI_LOGIN_NAME_INPUT")))
		{
			text = string.Empty;
		}
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.LoginManager.SelectName(text, SafeAction.Wrap<string>(this, delegate(string err)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (!string.IsNullOrEmpty(err))
			{
				ScreenManager.Instance.ShowError(err, null);
			}
			else
			{
				ScreenManager.Instance.CloseScreen("LoginNameUI");
			}
		}));
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x0007B1C0 File Offset: 0x000793C0
	private void OnDestroy()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnLoginNameUIClosed", typeof(SequenceEvent_GameEvent));
		this.cameraRotation.EnableInput();
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x0007B1E8 File Offset: 0x000793E8
	private string UppercaseFirst(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		return char.ToUpper(s[0]) + s.Substring(1);
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x0007B224 File Offset: 0x00079424
	public void OnSubmit(string inputString)
	{
		this.Name = this.UppercaseFirst(inputString);
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x0007B234 File Offset: 0x00079434
	private void Update()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		if (uiinput.selected && !this.hasMoved)
		{
			AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 207f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			this.hasMoved = true;
		}
		else if (!uiinput.selected && this.hasMoved)
		{
			AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.FromTo, this.origPosition, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			this.hasMoved = false;
		}
	}

	// Token: 0x0400140C RID: 5132
	private UIInput label;

	// Token: 0x0400140D RID: 5133
	private bool hasMoved;

	// Token: 0x0400140E RID: 5134
	private Vector3 origPosition;

	// Token: 0x0400140F RID: 5135
	private CameraRotation cameraRotation;

	// Token: 0x04001410 RID: 5136
	private UIInput[] _textInputFields = new UIInput[0];
}
