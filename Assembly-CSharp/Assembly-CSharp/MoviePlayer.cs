using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200021D RID: 541
public class MoviePlayer : MonoBehaviour
{
	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00052D84 File Offset: 0x00050F84
	public static MoviePlayer Instance
	{
		get
		{
			return MoviePlayer._this;
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00052D94 File Offset: 0x00050F94
	// (set) Token: 0x06000E0D RID: 3597 RVA: 0x00052D8C File Offset: 0x00050F8C
	public static bool IsPlaying { get; set; }

	// Token: 0x06000E0F RID: 3599 RVA: 0x00052D9C File Offset: 0x00050F9C
	private void Awake()
	{
		MoviePlayer._this = this;
		base.useGUILayout = false;
		if (base.audio == null)
		{
			base.gameObject.AddComponent<AudioSource>();
		}
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x00052DD4 File Offset: 0x00050FD4
	public void Play(string name, global::EB.Action onComplete)
	{
		base.enabled = true;
		base.StartCoroutine(this.DoPlay(name, delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		}));
		MoviePlayer.IsPlaying = true;
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x00052E18 File Offset: 0x00051018
	private IEnumerator DoPlay(string name, global::EB.Action onComplete)
	{
		MoviePlayer.IsPlaying = false;
		onComplete();
		yield break;
	}

	// Token: 0x04000CE1 RID: 3297
	private static MoviePlayer _this;
}
