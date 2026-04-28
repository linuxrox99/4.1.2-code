using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002F1 RID: 753
public class RaceWarsResultsUI : ResultsUI
{
	// Token: 0x170002EF RID: 751
	// (get) Token: 0x060016B0 RID: 5808 RVA: 0x00096248 File Offset: 0x00094448
	// (set) Token: 0x060016B1 RID: 5809 RVA: 0x00096250 File Offset: 0x00094450
	public global::EB.Action<RaceWarsResultsUI.RACEWARS_RESULT_ACTION> Callback
	{
		get
		{
			return this._callback;
		}
		set
		{
			this._callback = value;
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x0009625C File Offset: 0x0009445C
	private void Awake()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x00096274 File Offset: 0x00094474
	private void Start()
	{
		base.StartCoroutine(this.DoInit());
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x00096284 File Offset: 0x00094484
	private IEnumerator DoInit()
	{
		while (RaceWarsManager.Instance.Reporting)
		{
			yield return null;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		if (RaceWarsManager.Instance.ErrorReporting)
		{
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				this.OnNextClicked();
			}));
			yield break;
		}
		this._streakCap = Tuning.Instance.RaceWarsStreakCap;
		this._stepBeforeFinalStreak = Tuning.Instance.RaceWarsStepBeforeFinalStreak;
		this._smallStreakSteps = Tuning.Instance.RaceWarsSmallStreakStep;
		this._bigStreakSteps = Tuning.Instance.RaceWarsBigStreakStep;
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._streak = this._playerInfo.currentStreak;
		this._eventPoints = this._playerInfo.eventPoints;
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		if (RaceWarsManager.Instance.CurrentOpponent != null)
		{
			int opponentEp = RaceWarsManager.Instance.CurrentOpponent.eventPointScore;
			float eliteMulti = RaceWarsManager.Instance.EliteCarMulti;
			this._eventPointsGained = ((eliteMulti <= 1f || !Profile.Instance.Recipe.IsCurrentlyElite()) ? opponentEp : Mathf.RoundToInt((float)opponentEp * eliteMulti));
		}
		else
		{
			this._eventPointsGained = 0;
		}
		if (this._streak > this._stepBeforeFinalStreak)
		{
			this._steps = this._smallStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreak");
		}
		else if (this._streak == this._stepBeforeFinalStreak)
		{
			this._steps = this._bigStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreak");
		}
		else
		{
			this._steps = this._bigStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "NormalStreak");
		}
		NGUITools.SetActive(this._streakProgressObj, true);
		this._streakProgress = Util.FindComponent<StreakProgress>(this._streakProgressObj);
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(this._steps, this.IndicatorPosition(this._streak), null, false, false, false);
		this._evPointsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "EvPointsVal_Label"));
		this._totalEvPointsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "TotalEvPointsVal_Label"));
		this._currStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "StreakVal_Label"));
		if (this._evPointsLabel != null)
		{
			this._evPointsLabel.text = this._eventPointsGained.ToString();
		}
		if (this._totalEvPointsLabel != null)
		{
			this._totalEvPointsLabel.text = (this._eventPoints - this._eventPointsGained).ToString();
		}
		this._gachaBoxTexture = Util.GetObjectExactMatch(this._streakProgressObj, "GachaBox").GetComponent<UITexture>();
		this._newGachaBoxTexture = Util.GetObjectExactMatch(this._newStreakProgressObj, "GachaBox").GetComponent<UITexture>();
		this._rewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignNextRewards");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._eliteStamp = Util.GetObjectExactMatch(base.gameObject, "BonusStamp");
		NGUITools.SetActive(this._eliteStamp, false);
		base.StartCoroutine(this.Begin());
		yield break;
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x000962A0 File Offset: 0x000944A0
	private int IndicatorPosition(int currentStreak)
	{
		int num = 0;
		if (currentStreak == 0)
		{
			num = 0;
		}
		else if (currentStreak % this._bigStreakSteps == 0)
		{
			num = 6;
		}
		else if (currentStreak < this._bigStreakSteps * 3)
		{
			num = currentStreak - (int)(Mathf.Floor((float)(currentStreak / this._steps)) * (float)this._steps);
		}
		else if (currentStreak > this._bigStreakSteps * 3)
		{
			num = currentStreak - this._bigStreakSteps * 3;
		}
		return num - 1;
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x0009631C File Offset: 0x0009451C
	private IEnumerator Begin()
	{
		this.ToggleButton(this._nextButton, false);
		this.ToggleButton(this._shareButton, false);
		this.CheckMilestones();
		this.SetMileStoneLabels(this._streakProgressObj, this._streak);
		if (this._reachedStreakMStone)
		{
			int previousIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK) - 1;
			this.SetRewards(this._rewardsHolder, RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, previousIndex));
		}
		else
		{
			this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		}
		this._menuIsSkippable = true;
		MapManager.Class raceClass = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaID = this.GetGachaBoxTexture(this._streak);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaID, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoaded));
		this._timerObj = Util.GetObjectExactMatch(base.gameObject, "ChallengeTimer");
		if (this._streak % 3 == 0)
		{
			NGUITools.SetActive(this._timerObj, false);
		}
		yield return base.StartCoroutine(this.DoAnimations());
		yield break;
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x00096338 File Offset: 0x00094538
	private void CheckMilestones()
	{
		if (this._streak % Tuning.Instance.RaceWarsSmallStreakStep == 0 && this._streak != 0)
		{
			this._reachedStreakMStone = true;
			if (this._streak == Tuning.Instance.RaceWarsStreakCap || this._streak % Tuning.Instance.RaceWarsBigStreakStep == 0)
			{
				this._reachedGachaMStone = true;
			}
			else
			{
				this._reachedGachaMStone = false;
			}
		}
		else
		{
			this._reachedStreakMStone = false;
			this._reachedGachaMStone = false;
		}
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x000963C0 File Offset: 0x000945C0
	private void OnGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaBoxTexture.mainTexture = texture;
			this._gachaBoxTexture.transform.localScale = new Vector3(212f, 212f, 1f);
		}
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x0009640C File Offset: 0x0009460C
	private void OnNewGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._newGachaBoxTexture.mainTexture = texture;
			this._newGachaBoxTexture.transform.localScale = new Vector3(212f, 212f, 1f);
		}
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x00096458 File Offset: 0x00094658
	private void SetMileStoneLabels(GameObject streakObj, int currentStreak)
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(streakObj, "MileStone1"));
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(streakObj, "MileStone2"));
		if (currentStreak > this._stepBeforeFinalStreak)
		{
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE_FINAL", new object[0]);
		}
		else if (currentStreak > this._bigStreakSteps * 2)
		{
			int stepBeforeFinalStreak = this._stepBeforeFinalStreak;
			int num = this._stepBeforeFinalStreak - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { stepBeforeFinalStreak });
		}
		else if (currentStreak > this._bigStreakSteps)
		{
			int num2 = this._bigStreakSteps * 2;
			int num3 = this._bigStreakSteps * 2 - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num3 });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num2 });
		}
		else
		{
			int bigStreakSteps = this._bigStreakSteps;
			int num4 = this._bigStreakSteps - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num4 });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { bigStreakSteps });
		}
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x000965C8 File Offset: 0x000947C8
	private void SetRewards(GameObject rewardsHolder, List<RaceWarsManager.MileStoneReward> rewards)
	{
		if (rewards == null)
		{
			for (int i = 0; i < this._maxRewards; i++)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Label"));
				UISprite uisprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Icon"));
				UISprite uisprite2 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_BG"));
				UITexture uitexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Texture"));
				NGUITools.SetActive(uilabel.gameObject, false);
				NGUITools.SetActive(uisprite.gameObject, false);
				NGUITools.SetActive(uitexture.gameObject, false);
				if (uisprite2 != null)
				{
					NGUITools.SetActive(uisprite2.gameObject, false);
				}
			}
			return;
		}
		if (rewardsHolder != null)
		{
			for (int j = 0; j < this._maxRewards; j++)
			{
				UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Label"));
				UISprite uisprite3 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Icon"));
				UISprite uisprite4 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_BG"));
				UITexture uitexture2 = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Texture"));
				if (j < rewards.Count)
				{
					NGUITools.SetActive(uilabel2.gameObject, true);
					if (uisprite4 != null)
					{
						NGUITools.SetActive(uisprite4.gameObject, true);
					}
					uilabel2.text = rewards[j].quantity.ToString();
					if (rewards[j].type == 2 || rewards[j].type == 3 || rewards[j].type == 9 || rewards[j].type == 11)
					{
						NGUITools.SetActive(uisprite3.gameObject, false);
						NGUITools.SetActive(uitexture2.gameObject, true);
						RewardTextureHelper rewardTextureHelper = Util.FindComponent<RewardTextureHelper>(uitexture2.gameObject);
						rewardTextureHelper.LoadTexture(rewards[j].GetRewardIconName());
						uitexture2.transform.localScale = rewards[j].GetImgScale();
					}
					else if (rewards[j].type == 8 || rewards[j].type == 7)
					{
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.atlas = this._inGameAtlas;
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
					else
					{
						uisprite3.atlas = this._screenAtlas;
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
				}
				else
				{
					NGUITools.SetActive(uilabel2.gameObject, false);
					NGUITools.SetActive(uisprite3.gameObject, false);
					NGUITools.SetActive(uitexture2.gameObject, false);
					if (uisprite4 != null)
					{
						NGUITools.SetActive(uisprite4.gameObject, false);
					}
				}
			}
		}
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x00096980 File Offset: 0x00094B80
	private void Update()
	{
		if (!this._animFinished && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || FastGamepad.ActivateButtonPressed()))
		{
			this.FinishInitalAnimations();
		}
		else if (this._animFinished && FastGamepad.ActivateButtonPressed() && this._nextButton != null && ScreenManager.Instance.GetActivePopup() == null)
		{
			UIButton component = this._nextButton.GetComponent<UIButton>();
			if (component != null && component.isEnabled)
			{
				this.OnNextClicked();
			}
		}
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x00096A28 File Offset: 0x00094C28
	private IEnumerator DoAnimations()
	{
		float delay = 0f;
		yield return new WaitForSeconds(1f);
		this._streakProgress.AnimatePrevBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), 0.5f, 0f, !this.LostRaceWarsChallenge());
		yield return new WaitForSeconds(0.5f);
		this._streakProgress.AnimateCurrentArrow(0.125f, 0f);
		yield return new WaitForSeconds(0.125f);
		this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), 0.5f, 0f);
		yield return new WaitForSeconds(0.5f);
		this.AnimateCurrentEP();
		delay += this._animationDuration;
		this.AnimateTotalEP();
		this.AnimateStreak();
		delay += this._animationDuration;
		this._animationStarted = true;
		yield return new WaitForSeconds(delay);
		this.FinishInitalAnimations();
		yield break;
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x00096A44 File Offset: 0x00094C44
	private void AnimateCurrentEP()
	{
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._evPointsLabel, (float)this._eventPointsGained, 0f, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		if (RaceWarsManager.Instance.EliteCarMulti > 1f && Profile.Instance.Recipe.IsCurrentlyElite() && this._eliteStamp != null)
		{
			NGUITools.SetActive(this._eliteStamp, false);
			UILabel component = Util.GetObjectExactMatch(this._eliteStamp, "Label_multiplier").GetComponent<UILabel>();
			component.text = "X" + RaceWarsManager.Instance.EliteCarMulti.ToString();
			StampAnimation component2 = this._eliteStamp.GetComponent<StampAnimation>();
			component2.Begin(1f, true);
		}
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._evPointsLabel);
		});
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x00096B2C File Offset: 0x00094D2C
	private void AnimateTotalEP()
	{
		int num = this._playerInfo.eventPoints - this._eventPointsGained;
		global::EB.Debug.Log(num, new object[0]);
		int num2 = this._playerInfo.eventPoints;
		global::EB.Debug.Log(num2, new object[0]);
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._totalEvPointsLabel, (float)num, (float)num2, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._totalEvPointsLabel);
		});
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x00096BC8 File Offset: 0x00094DC8
	private void AnimateStreak()
	{
		int num = this._playerInfo.currentStreak;
		int num2 = num - 1;
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._currStreakLabel, (float)num2, (float)num, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._currStreakLabel);
		});
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x00096C24 File Offset: 0x00094E24
	private IEnumerator AnimateNewStreak()
	{
		GameObject frameHolder = Util.GetObjectExactMatch(base.gameObject, "FrameHolder");
		TweenScale frameAnimation = Util.FindComponent<TweenScale>(frameHolder);
		if (frameAnimation != null)
		{
			frameAnimation.Play(true);
		}
		yield return new WaitForSeconds(frameAnimation.duration);
		NGUITools.SetActive(this._newStreakProgressObj, true);
		this.SetMileStoneLabels(this._newStreakProgressObj, this._streak + 1);
		MapManager.Class raceClass = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaID = this.GetGachaBoxTexture(this._streak + 1);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaID, this, new global::EB.Action<Texture2D>(this.OnNewGachaBoxLoaded));
		base.StartCoroutine(this.SlideInOutAnimation(this._newStreakProgressObj, this._animationDuration, this._newStreakProgressObj.transform.localPosition, this._newStreakProgressObj.transform.localPosition - new Vector3(1000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration * 1.25f);
		GameObject bottomBox = this._rewardsHolder.transform.parent.gameObject;
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		base.StartCoroutine(this.SlideInOutAnimation(this._newStreakProgressObj, this._animationDuration, this._newStreakProgressObj.transform.localPosition, this._newStreakProgressObj.transform.localPosition - new Vector3(1000f, 0f, 0f)));
		base.StartCoroutine(this.SlideInOutAnimation(this._streakProgressObj, this._animationDuration * 2f, this._streakProgressObj.transform.localPosition, this._streakProgressObj.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		frameAnimation.Play(false);
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(frameAnimation.duration);
		this.ToggleButton(this._nextButton, true);
		this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		yield break;
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x00096C40 File Offset: 0x00094E40
	private IEnumerator ReopenScreen()
	{
		global::EB.Debug.Log("Reopening", new object[0]);
		Vector3 endPoint = new Vector3(0f, this._slider.transform.localPosition.y, this._slider.transform.localPosition.z);
		base.StartCoroutine(this.SlideInOutAnimation(this._slider, this._animationDuration, this._slider.transform.localPosition, endPoint));
		yield return new WaitForSeconds(this._animationDuration);
		if (this._streak % Tuning.Instance.RaceWarsBigStreakStep == 0 && this._streak != 0)
		{
			yield return base.StartCoroutine(this.AnimateNewStreak());
		}
		else if (this._streak % Tuning.Instance.RaceWarsSmallStreakStep == 0 && this._streak != Tuning.Instance.RaceWarsStreakCap)
		{
			yield return base.StartCoroutine(this.AnimateNewRewardSet());
		}
		this.ToggleButton(this._nextButton, true);
		this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		NGUITools.SetActive(this._eliteStamp, false);
		yield break;
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x00096C5C File Offset: 0x00094E5C
	private IEnumerator AnimateNewRewardSet()
	{
		GameObject bottomBox = this._rewardsHolder.transform.parent.gameObject;
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		this.ToggleButton(this._nextButton, true);
		this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		NGUITools.SetActive(this._eliteStamp, false);
		yield break;
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x00096C78 File Offset: 0x00094E78
	private IEnumerator AlphaAnimation(GameObject objectToAnimate, float duration, float startValue, float endValue)
	{
		LerpAlphaAnimation alphaAnim = Util.FindComponent<LerpAlphaAnimation>(objectToAnimate);
		if (alphaAnim == null)
		{
			alphaAnim = objectToAnimate.AddComponent<LerpAlphaAnimation>();
		}
		alphaAnim.animationDuration = duration;
		alphaAnim.startPoint = startValue;
		alphaAnim.endPoint = endValue;
		alphaAnim.BeginAnimation();
		while (alphaAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x00096CC8 File Offset: 0x00094EC8
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint)
	{
		TweenPosition slideAnim = objectToAnimate.AddComponent<TweenPosition>();
		slideAnim.duration = duration;
		slideAnim.from = startPoint;
		slideAnim.to = endPoint;
		slideAnim.Play(true);
		yield return new WaitForSeconds(slideAnim.duration);
		yield break;
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x00096D18 File Offset: 0x00094F18
	private void FinishInitalAnimations()
	{
		base.StopCoroutine("DoAnimations");
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._streakProgress.ForceFinishAnimations();
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
		if (this.ShouldShowRewards())
		{
			base.StartCoroutine(this.ShowRewardsScreens());
		}
		else
		{
			this.ToggleButton(this._nextButton, true);
			this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		}
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x00096DAC File Offset: 0x00094FAC
	private IEnumerator ShowRewardsScreens()
	{
		Vector3 endPoint = this._slider.transform.localPosition - new Vector3(2000f, 0f, 0f);
		base.StartCoroutine(this.SlideInOutAnimation(this._slider, this._animationDuration, this._slider.transform.localPosition, endPoint));
		yield return new WaitForSeconds(this._animationDuration);
		base.StartCoroutine(this.ManageRewardScreens());
		yield break;
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x00096DC8 File Offset: 0x00094FC8
	private bool LostRaceWarsChallenge()
	{
		return false;
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x00096DCC File Offset: 0x00094FCC
	private new void OnNextClicked()
	{
		if (this._streak >= Tuning.Instance.RaceWarsStreakCap)
		{
			RaceWarsManager.Instance.ReportReset();
		}
		if (this.Callback != null)
		{
			this.Callback(RaceWarsResultsUI.RACEWARS_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x00096E10 File Offset: 0x00095010
	private void ToggleButton(GameObject buttonObj, bool enable)
	{
		if (buttonObj == null)
		{
			return;
		}
		UIButton component = buttonObj.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = enable;
			if (enable)
			{
				component.UpdateColor(enable, true);
			}
		}
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x00096E54 File Offset: 0x00095054
	private new void OnShareClicked()
	{
		ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x00096E68 File Offset: 0x00095068
	private void OnRewardsCollected()
	{
		global::EB.Debug.Log("MessageReceived", new object[0]);
		base.StartCoroutine(this.ReopenScreen());
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x00096E88 File Offset: 0x00095088
	private bool ShouldShowRewards()
	{
		return this._reachedStreakMStone;
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x00096E90 File Offset: 0x00095090
	private string GetGachaBoxTexture(int streak)
	{
		if (streak > Tuning.Instance.RaceWarsStepBeforeFinalStreak)
		{
			return "RaceWars_Bonusbox_T6";
		}
		if (streak > Tuning.Instance.RaceWarsBigStreakStep * 2)
		{
			return "RaceWars_Bonusbox_T5";
		}
		if (streak > Tuning.Instance.RaceWarsBigStreakStep)
		{
			return "RaceWars_Bonusbox_T4";
		}
		if (streak <= Tuning.Instance.RaceWarsBigStreakStep)
		{
			return "RaceWars_Bonusbox_T3";
		}
		return "RaceWars_Bonusbox_T3";
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00096EFC File Offset: 0x000950FC
	protected override void OnBackClicked()
	{
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x00096F00 File Offset: 0x00095100
	private IEnumerator ManageRewardScreens()
	{
		if (this._streak >= Tuning.Instance.RaceWarsStreakCap)
		{
			ScreenManager.Instance.OpenPopup("RaceWarsFinalStreakPopupUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsFinalStreakPopupUI"))
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedStreakMStone)
		{
			RaceWarsRewardsUI._rewardType = RaceWarsManager.REWARD_TYPE.STREAK;
			ScreenManager.Instance.OpenPopup("RaceWarsRewardsUI", false);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsRewardsUI"))
			{
				yield return null;
			}
			this._reachedStreakMStone = false;
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedGachaMStone)
		{
			ScreenManager.Instance.OpenScreen("RaceWarsGachaRewardUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsScreenOpen("RaceWarsGachaRewardUI"))
			{
				yield return null;
			}
			this._reachedGachaMStone = false;
			yield return new WaitForEndOfFrame();
		}
		base.StartCoroutine(this.ReopenScreen());
		yield break;
	}

	// Token: 0x040016C5 RID: 5829
	private const string NEXT_TEXTURE_NAME_ENABLED = "Button_Green";

	// Token: 0x040016C6 RID: 5830
	private const string NEXT_TEXTURE_NAME_DISABLED = "Button_Grey";

	// Token: 0x040016C7 RID: 5831
	public float _animationDuration = 0.5f;

	// Token: 0x040016C8 RID: 5832
	public float _animateInDelay;

	// Token: 0x040016C9 RID: 5833
	private global::EB.Action<RaceWarsResultsUI.RACEWARS_RESULT_ACTION> _callback;

	// Token: 0x040016CA RID: 5834
	private StreakProgress _streakProgress;

	// Token: 0x040016CB RID: 5835
	private GameObject _timerObj;

	// Token: 0x040016CC RID: 5836
	private GameObject _streakProgressObj;

	// Token: 0x040016CD RID: 5837
	private GameObject _newStreakProgressObj;

	// Token: 0x040016CE RID: 5838
	private GameObject _rewardsHolder;

	// Token: 0x040016CF RID: 5839
	private GameObject _slider;

	// Token: 0x040016D0 RID: 5840
	private GameObject _eliteStamp;

	// Token: 0x040016D1 RID: 5841
	private int _maxRewards = 3;

	// Token: 0x040016D2 RID: 5842
	private int _eventPointsGained;

	// Token: 0x040016D3 RID: 5843
	private int _eventPoints;

	// Token: 0x040016D4 RID: 5844
	private int _streak;

	// Token: 0x040016D5 RID: 5845
	private int _steps;

	// Token: 0x040016D6 RID: 5846
	private int _streakCap;

	// Token: 0x040016D7 RID: 5847
	private int _stepBeforeFinalStreak;

	// Token: 0x040016D8 RID: 5848
	private int _smallStreakSteps;

	// Token: 0x040016D9 RID: 5849
	private int _bigStreakSteps;

	// Token: 0x040016DA RID: 5850
	private bool _animationStarted;

	// Token: 0x040016DB RID: 5851
	private bool _bonusAnimationStarted;

	// Token: 0x040016DC RID: 5852
	private UILabel _evPointsLabel;

	// Token: 0x040016DD RID: 5853
	private UILabel _totalEvPointsLabel;

	// Token: 0x040016DE RID: 5854
	private UILabel _currStreakLabel;

	// Token: 0x040016DF RID: 5855
	private bool _reachedStreakMStone;

	// Token: 0x040016E0 RID: 5856
	private bool _reachedGachaMStone;

	// Token: 0x040016E1 RID: 5857
	private UITexture _gachaBoxTexture;

	// Token: 0x040016E2 RID: 5858
	private UITexture _newGachaBoxTexture;

	// Token: 0x040016E3 RID: 5859
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x040016E4 RID: 5860
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x040016E5 RID: 5861
	public UIAtlas _screenAtlas;

	// Token: 0x040016E6 RID: 5862
	public UIAtlas _inGameAtlas;

	// Token: 0x020002F2 RID: 754
	public enum RACEWARS_RESULT_ACTION
	{
		// Token: 0x040016E8 RID: 5864
		NEXT,
		// Token: 0x040016E9 RID: 5865
		SHARE
	}
}
