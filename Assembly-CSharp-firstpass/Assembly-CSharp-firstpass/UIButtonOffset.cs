using System;
using UnityEngine;

// Token: 0x02000245 RID: 581
[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class UIButtonOffset : MonoBehaviour
{
	// Token: 0x06001158 RID: 4440 RVA: 0x000490A8 File Offset: 0x000472A8
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x000490B8 File Offset: 0x000472B8
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x000490E4 File Offset: 0x000472E4
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenPosition component = this.tweenTarget.GetComponent<TweenPosition>();
			if (component != null)
			{
				component.position = this.mPos;
				component.enabled = false;
			}
		}
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x00049130 File Offset: 0x00047330
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mPos = this.tweenTarget.localPosition;
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x0004916C File Offset: 0x0004736C
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mPos : (this.mPos + this.hover)) : (this.mPos + this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x000491E8 File Offset: 0x000473E8
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mPos : (this.mPos + this.hover)).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x04000994 RID: 2452
	public Transform tweenTarget;

	// Token: 0x04000995 RID: 2453
	public Vector3 hover = Vector3.zero;

	// Token: 0x04000996 RID: 2454
	public Vector3 pressed = new Vector3(2f, -2f);

	// Token: 0x04000997 RID: 2455
	public float duration = 0.2f;

	// Token: 0x04000998 RID: 2456
	private Vector3 mPos;

	// Token: 0x04000999 RID: 2457
	private bool mStarted;

	// Token: 0x0400099A RID: 2458
	private bool mHighlighted;
}
