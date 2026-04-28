using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002DA RID: 730
public class StreakProgress : MonoBehaviour
{
	// Token: 0x06001575 RID: 5493 RVA: 0x00089E28 File Offset: 0x00088028
	public void InitAudio(AudioEmitter audioEmitter, AudioEmitter generalEmitter, AudioEvent textFlashSFX)
	{
		this._audioEmitter = audioEmitter;
		this._generalEmitter = generalEmitter;
		this._textFlashSFX = textFlashSFX;
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x00089E40 File Offset: 0x00088040
	public void Init(int middleCircleIndex, int streakCount, GameObject personalBest, bool showNextCircleAsLoss, bool showBonusStreak, bool showEventPoints)
	{
		this.InitializeProgressBarObject(this._progressCircles, "circle");
		this.InitializeProgressBarObject(this._progressFills, "fill");
		this.InitializeProgressBarObject(this._progressArrows, "arrow");
		this.InitializeProgressBarObject(this._bonusStreaks, "BonusStreak");
		this.InitializeProgressBarObject(this._eventPoints, "EventPoints");
		this.InitializeProgressBarObject(this._progressStreaks, "Streak");
		if (this._bonusStreaks == null || this._bonusStreaks.Count <= 0)
		{
			showBonusStreak = false;
		}
		if (this._eventPoints == null || this._eventPoints.Count <= 0)
		{
			showEventPoints = false;
		}
		this.ToggleProgressBarObject(this._progressArrows, false);
		this.ToggleProgressBarObject(this._progressStreaks, false);
		int i;
		for (i = 0; i < middleCircleIndex - 1; i++)
		{
			if (i >= streakCount)
			{
				break;
			}
			if (i < this._progressCircles.Count)
			{
				this._progressCircles[i].GetComponent<StreakCircle>().Init(StreakCircle.State.Win, this.WinColor, false);
			}
			this._progressFills[i].GetComponent<UISlicedSprite>().spriteName = this.WinFill;
			if (i == 0 && streakCount < middleCircleIndex)
			{
				NGUITools.SetActive(this._progressFills[i], false);
			}
		}
		if (i < this._progressCircles.Count)
		{
			StreakCircle component = this._progressCircles[i].GetComponent<StreakCircle>();
			if (showNextCircleAsLoss)
			{
				component.Init(StreakCircle.State.Loss, this.LossColor, true);
			}
			else if (this._eventPoints == null || this._eventPoints.Count <= 0)
			{
				component.Init(StreakCircle.State.Win, this.WinColor, true);
			}
		}
		if (showBonusStreak)
		{
			for (int j = 0; j < i - 1; j++)
			{
				NGUITools.SetActive(this._bonusStreaks[j], false);
			}
			if (i > 0)
			{
				this._bonusStreaks[i - 1].GetComponent<BonusStreak>().Init(Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { 0 }), BonusStreak.TEXT_SIZE.LARGE, BonusStreak.TEXT_COLOR.BRIGHT);
				this._prevBonusStreakLabel = this._bonusStreaks[i - 1].GetComponent<UILabel>();
				this._prevBonusStreakLabel.alpha = 0f;
				this._prevStreakTitleLabel = Util.GetObjectExactMatch(this._progressStreaks[i - 1], "LabelStreak").GetComponent<UILabel>();
				this._prevStreakValueLabel = Util.GetObjectExactMatch(this._progressStreaks[i - 1], "LabelStreakVal").GetComponent<UILabel>();
				this._prevStreakTitleLabel.alpha = 0f;
				this._prevStreakValueLabel.alpha = 0f;
				this._prevStreakValueLabel.text = (OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1).ToString();
				NGUITools.SetActive(this._progressStreaks[i - 1], true);
			}
			this._bonusStreaks[i].GetComponent<BonusStreak>().Init(Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { 0 }), BonusStreak.TEXT_SIZE.LARGE, BonusStreak.TEXT_COLOR.BRIGHT);
			this._curBonusStreakLabel = this._bonusStreaks[i].GetComponent<UILabel>();
			this._curBonusStreakLabel.alpha = 0f;
			this._curStreakTitleLabel = Util.GetObjectExactMatch(this._progressStreaks[i], "LabelStreak").GetComponent<UILabel>();
			this._curStreakValueLabel = Util.GetObjectExactMatch(this._progressStreaks[i], "LabelStreakVal").GetComponent<UILabel>();
			this._curStreakValueLabel.text = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak().ToString();
			this._curStreakTitleLabel.alpha = 0f;
			this._curStreakValueLabel.alpha = 0f;
			NGUITools.SetActive(this._progressStreaks[i], true);
			int num = OnlineRaceUIHelper.GetCurrentDisplayBonus();
			for (int k = i + 1; k < this._bonusStreaks.Count; k++)
			{
				num += OnlineRaceUIHelper.GetDisplayBonusPerStreakIncrease();
				this._bonusStreaks[k].GetComponent<BonusStreak>().Init(Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { num }), BonusStreak.TEXT_SIZE.SMALL, BonusStreak.TEXT_COLOR.DARK);
			}
		}
		else
		{
			foreach (GameObject gameObject in this._bonusStreaks)
			{
				NGUITools.SetActive(gameObject, false);
			}
		}
		if (showEventPoints)
		{
			this._eventPoints[i].GetComponent<BonusStreak>().Init(Localizer.Format("ID_UI_SERIES_EP_COUNTER", new object[] { (i + 1).ToString() }), BonusStreak.TEXT_SIZE.LARGE, BonusStreak.TEXT_COLOR.BRIGHT);
			this._currentEventPointsLabel = this._eventPoints[i].GetComponent<UILabel>();
			this._currentEventPointsLabel.alpha = 0f;
			NGUITools.SetActive(this._eventPoints[i], true);
		}
		else
		{
			foreach (GameObject gameObject2 in this._eventPoints)
			{
				NGUITools.SetActive(gameObject2, false);
			}
		}
		if (i < this._progressFills.Count)
		{
			UISlicedSprite component2 = this._progressFills[i].GetComponent<UISlicedSprite>();
			if (showNextCircleAsLoss)
			{
				component2.spriteName = this.LossFill;
			}
			else
			{
				component2.spriteName = this.WinFill;
			}
		}
		if (!showNextCircleAsLoss && i < this._progressArrows.Count)
		{
			this._curArrow = this._progressArrows[i];
			this._curArrow.GetComponent<UISlicedSprite>().alpha = 0f;
			this._curArrow.transform.localScale = this.ARROW_SMALL_SCALE;
			NGUITools.SetActive(this._curArrow, true);
			this._curCircle = this._progressCircles[i];
		}
		i++;
		for (int l = i; l < middleCircleIndex; l++)
		{
			if (l < this._progressFills.Count)
			{
				NGUITools.SetActive(this._progressFills[l], false);
			}
		}
		while (i < this._progressCircles.Count)
		{
			if (i < this._progressCircles.Count)
			{
				this._progressCircles[i].GetComponent<StreakCircle>().Init(StreakCircle.State.Neutral, this.NeutralColor, false);
			}
			i++;
		}
		if (personalBest != null)
		{
			int num2 = (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK);
			int num3 = Mathf.Max(1, streakCount - 2);
			int num4 = num2 - num3;
			if (num4 < this._progressCircles.Count && num4 >= 0)
			{
				if (this._progressCircles[num4] != null)
				{
					this._progressCircles[num4].GetComponent<StreakCircle>().ShowPersonalBest(true, this.BestColor);
				}
				NGUITools.SetActive(personalBest, false);
			}
			else
			{
				NGUITools.SetActive(personalBest, true);
				UIUtils.SetLabelContents(personalBest, "LabelBestValue", Localizer.Format("ID_UI_STREAK_BEST_STREAK", new object[] { num2 }));
			}
		}
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x0008A5B0 File Offset: 0x000887B0
	public void AnimatePrevBonusStreak(int bonusStreak, float duration, float delay, bool fadeOut)
	{
		if (this._prevBonusStreakLabel == null)
		{
			return;
		}
		this._prevBonusStreakLabel.text = Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { bonusStreak });
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._prevStreakTitleLabel.gameObject, 0f, 0.39f, duration, delay, null));
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._prevStreakValueLabel.gameObject, 0f, 1f, duration, delay, null));
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._prevBonusStreakLabel.gameObject, 0f, 1f, duration, delay, SafeAction.Wrap<UITweener>(this, delegate(UITweener tween)
		{
			if (fadeOut)
			{
				float num = ((!this._forceFinishAnimations) ? 2f : 0f);
				TweenAlpha.Begin(this._prevBonusStreakLabel.gameObject, num, 0f);
				TweenAlpha.Begin(this._prevStreakTitleLabel.gameObject, num, 0f);
				TweenAlpha.Begin(this._prevStreakValueLabel.gameObject, num, 0f);
			}
		})));
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x0008A694 File Offset: 0x00088894
	public void AnimateCurrentBonusStreak(int previousStreak, int bonusStreak, float duration, float delay)
	{
		if (this._curBonusStreakLabel == null)
		{
			return;
		}
		this._curBonusStreakLabel.text = Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { previousStreak });
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._curBonusStreakLabel.gameObject, 0f, 1f, duration, delay, null));
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._curStreakTitleLabel.gameObject, 0f, 0.39f, duration, delay, null));
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._curStreakValueLabel.gameObject, 0f, 1f, duration, delay, null));
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._curBonusStreakLabel, (float)previousStreak, (float)bonusStreak, "ID_UI_MAP_ONLINE_BONUS", AnimateText.Formatting.Int, duration, delay, null, (previousStreak != bonusStreak) ? this._audioEmitter : null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			this.GlowText(this._curBonusStreakLabel, 0.5f, 1f, 2f, 1f, 0f);
			this.GlowText(this._curStreakValueLabel, 0.5f, 1f, 2f, 1f, 0f);
		});
		this._textAnimations.Add(textAnimation);
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x0008A7A8 File Offset: 0x000889A8
	public void AnimateCurrentEventPoints(int previousEP, int currentEP, float duration, float delay)
	{
		if (this._currentEventPointsLabel == null)
		{
			return;
		}
		this._currentEventPointsLabel.text = Localizer.Format("ID_UI_SERIES_EP_COUNTER", new object[] { currentEP });
		this._tweenAnimations.Add(this.TweenAlphaLabel(this._currentEventPointsLabel.gameObject, 0f, 1f, duration, delay, null));
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._currentEventPointsLabel, (float)previousEP, (float)currentEP, "ID_UI_SERIES_EP_COUNTER", AnimateText.Formatting.Int, duration, delay, null, this._audioEmitter);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			this.GlowText(this._currentEventPointsLabel, 0.5f, 1f, 2f, 1f, 0f);
		});
		this._textAnimations.Add(textAnimation);
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x0008A85C File Offset: 0x00088A5C
	public void AnimateCurrentArrow(float duration, float delay)
	{
		if (this._curArrow == null)
		{
			return;
		}
		this.TweenAlphaLabel(this._curArrow, 0f, 1f, duration, delay, null);
		TweenScale tweenScale = this._curArrow.AddComponent<TweenScale>();
		tweenScale.from = this._curArrow.transform.localScale;
		tweenScale.to = this.ARROW_LARGE_SCALE;
		tweenScale.duration = duration;
		tweenScale.delay = delay;
		tweenScale.enabled = true;
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x0008A8D8 File Offset: 0x00088AD8
	public void AnimateCurrentCircle(Color color)
	{
		this._curCircle.GetComponent<StreakCircle>().Init(StreakCircle.State.Win, color, true);
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x0008A8F0 File Offset: 0x00088AF0
	private TweenAlpha TweenAlphaLabel(GameObject gameObj, float fromAlpha, float toAlpha, float duration, float delay, global::EB.Action<UITweener> callback)
	{
		TweenAlpha tweenAlpha = gameObj.AddComponent<TweenAlpha>();
		tweenAlpha.from = fromAlpha;
		tweenAlpha.to = toAlpha;
		tweenAlpha.duration = duration;
		tweenAlpha.delay = delay;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = callback;
		return tweenAlpha;
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x0008A934 File Offset: 0x00088B34
	public void ForceFinishAnimations()
	{
		this._forceFinishAnimations = true;
		foreach (EZAnimation ezanimation in this._ezAnimations)
		{
			ezanimation.End();
		}
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		foreach (UITweener uitweener in this._tweenAnimations)
		{
			uitweener.enabled = false;
			TweenAlpha tweenAlpha = uitweener as TweenAlpha;
			if (null != tweenAlpha)
			{
				UIWidget component = uitweener.gameObject.GetComponent<UIWidget>();
				component.alpha = tweenAlpha.to;
				if (tweenAlpha.onFinished != null)
				{
					tweenAlpha.onFinished(tweenAlpha);
				}
			}
			TweenPosition tweenPosition = uitweener as TweenPosition;
			if (null != tweenPosition)
			{
				uitweener.gameObject.transform.localPosition = tweenPosition.to;
				if (tweenPosition.onFinished != null)
				{
					tweenPosition.onFinished(tweenPosition);
				}
			}
			TweenScale tweenScale = uitweener as TweenScale;
			if (null != tweenScale)
			{
				uitweener.gameObject.transform.localScale = tweenScale.to;
				if (tweenScale.onFinished != null)
				{
					tweenScale.onFinished(tweenScale);
				}
			}
		}
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x0008AB2C File Offset: 0x00088D2C
	private void InitializeProgressBarObject(List<GameObject> gameObjList, string gameObjectName)
	{
		gameObjList.Clear();
		int num = 0;
		for (;;)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, gameObjectName + num);
			if (!(objectExactMatch != null))
			{
				break;
			}
			gameObjList.Add(objectExactMatch);
			num++;
		}
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x0008AB80 File Offset: 0x00088D80
	private void ToggleProgressBarObject(List<GameObject> gameObjList, bool enable)
	{
		foreach (GameObject gameObject in gameObjList)
		{
			NGUITools.SetActive(gameObject, enable);
		}
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x0008ABE4 File Offset: 0x00088DE4
	private void GlowText(UILabel label, float textGlowDurationSecs, float textGlowScaleStart, float textGlowScaleEnd, float textGlowAlphaStart, float textGlowAlphaEnd)
	{
		this._generalEmitter.Play(this._textFlashSFX);
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
		tweenScale.from = gameObject2.transform.localScale * textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * textGlowScaleEnd;
		tweenScale.duration = textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = textGlowAlphaStart;
		tweenAlpha.to = textGlowAlphaEnd;
		tweenAlpha.duration = textGlowDurationSecs;
		tweenAlpha.enabled = true;
	}

	// Token: 0x04001568 RID: 5480
	public Color WinColor = Color.green;

	// Token: 0x04001569 RID: 5481
	public Color LossColor = Color.red;

	// Token: 0x0400156A RID: 5482
	public Color NeutralColor = Color.gray;

	// Token: 0x0400156B RID: 5483
	public Color BestColor = Color.yellow;

	// Token: 0x0400156C RID: 5484
	public string WinFill = "Progress_Fill";

	// Token: 0x0400156D RID: 5485
	public string LossFill = "Progress_Fill_Fail";

	// Token: 0x0400156E RID: 5486
	private List<GameObject> _progressCircles = new List<GameObject>();

	// Token: 0x0400156F RID: 5487
	private List<GameObject> _progressFills = new List<GameObject>();

	// Token: 0x04001570 RID: 5488
	private List<GameObject> _progressArrows = new List<GameObject>();

	// Token: 0x04001571 RID: 5489
	private List<GameObject> _bonusStreaks = new List<GameObject>();

	// Token: 0x04001572 RID: 5490
	private List<GameObject> _eventPoints = new List<GameObject>();

	// Token: 0x04001573 RID: 5491
	private List<GameObject> _progressStreaks = new List<GameObject>();

	// Token: 0x04001574 RID: 5492
	private UILabel _prevBonusStreakLabel;

	// Token: 0x04001575 RID: 5493
	private UILabel _curBonusStreakLabel;

	// Token: 0x04001576 RID: 5494
	private GameObject _curArrow;

	// Token: 0x04001577 RID: 5495
	private GameObject _curCircle;

	// Token: 0x04001578 RID: 5496
	private UILabel _prevStreakTitleLabel;

	// Token: 0x04001579 RID: 5497
	private UILabel _prevStreakValueLabel;

	// Token: 0x0400157A RID: 5498
	private UILabel _curStreakTitleLabel;

	// Token: 0x0400157B RID: 5499
	private UILabel _curStreakValueLabel;

	// Token: 0x0400157C RID: 5500
	private UILabel _prevEventPointsLabel;

	// Token: 0x0400157D RID: 5501
	private UILabel _currentEventPointsLabel;

	// Token: 0x0400157E RID: 5502
	private readonly Vector3 ARROW_SMALL_SCALE = new Vector3(50f, 34f, 1f);

	// Token: 0x0400157F RID: 5503
	private readonly Vector3 ARROW_LARGE_SCALE = new Vector3(97f, 34f, 1f);

	// Token: 0x04001580 RID: 5504
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x04001581 RID: 5505
	private List<EZAnimation> _ezAnimations = new List<EZAnimation>();

	// Token: 0x04001582 RID: 5506
	private List<UITweener> _tweenAnimations = new List<UITweener>();

	// Token: 0x04001583 RID: 5507
	private bool _forceFinishAnimations;

	// Token: 0x04001584 RID: 5508
	private AudioEmitter _audioEmitter;

	// Token: 0x04001585 RID: 5509
	private AudioEmitter _generalEmitter;

	// Token: 0x04001586 RID: 5510
	private AudioEvent _textFlashSFX;
}
