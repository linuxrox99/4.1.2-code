using System;
using UnityEngine;

// Token: 0x020001A1 RID: 417
public class PauseUVAnimator : MonoBehaviour, IPausable
{
	// Token: 0x060008EF RID: 2287 RVA: 0x00035F58 File Offset: 0x00034158
	private void Start()
	{
		this.Register();
		this._uvAnimator = base.GetComponent<UVAnimator>();
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x00035F6C File Offset: 0x0003416C
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x00035F74 File Offset: 0x00034174
	public void Pause()
	{
		if (this._uvAnimator != null)
		{
			this._uvAnimator.TogglePause(true);
		}
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x00035F94 File Offset: 0x00034194
	public void Resume()
	{
		if (this._uvAnimator != null)
		{
			this._uvAnimator.TogglePause(false);
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x00035FB4 File Offset: 0x000341B4
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x00035FBC File Offset: 0x000341BC
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000883 RID: 2179
	private UVAnimator _uvAnimator;
}
