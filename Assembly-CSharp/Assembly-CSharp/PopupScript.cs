using System;
using EB;
using UnityEngine;

// Token: 0x0200034D RID: 845
public class PopupScript : MonoBehaviour
{
	// Token: 0x060019F6 RID: 6646 RVA: 0x000B2F9C File Offset: 0x000B119C
	public void SetParentScreen(GameObject parentScreen)
	{
		this.parentScreen = parentScreen;
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x000B2FA8 File Offset: 0x000B11A8
	public void ClosePopup()
	{
		this.OnClose();
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x000B2FB0 File Offset: 0x000B11B0
	protected virtual void OnAwake()
	{
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x000B2FB4 File Offset: 0x000B11B4
	protected virtual void OnStart()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "CloseButton");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, this.showCloseButton);
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.Close;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch2);
		UIUtils.ResizeLabelForText(uilabel);
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x000B3024 File Offset: 0x000B1224
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName)
	{
		this.SetParameters(title, subtitle, desc, popupType, textureName, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", "ID_UI_VISUALCONFIRM_LEAVE");
	}

	// Token: 0x060019FB RID: 6651 RVA: 0x000B3050 File Offset: 0x000B1250
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName, string okLabel, string cancelLabel)
	{
		this.SetParameters(title, subtitle, desc, popupType, textureName, okLabel, cancelLabel, "ID_UI_VISUALCONFIRM_LEAVE");
	}

	// Token: 0x060019FC RID: 6652 RVA: 0x000B3074 File Offset: 0x000B1274
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName, string okLabel, string cancelLabel, string leaveLabel)
	{
		this._popupType = popupType;
		this.texName = textureName;
		UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", title);
		UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", subtitle);
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", desc);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnOk", okLabel);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnCancel", cancelLabel);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnLeave", leaveLabel);
		switch (popupType)
		{
		case PopupScript.POPUP_TYPE.OK:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._centerButtonPosition.x, this._okGameObject.transform.localPosition.y, this._centerButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, false);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, false);
			}
			break;
		case PopupScript.POPUP_TYPE.OK_CANCEL:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._rightButtonPosition.x, this._okGameObject.transform.localPosition.y, this._rightButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, true);
				this._cancelGameObject.transform.localPosition = new Vector3(this._leftButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._leftButtonPosition.z);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, false);
			}
			break;
		case PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._rightButtonPosition.x, this._okGameObject.transform.localPosition.y, this._rightButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, true);
				this._cancelGameObject.transform.localPosition = new Vector3(this._centerButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._centerButtonPosition.z);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, true);
				this._leaveGameObject.transform.localPosition = new Vector3(this._leftButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._leftButtonPosition.z);
			}
			break;
		}
		if (!string.IsNullOrEmpty(textureName))
		{
			TexturePoolManager.Instance.LoadTexture(textureName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
		else
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "PopupImage");
			NGUITools.SetActive(objectExactMatch, false);
		}
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x000B3408 File Offset: 0x000B1608
	private void OnTextureLoaded(Texture2D tex)
	{
		if (tex == null)
		{
			return;
		}
		global::EB.Debug.Log("OnTextureLoaded: " + tex.name, new object[0]);
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		component.mainTexture = tex;
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x000B345C File Offset: 0x000B165C
	protected virtual void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this.texName))
		{
			TexturePoolManager.Instance.ReleaseTexture(this.texName);
		}
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x000B348C File Offset: 0x000B168C
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x000B3490 File Offset: 0x000B1690
	protected virtual void HandleOpenPopup()
	{
		this.OnTransitionInComplete();
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x000B3498 File Offset: 0x000B1698
	protected virtual void OnClose()
	{
		this.OnTransitionOutComplete();
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x000B34A0 File Offset: 0x000B16A0
	protected virtual void OnTransitionInComplete()
	{
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x000B34A4 File Offset: 0x000B16A4
	protected virtual void OnTransitionOutComplete()
	{
		string text = base.GetType().ToString();
		if (text != "PopupScript")
		{
			ScreenManager.Instance.ClosePopup(text);
		}
		else
		{
			ScreenManager.Instance.ClosePopup();
		}
		if (this._callback != null)
		{
			this._callback(this._pressedButton);
		}
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x000B3504 File Offset: 0x000B1704
	private void Start()
	{
		this.OnStart();
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x000B350C File Offset: 0x000B170C
	private void Awake()
	{
		this.OnAwake();
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x000B3514 File Offset: 0x000B1714
	private void Update()
	{
		string text = base.GetType().ToString();
		this.OnUpdate();
	}

	// Token: 0x06001A07 RID: 6663 RVA: 0x000B3534 File Offset: 0x000B1734
	private void OnOpenPopup()
	{
		this.HandleOpenPopup();
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x000B353C File Offset: 0x000B173C
	protected virtual void Close(GameObject caller)
	{
		this.OnClose();
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x000B3544 File Offset: 0x000B1744
	private void UpdateLabelContents()
	{
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x000B3548 File Offset: 0x000B1748
	protected virtual void OnBackClicked()
	{
	}

	// Token: 0x04001AD1 RID: 6865
	public Vector3 _rightButtonPosition = new Vector3(194f, -76f, -1f);

	// Token: 0x04001AD2 RID: 6866
	public Vector3 _leftButtonPosition = new Vector3(-229f, -76f, -1f);

	// Token: 0x04001AD3 RID: 6867
	public Vector3 _centerButtonPosition = new Vector3(0f, -76f, -1f);

	// Token: 0x04001AD4 RID: 6868
	public global::EB.Action<PopupScript.CALLBACK_BUTTON> _callback;

	// Token: 0x04001AD5 RID: 6869
	public bool showCloseButton = true;

	// Token: 0x04001AD6 RID: 6870
	public GameObject parentScreen;

	// Token: 0x04001AD7 RID: 6871
	public GameObject _okGameObject;

	// Token: 0x04001AD8 RID: 6872
	public GameObject _cancelGameObject;

	// Token: 0x04001AD9 RID: 6873
	public GameObject _leaveGameObject;

	// Token: 0x04001ADA RID: 6874
	protected PopupScript.CALLBACK_BUTTON _pressedButton;

	// Token: 0x04001ADB RID: 6875
	protected bool _disableBackButton;

	// Token: 0x04001ADC RID: 6876
	private string texName;

	// Token: 0x04001ADD RID: 6877
	protected PopupScript.POPUP_TYPE _popupType;

	// Token: 0x0200034E RID: 846
	public enum POPUP_TYPE
	{
		// Token: 0x04001ADF RID: 6879
		OK,
		// Token: 0x04001AE0 RID: 6880
		OK_CANCEL,
		// Token: 0x04001AE1 RID: 6881
		LEAVE_SOFT_HARD
	}

	// Token: 0x0200034F RID: 847
	public enum CALLBACK_BUTTON
	{
		// Token: 0x04001AE3 RID: 6883
		OK,
		// Token: 0x04001AE4 RID: 6884
		CANCEL,
		// Token: 0x04001AE5 RID: 6885
		CLOSE,
		// Token: 0x04001AE6 RID: 6886
		SOFT_PURCHASE,
		// Token: 0x04001AE7 RID: 6887
		HARD_PURCHASE
	}
}
