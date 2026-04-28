using System;
using EB;
using UnityEngine;

// Token: 0x02000340 RID: 832
public class LerpRotationAnimation : MonoBehaviour
{
	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060019B1 RID: 6577 RVA: 0x000B1BF0 File Offset: 0x000AFDF0
	// (remove) Token: 0x060019B2 RID: 6578 RVA: 0x000B1C0C File Offset: 0x000AFE0C
	public event global::EB.Action animationComplete;

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x060019B3 RID: 6579 RVA: 0x000B1C28 File Offset: 0x000AFE28
	// (remove) Token: 0x060019B4 RID: 6580 RVA: 0x000B1C44 File Offset: 0x000AFE44
	public event global::EB.Action animationStart;

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x060019B6 RID: 6582 RVA: 0x000B1C88 File Offset: 0x000AFE88
	// (set) Token: 0x060019B5 RID: 6581 RVA: 0x000B1C60 File Offset: 0x000AFE60
	public Vector3 startPoint
	{
		get
		{
			return this.startPointQuat.eulerAngles;
		}
		set
		{
			this.startPointQuat = default(Quaternion);
			this.startPointQuat.eulerAngles = value;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x060019B8 RID: 6584 RVA: 0x000B1CC0 File Offset: 0x000AFEC0
	// (set) Token: 0x060019B7 RID: 6583 RVA: 0x000B1C98 File Offset: 0x000AFE98
	public Vector3 endPoint
	{
		get
		{
			return this.endPointQuat.eulerAngles;
		}
		set
		{
			this.endPointQuat = default(Quaternion);
			this.endPointQuat.eulerAngles = value;
		}
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x000B1CD0 File Offset: 0x000AFED0
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpRotationAnimation.State.WaitingToMove;
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
	public void StopAnimation()
	{
		this.state = LerpRotationAnimation.State.Stopped;
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x000B1CF0 File Offset: 0x000AFEF0
	public bool IsAnimating()
	{
		return this.state != LerpRotationAnimation.State.Stopped;
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x000B1D00 File Offset: 0x000AFF00
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x000B1D10 File Offset: 0x000AFF10
	public void Update()
	{
		switch (this.state)
		{
		case LerpRotationAnimation.State.Stopped:
			return;
		case LerpRotationAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpRotationAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpRotationAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpRotationAnimation.State.Stopped;
				this.progress = 0f;
				Quaternion quaternion = this.endPointQuat;
				base.transform.localRotation = quaternion;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Quaternion quaternion = Quaternion.Lerp(this.startPointQuat, this.endPointQuat, this.progress / this.animationDuration);
				base.transform.localRotation = quaternion;
			}
			break;
		}
	}

	// Token: 0x04001A7D RID: 6781
	public float timeToBeginAnimation;

	// Token: 0x04001A7E RID: 6782
	public float animationDuration;

	// Token: 0x04001A7F RID: 6783
	private Quaternion startPointQuat;

	// Token: 0x04001A80 RID: 6784
	private Quaternion endPointQuat;

	// Token: 0x04001A81 RID: 6785
	private float progress;

	// Token: 0x04001A82 RID: 6786
	private LerpRotationAnimation.State state;

	// Token: 0x02000341 RID: 833
	public enum State
	{
		// Token: 0x04001A86 RID: 6790
		Stopped,
		// Token: 0x04001A87 RID: 6791
		WaitingToMove,
		// Token: 0x04001A88 RID: 6792
		Moving
	}
}
