using System;
using UnityEngine;

// Token: 0x02000350 RID: 848
public class ProgressBar : MonoBehaviour
{
	// Token: 0x06001A0C RID: 6668 RVA: 0x000B356C File Offset: 0x000B176C
	public void Awake()
	{
		if (this._secondBarSprite != null)
		{
			this._secondBarSprite.gameObject.transform.localPosition = this._firstBarSprite.gameObject.transform.localPosition;
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06001A0D RID: 6669 RVA: 0x000B35B4 File Offset: 0x000B17B4
	public float FirstBarCurValue
	{
		get
		{
			return this._firstBarCurValue;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06001A0E RID: 6670 RVA: 0x000B35BC File Offset: 0x000B17BC
	public float SecondBarCurValue
	{
		get
		{
			return this._secondBarCurValue;
		}
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x000B35C4 File Offset: 0x000B17C4
	public void SetFirstBarValue(float newValue, float duration, float delay, bool animate = true)
	{
		if (newValue == this._firstBarCurValue)
		{
			return;
		}
		if (this._firstBarAnim != null)
		{
			AnimateProgressBar.Finish(this._firstBarAnim);
		}
		this._firstBarAnim = AnimateProgressBar.Do(this._firstBarSprite, this._firstBarCurValue + this.startOffset, newValue + this.startOffset, duration, delay, animate, this._emitter);
		this._firstBarCurValue = newValue;
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x000B362C File Offset: 0x000B182C
	public void SetSecondBarValue(float newValue, float duration, float delay, bool animate = true)
	{
		if (newValue == 0f)
		{
			this._secondBarCurValue = newValue;
			this._secondBarSprite.transform.localScale = new Vector3(0f, this._secondBarSprite.transform.localScale.y, this._secondBarSprite.transform.localScale.z);
		}
		if (newValue == this._secondBarCurValue)
		{
			return;
		}
		if (this._secondBarAnim != null)
		{
			AnimateProgressBar.Finish(this._secondBarAnim);
		}
		this._secondBarAnim = AnimateProgressBar.Do(this._secondBarSprite, this._secondBarCurValue + this.startOffset, newValue + this.startOffset, duration, delay, animate, null);
		this._secondBarCurValue = newValue;
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x000B36EC File Offset: 0x000B18EC
	public void RepositionSecondBar(float firstBarScale)
	{
		float num = this._firstBarSprite.gameObject.transform.localPosition.x + firstBarScale - this.secondBarStartOffset;
		if (num < this._firstBarSprite.gameObject.transform.localPosition.x)
		{
			num = this._firstBarSprite.gameObject.transform.localPosition.x;
		}
		this._secondBarSprite.gameObject.transform.localPosition = new Vector3(num, this._secondBarSprite.gameObject.transform.localPosition.y, this._secondBarSprite.gameObject.transform.localPosition.z);
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x000B37B8 File Offset: 0x000B19B8
	public void ResetAll()
	{
		this.ResetFirstBar();
		this.ResetSecondBar();
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x000B37C8 File Offset: 0x000B19C8
	public void ResetFirstBar()
	{
		this.ResetBar(ref this._firstBarSprite, ref this._firstBarCurValue);
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x000B37DC File Offset: 0x000B19DC
	public void ResetSecondBar()
	{
		this.ResetBar(ref this._secondBarSprite, ref this._secondBarCurValue);
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x000B37F0 File Offset: 0x000B19F0
	private void ResetBar(ref UISlicedSprite sprite, ref float currentValue)
	{
		currentValue = 0f;
		sprite.transform.localScale = new Vector3(0f, sprite.transform.localScale.y, sprite.transform.localScale.z);
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x000B3844 File Offset: 0x000B1A44
	public void OnDestroy()
	{
		AnimateProgressBar.FinishAll();
	}

	// Token: 0x04001AE8 RID: 6888
	public UISlicedSprite _firstBarSprite;

	// Token: 0x04001AE9 RID: 6889
	public UISlicedSprite _secondBarSprite;

	// Token: 0x04001AEA RID: 6890
	public float startOffset = 50f;

	// Token: 0x04001AEB RID: 6891
	public float secondBarStartOffset = 34f;

	// Token: 0x04001AEC RID: 6892
	private float _firstBarCurValue;

	// Token: 0x04001AED RID: 6893
	private float _secondBarCurValue;

	// Token: 0x04001AEE RID: 6894
	public AudioEmitter _emitter;

	// Token: 0x04001AEF RID: 6895
	private AnimateProgressBar.ProgressBarAnimation _firstBarAnim;

	// Token: 0x04001AF0 RID: 6896
	private AnimateProgressBar.ProgressBarAnimation _secondBarAnim;
}
