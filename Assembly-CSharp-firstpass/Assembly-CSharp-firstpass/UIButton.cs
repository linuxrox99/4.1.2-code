using System;
using UnityEngine;

// Token: 0x0200023E RID: 574
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	// Token: 0x06001138 RID: 4408 RVA: 0x000487F8 File Offset: 0x000469F8
	protected override void OnEnable()
	{
		if (this.isEnabled)
		{
			base.OnEnable();
		}
		else
		{
			this.UpdateColor(false, true);
		}
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x00048818 File Offset: 0x00046A18
	protected override void OnHover(bool isOver)
	{
		if (this.isEnabled)
		{
			base.OnHover(isOver);
		}
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x0004882C File Offset: 0x00046A2C
	protected override void OnPress(bool isPressed)
	{
		if (this.isEnabled)
		{
			base.OnPress(isPressed);
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x0600113B RID: 4411 RVA: 0x00048840 File Offset: 0x00046A40
	// (set) Token: 0x0600113C RID: 4412 RVA: 0x00048868 File Offset: 0x00046A68
	public bool isEnabled
	{
		get
		{
			Collider collider = base.collider;
			return collider && collider.enabled;
		}
		set
		{
			Collider collider = base.collider;
			if (!collider)
			{
				return;
			}
			if (collider.enabled != value)
			{
				collider.enabled = value;
				this.UpdateColor(value, false);
			}
		}
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x000488A4 File Offset: 0x00046AA4
	public void UpdateColor(bool shouldBeEnabled, bool immediate)
	{
		if (this.tweenTarget)
		{
			Color color = ((!shouldBeEnabled) ? this.disabledColor : base.defaultColor);
			TweenColor tweenColor = TweenColor.Begin(this.tweenTarget, 0.15f, color);
			if (immediate)
			{
				tweenColor.color = color;
				tweenColor.enabled = false;
			}
		}
	}

	// Token: 0x04000976 RID: 2422
	public Color disabledColor = Color.grey;
}
