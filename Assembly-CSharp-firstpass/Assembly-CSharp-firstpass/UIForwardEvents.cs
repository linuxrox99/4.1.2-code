using System;
using UnityEngine;

// Token: 0x02000258 RID: 600
[AddComponentMenu("NGUI/Interaction/Forward Events")]
public class UIForwardEvents : MonoBehaviour
{
	// Token: 0x060011CC RID: 4556 RVA: 0x0004C594 File Offset: 0x0004A794
	private void OnHover(bool isOver)
	{
		if (this.onHover && this.target != null)
		{
			this.target.SendMessage("OnHover", isOver, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0004C5CC File Offset: 0x0004A7CC
	private void OnPress(bool pressed)
	{
		if (this.onPress && this.target != null)
		{
			this.target.SendMessage("OnPress", pressed, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x0004C604 File Offset: 0x0004A804
	private void OnClick()
	{
		if (this.onClick && this.target != null)
		{
			this.target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x0004C634 File Offset: 0x0004A834
	private void OnDoubleClick()
	{
		if (this.onDoubleClick && this.target != null)
		{
			this.target.SendMessage("OnDoubleClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x0004C664 File Offset: 0x0004A864
	private void OnSelect(bool selected)
	{
		if (this.onSelect && this.target != null)
		{
			this.target.SendMessage("OnSelect", selected, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x0004C69C File Offset: 0x0004A89C
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag && this.target != null)
		{
			this.target.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x0004C6D4 File Offset: 0x0004A8D4
	private void OnDrop(GameObject go)
	{
		if (this.onDrop && this.target != null)
		{
			this.target.SendMessage("OnDrop", go, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0004C710 File Offset: 0x0004A910
	private void OnInput(string text)
	{
		if (this.onInput && this.target != null)
		{
			this.target.SendMessage("OnInput", text, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x0004C74C File Offset: 0x0004A94C
	private void OnSubmit()
	{
		if (this.onSubmit && this.target != null)
		{
			this.target.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x0004C77C File Offset: 0x0004A97C
	private void OnScroll(float delta)
	{
		if (this.onScroll && this.target != null)
		{
			this.target.SendMessage("OnScroll", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000A29 RID: 2601
	public GameObject target;

	// Token: 0x04000A2A RID: 2602
	public bool onHover;

	// Token: 0x04000A2B RID: 2603
	public bool onPress;

	// Token: 0x04000A2C RID: 2604
	public bool onClick;

	// Token: 0x04000A2D RID: 2605
	public bool onDoubleClick;

	// Token: 0x04000A2E RID: 2606
	public bool onSelect;

	// Token: 0x04000A2F RID: 2607
	public bool onDrag;

	// Token: 0x04000A30 RID: 2608
	public bool onDrop;

	// Token: 0x04000A31 RID: 2609
	public bool onInput;

	// Token: 0x04000A32 RID: 2610
	public bool onSubmit;

	// Token: 0x04000A33 RID: 2611
	public bool onScroll;
}
