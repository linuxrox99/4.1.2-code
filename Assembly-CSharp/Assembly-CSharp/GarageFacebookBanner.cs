using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200025F RID: 607
public class GarageFacebookBanner : MonoBehaviour, GarageBannerManager.IGarageBanner
{
	// Token: 0x0600103D RID: 4157 RVA: 0x00060AE8 File Offset: 0x0005ECE8
	private void Awake()
	{
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
		UIEventListener.Get(base.gameObject).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x00060B28 File Offset: 0x0005ED28
	public void EnableBanner(bool enabled)
	{
		NGUITools.SetActive(base.gameObject, enabled);
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x00060B38 File Offset: 0x0005ED38
	public void EnableCollider(bool enabled)
	{
		base.collider.enabled = enabled;
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00060B48 File Offset: 0x0005ED48
	public void EnableTabs(bool enabled)
	{
		if (this._tabContainer != null)
		{
			NGUITools.SetActive(this._tabContainer, enabled);
		}
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00060B68 File Offset: 0x0005ED68
	public GameObject GetGameObject()
	{
		return base.gameObject;
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00060B70 File Offset: 0x0005ED70
	private void OnClickBanner(GameObject button)
	{
		string text = "ID_UI_FB_INVITE_SEND";
		Localizer.GetString("ID_UI_FB_INVITE_SEND", out text);
		Hub.Instance.FacebookManager.SDK.Invite(text);
	}

	// Token: 0x0400103C RID: 4156
	private GameObject _tabContainer;
}
