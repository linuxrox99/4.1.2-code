using System;
using EB;
using UnityEngine;

// Token: 0x0200033E RID: 830
public class LerpAnimation : MonoBehaviour
{
	// Token: 0x14000006 RID: 6
	// (add) Token: 0x060019A7 RID: 6567 RVA: 0x000B1A28 File Offset: 0x000AFC28
	// (remove) Token: 0x060019A8 RID: 6568 RVA: 0x000B1A44 File Offset: 0x000AFC44
	public event global::EB.Action animationComplete;

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x060019A9 RID: 6569 RVA: 0x000B1A60 File Offset: 0x000AFC60
	// (remove) Token: 0x060019AA RID: 6570 RVA: 0x000B1A7C File Offset: 0x000AFC7C
	public event global::EB.Action animationStart;

	// Token: 0x060019AB RID: 6571 RVA: 0x000B1A98 File Offset: 0x000AFC98
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpAnimation.State.WaitingToMove;
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x000B1AAC File Offset: 0x000AFCAC
	public void StopAnimation()
	{
		this.state = LerpAnimation.State.Stopped;
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x000B1AB8 File Offset: 0x000AFCB8
	public bool IsAnimating()
	{
		return this.state != LerpAnimation.State.Stopped;
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x000B1AC8 File Offset: 0x000AFCC8
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x000B1AD8 File Offset: 0x000AFCD8
	public void Update()
	{
		switch (this.state)
		{
		case LerpAnimation.State.Stopped:
			return;
		case LerpAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpAnimation.State.Stopped;
				this.progress = 0f;
				Vector3 vector = this.endPoint;
				base.transform.localPosition = vector;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				base.transform.localPosition = vector;
			}
			break;
		}
	}

	// Token: 0x04001A71 RID: 6769
	public float timeToBeginAnimation;

	// Token: 0x04001A72 RID: 6770
	public float animationDuration;

	// Token: 0x04001A73 RID: 6771
	public Vector3 startPoint;

	// Token: 0x04001A74 RID: 6772
	public Vector3 endPoint;

	// Token: 0x04001A75 RID: 6773
	private float progress;

	// Token: 0x04001A76 RID: 6774
	private LerpAnimation.State state;

	// Token: 0x0200033F RID: 831
	public enum State
	{
		// Token: 0x04001A7A RID: 6778
		Stopped,
		// Token: 0x04001A7B RID: 6779
		WaitingToMove,
		// Token: 0x04001A7C RID: 6780
		Moving
	}
}
