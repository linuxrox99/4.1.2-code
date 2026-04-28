using System;
using UnityEngine;

// Token: 0x02000247 RID: 583
[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class UIButtonRotation : MonoBehaviour
{
	// Token: 0x06001169 RID: 4457 RVA: 0x00049558 File Offset: 0x00047758
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00049568 File Offset: 0x00047768
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x00049594 File Offset: 0x00047794
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenRotation component = this.tweenTarget.GetComponent<TweenRotation>();
			if (component != null)
			{
				component.rotation = this.mRot;
				component.enabled = false;
			}
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x000495E0 File Offset: 0x000477E0
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mRot = this.tweenTarget.localRotation;
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0004961C File Offset: 0x0004781C
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))) : (this.mRot * Quaternion.Euler(this.pressed))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x000496A4 File Offset: 0x000478A4
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x040009A8 RID: 2472
	public Transform tweenTarget;

	// Token: 0x040009A9 RID: 2473
	public Vector3 hover = Vector3.zero;

	// Token: 0x040009AA RID: 2474
	public Vector3 pressed = Vector3.zero;

	// Token: 0x040009AB RID: 2475
	public float duration = 0.2f;

	// Token: 0x040009AC RID: 2476
	private Quaternion mRot;

	// Token: 0x040009AD RID: 2477
	private bool mStarted;

	// Token: 0x040009AE RID: 2478
	private bool mHighlighted;
}
