using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002BE RID: 702
public class Motd1Image : MotdPopupItem
{
	// Token: 0x0600145F RID: 5215 RVA: 0x00081798 File Offset: 0x0007F998
	public override void Init(MOTDTemplate template, MotdPopupUI parent)
	{
		base.Init(template, parent);
		base.InitLabel("LabelSubtitle", "subject", true);
		base.InitLabel("LabelDesc", "text", false);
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
