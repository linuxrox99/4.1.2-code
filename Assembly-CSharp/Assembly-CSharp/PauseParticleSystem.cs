using System;
using UnityEngine;

// Token: 0x0200019F RID: 415
public class PauseParticleSystem : MonoBehaviour, IPausable
{
	// Token: 0x060008E1 RID: 2273 RVA: 0x00035E34 File Offset: 0x00034034
	private void Start()
	{
		this.Register();
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x00035E3C File Offset: 0x0003403C
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00035E44 File Offset: 0x00034044
	public void Pause()
	{
		if (base.particleSystem != null)
		{
			if (base.particleSystem.isPlaying)
			{
				this.isPlaying = true;
				base.particleSystem.Pause(true);
			}
			else
			{
				this.isPlaying = false;
			}
		}
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00035E94 File Offset: 0x00034094
	public void Resume()
	{
		if (base.particleSystem != null && this.isPlaying)
		{
			base.particleSystem.Play(true);
		}
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x00035ECC File Offset: 0x000340CC
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00035ED4 File Offset: 0x000340D4
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000881 RID: 2177
	private bool isPlaying;
}
