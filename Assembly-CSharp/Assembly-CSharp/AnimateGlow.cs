using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200032A RID: 810
[RequireComponent(typeof(TweenColor))]
public class AnimateGlow : MonoBehaviour
{
	// Token: 0x06001927 RID: 6439 RVA: 0x000AD480 File Offset: 0x000AB680
	private void Start()
	{
		this.sprite = Util.FindComponent<UISlicedSprite>(base.gameObject);
		this.sprite.color = new Color(this.sprite.color.r, this.sprite.color.g, this.sprite.color.b, 0f);
		this.origPos = base.transform.localPosition;
		this.PositionToMove = new Vector3(this.origPos.x + this._distanceToTravel, this.origPos.y, this.origPos.z);
		this.Tweencolor = Util.FindComponent<TweenColor>(base.gameObject);
		this.Tweencolor.enabled = false;
		base.StartCoroutine(this.AnimateButton());
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x000AD55C File Offset: 0x000AB75C
	private IEnumerator AnimateButton()
	{
		for (;;)
		{
			this.PositionToMove = new Vector3(this.origPos.x + this._distanceToTravel, this.origPos.y, this.origPos.z);
			this.Tweencolor.duration = this.FadeDuration;
			if (this.origPos != base.transform.localPosition)
			{
				yield return new WaitForSeconds(this.FadeDuration);
				this.Tweencolor.Play(false);
				yield return new WaitForSeconds(1f);
				base.transform.localPosition = this.origPos;
			}
			else if (this.origPos == base.transform.localPosition)
			{
				yield return new WaitForSeconds(this.CycleTime);
				if (!this.Tweencolor.enabled)
				{
					this.Tweencolor.enabled = true;
				}
				this.Tweencolor.Play(true);
				AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.FromTo, this.PositionToMove, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this.GlowSpeed, 0f, null, null);
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x040019BE RID: 6590
	public float _distanceToTravel;

	// Token: 0x040019BF RID: 6591
	private Vector3 origPos;

	// Token: 0x040019C0 RID: 6592
	private TweenColor Tweencolor;

	// Token: 0x040019C1 RID: 6593
	private Vector3 PositionToMove;

	// Token: 0x040019C2 RID: 6594
	public float CycleTime = 10f;

	// Token: 0x040019C3 RID: 6595
	public float GlowSpeed = 0.5f;

	// Token: 0x040019C4 RID: 6596
	public float FadeDuration = 0.5f;

	// Token: 0x040019C5 RID: 6597
	private UISlicedSprite sprite;
}
