using System;
using UnityEngine;

// Token: 0x02000286 RID: 646
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : IgnoreTimeScale
{
	// Token: 0x0600133F RID: 4927 RVA: 0x00055418 File Offset: 0x00053618
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x00055428 File Offset: 0x00053628
	private void Update()
	{
		float num = ((!this.ignoreTimeScale) ? Time.deltaTime : base.UpdateRealTimeDelta());
		if (this.worldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).magnitude * 0.001f;
			}
			this.mTrans.position = NGUIMath.SpringLerp(this.mTrans.position, this.target, this.strength, num);
			if (this.mThreshold >= (this.target - this.mTrans.position).magnitude)
			{
				this.mTrans.position = this.target;
				if (this.onFinished != null)
				{
					this.onFinished(this);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				base.enabled = false;
			}
		}
		else
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.localPosition).magnitude * 0.001f;
			}
			this.mTrans.localPosition = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, num);
			if (this.mThreshold >= (this.target - this.mTrans.localPosition).magnitude)
			{
				this.mTrans.localPosition = this.target;
				if (this.onFinished != null)
				{
					this.onFinished(this);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				base.enabled = false;
			}
		}
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x00055640 File Offset: 0x00053840
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPosition springPosition = go.GetComponent<SpringPosition>();
		if (springPosition == null)
		{
			springPosition = go.AddComponent<SpringPosition>();
		}
		springPosition.target = pos;
		springPosition.strength = strength;
		springPosition.onFinished = null;
		if (!springPosition.enabled)
		{
			springPosition.mThreshold = 0f;
			springPosition.enabled = true;
		}
		return springPosition;
	}

	// Token: 0x04000B60 RID: 2912
	public Vector3 target = Vector3.zero;

	// Token: 0x04000B61 RID: 2913
	public float strength = 10f;

	// Token: 0x04000B62 RID: 2914
	public bool worldSpace;

	// Token: 0x04000B63 RID: 2915
	public bool ignoreTimeScale;

	// Token: 0x04000B64 RID: 2916
	public GameObject eventReceiver;

	// Token: 0x04000B65 RID: 2917
	public string callWhenFinished;

	// Token: 0x04000B66 RID: 2918
	public SpringPosition.OnFinished onFinished;

	// Token: 0x04000B67 RID: 2919
	private Transform mTrans;

	// Token: 0x04000B68 RID: 2920
	private float mThreshold;

	// Token: 0x0200034A RID: 842
	// (Invoke) Token: 0x0600183E RID: 6206
	public delegate void OnFinished(SpringPosition spring);
}
