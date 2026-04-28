using System;
using System.Collections;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001B7 RID: 439
public class ShiftButton : MonoBehaviour
{
	// Token: 0x06000A91 RID: 2705 RVA: 0x00042158 File Offset: 0x00040358
	private void Awake()
	{
		this._shifterBtn = base.gameObject.GetComponent<UIButton>();
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x0004216C File Offset: 0x0004036C
	private void OnDrag(Vector2 delta)
	{
		if (!this.isAnimating && this._canShift)
		{
			this._totalDelta += delta.y;
		}
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x000421A4 File Offset: 0x000403A4
	private void OnPress(bool pressed)
	{
		if (!pressed)
		{
			this._canShift = true;
		}
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x000421B4 File Offset: 0x000403B4
	private void Update()
	{
		if (this.ViewTarget != null)
		{
			if (this._totalDelta != 0f && !this.isAnimating)
			{
				float num = Mathf.Clamp(this._totalDelta, -1f * Mathf.Abs(this.maxDeflection), Mathf.Abs(this.maxDeflection));
				this.ViewTarget.transform.localPosition = new Vector3(0f, 1.5f * num, 0f);
			}
			if (this._shifterBtn.isEnabled && this._canShift && (this._totalDelta > this.shiftThreshold || FastGamepad.Instance.ShiftUpPressed()))
			{
				this.DoShiftUp();
			}
			else if (this._shifterBtn.isEnabled && this._canShift && (this._totalDelta < -1f * this.shiftThreshold || FastGamepad.Instance.ShiftDownPressed()))
			{
				this.DoShiftDown();
			}
		}
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x000422C8 File Offset: 0x000404C8
	private void ShiftUpClicked()
	{
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x000422CC File Offset: 0x000404CC
	private void ShiftDownClicked()
	{
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x000422D0 File Offset: 0x000404D0
	private void DoShiftUp()
	{
		EB.Sequence.Component.Activate(base.gameObject, "OnShiftUpTouched", typeof(SequenceEvent_GameEvent));
		this.ControllerTarget.SendMessage("OnShiftUpTouched");
		base.StartCoroutine(this.animate(true, false));
		this._totalDelta = 0f;
		this._canShift = false;
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x00042328 File Offset: 0x00040528
	private void DoShiftDown()
	{
		this.ControllerTarget.SendMessage("OnShiftDownTouched");
		base.StartCoroutine(this.animate(false, true));
		this._totalDelta = 0f;
		this._canShift = false;
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x0004235C File Offset: 0x0004055C
	private IEnumerator animate(bool shiftUp, bool shiftDown)
	{
		while (this.isAnimating)
		{
			yield return 1;
		}
		this.isAnimating = true;
		if (shiftUp)
		{
			AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, new Vector3(0f, this.shiftAnimationRange, 0f), new EZAnimation.Interpolator(EZAnimation.linear), this.shiftAnimationDuration, this.releaseDelay, null, null);
			yield return new WaitForSeconds(this.shiftAnimationDuration);
		}
		else if (shiftDown)
		{
			AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, new Vector3(0f, -this.shiftAnimationRange, 0f), new EZAnimation.Interpolator(EZAnimation.linear), this.shiftAnimationDuration, this.releaseDelay, null, null);
			yield return new WaitForSeconds(this.shiftAnimationDuration);
		}
		AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, Vector3.zero, new EZAnimation.Interpolator(EZAnimation.linear), this.releaseDuration, this.releaseDelay, null, null);
		yield return new WaitForSeconds(this.releaseDuration);
		this.isAnimating = false;
		this._canShift = true;
		yield break;
	}

	// Token: 0x04000A7F RID: 2687
	public GameObject ControllerTarget;

	// Token: 0x04000A80 RID: 2688
	public GameObject ViewTarget;

	// Token: 0x04000A81 RID: 2689
	public GameObject ShiftIcon;

	// Token: 0x04000A82 RID: 2690
	public float shiftThreshold = 25f;

	// Token: 0x04000A83 RID: 2691
	public float releaseDuration = 0.25f;

	// Token: 0x04000A84 RID: 2692
	public float releaseDelay;

	// Token: 0x04000A85 RID: 2693
	public float maxDeflection = 25f;

	// Token: 0x04000A86 RID: 2694
	public float shiftAnimationRange = 32f;

	// Token: 0x04000A87 RID: 2695
	public float shiftAnimationDuration = 0.1f;

	// Token: 0x04000A88 RID: 2696
	private bool _isPressed;

	// Token: 0x04000A89 RID: 2697
	private float _totalDelta;

	// Token: 0x04000A8A RID: 2698
	private bool _canShift = true;

	// Token: 0x04000A8B RID: 2699
	private UIButton _shifterBtn;

	// Token: 0x04000A8C RID: 2700
	private bool isAnimating;
}
