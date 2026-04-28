using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021A RID: 538
[ExecuteInEditMode]
public class HolidayLightAnimator : MonoBehaviour
{
	// Token: 0x06000E05 RID: 3589 RVA: 0x00052A50 File Offset: 0x00050C50
	private void Start()
	{
		if (this.channels == null)
		{
			this.channels = new List<HolidayLightAnimator.Channel>(4);
			for (int i = 0; i < 4; i++)
			{
				this.channels.Add(new HolidayLightAnimator.Channel());
			}
			this.crossfadeTime = 0.5f;
		}
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x00052AA4 File Offset: 0x00050CA4
	public void Init()
	{
		this.currentAnimationIndex = new int[4];
		this.currentAnimationDuration = new float[4];
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x00052AC0 File Offset: 0x00050CC0
	private Color UpdateChannel(int c, float dT)
	{
		HolidayLightAnimator.Channel channel = this.channels[c];
		if (channel == null || channel.animations == null || channel.animations.Count == 0)
		{
			return Color.white;
		}
		if (this.currentAnimationIndex[c] >= channel.animations.Count)
		{
			this.currentAnimationIndex[c] = 0;
		}
		HolidayLightAnimator.Animation animation = channel.animations[this.currentAnimationIndex[c]];
		this.currentAnimationDuration[c] += dT;
		if (this.currentAnimationDuration[c] > animation.duration + this.crossfadeTime)
		{
			this.currentAnimationIndex[c] = (this.currentAnimationIndex[c] + 1) % channel.animations.Count;
			animation = channel.animations[this.currentAnimationIndex[c]];
			this.currentAnimationDuration[c] = 0f;
			return animation.color;
		}
		if (this.currentAnimationDuration[c] > animation.duration && channel.animations.Count > 1)
		{
			int num = (this.currentAnimationIndex[c] + 1) % channel.animations.Count;
			HolidayLightAnimator.Animation animation2 = channel.animations[num];
			return Color.Lerp(animation.color, animation2.color, (this.currentAnimationDuration[c] - animation.duration) / this.crossfadeTime);
		}
		return animation.color;
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x00052C20 File Offset: 0x00050E20
	public void DoUpdate()
	{
		if (this.channels == null || this.channels.Count < 4)
		{
			return;
		}
		float smoothDeltaTime = Time.smoothDeltaTime;
		Color color = this.UpdateChannel(0, smoothDeltaTime);
		Color color2 = this.UpdateChannel(1, smoothDeltaTime);
		Color color3 = this.UpdateChannel(2, smoothDeltaTime);
		Color color4 = this.UpdateChannel(3, smoothDeltaTime);
		Color color5 = new Color(color.r, color2.r, color3.r, color4.r);
		Color color6 = new Color(color.g, color2.g, color3.g, color4.g);
		Color color7 = new Color(color.b, color2.b, color3.b, color4.b);
		Color color8 = new Color(color.a, color2.a, color3.a, color4.a);
		Shader.SetGlobalVector("holidayLightColorR", color5);
		Shader.SetGlobalVector("holidayLightColorG", color6);
		Shader.SetGlobalVector("holidayLightColorB", color7);
		Shader.SetGlobalVector("holidayLightColorA", color8);
	}

	// Token: 0x04000CDA RID: 3290
	public List<HolidayLightAnimator.Channel> channels;

	// Token: 0x04000CDB RID: 3291
	public float crossfadeTime;

	// Token: 0x04000CDC RID: 3292
	private int[] currentAnimationIndex;

	// Token: 0x04000CDD RID: 3293
	private float[] currentAnimationDuration;

	// Token: 0x0200021B RID: 539
	[Serializable]
	public class Animation
	{
		// Token: 0x04000CDE RID: 3294
		public Color color = Color.white;

		// Token: 0x04000CDF RID: 3295
		public float duration = 3f;
	}

	// Token: 0x0200021C RID: 540
	[Serializable]
	public class Channel
	{
		// Token: 0x06000E0A RID: 3594 RVA: 0x00052D68 File Offset: 0x00050F68
		public Channel()
		{
			this.animations = new List<HolidayLightAnimator.Animation>();
		}

		// Token: 0x04000CE0 RID: 3296
		public List<HolidayLightAnimator.Animation> animations;
	}
}
