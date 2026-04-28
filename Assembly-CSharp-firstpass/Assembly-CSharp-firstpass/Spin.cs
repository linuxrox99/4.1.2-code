using System;
using UnityEngine;

// Token: 0x02000238 RID: 568
[AddComponentMenu("NGUI/Examples/Spin")]
public class Spin : MonoBehaviour
{
	// Token: 0x06001121 RID: 4385 RVA: 0x00047FC4 File Offset: 0x000461C4
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRb = base.rigidbody;
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x00047FE0 File Offset: 0x000461E0
	private void Update()
	{
		if (this.mRb == null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x00048000 File Offset: 0x00046200
	private void FixedUpdate()
	{
		if (this.mRb != null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x00048020 File Offset: 0x00046220
	public void ApplyDelta(float delta)
	{
		delta *= 360f;
		Quaternion quaternion = Quaternion.Euler(this.rotationsPerSecond * delta);
		if (this.mRb == null)
		{
			this.mTrans.rotation = this.mTrans.rotation * quaternion;
		}
		else
		{
			this.mRb.MoveRotation(this.mRb.rotation * quaternion);
		}
	}

	// Token: 0x0400095E RID: 2398
	public Vector3 rotationsPerSecond = new Vector3(0f, 0.1f, 0f);

	// Token: 0x0400095F RID: 2399
	private Rigidbody mRb;

	// Token: 0x04000960 RID: 2400
	private Transform mTrans;
}
