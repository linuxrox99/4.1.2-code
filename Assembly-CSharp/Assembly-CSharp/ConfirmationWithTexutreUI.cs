using System;
using EB;
using UnityEngine;

// Token: 0x02000271 RID: 625
public class ConfirmationWithTexutreUI : PopupScript
{
	// Token: 0x060010EA RID: 4330 RVA: 0x00064ED8 File Offset: 0x000630D8
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, textureName, currency, disableBackButton, popupType, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", callback);
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x00064F04 File Offset: 0x00063104
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(titleStringId, subtitleStringId, description, popupType, textureName, okLabel, cancelLabel);
		this._disableBackButton = disableBackButton;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		if (objectExactMatch != null)
		{
			if (currency > 0)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UIUtils.SetLabelContents(objectExactMatch, Localizer.FormatNumber((float)currency, true));
			}
			else
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
		}
		this._callback = callback;
		if (string.IsNullOrEmpty(textureName))
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			if (objectExactMatch2 != null)
			{
				UILabel component = objectExactMatch2.GetComponent<UILabel>();
				if (component != null)
				{
					component.pivot = UIWidget.Pivot.Top;
				}
				objectExactMatch2.transform.localPosition = new Vector3(0f, objectExactMatch2.transform.localPosition.y, objectExactMatch2.transform.localPosition.z);
			}
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle");
			if (objectExactMatch3 != null)
			{
				UILabel component2 = objectExactMatch3.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.pivot = UIWidget.Pivot.Center;
				}
				objectExactMatch3.transform.localPosition = new Vector3(0f, objectExactMatch3.transform.localPosition.y, objectExactMatch3.transform.localPosition.z);
			}
		}
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00065070 File Offset: 0x00063270
	private void Update()
	{
		bool flag = ScreenManager.Instance.GetActivePopup() == base.gameObject || ScreenManager.Instance.GetActiveScreen() == base.gameObject;
		if (flag && (FastGamepad.ActivateButtonPressed() || FastGamepad.Instance.OKPressed()))
		{
			this.OnOk();
		}
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x000650D8 File Offset: 0x000632D8
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x000650E8 File Offset: 0x000632E8
	private void OnCancel()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x000650F8 File Offset: 0x000632F8
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnCancel();
		}
	}
}
