using System;
using UnityEngine;

// Token: 0x020001A2 RID: 418
public class PauseUVScroll : MonoBehaviour, IPausable
{
	// Token: 0x060008F6 RID: 2294 RVA: 0x00035FCC File Offset: 0x000341CC
	private void Start()
	{
		this.Register();
		this._uvScroll = base.GetComponent<UVScroll>();
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x00035FE0 File Offset: 0x000341E0
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x00035FE8 File Offset: 0x000341E8
	public void Pause()
	{
		if (this._uvScroll != null)
		{
			this._uvScroll.TogglePause(true);
		}
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x00036008 File Offset: 0x00034208
	public void Resume()
	{
		if (this._uvScroll != null)
		{
			this._uvScroll.TogglePause(false);
		}
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x00036028 File Offset: 0x00034228
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x00036030 File Offset: 0x00034230
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000884 RID: 2180
	private UVScroll _uvScroll;
}
