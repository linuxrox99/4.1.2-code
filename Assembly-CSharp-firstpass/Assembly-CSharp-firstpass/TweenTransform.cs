using System;
using UnityEngine;

// Token: 0x0200028E RID: 654
[AddComponentMenu("NGUI/Tween/Transform")]
public class TweenTransform : UITweener
{
	// Token: 0x0600136E RID: 4974 RVA: 0x00055E64 File Offset: 0x00054064
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this.to != null)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
				this.mPos = this.mTrans.position;
				this.mRot = this.mTrans.rotation;
				this.mScale = this.mTrans.localScale;
			}
			if (this.from != null)
			{
				this.mTrans.position = this.from.position * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.from.localScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.from.rotation, this.to.rotation, factor);
			}
			else
			{
				this.mTrans.position = this.mPos * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.mScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.mRot, this.to.rotation, factor);
			}
			if (this.parentWhenFinished && isFinished)
			{
				this.mTrans.parent = this.to;
			}
		}
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x0005602C File Offset: 0x0005422C
	public static TweenTransform Begin(GameObject go, float duration, Transform to)
	{
		return TweenTransform.Begin(go, duration, null, to);
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x00056038 File Offset: 0x00054238
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to)
	{
		TweenTransform tweenTransform = UITweener.Begin<TweenTransform>(go, duration);
		tweenTransform.from = from;
		tweenTransform.to = to;
		if (duration <= 0f)
		{
			tweenTransform.Sample(1f, true);
			tweenTransform.enabled = false;
		}
		return tweenTransform;
	}

	// Token: 0x04000B85 RID: 2949
	public Transform from;

	// Token: 0x04000B86 RID: 2950
	public Transform to;

	// Token: 0x04000B87 RID: 2951
	public bool parentWhenFinished;

	// Token: 0x04000B88 RID: 2952
	private Transform mTrans;

	// Token: 0x04000B89 RID: 2953
	private Vector3 mPos;

	// Token: 0x04000B8A RID: 2954
	private Quaternion mRot;

	// Token: 0x04000B8B RID: 2955
	private Vector3 mScale;
}
