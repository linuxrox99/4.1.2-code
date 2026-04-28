using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000335 RID: 821
public class AnimateProgressBar : MonoBehaviour
{
	// Token: 0x0600197C RID: 6524 RVA: 0x000B0728 File Offset: 0x000AE928
	public static AnimateProgressBar.ProgressBarAnimation Do(UISlicedSprite sprite, float startValue, float endValue, float duration, float delay, bool animate = true, AudioEmitter emitter = null)
	{
		if (AnimateProgressBar._animateProgressBarGameObj == null)
		{
			AnimateProgressBar._animateProgressBarGameObj = new GameObject("ProgressBarAnimation");
			AnimateProgressBar._animateProgressBarGameObj.AddComponent<AnimateProgressBar>();
		}
		AnimateProgressBar.ProgressBarAnimation progressBarAnimation = new AnimateProgressBar.ProgressBarAnimation();
		progressBarAnimation.sprite = sprite;
		progressBarAnimation.startValue = startValue;
		progressBarAnimation.currentValue = startValue;
		progressBarAnimation.endValue = endValue;
		progressBarAnimation.startTime = Time.time + delay;
		progressBarAnimation.stepAmount = (endValue - startValue) / duration;
		AnimateProgressBar._animationList.Add(progressBarAnimation);
		if (!animate)
		{
			AnimateProgressBar.Finish(progressBarAnimation);
		}
		if (emitter != null)
		{
			emitter.m_AudioEvent.m_Loop = true;
			emitter.Play();
			progressBarAnimation.emitter = emitter;
		}
		return progressBarAnimation;
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x000B07E0 File Offset: 0x000AE9E0
	public static void Finish(AnimateProgressBar.ProgressBarAnimation theAnim)
	{
		Vector3 localScale = theAnim.sprite.transform.localScale;
		theAnim.currentValue = theAnim.endValue;
		theAnim.sprite.transform.localScale = new Vector3(theAnim.currentValue, localScale.y, localScale.z);
		if (theAnim.emitter != null)
		{
			theAnim.emitter.Stop();
		}
		AnimateProgressBar._animationList.Remove(theAnim);
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x000B085C File Offset: 0x000AEA5C
	public static void FinishAll()
	{
		while (AnimateProgressBar._animationList.Count != 0)
		{
			AnimateProgressBar.Finish(AnimateProgressBar._animationList[0]);
		}
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x000B0890 File Offset: 0x000AEA90
	private void Update()
	{
		foreach (AnimateProgressBar.ProgressBarAnimation progressBarAnimation in AnimateProgressBar._animationList)
		{
			if (progressBarAnimation != null)
			{
				if (Time.time >= progressBarAnimation.startTime)
				{
					if (progressBarAnimation.currentValue > progressBarAnimation.endValue)
					{
						if (progressBarAnimation.emitter != null)
						{
							progressBarAnimation.emitter.Stop();
						}
						progressBarAnimation.currentValue = progressBarAnimation.endValue;
						this.UpdateProgressBar(progressBarAnimation);
						AnimateProgressBar._animationList.Remove(progressBarAnimation);
						break;
					}
					this.UpdateProgressBar(progressBarAnimation);
					progressBarAnimation.currentValue += progressBarAnimation.stepAmount * Time.deltaTime;
					if (progressBarAnimation.emitter != null)
					{
						float num = progressBarAnimation.currentValue / (progressBarAnimation.endValue - progressBarAnimation.startValue);
						float num2 = 1f;
						float num3 = 0.1f;
						float num4 = num * num3 + num2;
						progressBarAnimation.emitter.SetPitchScalar(num4);
					}
				}
			}
		}
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x000B09C4 File Offset: 0x000AEBC4
	private void UpdateProgressBar(AnimateProgressBar.ProgressBarAnimation theAnim)
	{
		Vector3 localScale = theAnim.sprite.transform.localScale;
		theAnim.sprite.transform.localScale = new Vector3(theAnim.currentValue, localScale.y, localScale.z);
	}

	// Token: 0x04001A2E RID: 6702
	private static List<AnimateProgressBar.ProgressBarAnimation> _animationList = new List<AnimateProgressBar.ProgressBarAnimation>();

	// Token: 0x04001A2F RID: 6703
	private static GameObject _animateProgressBarGameObj = null;

	// Token: 0x04001A30 RID: 6704
	private AudioEvent _sound;

	// Token: 0x02000336 RID: 822
	public class ProgressBarAnimation
	{
		// Token: 0x04001A31 RID: 6705
		public UISlicedSprite sprite;

		// Token: 0x04001A32 RID: 6706
		public float startValue;

		// Token: 0x04001A33 RID: 6707
		public float currentValue;

		// Token: 0x04001A34 RID: 6708
		public float endValue;

		// Token: 0x04001A35 RID: 6709
		public float startTime;

		// Token: 0x04001A36 RID: 6710
		public float currentTime;

		// Token: 0x04001A37 RID: 6711
		public float stepAmount;

		// Token: 0x04001A38 RID: 6712
		public AudioEmitter emitter;
	}
}
