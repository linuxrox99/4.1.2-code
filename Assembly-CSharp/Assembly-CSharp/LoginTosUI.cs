using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B9 RID: 697
public class LoginTosUI : MonoBehaviour
{
	// Token: 0x060013E1 RID: 5089 RVA: 0x0007B348 File Offset: 0x00079548
	public void SetData(Hashtable data, bool toggleOkButton = false)
	{
		string text = Dot.String("tos_link", data, string.Empty);
		string text2 = Dot.String("privacy_link", data, string.Empty);
		string text3 = Dot.String("message", data, string.Empty);
		UIUtils.SetLabelContents(base.gameObject, "Label_Message", text3);
		GameObject gameObject = UIUtils.SetLabelContents(base.gameObject, "Label_ToS", text);
		GameObject gameObject2 = UIUtils.SetLabelContents(base.gameObject, "Label_Privacy", text2);
		UIEventListener.Get(gameObject).onClick = new UIEventListener.VoidDelegate(this.OnClick);
		UIEventListener.Get(gameObject2).onClick = new UIEventListener.VoidDelegate(this.OnClick);
		this.ToggleOkBtn(toggleOkButton);
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x0007B3F8 File Offset: 0x000795F8
	public void ToggleOkBtn(bool enable)
	{
		NGUITools.SetActive(this._buttonOk, enable);
		NGUITools.SetActive(this._buttonAccept, !enable);
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x0007B418 File Offset: 0x00079618
	private void Awake()
	{
		this._buttonAccept = Util.GetObjectExactMatch(base.gameObject, "Button_Accept");
		if (this._buttonAccept != null)
		{
			this._buttonAccept.GetComponent<ButtonScript>().onButtonClick += this.OnAccept;
		}
		NGUITools.SetActive(this._buttonAccept, false);
		this._buttonOk = Util.GetObjectExactMatch(base.gameObject, "Button_OK");
		if (this._buttonOk != null)
		{
			this._buttonOk.GetComponent<ButtonScript>().onButtonClick += this.OnClose;
		}
		NGUITools.SetActive(this._buttonOk, false);
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x0007B4C4 File Offset: 0x000796C4
	private void OnClose(GameObject src)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x0007B4D0 File Offset: 0x000796D0
	private void OnAccept(GameObject src)
	{
		Hub.Instance.TosManager.Accept();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x0007B4EC File Offset: 0x000796EC
	private void OnClick(GameObject src)
	{
		UILabel component = src.GetComponent<UILabel>();
		if (component && component.text.StartsWith("http"))
		{
			Application.OpenURL(component.text);
		}
	}

	// Token: 0x04001412 RID: 5138
	private GameObject _buttonOk;

	// Token: 0x04001413 RID: 5139
	private GameObject _buttonAccept;
}
