using System;
using UnityEngine;

// Token: 0x02000239 RID: 569
[AddComponentMenu("NGUI/Examples/Spin With Mouse")]
public class SpinWithMouse : MonoBehaviour
{
	// Token: 0x06001126 RID: 4390 RVA: 0x000480AC File Offset: 0x000462AC
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x000480BC File Offset: 0x000462BC
	private void OnDrag(Vector2 delta)
	{
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		if (this.target != null)
		{
			this.target.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.target.localRotation;
		}
		else
		{
			this.mTrans.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.mTrans.localRotation;
		}
	}

	// Token: 0x04000961 RID: 2401
	public Transform target;

	// Token: 0x04000962 RID: 2402
	public float speed = 1f;

	// Token: 0x04000963 RID: 2403
	private Transform mTrans;
}
