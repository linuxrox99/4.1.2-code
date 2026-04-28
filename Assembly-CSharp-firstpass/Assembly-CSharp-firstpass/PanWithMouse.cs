using System;
using UnityEngine;

// Token: 0x02000234 RID: 564
[AddComponentMenu("NGUI/Examples/Pan With Mouse")]
public class PanWithMouse : IgnoreTimeScale
{
	// Token: 0x06001117 RID: 4375 RVA: 0x00047A60 File Offset: 0x00045C60
	private void Start()
	{
		this.mTrans = base.transform;
		this.mStart = this.mTrans.localRotation;
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x00047A80 File Offset: 0x00045C80
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		Vector3 mousePosition = Input.mousePosition;
		float num2 = (float)Screen.width * 0.5f;
		float num3 = (float)Screen.height * 0.5f;
		if (this.range < 0.1f)
		{
			this.range = 0.1f;
		}
		float num4 = Mathf.Clamp((mousePosition.x - num2) / num2 / this.range, -1f, 1f);
		float num5 = Mathf.Clamp((mousePosition.y - num3) / num3 / this.range, -1f, 1f);
		this.mRot = Vector2.Lerp(this.mRot, new Vector2(num4, num5), num * 5f);
		this.mTrans.localRotation = this.mStart * Quaternion.Euler(-this.mRot.y * this.degrees.y, this.mRot.x * this.degrees.x, 0f);
	}

	// Token: 0x04000951 RID: 2385
	public Vector2 degrees = new Vector2(5f, 3f);

	// Token: 0x04000952 RID: 2386
	public float range = 1f;

	// Token: 0x04000953 RID: 2387
	private Transform mTrans;

	// Token: 0x04000954 RID: 2388
	private Quaternion mStart;

	// Token: 0x04000955 RID: 2389
	private Vector2 mRot = Vector2.zero;
}
