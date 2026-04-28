using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002D7 RID: 727
public class StreakCircle : MonoBehaviour
{
	// Token: 0x06001567 RID: 5479 RVA: 0x00089704 File Offset: 0x00087904
	public void Init(StreakCircle.State state, Color col, bool showGlow)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "arrow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, state == StreakCircle.State.Loss);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "flag_lost");
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, state == StreakCircle.State.Loss);
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "flag_won");
		if (objectExactMatch3 != null)
		{
			NGUITools.SetActive(objectExactMatch3, state == StreakCircle.State.Win);
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Glows");
		if (objectExactMatch4 != null)
		{
			NGUITools.SetActive(objectExactMatch4, showGlow);
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "front");
		if (objectExactMatch5 != null)
		{
			UIUtils.SetWidgetColor(objectExactMatch5, col);
		}
		foreach (UISprite uisprite in this._radarCircles)
		{
			if (uisprite != null)
			{
				float alpha = uisprite.alpha;
				uisprite.color = col;
				uisprite.alpha = alpha;
			}
		}
		this.initialScale = new float[this._radarCircles.Length];
		for (int j = 0; j < this._radarCircles.Length; j++)
		{
			if (this._radarCircles[j] != null)
			{
				this.initialScale[j] = this._radarCircles[j].transform.localScale.x;
				this._radarCircles[j].transform.localScale = new Vector3(0f, 0f, 1f);
			}
		}
		this.ShowPersonalBest(false, col);
		if (showGlow)
		{
			base.StartCoroutine("UpdateOuterPulse");
			base.StartCoroutine("UpdateInnerPulse");
		}
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x000898D8 File Offset: 0x00087AD8
	public void ShowPersonalBest(bool show, Color col)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "best");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, show);
			if (show)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "front");
				UIUtils.SetWidgetColor(objectExactMatch2, col);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "back");
				UIUtils.SetWidgetColor(objectExactMatch3, col);
			}
		}
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x0008993C File Offset: 0x00087B3C
	private void UpdatePulse(ref float timer, UISprite pulseSprite, float initialScale)
	{
		timer += global::UnityEngine.Time.fixedDeltaTime;
		float num = timer % this._pulseTime;
		timer %= this._pulseTime + this._pulseDelay;
		if (pulseSprite != null)
		{
			if (timer / this._pulseTime > 1f)
			{
				pulseSprite.transform.localScale = new Vector3(0f, 0f, 1f);
			}
			else
			{
				pulseSprite.color = new Color(pulseSprite.color.r, pulseSprite.color.g, pulseSprite.color.b, 1f - num);
				float num2 = initialScale * num;
				pulseSprite.transform.localScale = new Vector3(num2, num2, 1f);
			}
		}
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x00089A0C File Offset: 0x00087C0C
	private IEnumerator UpdateOuterPulse()
	{
		yield return new WaitForSeconds(this._pulseDelay);
		if (this._radarCircles.Length <= 1 || !(this._radarCircles[1] != null))
		{
			yield break;
		}
		for (;;)
		{
			this.UpdatePulse(ref this._timer1, this._radarCircles[1], this.initialScale[1]);
			yield return new WaitForFixedUpdate();
		}
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x00089A28 File Offset: 0x00087C28
	private IEnumerator UpdateInnerPulse()
	{
		if (this._radarCircles.Length <= 0 || !(this._radarCircles[0] != null))
		{
			yield break;
		}
		for (;;)
		{
			this.UpdatePulse(ref this._timer0, this._radarCircles[0], this.initialScale[0]);
			yield return new WaitForFixedUpdate();
		}
	}

	// Token: 0x0400155C RID: 5468
	public UISprite[] _radarCircles;

	// Token: 0x0400155D RID: 5469
	public float _pulseTime = 2f;

	// Token: 0x0400155E RID: 5470
	public float _pulseDelay = 0.25f;

	// Token: 0x0400155F RID: 5471
	private float _timer0;

	// Token: 0x04001560 RID: 5472
	private float _timer1;

	// Token: 0x04001561 RID: 5473
	private float[] initialScale;

	// Token: 0x020002D8 RID: 728
	public enum State
	{
		// Token: 0x04001563 RID: 5475
		Win,
		// Token: 0x04001564 RID: 5476
		Loss,
		// Token: 0x04001565 RID: 5477
		Neutral
	}
}
