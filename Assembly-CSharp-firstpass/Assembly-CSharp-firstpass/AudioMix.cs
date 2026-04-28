using System;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class AudioMix : MonoBehaviour
{
	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B438 File Offset: 0x00009638
	// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000B440 File Offset: 0x00009640
	public bool ActivateAtStart
	{
		get
		{
			return this.m_ActivateAtStart;
		}
		set
		{
			this.m_ActivateAtStart = value;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B44C File Offset: 0x0000964C
	// (set) Token: 0x060001EB RID: 491 RVA: 0x0000B454 File Offset: 0x00009654
	public AudioCategory[] AudioCategories
	{
		get
		{
			return this.m_AudioCategories;
		}
		set
		{
			this.m_AudioCategories = value;
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060001EC RID: 492 RVA: 0x0000B460 File Offset: 0x00009660
	// (set) Token: 0x060001ED RID: 493 RVA: 0x0000B468 File Offset: 0x00009668
	public float VolumeDB
	{
		get
		{
			return this.m_VolumeDB;
		}
		set
		{
			this.m_VolumeDB = value;
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060001EE RID: 494 RVA: 0x0000B474 File Offset: 0x00009674
	// (set) Token: 0x060001EF RID: 495 RVA: 0x0000B47C File Offset: 0x0000967C
	public int Priority
	{
		get
		{
			return this.m_Priority;
		}
		set
		{
			this.m_Priority = value;
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B488 File Offset: 0x00009688
	// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000B490 File Offset: 0x00009690
	public float FadeInTime
	{
		get
		{
			return this.m_FadeInTime;
		}
		set
		{
			this.m_FadeInTime = value;
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000B49C File Offset: 0x0000969C
	// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000B4A4 File Offset: 0x000096A4
	public float FadeOutTime
	{
		get
		{
			return this.m_FadeOutTime;
		}
		set
		{
			this.m_FadeOutTime = value;
		}
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000B4B0 File Offset: 0x000096B0
	public void Awake()
	{
		AudioMixer.SetUpAudioMixerGameObject();
		this.m_Priority = Mathf.Clamp(this.m_Priority, 0, 255);
		this.m_FadeInTime = Mathf.Max(new float[] { this.m_FadeInTime, 0f, this.m_FadeInTime });
		this.m_FadeOutTime = Mathf.Max(new float[] { this.m_FadeOutTime, 0f, this.m_FadeOutTime });
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000B520 File Offset: 0x00009720
	public void Start()
	{
		if (this.m_ActivateAtStart)
		{
			AudioMix audioMix = this;
			Messenger<AudioMix>.Broadcast(AudioMixer.GetAudioMixerGameObject(), "ActivateAudioMix", ref audioMix);
		}
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000B54C File Offset: 0x0000974C
	public void OnDestroy()
	{
		if (AudioMixer.Exists())
		{
			AudioMix audioMix = this;
			bool flag = true;
			Messenger<AudioMix, bool>.Broadcast(AudioMixer.GetAudioMixerGameObject(), "DeactivateAudioMix", ref audioMix, ref flag);
		}
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000B57C File Offset: 0x0000977C
	public void Activate()
	{
		this.m_ReferenceCount++;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000B58C File Offset: 0x0000978C
	public void Deactivate(bool Force)
	{
		if (Force)
		{
			this.m_ReferenceCount = 1;
		}
		if (this.m_ReferenceCount > 0)
		{
			this.m_ReferenceCount--;
		}
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000B5B8 File Offset: 0x000097B8
	public bool GetIsActive()
	{
		return this.m_ReferenceCount > 0;
	}

	// Token: 0x04000170 RID: 368
	public bool m_ActivateAtStart = true;

	// Token: 0x04000171 RID: 369
	public AudioCategory[] m_AudioCategories;

	// Token: 0x04000172 RID: 370
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x04000173 RID: 371
	[HideInInspector]
	public int m_Priority = 128;

	// Token: 0x04000174 RID: 372
	public float m_FadeInTime;

	// Token: 0x04000175 RID: 373
	public float m_FadeOutTime;

	// Token: 0x04000176 RID: 374
	private int m_ReferenceCount;
}
