using System;
using EB;
using UnityEngine;

// Token: 0x02000344 RID: 836
public class LoopingAnimation : MonoBehaviour
{
	// Token: 0x060019C7 RID: 6599 RVA: 0x000B2034 File Offset: 0x000B0234
	private void Start()
	{
		this.AnimateArrow(null);
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x000B2040 File Offset: 0x000B0240
	private void StartAnimation()
	{
		this._animating = true;
		this.AnimateArrow(null);
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x000B2050 File Offset: 0x000B0250
	private void StopAnimation()
	{
		this._animating = false;
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x000B205C File Offset: 0x000B025C
	private void ForceStopAnimation()
	{
		this._animating = false;
		this._arrowAnimDirection = 1f;
		if (this._curAnimation != null)
		{
			this._curAnimation.End();
		}
	}

	// Token: 0x060019CB RID: 6603 RVA: 0x000B2094 File Offset: 0x000B0294
	private void AnimateArrow(EZAnimation anim)
	{
		if (!this._animating && this._arrowAnimDirection == 1f)
		{
			return;
		}
		this._curAnimation = AnimatePosition.Do(base.gameObject, this._animMode, this._destination * this._arrowAnimDirection, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimateArrow));
		this._arrowAnimDirection *= -1f;
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x000B2118 File Offset: 0x000B0318
	private void OnDestroy()
	{
		this.ForceStopAnimation();
	}

	// Token: 0x04001A97 RID: 6807
	public EZAnimation.ANIM_MODE _animMode;

	// Token: 0x04001A98 RID: 6808
	public EZAnimation.Interpolator _animationType = new EZAnimation.Interpolator(EZAnimation.sinusInOut);

	// Token: 0x04001A99 RID: 6809
	public Vector3 _destination = new Vector3(0f, 100f, 0f);

	// Token: 0x04001A9A RID: 6810
	public float _duration = 1f;

	// Token: 0x04001A9B RID: 6811
	public float _delay;

	// Token: 0x04001A9C RID: 6812
	private float _arrowAnimDirection = 1f;

	// Token: 0x04001A9D RID: 6813
	private bool _animating = true;

	// Token: 0x04001A9E RID: 6814
	private AnimatePosition _curAnimation;
}
