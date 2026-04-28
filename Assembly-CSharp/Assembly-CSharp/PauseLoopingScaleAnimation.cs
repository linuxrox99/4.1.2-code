using System;
using UnityEngine;

// Token: 0x0200019C RID: 412
public class PauseLoopingScaleAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060008D0 RID: 2256 RVA: 0x00035C94 File Offset: 0x00033E94
	private void Start()
	{
		this.Register();
		this._loopingScaleAnimation = base.GetComponent<LoopingScaleAnimation>();
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x00035CA8 File Offset: 0x00033EA8
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x00035CB0 File Offset: 0x00033EB0
	public void Pause()
	{
		if (this._loopingScaleAnimation != null)
		{
			this._loopingScaleAnimation.TogglePause(true);
		}
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x00035CD0 File Offset: 0x00033ED0
	public void Resume()
	{
		if (this._loopingScaleAnimation != null)
		{
			this._loopingScaleAnimation.TogglePause(false);
		}
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x00035CF0 File Offset: 0x00033EF0
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00035CF8 File Offset: 0x00033EF8
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x0400087F RID: 2175
	private LoopingScaleAnimation _loopingScaleAnimation;
}
