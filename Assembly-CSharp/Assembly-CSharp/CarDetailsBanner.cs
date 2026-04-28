using System;
using EB;
using UnityEngine;

// Token: 0x0200025C RID: 604
public class CarDetailsBanner : SaleBannerBase
{
	// Token: 0x0600102B RID: 4139 RVA: 0x00060604 File Offset: 0x0005E804
	protected override void InitializeWidgets()
	{
		this._widgets.BeforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Backing");
		if (gameObject != null)
		{
			this._widgets.Backing = gameObject.GetComponent<UISprite>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
		if (gameObject != null)
		{
			this._widgets.LabelDescription = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "LabelTimer");
		if (gameObject != null)
		{
			this._widgets.LabelTimer = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (gameObject != null)
		{
			this._widgets.Texture = gameObject.GetComponent<UITexture>();
		}
	}
}
