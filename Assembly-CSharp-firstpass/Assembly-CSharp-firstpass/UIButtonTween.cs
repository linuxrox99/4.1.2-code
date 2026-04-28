using System;
using AnimationOrTween;
using EB;
using UnityEngine;

// Token: 0x0200024B RID: 587
[AddComponentMenu("NGUI/Interaction/Button Tween")]
public class UIButtonTween : MonoBehaviour
{
	// Token: 0x0600117B RID: 4475 RVA: 0x00049A10 File Offset: 0x00047C10
	private void Start()
	{
		this.mStarted = true;
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x00049A44 File Offset: 0x00047C44
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x00049A70 File Offset: 0x00047C70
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

	// Token: 0x0600117E RID: 4478 RVA: 0x00049AC8 File Offset: 0x00047CC8
	private void OnPress(bool isPressed)
	{
		if (base.enabled && (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed)))
		{
			this.Play(isPressed);
		}
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x00049B18 File Offset: 0x00047D18
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x00049B38 File Offset: 0x00047D38
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x00049B5C File Offset: 0x00047D5C
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			this.Play(true);
		}
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x00049BB0 File Offset: 0x00047DB0
	private void OnActivate(bool isActive)
	{
		if (base.enabled && (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && isActive) || (this.trigger == Trigger.OnActivateFalse && !isActive)))
		{
			this.Play(isActive);
		}
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00049C00 File Offset: 0x00047E00
	private void Update()
	{
		if (this.disableWhenFinished != DisableCondition.DoNotDisable && this.mTweens != null)
		{
			bool flag = true;
			bool flag2 = true;
			int i = 0;
			int num = this.mTweens.Length;
			while (i < num)
			{
				UITweener uitweener = this.mTweens[i];
				if (uitweener.enabled)
				{
					flag = false;
					break;
				}
				if (uitweener.direction != (Direction)this.disableWhenFinished)
				{
					flag2 = false;
				}
				i++;
			}
			if (flag)
			{
				if (flag2)
				{
					NGUITools.SetActive(this.tweenTarget, false);
				}
				this.mTweens = null;
			}
		}
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x00049C94 File Offset: 0x00047E94
	public void Play(bool forward)
	{
		GameObject gameObject = ((!(this.tweenTarget == null)) ? this.tweenTarget : base.gameObject);
		if (!NGUITools.GetActive(gameObject))
		{
			if (this.ifDisabledOnPlay != EnableCondition.EnableThenPlay)
			{
				return;
			}
			NGUITools.SetActive(gameObject, true);
		}
		this.mTweens = ((!this.includeChildren) ? gameObject.GetComponents<UITweener>() : gameObject.GetComponentsInChildren<UITweener>());
		if (this.mTweens.Length == 0)
		{
			if (this.disableWhenFinished != DisableCondition.DoNotDisable)
			{
				NGUITools.SetActive(this.tweenTarget, false);
			}
		}
		else
		{
			bool flag = false;
			if (this.playDirection == Direction.Reverse)
			{
				forward = !forward;
			}
			int i = 0;
			int num = this.mTweens.Length;
			while (i < num)
			{
				UITweener uitweener = this.mTweens[i];
				if (uitweener.tweenGroup == this.tweenGroup)
				{
					if (!flag && !NGUITools.GetActive(gameObject))
					{
						flag = true;
						NGUITools.SetActive(gameObject, true);
					}
					if (this.playDirection == Direction.Toggle)
					{
						uitweener.Toggle();
					}
					else
					{
						uitweener.Play(forward);
					}
					if (this.resetOnPlay)
					{
						uitweener.Reset();
					}
					uitweener.onFinished = this.onFinished;
					if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
					{
						uitweener.eventReceiver = this.eventReceiver;
						uitweener.callWhenFinished = this.callWhenFinished;
					}
				}
				i++;
			}
		}
	}

	// Token: 0x040009C0 RID: 2496
	public GameObject tweenTarget;

	// Token: 0x040009C1 RID: 2497
	public int tweenGroup;

	// Token: 0x040009C2 RID: 2498
	public Trigger trigger;

	// Token: 0x040009C3 RID: 2499
	public Direction playDirection = Direction.Forward;

	// Token: 0x040009C4 RID: 2500
	public bool resetOnPlay;

	// Token: 0x040009C5 RID: 2501
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x040009C6 RID: 2502
	public DisableCondition disableWhenFinished;

	// Token: 0x040009C7 RID: 2503
	public bool includeChildren;

	// Token: 0x040009C8 RID: 2504
	public GameObject eventReceiver;

	// Token: 0x040009C9 RID: 2505
	public string callWhenFinished;

	// Token: 0x040009CA RID: 2506
	public global::EB.Action<UITweener> onFinished;

	// Token: 0x040009CB RID: 2507
	private UITweener[] mTweens;

	// Token: 0x040009CC RID: 2508
	private bool mStarted;

	// Token: 0x040009CD RID: 2509
	private bool mHighlighted;
}
