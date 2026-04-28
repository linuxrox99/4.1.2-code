using System;
using UnityEngine;

// Token: 0x020001A0 RID: 416
public class PauseSpriteAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060008E8 RID: 2280 RVA: 0x00035EE4 File Offset: 0x000340E4
	private void Start()
	{
		this.Register();
		this._spriteAnimation = base.GetComponent<SpriteAnimation>();
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x00035EF8 File Offset: 0x000340F8
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x00035F00 File Offset: 0x00034100
	public void Pause()
	{
		if (this._spriteAnimation != null)
		{
			this._spriteAnimation.TogglePause(true);
		}
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x00035F20 File Offset: 0x00034120
	public void Resume()
	{
		if (this._spriteAnimation != null)
		{
			this._spriteAnimation.TogglePause(false);
		}
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x00035F40 File Offset: 0x00034140
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x00035F48 File Offset: 0x00034148
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000882 RID: 2178
	private SpriteAnimation _spriteAnimation;
}
