using System;
using EB;
using UnityEngine;

// Token: 0x02000049 RID: 73
public class AudioBridge : MonoBehaviour
{
	// Token: 0x17000046 RID: 70
	// (get) Token: 0x0600023B RID: 571 RVA: 0x0000DA84 File Offset: 0x0000BC84
	private static AudioBridge Instance
	{
		get
		{
			if (AudioBridge._instance == null)
			{
				GameObject gameObject = new GameObject("AudioBridge", new Type[]
				{
					typeof(AudioBridge),
					typeof(AudioEmitter)
				});
				AudioBridge._instance = gameObject.GetComponent<AudioBridge>();
				AudioBridge._instance._emitter = gameObject.AddComponent<AudioEmitter>();
				AudioBridge._instance._emitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
			}
			return AudioBridge._instance;
		}
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000DAFC File Offset: 0x0000BCFC
	public static bool Playing(AudioEvent e)
	{
		return AudioBridge.Instance._emitter.GetIsPlaying(e);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000DB10 File Offset: 0x0000BD10
	public static void Play(AudioEvent e)
	{
		global::EB.Debug.Log(">>>>> Playing..." + e, new object[0]);
		AudioBridge.Instance._emitter.Play(e);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000DB3C File Offset: 0x0000BD3C
	public static AudioEmitter PlayLooping(AudioEvent e)
	{
		global::EB.Debug.Log(">>>>> Playing looped..." + e, new object[0]);
		return AudioBridge.Instance._Play(e);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000DB60 File Offset: 0x0000BD60
	private AudioEmitter _Play(AudioEvent e)
	{
		AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		audioEmitter.Play(e);
		return audioEmitter;
	}

	// Token: 0x04000196 RID: 406
	private static AudioBridge _instance;

	// Token: 0x04000197 RID: 407
	private AudioEmitter _emitter;
}
