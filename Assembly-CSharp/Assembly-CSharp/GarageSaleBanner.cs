using System;
using EB;
using UnityEngine;

// Token: 0x02000261 RID: 609
public class GarageSaleBanner : SaleBannerBase, GarageBannerManager.IGarageBanner
{
	// Token: 0x06001050 RID: 4176 RVA: 0x00061140 File Offset: 0x0005F340
	protected override void OnAwake()
	{
		base.OnAwake();
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00061160 File Offset: 0x0005F360
	protected override void InitializeWidgets()
	{
		this._widgets.BeforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Backing");
		if (gameObject != null)
		{
			this._widgets.Backing = gameObject.GetComponent<UISprite>();
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "BeginnerSale");
		gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelDescription");
		if (gameObject != null)
		{
			this._widgets.LabelDescription = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelTimer");
		if (gameObject != null)
		{
			this._widgets.LabelTimer = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
		if (gameObject != null)
		{
			this._widgets.Texture = gameObject.GetComponent<UITexture>();
		}
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x00061248 File Offset: 0x0005F448
	public void EnableBanner(bool enabled)
	{
		base.Enable(enabled);
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00061254 File Offset: 0x0005F454
	public void EnableCollider(bool enabled)
	{
		base.collider.enabled = enabled;
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00061264 File Offset: 0x0005F464
	public void EnableTabs(bool enabled)
	{
		if (this._tabContainer != null)
		{
			NGUITools.SetActive(this._tabContainer, enabled);
		}
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00061284 File Offset: 0x0005F484
	public GameObject GetGameObject()
	{
		return base.gameObject;
	}

	// Token: 0x04001042 RID: 4162
	private GameObject _tabContainer;
}
