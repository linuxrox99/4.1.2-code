using System;
using UnityEngine;

// Token: 0x0200028C RID: 652
[AddComponentMenu("NGUI/Tween/Rotation")]
public class TweenRotation : UITweener
{
	// Token: 0x1700031F RID: 799
	// (get) Token: 0x06001362 RID: 4962 RVA: 0x00055C48 File Offset: 0x00053E48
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

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06001363 RID: 4963 RVA: 0x00055C70 File Offset: 0x00053E70
	// (set) Token: 0x06001364 RID: 4964 RVA: 0x00055C80 File Offset: 0x00053E80
	public Quaternion rotation
	{
		get
		{
			return this.cachedTransform.localRotation;
		}
		set
		{
			this.cachedTransform.localRotation = value;
		}
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x00055C90 File Offset: 0x00053E90
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localRotation = Quaternion.Slerp(Quaternion.Euler(this.from), Quaternion.Euler(this.to), factor);
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x00055CC4 File Offset: 0x00053EC4
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot)
	{
		TweenRotation tweenRotation = UITweener.Begin<TweenRotation>(go, duration);
		tweenRotation.from = tweenRotation.rotation.eulerAngles;
		tweenRotation.to = rot.eulerAngles;
		if (duration <= 0f)
		{
			tweenRotation.Sample(1f, true);
			tweenRotation.enabled = false;
		}
		return tweenRotation;
	}

	// Token: 0x04000B7D RID: 2941
	public Vector3 from;

	// Token: 0x04000B7E RID: 2942
	public Vector3 to;

	// Token: 0x04000B7F RID: 2943
	private Transform mTrans;
}
