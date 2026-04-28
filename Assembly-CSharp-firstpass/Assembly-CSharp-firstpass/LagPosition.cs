using System;
using UnityEngine;

// Token: 0x02000230 RID: 560
[AddComponentMenu("NGUI/Examples/Lag Position")]
public class LagPosition : MonoBehaviour
{
	// Token: 0x0600110B RID: 4363 RVA: 0x000476F0 File Offset: 0x000458F0
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localPosition;
		if (this.ignoreTimeScale)
		{
			UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
		else
		{
			UpdateManager.AddLateUpdate(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0004775C File Offset: 0x0004595C
	private void OnEnable()
	{
		this.mTrans = base.transform;
		this.mAbsolute = this.mTrans.position;
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x0004777C File Offset: 0x0004597C
	private void CoroutineUpdate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			Vector3 vector = parent.position + parent.rotation * this.mRelative;
			this.mAbsolute.x = Mathf.Lerp(this.mAbsolute.x, vector.x, Mathf.Clamp01(delta * this.speed.x));
			this.mAbsolute.y = Mathf.Lerp(this.mAbsolute.y, vector.y, Mathf.Clamp01(delta * this.speed.y));
			this.mAbsolute.z = Mathf.Lerp(this.mAbsolute.z, vector.z, Mathf.Clamp01(delta * this.speed.z));
			this.mTrans.position = this.mAbsolute;
		}
	}

	// Token: 0x04000940 RID: 2368
	public int updateOrder;

	// Token: 0x04000941 RID: 2369
	public Vector3 speed = new Vector3(10f, 10f, 10f);

	// Token: 0x04000942 RID: 2370
	public bool ignoreTimeScale;

	// Token: 0x04000943 RID: 2371
	private Transform mTrans;

	// Token: 0x04000944 RID: 2372
	private Vector3 mRelative;

	// Token: 0x04000945 RID: 2373
	private Vector3 mAbsolute;
}
