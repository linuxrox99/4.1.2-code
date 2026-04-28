using System;
using AnimationOrTween;
using UnityEngine;

// Token: 0x02000246 RID: 582
[AddComponentMenu("NGUI/Interaction/Button Play Animation")]
public class UIButtonPlayAnimation : MonoBehaviour
{
	// Token: 0x0600115F RID: 4447 RVA: 0x00049258 File Offset: 0x00047458
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x00049264 File Offset: 0x00047464
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x00049290 File Offset: 0x00047490
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (this.trigger == Trigger.OnHover || (this.trigger == Trigger.OnHoverTrue && isOver) || (this.trigger == Trigger.OnHoverFalse && !isOver))
			{
				this.Play(isOver);
			}
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x000492E8 File Offset: 0x000474E8
	private void OnPress(bool isPressed)
	{
		if (base.enabled && (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed)))
		{
			this.Play(isPressed);
		}
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x00049338 File Offset: 0x00047538
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x00049358 File Offset: 0x00047558
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0004937C File Offset: 0x0004757C
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			this.Play(true);
		}
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x000493D0 File Offset: 0x000475D0
	private void OnActivate(bool isActive)
	{
		if (base.enabled && (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && isActive) || (this.trigger == Trigger.OnActivateFalse && !isActive)))
		{
			this.Play(isActive);
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x00049420 File Offset: 0x00047620
	private void Play(bool forward)
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<Animation>();
		}
		if (this.target != null)
		{
			if (this.clearSelection && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			int num = (int)(-(int)this.playDirection);
			Direction direction = (Direction)((!forward) ? num : ((int)this.playDirection));
			ActiveAnimation activeAnimation = ActiveAnimation.Play(this.target, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished);
			if (activeAnimation == null)
			{
				return;
			}
			if (this.resetOnPlay)
			{
				activeAnimation.Reset();
			}
			activeAnimation.onFinished = this.onFinished;
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				activeAnimation.eventReceiver = this.eventReceiver;
				activeAnimation.callWhenFinished = this.callWhenFinished;
			}
			else
			{
				activeAnimation.eventReceiver = null;
			}
		}
	}

	// Token: 0x0400099B RID: 2459
	public Animation target;

	// Token: 0x0400099C RID: 2460
	public string clipName;

	// Token: 0x0400099D RID: 2461
	public Trigger trigger;

	// Token: 0x0400099E RID: 2462
	public Direction playDirection = Direction.Forward;

	// Token: 0x0400099F RID: 2463
	public bool resetOnPlay;

	// Token: 0x040009A0 RID: 2464
	public bool clearSelection;

	// Token: 0x040009A1 RID: 2465
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x040009A2 RID: 2466
	public DisableCondition disableWhenFinished;

	// Token: 0x040009A3 RID: 2467
	public GameObject eventReceiver;

	// Token: 0x040009A4 RID: 2468
	public string callWhenFinished;

	// Token: 0x040009A5 RID: 2469
	public ActiveAnimation.OnFinished onFinished;

	// Token: 0x040009A6 RID: 2470
	private bool mStarted;

	// Token: 0x040009A7 RID: 2471
	private bool mHighlighted;
}
