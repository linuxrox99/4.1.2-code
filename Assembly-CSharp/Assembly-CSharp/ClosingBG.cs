using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200026D RID: 621
public class ClosingBG : MonoBehaviour
{
	// Token: 0x060010C5 RID: 4293 RVA: 0x00064054 File Offset: 0x00062254
	private void Awake()
	{
		this._bgAbove = Util.GetObjectExactMatch(base.gameObject, "BGAbove");
		this._bgBelow = Util.GetObjectExactMatch(base.gameObject, "BGBelow");
		this._originalPositions.Add(this._bgAbove, this._bgAbove.transform.localPosition);
		this._originalPositions.Add(this._bgBelow, this._bgBelow.transform.localPosition);
		this._bgAbove.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._bgBelow.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._emitter = base.gameObject.AddComponent<AudioEmitter>();
		this._emitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00064134 File Offset: 0x00062334
	private void Start()
	{
		this.Animate();
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0006413C File Offset: 0x0006233C
	public bool AnimationFinished
	{
		get
		{
			return this._animFinishedAbove && this._animFinishedBelow;
		}
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00064154 File Offset: 0x00062354
	public void Animate()
	{
		float num = 0f;
		this._emitter.Play(this._bounceAudio);
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove] + new Vector3(0f, 2000f, 0f), this._originalPositions[this._bgAbove], new EZAnimation.Interpolator(EZAnimation.sinusOut), this._closeAnimDuration, num, null, null));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow] + new Vector3(0f, -2000f, 0f), this._originalPositions[this._bgBelow], new EZAnimation.Interpolator(EZAnimation.sinusOut), this._closeAnimDuration, num, null, null));
		float num2 = this._bounceAnimDuration / 1.5f;
		num += this._closeAnimDuration;
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove], this._originalPositions[this._bgAbove] + new Vector3(0f, this._bounceDistance, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), num2, num, null, null));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow], this._originalPositions[this._bgBelow] + new Vector3(0f, -this._bounceDistance, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), num2, num, null, null));
		float num3 = this._bounceAnimDuration - num2;
		num += num2;
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove] + new Vector3(0f, this._bounceDistance, 0f), this._originalPositions[this._bgAbove], new EZAnimation.Interpolator(EZAnimation.sinusOut), num3, num, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._animFinishedAbove = true;
		})));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow] + new Vector3(0f, -this._bounceDistance, 0f), this._originalPositions[this._bgBelow], new EZAnimation.Interpolator(EZAnimation.sinusOut), num3, num, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._animFinishedBelow = true;
		})));
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0006441C File Offset: 0x0006261C
	public void FinishAnimations()
	{
		foreach (AnimatePosition animatePosition in this._animations)
		{
			animatePosition.End();
		}
		this._bgAbove.transform.localPosition = this._originalPositions[this._bgAbove];
		this._bgBelow.transform.localPosition = this._originalPositions[this._bgBelow];
	}

	// Token: 0x040010AD RID: 4269
	public float _closeAnimDuration;

	// Token: 0x040010AE RID: 4270
	public float _bounceAnimDuration;

	// Token: 0x040010AF RID: 4271
	public float _bounceDistance;

	// Token: 0x040010B0 RID: 4272
	public AudioEvent _bounceAudio;

	// Token: 0x040010B1 RID: 4273
	private GameObject _bgAbove;

	// Token: 0x040010B2 RID: 4274
	private GameObject _bgBelow;

	// Token: 0x040010B3 RID: 4275
	private AudioEmitter _emitter;

	// Token: 0x040010B4 RID: 4276
	private bool _animFinishedAbove;

	// Token: 0x040010B5 RID: 4277
	private bool _animFinishedBelow;

	// Token: 0x040010B6 RID: 4278
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	// Token: 0x040010B7 RID: 4279
	private List<AnimatePosition> _animations = new List<AnimatePosition>();
}
