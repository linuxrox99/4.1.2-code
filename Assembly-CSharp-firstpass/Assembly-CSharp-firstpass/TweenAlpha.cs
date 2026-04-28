using System;
using UnityEngine;

// Token: 0x02000287 RID: 647
[AddComponentMenu("NGUI/Tween/Alpha")]
public class TweenAlpha : UITweener
{
	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06001343 RID: 4931 RVA: 0x000556BC File Offset: 0x000538BC
	// (set) Token: 0x06001344 RID: 4932 RVA: 0x00055708 File Offset: 0x00053908
	public float alpha
	{
		get
		{
			if (this.mWidget != null)
			{
				return this.mWidget.alpha;
			}
			if (this.mPanel != null)
			{
				return this.mPanel.alpha;
			}
			return 0f;
		}
		set
		{
			if (this.mWidget != null)
			{
				this.mWidget.alpha = value;
			}
			else if (this.mPanel != null)
			{
				this.mPanel.alpha = value;
			}
		}
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x00055754 File Offset: 0x00053954
	private void Awake()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		if (this.mPanel == null)
		{
			this.mWidget = base.GetComponentInChildren<UIWidget>();
		}
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x00055780 File Offset: 0x00053980
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.alpha = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x0005579C File Offset: 0x0005399C
	public static TweenAlpha Begin(GameObject go, float duration, float alpha)
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(go, duration);
		tweenAlpha.from = tweenAlpha.alpha;
		tweenAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenAlpha.Sample(1f, true);
			tweenAlpha.enabled = false;
		}
		return tweenAlpha;
	}

	// Token: 0x04000B69 RID: 2921
	public float from = 1f;

	// Token: 0x04000B6A RID: 2922
	public float to = 1f;

	// Token: 0x04000B6B RID: 2923
	private Transform mTrans;

	// Token: 0x04000B6C RID: 2924
	private UIWidget mWidget;

	// Token: 0x04000B6D RID: 2925
	private UIPanel mPanel;
}
