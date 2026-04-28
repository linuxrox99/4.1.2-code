using System;
using UnityEngine;

// Token: 0x0200034A RID: 842
public class NGUIAlphaAnim : MonoBehaviour
{
	// Token: 0x060019E6 RID: 6630 RVA: 0x000B29B0 File Offset: 0x000B0BB0
	private void Update()
	{
		if (this.clip.isPlaying)
		{
			if (this.widget != null && this.widget.alpha > 0.001f && this.widget.alpha < 0.999f)
			{
				this.widget.alpha = this.widget.alpha + 0.0001f;
			}
			if (this.panel != null && this.panel.alpha > 0.001f && this.panel.alpha < 0.999f)
			{
				this.panel.alpha = this.panel.alpha + 0.0001f;
			}
		}
	}

	// Token: 0x04001AC2 RID: 6850
	public Animation clip;

	// Token: 0x04001AC3 RID: 6851
	public UIWidget widget;

	// Token: 0x04001AC4 RID: 6852
	public UIPanel panel;
}
