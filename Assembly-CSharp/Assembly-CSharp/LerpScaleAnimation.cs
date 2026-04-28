using System;
using EB;
using UnityEngine;

// Token: 0x02000342 RID: 834
public class LerpScaleAnimation : MonoBehaviour
{
	// Token: 0x1400000A RID: 10
	// (add) Token: 0x060019BF RID: 6591 RVA: 0x000B1E28 File Offset: 0x000B0028
	// (remove) Token: 0x060019C0 RID: 6592 RVA: 0x000B1E44 File Offset: 0x000B0044
	public event global::EB.Action animationComplete;

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x060019C1 RID: 6593 RVA: 0x000B1E60 File Offset: 0x000B0060
	// (remove) Token: 0x060019C2 RID: 6594 RVA: 0x000B1E7C File Offset: 0x000B007C
	public event global::EB.Action animationStart;

	// Token: 0x060019C3 RID: 6595 RVA: 0x000B1E98 File Offset: 0x000B0098
	private void Awake()
	{
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x000B1E9C File Offset: 0x000B009C
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpScaleAnimation.State.WaitingToMove;
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x000B1EB0 File Offset: 0x000B00B0
	public void Update()
	{
		switch (this.state)
		{
		case LerpScaleAnimation.State.Stopped:
			return;
		case LerpScaleAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation || this.disabledForPerformance)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpScaleAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpScaleAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration || this.disabledForPerformance)
			{
				this.state = LerpScaleAnimation.State.Stopped;
				this.progress = 0f;
				Vector3 vector = this.endPoint;
				base.transform.localScale = vector;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				base.transform.localScale = vector;
			}
			break;
		}
	}

	// Token: 0x04001A89 RID: 6793
	public bool turnOffForLowQualityDevices;

	// Token: 0x04001A8A RID: 6794
	public float timeToBeginAnimation;

	// Token: 0x04001A8B RID: 6795
	public float animationDuration;

	// Token: 0x04001A8C RID: 6796
	public Vector3 startPoint;

	// Token: 0x04001A8D RID: 6797
	public Vector3 endPoint;

	// Token: 0x04001A8E RID: 6798
	private float progress;

	// Token: 0x04001A8F RID: 6799
	private LerpScaleAnimation.State state;

	// Token: 0x04001A90 RID: 6800
	private bool disabledForPerformance;

	// Token: 0x02000343 RID: 835
	public enum State
	{
		// Token: 0x04001A94 RID: 6804
		Stopped,
		// Token: 0x04001A95 RID: 6805
		WaitingToMove,
		// Token: 0x04001A96 RID: 6806
		Moving
	}
}
