using System;
using UnityEngine;

// Token: 0x02000284 RID: 644
public class AnimatedAlpha : MonoBehaviour
{
	// Token: 0x06001339 RID: 4921 RVA: 0x00055220 File Offset: 0x00053420
	private void Awake()
	{
		this._widget = base.GetComponent<UIWidget>();
		this._panel = base.GetComponent<UIPanel>();
		if (this._widget != null)
		{
			this._widget.alpha = this._fromAlpha;
		}
		if (this._panel != null)
		{
			this._panel.alpha = this._fromAlpha;
		}
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x0005528C File Offset: 0x0005348C
	private void Update()
	{
		if (!this._animate)
		{
			return;
		}
		if (this._startDelay > 0f && this._curDelayedTime < this._startDelay)
		{
			this._curDelayedTime += Time.deltaTime;
			return;
		}
		float num = Mathf.Clamp01(Mathf.Lerp(this._fromAlpha, this._toAlpha, this._curTime / this._duration));
		if (this._widget != null)
		{
			this._widget.alpha = num;
		}
		if (this._panel != null)
		{
			this._panel.alpha = num;
		}
		if (num == this._toAlpha)
		{
			if (this._totalLoopAnimation == 0f && !this._infinit)
			{
				this._animate = false;
			}
			else
			{
				if (!this._infinit)
				{
					this._totalLoopAnimation -= 1f;
				}
				this._curTime = 0f;
				float toAlpha = this._toAlpha;
				this._toAlpha = this._fromAlpha;
				this._fromAlpha = toAlpha;
			}
		}
		this._curTime += Time.deltaTime;
	}

	// Token: 0x04000B53 RID: 2899
	public float _fromAlpha = 1f;

	// Token: 0x04000B54 RID: 2900
	public float _toAlpha = 1f;

	// Token: 0x04000B55 RID: 2901
	public float _duration = 1f;

	// Token: 0x04000B56 RID: 2902
	public float _startDelay;

	// Token: 0x04000B57 RID: 2903
	public float _totalLoopAnimation;

	// Token: 0x04000B58 RID: 2904
	public bool _infinit;

	// Token: 0x04000B59 RID: 2905
	private bool _animate = true;

	// Token: 0x04000B5A RID: 2906
	private UIWidget _widget;

	// Token: 0x04000B5B RID: 2907
	private UIPanel _panel;

	// Token: 0x04000B5C RID: 2908
	private float _curTime;

	// Token: 0x04000B5D RID: 2909
	private float _curDelayedTime;
}
