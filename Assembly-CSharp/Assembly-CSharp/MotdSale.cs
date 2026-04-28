using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C2 RID: 706
public class MotdSale : MotdPopupItem
{
	// Token: 0x06001480 RID: 5248 RVA: 0x0008284C File Offset: 0x00080A4C
	public override void Init(MOTDTemplate template, MotdPopupUI parent)
	{
		base.Init(template, parent);
		base.InitLabel("LabelSubject", "subject", true);
		base.InitLabel("LabelBanner", "bannerText", true);
		base.InitLabel("LabelDesc1", "descriptionLine1", false);
		base.InitLabel("LabelDesc2", "descriptionLine2", false);
		if (this._texture != null)
		{
			this._imageUrl = template.GetParamAsImage("imageURL");
			if (!string.IsNullOrEmpty(this._imageUrl))
			{
				TexturePoolManager.Instance.LoadTexture(this._imageUrl, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			}
		}
	}
}
