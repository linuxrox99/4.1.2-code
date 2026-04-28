using System;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class LookAtCameraYRotationOnly : MonoBehaviour
{
	// Token: 0x06000290 RID: 656 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
	private void Start()
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000F404 File Offset: 0x0000D604
	private void Update()
	{
		if (BillboardTarget.Target != null)
		{
			Vector3 vector = BillboardTarget.Target.position - base.transform.position;
			vector.y = 0f;
			base.transform.LookAt(base.transform.position + vector);
		}
	}
}
