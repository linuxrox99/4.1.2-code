using System;
using UnityEngine;

// Token: 0x020001BC RID: 444
public class ToggleScreenShotBg : MonoBehaviour
{
	// Token: 0x06000AA6 RID: 2726 RVA: 0x0004257C File Offset: 0x0004077C
	private void Awake()
	{
		this.ToggleBgPlane(false);
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x00042588 File Offset: 0x00040788
	public void ToggleBgPlane(bool enable)
	{
		if (this._plane != null)
		{
			this._plane.SetActive(enable);
		}
	}

	// Token: 0x04000A92 RID: 2706
	public GameObject _plane;
}
