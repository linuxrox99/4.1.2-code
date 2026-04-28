using System;
using EB;
using UnityEngine;

// Token: 0x02000240 RID: 576
[AddComponentMenu("NGUI/Interaction/Button Color")]
public class UIButtonColor : MonoBehaviour
{
	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06001141 RID: 4417 RVA: 0x00048980 File Offset: 0x00046B80
	// (set) Token: 0x06001142 RID: 4418 RVA: 0x00048988 File Offset: 0x00046B88
	public Color defaultColor
	{
		get
		{
			return this.mColor;
		}
		set
		{
			this.mColor = value;
		}
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x00048994 File Offset: 0x00046B94
	private void Start()
	{
		this.Init();
		this.mStarted = true;
		this.OnEnable();
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x000489AC File Offset: 0x00046BAC
	protected virtual void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x000489D8 File Offset: 0x00046BD8
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenColor component = this.tweenTarget.GetComponent<TweenColor>();
			if (component != null)
			{
				component.color = this.mColor;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x00048A24 File Offset: 0x00046C24
	protected void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
		UIWidget component = this.tweenTarget.GetComponent<UIWidget>();
		if (component != null)
		{
			this.mColor = component.color;
		}
		else
		{
			Renderer renderer = this.tweenTarget.renderer;
			if (renderer != null)
			{
				this.mColor = renderer.material.color;
			}
			else
			{
				Light light = this.tweenTarget.light;
				if (light != null)
				{
					this.mColor = light.color;
				}
				else
				{
					global::EB.Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has nothing for UIButtonColor to color", new object[] { this });
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x00048AFC File Offset: 0x00046CFC
	protected virtual void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenColor.Begin(this.tweenTarget, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mColor : this.hover) : this.pressed);
		}
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x00048B58 File Offset: 0x00046D58
	protected virtual void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenColor.Begin(this.tweenTarget, this.duration, (!isOver) ? this.mColor : this.hover);
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x04000979 RID: 2425
	public GameObject tweenTarget;

	// Token: 0x0400097A RID: 2426
	public Color hover = new Color(0.6f, 1f, 0.2f, 1f);

	// Token: 0x0400097B RID: 2427
	public Color pressed = Color.grey;

	// Token: 0x0400097C RID: 2428
	public float duration = 0.2f;

	// Token: 0x0400097D RID: 2429
	protected Color mColor;

	// Token: 0x0400097E RID: 2430
	protected bool mStarted;

	// Token: 0x0400097F RID: 2431
	protected bool mHighlighted;
}
