using System;
using EB;
using UnityEngine;

// Token: 0x0200033C RID: 828
public class LerpAlphaAnimation : MonoBehaviour
{
	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600199C RID: 6556 RVA: 0x000B184C File Offset: 0x000AFA4C
	// (remove) Token: 0x0600199D RID: 6557 RVA: 0x000B1868 File Offset: 0x000AFA68
	public event global::EB.Action animationComplete;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x0600199E RID: 6558 RVA: 0x000B1884 File Offset: 0x000AFA84
	// (remove) Token: 0x0600199F RID: 6559 RVA: 0x000B18A0 File Offset: 0x000AFAA0
	public event global::EB.Action animationStart;

	// Token: 0x060019A0 RID: 6560 RVA: 0x000B18BC File Offset: 0x000AFABC
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpAlphaAnimation.State.WaitingToMove;
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x000B18D0 File Offset: 0x000AFAD0
	public void StopAnimation()
	{
		this.state = LerpAlphaAnimation.State.Stopped;
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x000B18DC File Offset: 0x000AFADC
	public bool IsAnimating()
	{
		return this.state != LerpAlphaAnimation.State.Stopped;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x000B18EC File Offset: 0x000AFAEC
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x000B18FC File Offset: 0x000AFAFC
	private void Awake()
	{
		this.widget = Util.FindComponent<UIWidget>(base.gameObject);
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x000B1910 File Offset: 0x000AFB10
	public void Update()
	{
		switch (this.state)
		{
		case LerpAlphaAnimation.State.Stopped:
			return;
		case LerpAlphaAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpAlphaAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpAlphaAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpAlphaAnimation.State.Stopped;
				this.progress = 0f;
				float num = this.endPoint;
				this.widget.alpha = num;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				float num = Mathf.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				this.widget.alpha = num;
			}
			break;
		}
	}

	// Token: 0x04001A64 RID: 6756
	public float timeToBeginAnimation;

	// Token: 0x04001A65 RID: 6757
	public float animationDuration;

	// Token: 0x04001A66 RID: 6758
	public float startPoint;

	// Token: 0x04001A67 RID: 6759
	public float endPoint;

	// Token: 0x04001A68 RID: 6760
	private float progress;

	// Token: 0x04001A69 RID: 6761
	private LerpAlphaAnimation.State state;

	// Token: 0x04001A6A RID: 6762
	private UIWidget widget;

	// Token: 0x0200033D RID: 829
	public enum State
	{
		// Token: 0x04001A6E RID: 6766
		Stopped,
		// Token: 0x04001A6F RID: 6767
		WaitingToMove,
		// Token: 0x04001A70 RID: 6768
		Moving
	}
}
