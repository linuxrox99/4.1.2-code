using System;
using UnityEngine;

// Token: 0x02000248 RID: 584
[AddComponentMenu("NGUI/Interaction/Button Scale")]
public class UIButtonScale : MonoBehaviour
{
	// Token: 0x06001170 RID: 4464 RVA: 0x0004975C File Offset: 0x0004795C
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0004976C File Offset: 0x0004796C
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00049798 File Offset: 0x00047998
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenScale component = this.tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.scale = this.mScale;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x000497E4 File Offset: 0x000479E4
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mScale = this.tweenTarget.localScale;
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00049820 File Offset: 0x00047A20
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mScale : Vector3.Scale(this.mScale, this.hover)) : Vector3.Scale(this.mScale, this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x0004989C File Offset: 0x00047A9C
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mScale : Vector3.Scale(this.mScale, this.hover)).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x040009AF RID: 2479
	public Transform tweenTarget;

	// Token: 0x040009B0 RID: 2480
	public Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x040009B1 RID: 2481
	public Vector3 pressed = new Vector3(1.05f, 1.05f, 1.05f);

	// Token: 0x040009B2 RID: 2482
	public float duration = 0.2f;

	// Token: 0x040009B3 RID: 2483
	private Vector3 mScale;

	// Token: 0x040009B4 RID: 2484
	private bool mStarted;

	// Token: 0x040009B5 RID: 2485
	private bool mHighlighted;
}
