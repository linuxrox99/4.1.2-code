using System;
using EB;
using UnityEngine;

// Token: 0x0200028F RID: 655
[AddComponentMenu("NGUI/Tween/Volume")]
public class TweenVolume : UITweener
{
	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06001372 RID: 4978 RVA: 0x00056090 File Offset: 0x00054290
	public AudioSource audioSource
	{
		get
		{
			if (this.mSource == null)
			{
				this.mSource = base.audio;
				if (this.mSource == null)
				{
					this.mSource = base.GetComponentInChildren<AudioSource>();
					if (this.mSource == null)
					{
						global::EB.Debug.LogError("TweenVolume needs an AudioSource to work with", new object[] { this });
						base.enabled = false;
					}
				}
			}
			return this.mSource;
		}
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06001373 RID: 4979 RVA: 0x0005610C File Offset: 0x0005430C
	// (set) Token: 0x06001374 RID: 4980 RVA: 0x0005611C File Offset: 0x0005431C
	public float volume
	{
		get
		{
			return this.audioSource.volume;
		}
		set
		{
			this.audioSource.volume = value;
		}
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x0005612C File Offset: 0x0005432C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.volume = this.from * (1f - factor) + this.to * factor;
		this.mSource.enabled = this.mSource.volume > 0.01f;
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x00056174 File Offset: 0x00054374
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume)
	{
		TweenVolume tweenVolume = UITweener.Begin<TweenVolume>(go, duration);
		tweenVolume.from = tweenVolume.volume;
		tweenVolume.to = targetVolume;
		if (duration <= 0f)
		{
			tweenVolume.Sample(1f, true);
			tweenVolume.enabled = false;
		}
		return tweenVolume;
	}

	// Token: 0x04000B8C RID: 2956
	public float from;

	// Token: 0x04000B8D RID: 2957
	public float to = 1f;

	// Token: 0x04000B8E RID: 2958
	private AudioSource mSource;
}
