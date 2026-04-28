using System;
using UnityEngine;

// Token: 0x0200028A RID: 650
[AddComponentMenu("NGUI/Tween/Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06001356 RID: 4950 RVA: 0x00055AAC File Offset: 0x00053CAC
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

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06001357 RID: 4951 RVA: 0x00055AD4 File Offset: 0x00053CD4
	// (set) Token: 0x06001358 RID: 4952 RVA: 0x00055AE4 File Offset: 0x00053CE4
	public float orthoSize
	{
		get
		{
			return this.cachedCamera.orthographicSize;
		}
		set
		{
			this.cachedCamera.orthographicSize = value;
		}
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x00055AF4 File Offset: 0x00053CF4
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedCamera.orthographicSize = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x00055B24 File Offset: 0x00053D24
	public static TweenOrthoSize Begin(GameObject go, float duration, float to)
	{
		TweenOrthoSize tweenOrthoSize = UITweener.Begin<TweenOrthoSize>(go, duration);
		tweenOrthoSize.from = tweenOrthoSize.orthoSize;
		tweenOrthoSize.to = to;
		if (duration <= 0f)
		{
			tweenOrthoSize.Sample(1f, true);
			tweenOrthoSize.enabled = false;
		}
		return tweenOrthoSize;
	}

	// Token: 0x04000B77 RID: 2935
	public float from;

	// Token: 0x04000B78 RID: 2936
	public float to;

	// Token: 0x04000B79 RID: 2937
	private Camera mCam;
}
