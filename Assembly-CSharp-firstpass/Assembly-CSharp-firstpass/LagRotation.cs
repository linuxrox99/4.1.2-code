using System;
using UnityEngine;

// Token: 0x02000231 RID: 561
[AddComponentMenu("NGUI/Examples/Lag Rotation")]
public class LagRotation : MonoBehaviour
{
	// Token: 0x0600110F RID: 4367 RVA: 0x00047880 File Offset: 0x00045A80
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localRotation;
		this.mAbsolute = this.mTrans.rotation;
		if (this.ignoreTimeScale)
		{
			UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
		else
		{
			UpdateManager.AddLateUpdate(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x000478FC File Offset: 0x00045AFC
	private void CoroutineUpdate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			this.mAbsolute = Quaternion.Slerp(this.mAbsolute, parent.rotation * this.mRelative, delta * this.speed);
			this.mTrans.rotation = this.mAbsolute;
		}
	}

	// Token: 0x04000946 RID: 2374
	public int updateOrder;

	// Token: 0x04000947 RID: 2375
	public float speed = 10f;

	// Token: 0x04000948 RID: 2376
	public bool ignoreTimeScale;

	// Token: 0x04000949 RID: 2377
	private Transform mTrans;

	// Token: 0x0400094A RID: 2378
	private Quaternion mRelative;

	// Token: 0x0400094B RID: 2379
	private Quaternion mAbsolute;
}
