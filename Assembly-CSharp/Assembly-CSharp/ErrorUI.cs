using System;
using EB;
using UnityEngine;

// Token: 0x02000280 RID: 640
public class ErrorUI : PopupScript
{
	// Token: 0x0600117E RID: 4478 RVA: 0x00068F94 File Offset: 0x00067194
	public void ShowError(string error, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_ERROR_TITLE");
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", error);
		this._callback = callback;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.Close;
		}
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x00069008 File Offset: 0x00067208
	public void ShowOopsTitle(bool show)
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle"), show);
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x00069020 File Offset: 0x00067220
	public void SetBGAlpha(float a)
	{
		a = Mathf.Clamp(a, 0f, 1f);
		UISprite component = Util.GetObjectExactMatch(base.gameObject, "fader").GetComponent<UISprite>();
		if (component != null)
		{
			component.alpha = a;
		}
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x00069068 File Offset: 0x00067268
	private void Update()
	{
		bool flag = ScreenManager.Instance.GetActivePopup() == base.gameObject || ScreenManager.Instance.GetActiveScreen() == base.gameObject;
		if (flag && (FastGamepad.ActivateButtonPressed() || FastGamepad.Instance.OKPressed()))
		{
			this.Close(base.gameObject);
		}
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x000690D4 File Offset: 0x000672D4
	protected override void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName)
	{
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x000690D8 File Offset: 0x000672D8
	protected override void OnTransitionOutComplete()
	{
		base.OnTransitionOutComplete();
	}
}
