using System;
using UnityEngine;

// Token: 0x020002B8 RID: 696
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
[RequireComponent(typeof(Camera))]
public class UIViewport : MonoBehaviour
{
	// Token: 0x060014C6 RID: 5318 RVA: 0x00062770 File Offset: 0x00060970
	private void Start()
	{
		this.mCam = base.camera;
		if (this.sourceCamera == null)
		{
			this.sourceCamera = Camera.main;
		}
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x000627A8 File Offset: 0x000609A8
	private void LateUpdate()
	{
		if (this.topLeft != null && this.bottomRight != null)
		{
			Vector3 vector = this.sourceCamera.WorldToScreenPoint(this.topLeft.position);
			Vector3 vector2 = this.sourceCamera.WorldToScreenPoint(this.bottomRight.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = this.fullSize * rect.height;
			if (rect != this.mCam.rect)
			{
				this.mCam.rect = rect;
			}
			if (this.mCam.orthographicSize != num)
			{
				this.mCam.orthographicSize = num;
			}
		}
	}

	// Token: 0x04000CE8 RID: 3304
	public Camera sourceCamera;

	// Token: 0x04000CE9 RID: 3305
	public Transform topLeft;

	// Token: 0x04000CEA RID: 3306
	public Transform bottomRight;

	// Token: 0x04000CEB RID: 3307
	public float fullSize = 1f;

	// Token: 0x04000CEC RID: 3308
	private Camera mCam;
}
