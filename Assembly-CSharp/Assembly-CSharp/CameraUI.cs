using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000268 RID: 616
public class CameraUI : MonoBehaviour
{
	// Token: 0x0600108D RID: 4237 RVA: 0x00062398 File Offset: 0x00060598
	private void Start()
	{
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
			if (!Hub.Instance.FacebookManager.IsLoggedIn)
			{
				objectExactMatch.collider.enabled = false;
				UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
				foreach (UIWidget uiwidget in componentsInChildren)
				{
					uiwidget.alpha = 0.2f;
				}
			}
		}
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00062418 File Offset: 0x00060618
	private void OnBackClicked()
	{
		if (UICameraController.Instance.CameraTransitionProgress >= 1f)
		{
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x00062454 File Offset: 0x00060654
	private void OnShare()
	{
		if (!this._busy)
		{
			this._busy = true;
			this.DoShare();
		}
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00062470 File Offset: 0x00060670
	private void DoShare()
	{
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			string[] array = new string[] { "publish_actions" };
			Hub.Instance.FacebookManager.SDK.CheckPermissions(array, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (success)
				{
					Camera camera = GameObject.Find("Main Camera").camera;
					if (camera != null)
					{
						GameObject gameObject2 = new GameObject("Share camera", new Type[] { typeof(Camera) });
						gameObject2.camera.CopyFrom(camera);
						Texture2D texture2D = global::TextureUtils.TakeScreenshot(gameObject2.camera, 512, 384, 2, 2);
						global::UnityEngine.Object.Destroy(gameObject2);
						base.StartCoroutine(PhotoManager.Instance.GenerateCompositeImage(texture2D, delegate(Texture2D tex)
						{
							PhotoManager.Instance.StorePhoto("sharing", tex);
							ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
							this._busy = false;
						}));
					}
				}
				else
				{
					GameObject gameObject3 = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
					if (gameObject3 != null)
					{
						ConfirmationUI component2 = gameObject3.GetComponent<ConfirmationUI>();
						if (component2 != null)
						{
							component2.SetParametersFB("ID_UI_FB_PERMISSION_TITLE", "ID_UI_FB_PERMISSION_WARNING_SHORT", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
						}
					}
					this._busy = false;
				}
			}));
		}
		else
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			if (gameObject != null)
			{
				ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
				if (component != null)
				{
					component.SetParametersFB("ID_UI_LOGIN_FACEBOOK_TITLE", "ID_UI_LOGIN_FACEBOOK_WARNING_LONG", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
				}
			}
			this._busy = false;
		}
	}

	// Token: 0x0400108D RID: 4237
	private bool _busy;
}
