using System;
using EB;
using UnityEngine;

// Token: 0x02000324 RID: 804
public class WebViewCallbacks : MonoBehaviour
{
	// Token: 0x06001910 RID: 6416 RVA: 0x000ACC4C File Offset: 0x000AAE4C
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		WebViewCallbacks.ExecuteOnURL = null;
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x000ACC60 File Offset: 0x000AAE60
	private void WebViewDidShow()
	{
		global::EB.Debug.LogError("WebViewDidShow", new object[0]);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
			Camera.mainCamera.SendMessage("DisableRender");
		}
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x000ACCAC File Offset: 0x000AAEAC
	private void WebViewWillHide()
	{
		global::EB.Debug.LogError("WebViewWillHide", new object[0]);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("EnableRender");
			Camera.mainCamera.SendMessage("EnableInput");
		}
		ScreenManager.Instance.BroadcastMessage("OnWebViewClosed");
	}

	// Token: 0x06001913 RID: 6419 RVA: 0x000ACD08 File Offset: 0x000AAF08
	private void OnPopupUrl(string url)
	{
		global::EB.Debug.LogError(url, new object[0]);
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x06001914 RID: 6420 RVA: 0x000ACD18 File Offset: 0x000AAF18
	// (set) Token: 0x06001915 RID: 6421 RVA: 0x000ACD20 File Offset: 0x000AAF20
	public static global::EB.Action<string> ExecuteOnURL { get; set; }

	// Token: 0x06001916 RID: 6422 RVA: 0x000ACD28 File Offset: 0x000AAF28
	public static void ForceExecuteOnUrl(string url)
	{
		if (WebViewCallbacks.ExecuteOnURL != null)
		{
			global::EB.Uri uri = new global::EB.Uri(url);
			if (uri.Protocol == "client")
			{
				WebViewCallbacks.ExecuteOnURL(uri.Path);
			}
			else if (uri.Protocol.Contains("http"))
			{
				Application.OpenURL(url);
			}
		}
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x000ACD8C File Offset: 0x000AAF8C
	private void OnUrl(string url)
	{
		WebViewCallbacks.ExecuteOnURL(url);
	}
}
