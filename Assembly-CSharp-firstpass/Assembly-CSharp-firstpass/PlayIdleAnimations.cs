using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000235 RID: 565
[AddComponentMenu("NGUI/Examples/Play Idle Animations")]
public class PlayIdleAnimations : MonoBehaviour
{
	// Token: 0x0600111A RID: 4378 RVA: 0x00047B9C File Offset: 0x00045D9C
	private void Start()
	{
		this.mAnim = base.GetComponentInChildren<Animation>();
		if (this.mAnim == null)
		{
			global::EB.Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has no Animation component", new object[0]);
			global::UnityEngine.Object.Destroy(this);
		}
		else
		{
			foreach (object obj in this.mAnim)
			{
				AnimationState animationState = (AnimationState)obj;
				if (animationState.clip.name == "idle")
				{
					animationState.layer = 0;
					this.mIdle = animationState.clip;
					this.mAnim.Play(this.mIdle.name);
				}
				else if (animationState.clip.name.StartsWith("idle"))
				{
					animationState.layer = 1;
					this.mBreaks.Add(animationState.clip);
				}
			}
			if (this.mBreaks.Count == 0)
			{
				global::UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x00047CE0 File Offset: 0x00045EE0
	private void Update()
	{
		if (this.mNextBreak < global::UnityEngine.Time.time)
		{
			if (this.mBreaks.Count == 1)
			{
				AnimationClip animationClip = this.mBreaks[0];
				this.mNextBreak = global::UnityEngine.Time.time + animationClip.length + global::UnityEngine.Random.Range(5f, 15f);
				this.mAnim.CrossFade(animationClip.name);
			}
			else
			{
				int num = global::UnityEngine.Random.Range(0, this.mBreaks.Count - 1);
				if (this.mLastIndex == num)
				{
					num++;
					if (num >= this.mBreaks.Count)
					{
						num = 0;
					}
				}
				this.mLastIndex = num;
				AnimationClip animationClip2 = this.mBreaks[num];
				this.mNextBreak = global::UnityEngine.Time.time + animationClip2.length + global::UnityEngine.Random.Range(2f, 8f);
				this.mAnim.CrossFade(animationClip2.name);
			}
		}
	}

	// Token: 0x04000956 RID: 2390
	private Animation mAnim;

	// Token: 0x04000957 RID: 2391
	private AnimationClip mIdle;

	// Token: 0x04000958 RID: 2392
	private List<AnimationClip> mBreaks = new List<AnimationClip>();

	// Token: 0x04000959 RID: 2393
	private float mNextBreak;

	// Token: 0x0400095A RID: 2394
	private int mLastIndex;
}
