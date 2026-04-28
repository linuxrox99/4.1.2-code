using System;
using UnityEngine;

// Token: 0x02000243 RID: 579
[AddComponentMenu("NGUI/Interaction/Button Message")]
public class UIButtonMessage : MonoBehaviour
{
	// Token: 0x06001150 RID: 4432 RVA: 0x00048ED4 File Offset: 0x000470D4
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x00048EE0 File Offset: 0x000470E0
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x00048F0C File Offset: 0x0004710C
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if ((isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOut))
			{
				this.Send();
			}
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x00048F58 File Offset: 0x00047158
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonMessage.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonMessage.Trigger.OnRelease)))
		{
			this.Send();
		}
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x00048F90 File Offset: 0x00047190
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnClick)
		{
			this.Send();
		}
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x00048FB0 File Offset: 0x000471B0
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnDoubleClick)
		{
			this.Send();
		}
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x00048FD0 File Offset: 0x000471D0
	private void Send()
	{
		if (string.IsNullOrEmpty(this.functionName))
		{
			return;
		}
		if (this.target == null)
		{
			this.target = base.gameObject;
		}
		if (this.includeChildren)
		{
			Transform[] componentsInChildren = this.target.GetComponentsInChildren<Transform>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				Transform transform = componentsInChildren[i];
				transform.gameObject.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
				i++;
			}
		}
		else
		{
			this.target.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000987 RID: 2439
	public GameObject target;

	// Token: 0x04000988 RID: 2440
	public string functionName;

	// Token: 0x04000989 RID: 2441
	public UIButtonMessage.Trigger trigger;

	// Token: 0x0400098A RID: 2442
	public bool includeChildren;

	// Token: 0x0400098B RID: 2443
	private bool mStarted;

	// Token: 0x0400098C RID: 2444
	private bool mHighlighted;

	// Token: 0x02000244 RID: 580
	public enum Trigger
	{
		// Token: 0x0400098E RID: 2446
		OnClick,
		// Token: 0x0400098F RID: 2447
		OnMouseOver,
		// Token: 0x04000990 RID: 2448
		OnMouseOut,
		// Token: 0x04000991 RID: 2449
		OnPress,
		// Token: 0x04000992 RID: 2450
		OnRelease,
		// Token: 0x04000993 RID: 2451
		OnDoubleClick
	}
}
