using System;
using EB;
using UnityEngine;

// Token: 0x02000346 RID: 838
public class StampAnimation : MonoBehaviour
{
	// Token: 0x1700030C RID: 780
	// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000B2318 File Offset: 0x000B0518
	// (set) Token: 0x060019D7 RID: 6615 RVA: 0x000B2320 File Offset: 0x000B0520
	public global::EB.Action<EZAnimation> OnAnimationFinishedDelegate
	{
		get
		{
			return this._onAnimationFinishedDelegate;
		}
		set
		{
			this._onAnimationFinishedDelegate = value;
		}
	}

	// Token: 0x060019D8 RID: 6616 RVA: 0x000B232C File Offset: 0x000B052C
	private void Awake()
	{
		this._initialScale = base.transform.localScale;
		base.transform.localScale *= this._initialSizeMultiplier;
		this._started = false;
	}

	// Token: 0x060019D9 RID: 6617 RVA: 0x000B2370 File Offset: 0x000B0570
	public void Begin(float timeScale = 1f, bool onceOnly = false)
	{
		if (!this._started)
		{
			if (onceOnly)
			{
				this._started = true;
			}
			this._timeScale = timeScale;
			base.transform.localScale *= this._initialSizeMultiplier;
			NGUITools.SetActive(base.gameObject, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnMinSize);
			this._anim = AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, this._initialScale * this._minimumSizeMultiplier, new EZAnimation.Interpolator(EZAnimation.linear), this._downScaleDuration * this._timeScale, 0f, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x060019DA RID: 6618 RVA: 0x000B241C File Offset: 0x000B061C
	private void OnDestroy()
	{
		if (this._anim != null)
		{
			this._anim.Stop();
		}
	}

	// Token: 0x060019DB RID: 6619 RVA: 0x000B2434 File Offset: 0x000B0634
	private void OnMinSize(EZAnimation anim)
	{
		this._anim = AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, this._initialScale, new EZAnimation.Interpolator(EZAnimation.linear), this._bounceDuration * this._timeScale, 0f, null, this._onAnimationFinishedDelegate);
	}

	// Token: 0x04001AA8 RID: 6824
	public float _downScaleDuration = 0.6f;

	// Token: 0x04001AA9 RID: 6825
	public float _bounceDuration = 0.15f;

	// Token: 0x04001AAA RID: 6826
	public float _initialSizeMultiplier = 1.5f;

	// Token: 0x04001AAB RID: 6827
	public float _minimumSizeMultiplier = 0.95f;

	// Token: 0x04001AAC RID: 6828
	private Vector3 _initialScale;

	// Token: 0x04001AAD RID: 6829
	private float _timeScale;

	// Token: 0x04001AAE RID: 6830
	private EZAnimation _anim;

	// Token: 0x04001AAF RID: 6831
	private global::EB.Action<EZAnimation> _onAnimationFinishedDelegate;

	// Token: 0x04001AB0 RID: 6832
	private bool _started;
}
