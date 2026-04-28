using System;
using UnityEngine;

// Token: 0x02000274 RID: 628
[AddComponentMenu("NGUI/Internal/Ignore TimeScale Behaviour")]
public class IgnoreTimeScale : MonoBehaviour
{
	// Token: 0x170002FA RID: 762
	// (get) Token: 0x06001272 RID: 4722 RVA: 0x00050CB4 File Offset: 0x0004EEB4
	public float realTimeDelta
	{
		get
		{
			return this.mTimeDelta;
		}
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x00050CBC File Offset: 0x0004EEBC
	protected virtual void OnEnable()
	{
		this.mTimeStarted = true;
		this.mTimeDelta = 0f;
		this.mTimeStart = Time.realtimeSinceStartup;
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00050CDC File Offset: 0x0004EEDC
	protected float UpdateRealTimeDelta()
	{
		if (this.mTimeStarted)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup - this.mTimeStart;
			this.mActual += Mathf.Max(0f, num);
			this.mTimeDelta = 0.001f * Mathf.Round(this.mActual * 1000f);
			this.mActual -= this.mTimeDelta;
			if (this.mTimeDelta > 1f)
			{
				this.mTimeDelta = 1f;
			}
			this.mTimeStart = realtimeSinceStartup;
		}
		else
		{
			this.mTimeStarted = true;
			this.mTimeStart = Time.realtimeSinceStartup;
			this.mTimeDelta = 0f;
		}
		return this.mTimeDelta;
	}

	// Token: 0x04000AE8 RID: 2792
	private float mTimeStart;

	// Token: 0x04000AE9 RID: 2793
	private float mTimeDelta;

	// Token: 0x04000AEA RID: 2794
	private float mActual;

	// Token: 0x04000AEB RID: 2795
	private bool mTimeStarted;
}
