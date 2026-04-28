using System;
using UnityEngine;

// Token: 0x0200023C RID: 572
[AddComponentMenu("NGUI/Examples/Window Drag Tilt")]
public class WindowDragTilt : MonoBehaviour
{
	// Token: 0x06001130 RID: 4400 RVA: 0x00048600 File Offset: 0x00046800
	private void Start()
	{
		UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x0004861C File Offset: 0x0004681C
	private void OnEnable()
	{
		this.mInit = true;
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x00048628 File Offset: 0x00046828
	private void CoroutineUpdate(float delta)
	{
		if (this.mInit)
		{
			this.mInit = false;
			this.mTrans = base.transform;
			this.mLastPos = this.mTrans.position;
		}
		Vector3 vector = this.mTrans.position - this.mLastPos;
		this.mLastPos = this.mTrans.position;
		this.mAngle += vector.x * this.degrees;
		this.mAngle = NGUIMath.SpringLerp(this.mAngle, 0f, 20f, delta);
		this.mTrans.localRotation = Quaternion.Euler(0f, 0f, -this.mAngle);
	}

	// Token: 0x0400096F RID: 2415
	public int updateOrder;

	// Token: 0x04000970 RID: 2416
	public float degrees = 30f;

	// Token: 0x04000971 RID: 2417
	private Vector3 mLastPos;

	// Token: 0x04000972 RID: 2418
	private Transform mTrans;

	// Token: 0x04000973 RID: 2419
	private float mAngle;

	// Token: 0x04000974 RID: 2420
	private bool mInit = true;
}
