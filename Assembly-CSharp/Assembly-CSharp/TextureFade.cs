using System;
using UnityEngine;

// Token: 0x02000313 RID: 787
public class TextureFade : MonoBehaviour
{
	// Token: 0x0600181A RID: 6170 RVA: 0x000A4FC8 File Offset: 0x000A31C8
	public void HideTexture()
	{
		if (this.tex != null)
		{
			this.tex.alpha = 0f;
			this.fade = false;
		}
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x000A5000 File Offset: 0x000A3200
	public void SetTexture(UITexture t)
	{
		this.tex = t;
		if (this.tex != null)
		{
			this.tex.alpha = 0f;
			this.alpha = 0f;
			this.fade = true;
		}
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x000A5048 File Offset: 0x000A3248
	private void Update()
	{
		if (this.fade)
		{
			this.alpha += Time.deltaTime * this.speedMult;
			if (this.alpha >= 1f)
			{
				this.alpha = 1f;
			}
			this.tex.alpha = this.alpha;
		}
	}

	// Token: 0x0400188A RID: 6282
	public UITexture tex;

	// Token: 0x0400188B RID: 6283
	private bool fade;

	// Token: 0x0400188C RID: 6284
	private float alpha;

	// Token: 0x0400188D RID: 6285
	private float speedMult = 2f;
}
