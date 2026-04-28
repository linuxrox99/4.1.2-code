using System;
using UnityEngine;

// Token: 0x02000233 RID: 563
[AddComponentMenu("NGUI/Examples/Look At Target")]
public class LookAtTarget : MonoBehaviour
{
	// Token: 0x06001114 RID: 4372 RVA: 0x00047998 File Offset: 0x00045B98
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x000479A8 File Offset: 0x00045BA8
	private void LateUpdate()
	{
		if (this.target != null)
		{
			Vector3 vector = this.target.position - this.mTrans.position;
			float magnitude = vector.magnitude;
			if (magnitude > 0.001f)
			{
				Quaternion quaternion = Quaternion.LookRotation(vector);
				this.mTrans.rotation = Quaternion.Slerp(this.mTrans.rotation, quaternion, Mathf.Clamp01(this.speed * Time.deltaTime));
			}
		}
	}

	// Token: 0x0400094D RID: 2381
	public int level;

	// Token: 0x0400094E RID: 2382
	public Transform target;

	// Token: 0x0400094F RID: 2383
	public float speed = 8f;

	// Token: 0x04000950 RID: 2384
	private Transform mTrans;
}
