using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002D5 RID: 725
public class OnlineResultsUI : ResultsUI
{
	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06001551 RID: 5457 RVA: 0x00088AD0 File Offset: 0x00086CD0
	// (set) Token: 0x06001552 RID: 5458 RVA: 0x00088AD8 File Offset: 0x00086CD8
	public global::EB.Action<OnlineResultsUI.ONLINE_RESULT_ACTION> Callback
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

	// Token: 0x06001553 RID: 5459 RVA: 0x00088AE4 File Offset: 0x00086CE4
	private void Awake()
	{
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._xpLabel = Util.GetObjectExactMatch(base.gameObject, "LabelXPVal").GetComponent<UILabel>();
		this._xpExtraLabel = Util.GetObjectExactMatch(base.gameObject, "LabelXPExtraVal").GetComponent<UILabel>();
		this._respectLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRespectVal").GetComponent<UILabel>();
		this._respectExtraLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRespectExtraVal").GetComponent<UILabel>();
		this._streakProgress = Util.GetObjectExactMatch(base.gameObject, "StreakProgress").GetComponent<StreakProgress>();
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(4, OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1, Util.GetObjectExactMatch(base.gameObject, "bestStreak"), this.LostOnlineRace(), true, false);
		if (this._restartButton != null)
		{
			NGUITools.SetActive(this._restartButton, this.LostOnlineRace());
		}
		if (this._shareButton != null)
		{
			NGUITools.SetActive(this._shareButton, !this.LostOnlineRace());
		}
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(objectExactMatch, false);
		base.SetupVipStamp();
		if (!this.LostOnlineRace() && !Tuning.Instance.EnableFacebookPhotoShare)
		{
			this._shareButton.collider.enabled = false;
			UIWidget[] componentsInChildren = this._shareButton.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
		Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue").GetComponent<UILabel>().text = Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetCurrentDisplayBonus() });
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x00088D10 File Offset: 0x00086F10
	private void Start()
	{
		UIUtils.SetWidgetColor(Util.GetObjectExactMatch(base.gameObject, "LabelBonusFrame"), (!this.LostOnlineRace()) ? this._bonusStampWonColor : this._bonusStampLostColor);
		UIUtils.SetWidgetColor(Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue"), (!this.LostOnlineRace()) ? this._bonusStampWonColor : this._bonusStampLostColor);
		this.calculateRewards();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(objectExactMatch, false);
		base.InitXpBar();
		this._menuIsSkippable = true;
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			if (this.stampAnimations[i] != null)
			{
				NGUITools.SetActive(this.stampAnimations[i].gameObject, false);
			}
		}
		this._xpLabel.text = Localizer.FormatNumber((float)this._prevXPReward, true);
		this._xpExtraLabel.text = "--";
		this._respectLabel.text = Localizer.FormatNumber((float)this._prevRespectReward, true);
		this._respectExtraLabel.text = "--";
		this.CacheOnlineRaceResults();
		this._levelLabel.text = Profile.Instance.Level.ToString();
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x00088E68 File Offset: 0x00087068
	private void Update()
	{
		if (!this._animFinished && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || FastGamepad.ActivateButtonPressed()))
		{
			this.FinishAllAnimations();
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

	// Token: 0x06001556 RID: 5462 RVA: 0x00088F10 File Offset: 0x00087110
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._streakProgress.ForceFinishAnimations();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountXpBonus > 0f)
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus));
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label");
			UIUtils.SetLabelContents(objectExactMatch, "+" + this._xpReward);
			base.DoVipStamp();
		}
		base.CalculateNewXpAndLevel();
		base.ForceXPBar();
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x00088FF4 File Offset: 0x000871F4
	private void calculateRewards()
	{
		this._xpReward = ((Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 1) ? RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward : RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward2);
		if (!RaceManager.Instance.HasPlayerWon())
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.LossXpMultiplier);
		}
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.RaceXpMultiplier);
		this._prevXPReward = this._xpReward;
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * OnlineRaceManager.Instance.Multiplier);
		this._newXPReward = this._xpReward;
		if (RaceManager.Instance.HasPlayerWon())
		{
			int respectReward = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectReward;
			this._prevRespectReward = Mathf.RoundToInt((float)respectReward * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWin, Profile.Instance.RespectPoints));
			this._newRespectReward = Mathf.RoundToInt((float)this._prevRespectReward * OnlineRaceManager.Instance.Multiplier);
		}
		else
		{
			int respectPenalty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty;
			this._prevRespectReward = Mathf.RoundToInt((float)respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
			this._newRespectReward = Mathf.RoundToInt((float)this._prevRespectReward * OnlineRaceManager.Instance.Multiplier);
		}
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x0008919C File Offset: 0x0008739C
	private void CacheOnlineRaceResults()
	{
		if (!this._xpAwarded)
		{
			Profile.Instance.CacheXp("result", this._newXPReward);
			if (PremiumAccountManager.Instance.IsMember())
			{
				Profile.Instance.CacheXp("result", Mathf.RoundToInt((float)this._newXPReward * Tuning.Instance.PremiumAccountXpBonus));
			}
			this._xpAwarded = true;
		}
		Profile.Instance.CacheRespect("result", this._newRespectReward);
		this.ReportTournamentStats();
		this.ReportTelemetry();
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x00089228 File Offset: 0x00087428
	private IEnumerator DoAnimations()
	{
		float delay = 0f;
		if (!this.LostOnlineRace())
		{
			this._streakProgress.AnimatePrevBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), this._animationDuration, 0f, !this.LostOnlineRace());
			delay += this._animationDuration;
			this._streakProgress.AnimateCurrentArrow(this._animationDuration, delay);
			delay += this._animationDuration;
			this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
			delay += this._animationDuration;
		}
		else
		{
			this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetCurrentDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
			delay += this._animationDuration;
		}
		this._animationStarted = true;
		yield return new WaitForSeconds(delay);
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		yield break;
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x00089244 File Offset: 0x00087444
	private IEnumerator StartBonusStampAnimation()
	{
		if (this._bonusAnimationStarted)
		{
			yield return null;
		}
		this._bonusAnimationStarted = true;
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			float stampTotalDelay = 0f;
			if (i < this.stampAnimationDelays.Length)
			{
				stampTotalDelay = this.stampAnimationDelays[i];
			}
			yield return new WaitForSeconds(stampTotalDelay);
			if (this.stampAnimations[i] != null)
			{
				if ((OnlineRaceManager.Instance.IsMultiplierMax && this.stampAnimations[i].name == "Animate2") || (!OnlineRaceManager.Instance.IsMultiplierMax && this.stampAnimations[i].name == "Animate1"))
				{
					this.stampAnimations[i].OnAnimationFinishedDelegate = SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation ezAnim)
					{
						AnimateText.Do(this._respectExtraLabel, 0f, (float)this._newRespectReward, (!this.LostOnlineRace()) ? "+" : string.Empty, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
						AnimateText.TextAnimation textAnimation = AnimateText.Do(this._xpExtraLabel, 0f, (float)this._newXPReward, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
						textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
						{
							base.GlowText(this._respectExtraLabel);
							base.GlowText(this._xpExtraLabel);
							base.StartCoroutine("AnimateXPBar", 0.0);
						});
					});
				}
				if (this.stampAnimations[i].name != "Animate2" || OnlineRaceManager.Instance.IsMultiplierMax)
				{
					this.stampAnimations[i].Begin(1f, false);
				}
			}
		}
		yield break;
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x00089260 File Offset: 0x00087460
	private new void OnNextClicked()
	{
		PhotoManager.Instance.RemovePhoto("sharing");
		if (this.Callback != null)
		{
			this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x00089294 File Offset: 0x00087494
	private new void OnShareClicked()
	{
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			string[] array = new string[] { "publish_actions" };
			Hub.Instance.FacebookManager.SDK.CheckPermissions(array, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (success)
				{
					ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
				}
				else
				{
					ScreenManager.Instance.ShowConfirmation("ID_UI_FB_PERMISSION_TITLE", "ID_UI_FB_PERMISSION_WARNING", true, null);
				}
			}));
		}
		else
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_LOGIN_FACEBOOK_TITLE", "ID_UI_LOGIN_FACEBOOK_WARNING_LONG", true, null);
		}
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x00089318 File Offset: 0x00087518
	private new void OnRestartClicked()
	{
		if (this.ShouldResetStreak())
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("StreakEndedUI", true);
			StreakEndedUI component = gameObject.GetComponent<StreakEndedUI>();
			component.SetCallback(delegate(PopupScript.CALLBACK_BUTTON cbButton)
			{
				global::EB.Debug.Log("streak ended UI callback: " + cbButton.ToString(), new object[0]);
				if (cbButton != PopupScript.CALLBACK_BUTTON.OK)
				{
					if (cbButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
					}
				}
				else
				{
					if (this._prevRespectReward < 0)
					{
						int num = Mathf.Abs(this._newRespectReward);
						num += Mathf.Abs(this._prevRespectReward);
						Profile.Instance.AddRespectPoints(num);
						Hashtable hashtable = new Hashtable();
						hashtable["respect"] = num;
						Telemetry.Event("custom/streak_continue", 1, hashtable);
					}
					this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
				}
			});
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_RESULTS_CONFIRM_RESTART_TITLE", "ID_UI_RESULTS_CONFIRM_RESTART_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
				}
			});
		}
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x00089380 File Offset: 0x00087580
	private new void OnBackClicked()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Restart_btn");
		if (objectExactMatch.activeInHierarchy && objectExactMatch.collider.enabled)
		{
			this.OnRestartClicked();
		}
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x000893C0 File Offset: 0x000875C0
	private bool LostOnlineRace()
	{
		return OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST;
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x000893D0 File Offset: 0x000875D0
	private bool ShouldResetStreak()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE && OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0 && (OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now <= 0 || this.LostOnlineRace());
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x00089428 File Offset: 0x00087628
	private void ReportTournamentStats()
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._newXPReward : Mathf.RoundToInt((float)this._newXPReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		hashtable["xp"] = num;
		hashtable["respect"] = this._newRespectReward;
		hashtable2["raceid"] = RaceManager.Instance.RaceData.raceID;
		hashtable3["recipe"] = RaceManager.Instance.PlayerCarRecipe.ToHashtable();
		hashtable3["tier"] = (int)(RaceManager.Instance.PlayerCarRecipe.CarClass + 1);
		TournamentManager.Instance.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x00089508 File Offset: 0x00087708
	private void ReportTelemetry()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["respect"] = this._newRespectReward;
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._newXPReward : Mathf.RoundToInt((float)this._newXPReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		hashtable["xp"] = num;
		hashtable["totalXp"] = Profile.Instance.XP + num;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		hashtable["ors"] = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak();
		Telemetry.Event("custom/online_race_complete", 1, hashtable);
	}

	// Token: 0x04001547 RID: 5447
	public StampAnimation[] stampAnimations;

	// Token: 0x04001548 RID: 5448
	public float[] stampAnimationDelays;

	// Token: 0x04001549 RID: 5449
	public Color _bonusStampLostColor = Color.white;

	// Token: 0x0400154A RID: 5450
	public Color _bonusStampWonColor = Color.white;

	// Token: 0x0400154B RID: 5451
	public float _animationDuration = 1f;

	// Token: 0x0400154C RID: 5452
	private global::EB.Action<OnlineResultsUI.ONLINE_RESULT_ACTION> _callback;

	// Token: 0x0400154D RID: 5453
	private StreakProgress _streakProgress;

	// Token: 0x0400154E RID: 5454
	private int _newRespectReward;

	// Token: 0x0400154F RID: 5455
	private int _prevRespectReward;

	// Token: 0x04001550 RID: 5456
	private int _newXPReward;

	// Token: 0x04001551 RID: 5457
	private int _prevXPReward;

	// Token: 0x04001552 RID: 5458
	private bool _animationStarted;

	// Token: 0x04001553 RID: 5459
	private bool _bonusAnimationStarted;

	// Token: 0x04001554 RID: 5460
	private UILabel _xpLabel;

	// Token: 0x04001555 RID: 5461
	private UILabel _xpExtraLabel;

	// Token: 0x04001556 RID: 5462
	private UILabel _respectLabel;

	// Token: 0x04001557 RID: 5463
	private UILabel _respectExtraLabel;

	// Token: 0x020002D6 RID: 726
	public enum ONLINE_RESULT_ACTION
	{
		// Token: 0x0400155A RID: 5466
		NEXT,
		// Token: 0x0400155B RID: 5467
		RESTART
	}
}
