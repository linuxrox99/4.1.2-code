using System;
using UnityEngine;

// Token: 0x02000289 RID: 649
[AddComponentMenu("NGUI/Tween/Field of View")]
[RequireComponent(typeof(Camera))]
public class TweenFOV : UITweener
{
	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06001350 RID: 4944 RVA: 0x000559E4 File Offset: 0x00053BE4
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.camera;
			}
			return this.mCam;
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06001351 RID: 4945 RVA: 0x00055A0C File Offset: 0x00053C0C
	// (set) Token: 0x06001352 RID: 4946 RVA: 0x00055A1C File Offset: 0x00053C1C
	public float fov
	{
		get
		{
			return this.cachedCamera.fov;
		}
		set
		{
			this.cachedCamera.fov = value;
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x00055A2C File Offset: 0x00053C2C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedCamera.fov = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x00055A5C File Offset: 0x00053C5C
	public static TweenFOV Begin(GameObject go, float duration, float to)
	{
		TweenFOV tweenFOV = UITweener.Begin<TweenFOV>(go, duration);
		tweenFOV.from = tweenFOV.fov;
		tweenFOV.to = to;
		if (duration <= 0f)
		{
			tweenFOV.Sample(1f, true);
			tweenFOV.enabled = false;
		}
		return tweenFOV;
	}

	// Token: 0x04000B74 RID: 2932
	public float from;

	// Token: 0x04000B75 RID: 2933
	public float to;

	// Token: 0x04000B76 RID: 2934
	private Camera mCam;
}
