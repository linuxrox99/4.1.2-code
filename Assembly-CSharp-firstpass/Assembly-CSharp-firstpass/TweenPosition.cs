using System;
using UnityEngine;

// Token: 0x0200028B RID: 651
[AddComponentMenu("NGUI/Tween/Position")]
public class TweenPosition : UITweener
{
	// Token: 0x1700031D RID: 797
	// (get) Token: 0x0600135C RID: 4956 RVA: 0x00055B74 File Offset: 0x00053D74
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

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x0600135D RID: 4957 RVA: 0x00055B9C File Offset: 0x00053D9C
	// (set) Token: 0x0600135E RID: 4958 RVA: 0x00055BAC File Offset: 0x00053DAC
	public Vector3 position
	{
		get
		{
			return this.cachedTransform.localPosition;
		}
		set
		{
			this.cachedTransform.localPosition = value;
		}
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x00055BBC File Offset: 0x00053DBC
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localPosition = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x00055BF8 File Offset: 0x00053DF8
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.from = tweenPosition.position;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x04000B7A RID: 2938
	public Vector3 from;

	// Token: 0x04000B7B RID: 2939
	public Vector3 to;

	// Token: 0x04000B7C RID: 2940
	private Transform mTrans;
}
