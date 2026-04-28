using System;
using EB;
using UnityEngine;

// Token: 0x02000345 RID: 837
public class LoopingScaleAnimation : MonoBehaviour
{
	// Token: 0x060019CE RID: 6606 RVA: 0x000B219C File Offset: 0x000B039C
	private void Start()
	{
		this.AnimatePulse(null);
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x000B21A8 File Offset: 0x000B03A8
	private void StartAnimation()
	{
		this._animating = true;
		this.AnimatePulse(null);
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x000B21B8 File Offset: 0x000B03B8
	private void StopAnimation()
	{
		this._animating = false;
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x000B21C4 File Offset: 0x000B03C4
	private void ForceStopAnimation()
	{
		this._animating = false;
		this._growing = true;
		if (this._curAnimation != null)
		{
			this._curAnimation.End();
		}
	}

	// Token: 0x060019D2 RID: 6610 RVA: 0x000B21F8 File Offset: 0x000B03F8
	public void TogglePause(bool paused)
	{
		if (paused)
		{
			this.ForceStopAnimation();
		}
		else
		{
			this.StartAnimation();
		}
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x000B2214 File Offset: 0x000B0414
	private void AnimatePulse(EZAnimation anim)
	{
		if (!this._animating)
		{
			return;
		}
		this._growing = !this._growing;
		if (this._growing)
		{
			this._curAnimation = AnimateScale.Do(base.gameObject, this._animMode, this._smallScale, this._largeScale, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimatePulse));
		}
		else
		{
			this._curAnimation = AnimateScale.Do(base.gameObject, this._animMode, this._largeScale, this._smallScale, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimatePulse));
		}
	}

	// Token: 0x060019D4 RID: 6612 RVA: 0x000B22D0 File Offset: 0x000B04D0
	private void OnDestroy()
	{
		this.ForceStopAnimation();
	}

	// Token: 0x04001A9F RID: 6815
	private EZAnimation.ANIM_MODE _animMode = EZAnimation.ANIM_MODE.FromTo;

	// Token: 0x04001AA0 RID: 6816
	public EZAnimation.Interpolator _animationType = new EZAnimation.Interpolator(EZAnimation.sinusInOut);

	// Token: 0x04001AA1 RID: 6817
	public Vector3 _smallScale = new Vector3(0.9f, 0.9f, 0.9f);

	// Token: 0x04001AA2 RID: 6818
	public Vector3 _largeScale = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x04001AA3 RID: 6819
	public float _duration = 1f;

	// Token: 0x04001AA4 RID: 6820
	public float _delay;

	// Token: 0x04001AA5 RID: 6821
	private bool _growing = true;

	// Token: 0x04001AA6 RID: 6822
	private bool _animating = true;

	// Token: 0x04001AA7 RID: 6823
	private AnimateScale _curAnimation;
}
