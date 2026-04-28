using System;
using UnityEngine;

// Token: 0x0200023B RID: 571
[AddComponentMenu("NGUI/Examples/Window Auto-Yaw")]
public class WindowAutoYaw : MonoBehaviour
{
	// Token: 0x0600112C RID: 4396 RVA: 0x0004850C File Offset: 0x0004670C
	private void OnDisable()
	{
		this.mTrans.localRotation = Quaternion.identity;
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x00048520 File Offset: 0x00046720
	private void Start()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mTrans = base.transform;
		UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x00048578 File Offset: 0x00046778
	private void CoroutineUpdate(float delta)
	{
		if (this.uiCamera != null)
		{
			Vector3 vector = this.uiCamera.WorldToViewportPoint(this.mTrans.position);
			this.mTrans.localRotation = Quaternion.Euler(0f, (vector.x * 2f - 1f) * this.yawAmount, 0f);
		}
	}

	// Token: 0x0400096B RID: 2411
	public int updateOrder;

	// Token: 0x0400096C RID: 2412
	public Camera uiCamera;

	// Token: 0x0400096D RID: 2413
	public float yawAmount = 20f;

	// Token: 0x0400096E RID: 2414
	private Transform mTrans;
}
