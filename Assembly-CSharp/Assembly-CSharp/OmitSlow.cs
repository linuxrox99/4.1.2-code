using System;
using UnityEngine;

// Token: 0x0200021E RID: 542
public class OmitSlow : MonoBehaviour
{
	// Token: 0x06000E13 RID: 3603 RVA: 0x00052E44 File Offset: 0x00051044
	private void Start()
	{
		if (Misc.IsSlow())
		{
			global::UnityEngine.Object.Destroy(base.renderer);
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				global::UnityEngine.Object.Destroy(renderer);
			}
		}
	}
}
