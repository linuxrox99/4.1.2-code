using System;
using UnityEngine;

// Token: 0x0200027E RID: 638
public class UINode
{
	// Token: 0x060012F9 RID: 4857 RVA: 0x000541B8 File Offset: 0x000523B8
	public UINode(Transform t)
	{
		this.trans = t;
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x060012FA RID: 4858 RVA: 0x000541D8 File Offset: 0x000523D8
	// (set) Token: 0x060012FB RID: 4859 RVA: 0x00054204 File Offset: 0x00052404
	public int visibleFlag
	{
		get
		{
			return (!(this.widget != null)) ? this.mVisibleFlag : this.widget.visibleFlag;
		}
		set
		{
			if (this.widget != null)
			{
				this.widget.visibleFlag = value;
			}
			else
			{
				this.mVisibleFlag = value;
			}
		}
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x00054230 File Offset: 0x00052430
	public bool HasChanged()
	{
		if (this.widget != null && this.widget.finalAlpha != this.mLastAlpha)
		{
			this.mLastAlpha = this.widget.finalAlpha;
			this.trans.hasChanged = false;
			return true;
		}
		if (this.trans.hasChanged)
		{
			this.trans.hasChanged = false;
			return true;
		}
		return false;
	}

	// Token: 0x04000B2A RID: 2858
	private int mVisibleFlag = -1;

	// Token: 0x04000B2B RID: 2859
	public Transform trans;

	// Token: 0x04000B2C RID: 2860
	public UIWidget widget;

	// Token: 0x04000B2D RID: 2861
	private float mLastAlpha;

	// Token: 0x04000B2E RID: 2862
	public int changeFlag = -1;
}
