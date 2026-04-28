using System;
using UnityEngine;

// Token: 0x020002A8 RID: 680
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Orthographic Camera")]
public class UIOrthoCamera : MonoBehaviour
{
	// Token: 0x0600143B RID: 5179 RVA: 0x0005DC64 File Offset: 0x0005BE64
	private void Start()
	{
		this.mCam = base.camera;
		this.mTrans = base.transform;
		this.mCam.orthographic = true;
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x0005DC98 File Offset: 0x0005BE98
	private void Update()
	{
		float num = this.mCam.rect.yMin * (float)Screen.height;
		float num2 = this.mCam.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 0.5f * this.mTrans.lossyScale.y;
		if (!Mathf.Approximately(this.mCam.orthographicSize, num3))
		{
			this.mCam.orthographicSize = num3;
		}
	}

	// Token: 0x04000C71 RID: 3185
	private Camera mCam;

	// Token: 0x04000C72 RID: 3186
	private Transform mTrans;
}
