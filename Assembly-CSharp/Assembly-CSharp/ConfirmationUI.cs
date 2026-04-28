using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200026F RID: 623
public class ConfirmationUI : PopupScript
{
	// Token: 0x060010D2 RID: 4306 RVA: 0x00064604 File Offset: 0x00062804
	protected override void OnAwake()
	{
		this._buttonFB = Util.GetObjectExactMatch(base.gameObject, "FacebookButton");
		NGUITools.SetActive(this._buttonFB, false);
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00064634 File Offset: 0x00062834
	public void SetParameters(string title, string desc, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null);
		this._callback = callback;
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x00064650 File Offset: 0x00062850
	public void SetParameters(string title, string desc, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null, okLabel, cancelLabel);
		this._callback = callback;
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x00064678 File Offset: 0x00062878
	public void SetParametersFB(string title, string desc, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null, okLabel, cancelLabel);
		this._callback = callback;
		if (this._buttonFB != null)
		{
			NGUITools.SetActive(this._buttonFB, true);
			this._buttonFB.transform.position = this._okGameObject.transform.position;
			NGUITools.SetActive(this._okGameObject, false);
		}
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x000646EC File Offset: 0x000628EC
	private void Update()
	{
		bool flag = ScreenManager.Instance.GetActivePopup() == base.gameObject || ScreenManager.Instance.GetActiveScreen() == base.gameObject;
		if (flag && (FastGamepad.ActivateButtonPressed() || FastGamepad.Instance.OKPressed()))
		{
			this.OnOk();
		}
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00064754 File Offset: 0x00062954
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x00064764 File Offset: 0x00062964
	private void OnCancel()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this.OnOk();
			return;
		}
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00064788 File Offset: 0x00062988
	private void OnFB()
	{
		Hub.Instance.LoginManager.LoginFacebook();
		base.ClosePopup();
	}

	// Token: 0x040010B8 RID: 4280
	private GameObject _buttonFB;
}
