using System;
using EB;
using UnityEngine;

// Token: 0x02000325 RID: 805
public class WebViewPopupUI : PopupScript
{
	// Token: 0x0600191A RID: 6426 RVA: 0x000ACDD8 File Offset: 0x000AAFD8
	public static void SetupPopup(ScreenManager.PopupType s, string title, string label, bool prize = false, string url = "")
	{
		WebViewPopupUI.screenToOpen = s;
		WebViewPopupUI.titleLabel = title;
		WebViewPopupUI.buttonLabel = label;
		WebViewPopupUI.wonPrize = prize;
		WebViewPopupUI.customurl = url;
	}

	// Token: 0x0600191B RID: 6427 RVA: 0x000ACDFC File Offset: 0x000AAFFC
	private void Start()
	{
		base.OnStart();
		WebViewCallbacks.ExecuteOnURL = new global::EB.Action<string>(this.OnCallToAction);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		if (objectExactMatch != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
			uilabel.text = WebViewPopupUI.titleLabel;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript.onButtonClick += this.OnButtonPress;
			UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel2.text = WebViewPopupUI.buttonLabel;
			ControllerCursor.LockToPos(objectExactMatch2.transform.position);
		}
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		Transform transform = Util.GetObject(base.gameObject, "bg_inner", true).transform;
		Vector3 localScale = transform.localScale;
		Vector3 localPosition = transform.localPosition;
		float num = localScale.y / (float)uiroot.manualHeight;
		float num2 = 0.5f - num * 0.5f - localPosition.y / (float)uiroot.manualHeight;
		ScreenManager.Instance.OpenWebPopup(WebViewPopupUI.screenToOpen, 0f, num2, 1f, num, WebViewPopupUI.customurl);
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x000ACF3C File Offset: 0x000AB13C
	protected override void OnClose()
	{
		ScreenManager.Instance.CloseWebPopup();
		base.OnClose();
		WebViewCallbacks.ExecuteOnURL = null;
		if (WebViewPopupUI.screenToOpen == ScreenManager.PopupType.Message)
		{
			ScreenManager.Instance.BroadcastMessage("MOTDClosed");
		}
		ControllerCursor.UnlockPos();
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x000ACF80 File Offset: 0x000AB180
	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			this.OnClose();
		}
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x000ACF90 File Offset: 0x000AB190
	private void OnCallToAction(string url)
	{
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x000ACF94 File Offset: 0x000AB194
	private void OnButtonPress(GameObject caller)
	{
		switch (WebViewPopupUI.screenToOpen)
		{
		case ScreenManager.PopupType.TournamentStarted:
			base.ClosePopup();
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			break;
		case ScreenManager.PopupType.TournamentEnded:
			base.ClosePopup();
			if (WebViewPopupUI.wonPrize)
			{
				ScreenManager.OpenWebView(ScreenManager.PageType.Prizes, false);
			}
			break;
		case ScreenManager.PopupType.Message:
			base.ClosePopup();
			ScreenManager.Instance.BroadcastMessage("MOTDClosed");
			break;
		default:
			base.ClosePopup();
			break;
		}
	}

	// Token: 0x040019AA RID: 6570
	private static ScreenManager.PopupType screenToOpen;

	// Token: 0x040019AB RID: 6571
	private static bool wonPrize = false;

	// Token: 0x040019AC RID: 6572
	private static string customurl = string.Empty;

	// Token: 0x040019AD RID: 6573
	private static string titleLabel = string.Empty;

	// Token: 0x040019AE RID: 6574
	private static string buttonLabel = string.Empty;
}
