using System;
using UnityEngine;

// Token: 0x02000249 RID: 585
[AddComponentMenu("NGUI/Interaction/Button Sound")]
public class UIButtonSound : MonoBehaviour
{
	// Token: 0x06001177 RID: 4471 RVA: 0x0004991C File Offset: 0x00047B1C
	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && this.trigger == UIButtonSound.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonSound.Trigger.OnMouseOut)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x00049970 File Offset: 0x00047B70
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonSound.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonSound.Trigger.OnRelease)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x000499C4 File Offset: 0x00047BC4
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonSound.Trigger.OnClick)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x040009B6 RID: 2486
	public AudioClip audioClip;

	// Token: 0x040009B7 RID: 2487
	public UIButtonSound.Trigger trigger;

	// Token: 0x040009B8 RID: 2488
	public float volume = 1f;

	// Token: 0x040009B9 RID: 2489
	public float pitch = 1f;

	// Token: 0x0200024A RID: 586
	public enum Trigger
	{
		// Token: 0x040009BB RID: 2491
		OnClick,
		// Token: 0x040009BC RID: 2492
		OnMouseOver,
		// Token: 0x040009BD RID: 2493
		OnMouseOut,
		// Token: 0x040009BE RID: 2494
		OnPress,
		// Token: 0x040009BF RID: 2495
		OnRelease
	}
}
