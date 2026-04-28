using System;
using System.Collections;
using EB;
using EB.Sparx;
using Facebook;
using UnityEngine;

// Token: 0x020002E3 RID: 739
public class PhotoShareUI : MonoBehaviour
{
	// Token: 0x170002EA RID: 746
	// (get) Token: 0x0600160F RID: 5647 RVA: 0x0009040C File Offset: 0x0008E60C
	// (set) Token: 0x06001610 RID: 5648 RVA: 0x00090450 File Offset: 0x0008E650
	private string Caption
	{
		get
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			return (!(uiinput != null)) ? string.Empty : uiinput.text;
		}
		set
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			if (uiinput != null)
			{
				uiinput.text = value;
			}
		}
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x00090488 File Offset: 0x0008E688
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (objectExactMatch != null)
		{
			UITexture component = objectExactMatch.GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = PhotoManager.Instance.GetPhoto("sharing");
			}
		}
		base.transform.localPosition = new Vector3(0f, 0f, -295f);
		if (!Hub.Instance.FacebookManager.IsLoggedIn)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
			NGUITools.SetActive(objectExactMatch2, false);
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "ButtonCancel");
			objectExactMatch3.transform.localPosition = new Vector3(0f, -170f, 0f);
		}
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x00090558 File Offset: 0x0008E758
	public void OnSubmit(string inputString)
	{
		this.Caption = inputString;
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x00090564 File Offset: 0x0008E764
	private void OnShare(GameObject caller)
	{
		this._doShare = true;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			global::EB.Debug.Log("I have an access token already", new object[0]);
			base.StartCoroutine(this.DoShare());
		}
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x000905C0 File Offset: 0x0008E7C0
	private IEnumerator DoShare()
	{
		while (Hub.Instance.FacebookManager.State == SubSystemState.Connecting)
		{
			yield return new WaitForFixedUpdate();
		}
		global::UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"FB AppId is ",
			FB.AppId,
			", AccessToken is ",
			FB.AccessToken,
			", expires at ",
			FB.AccessTokenExpiresAt,
			" current time is ",
			global::EB.Time.Now
		}));
		this._doShare = false;
		byte[] bytes = global::EB.TextureUtils.ToJPG(PhotoManager.Instance.GetPhoto("sharing"), 100f);
		WWWForm options = new WWWForm();
		options.AddField("message", this.Caption);
		options.AddBinaryData("image", bytes);
		Hub.Instance.FacebookManager.SDK.API("/me/photos", HttpMethod.POST, options, SafeAction.Wrap<FBResult>(this, delegate(FBResult result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result != null)
			{
				if (string.IsNullOrEmpty(result.Error))
				{
					ScreenManager.Instance.CloseScreen();
				}
				else
				{
					global::EB.Debug.LogError(result.Error, new object[0]);
					ScreenManager.Instance.ShowError(result.Error + " - " + result.Text, null);
				}
			}
			else
			{
				global::EB.Debug.LogError("FBResult is null", new object[0]);
				ScreenManager.Instance.ShowError("ID_SPARX_ERROR_FACEBOOK", null);
			}
		}));
		yield break;
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x000905DC File Offset: 0x0008E7DC
	private void OnCancel(GameObject caller)
	{
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x000905E8 File Offset: 0x0008E7E8
	private void OnDestroy()
	{
	}

	// Token: 0x0400160D RID: 5645
	private bool _doShare;
}
