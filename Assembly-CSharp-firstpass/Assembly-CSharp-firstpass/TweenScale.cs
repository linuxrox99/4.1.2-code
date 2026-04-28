using System;
using UnityEngine;

// Token: 0x0200028D RID: 653
[AddComponentMenu("NGUI/Tween/Scale")]
public class TweenScale : UITweener
{
	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06001368 RID: 4968 RVA: 0x00055D3C File Offset: 0x00053F3C
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06001369 RID: 4969 RVA: 0x00055D64 File Offset: 0x00053F64
	// (set) Token: 0x0600136A RID: 4970 RVA: 0x00055D74 File Offset: 0x00053F74
	public Vector3 scale
	{
		get
		{
			return this.cachedTransform.localScale;
		}
		set
		{
			this.cachedTransform.localScale = value;
		}
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x00055D84 File Offset: 0x00053F84
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localScale = this.from * (1f - factor) + this.to * factor;
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x00055E14 File Offset: 0x00054014
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale)
	{
		TweenScale tweenScale = UITweener.Begin<TweenScale>(go, duration);
		tweenScale.from = tweenScale.scale;
		tweenScale.to = scale;
		if (duration <= 0f)
		{
			tweenScale.Sample(1f, true);
			tweenScale.enabled = false;
		}
		return tweenScale;
	}

	// Token: 0x04000B80 RID: 2944
	public Vector3 from = Vector3.one;

	// Token: 0x04000B81 RID: 2945
	public Vector3 to = Vector3.one;

	// Token: 0x04000B82 RID: 2946
	public bool updateTable;

	// Token: 0x04000B83 RID: 2947
	private Transform mTrans;

	// Token: 0x04000B84 RID: 2948
	private UITable mTable;
}
