using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E9 RID: 745
public class RaceWarsChallengePopupUI : MonoBehaviour
{
	// Token: 0x170002EE RID: 750
	// (get) Token: 0x0600164F RID: 5711 RVA: 0x000922E0 File Offset: 0x000904E0
	public float ChallengeDifficulty
	{
		get
		{
			return this._challengeDifficulty;
		}
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x000922E8 File Offset: 0x000904E8
	private void Awake()
	{
		UICameraController.Instance.ToggleEnableInput(false);
		this._audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._opponentInfo = this._challengeInfo.currOpponents[0];
		if (this._challengeInfo == null || this._opponentInfo == null)
		{
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				this.Close();
			});
		}
		RaceWarsManager.Instance.CurrentOpponent = this._opponentInfo;
		this._challengeInfo.challengeActive = true;
		this._challengeInfo.wasChallengeDisplayed = true;
		if (this._challengeInfo.challengeDisplayedTime == 0)
		{
			this._challengeInfo.SetChallengeDisplayedTimeNow();
		}
		UILabel component = Util.GetObjectExactMatch(this._infoHolder, "Label_StreakValue").GetComponent<UILabel>();
		component.text = this._playerInfo.currentStreak.ToString();
		UISprite component2 = Util.GetObjectExactMatch(this._infoHolder, "Sprite_RaceType").GetComponent<UISprite>();
		component2.spriteName = ((this._opponentInfo.raceType != RaceDB.RACE_TYPE.DRAG) ? "map_icon_drift" : "map_icon_drag");
		component2.MakePixelPerfect();
		component2.transform.localScale = component2.transform.localScale * 0.5f;
		UILabel component3 = Util.GetObjectExactMatch(this._infoHolder, "Label_Ep").GetComponent<UILabel>();
		int eventPointScore = this._opponentInfo.eventPointScore;
		component3.text = eventPointScore.ToString();
		UILabel component4 = Util.GetObjectExactMatch(this._playerHolder, "Label_PlayerName").GetComponent<UILabel>();
		component4.text = ((!Hub.Instance.LoginManager.LocalUser.HasName) ? "ID_UI_HUD_YOU" : Hub.Instance.LoginManager.LocalUser.Name);
		this._eliteLabelHolder = Util.GetObjectExactMatch(this._playerHolder, "Holder_Elite");
		NGUITools.SetActive(this._eliteLabelHolder, false);
		UILabel component5 = Util.GetObjectExactMatch(this._playerHolder, "Label_PlayerCar").GetComponent<UILabel>();
		component5.text = CarDB.GetCarMetaData(Profile.Instance.Recipe.Name).friendlyName.ToUpper();
		UILabel component6 = Util.GetObjectExactMatch(this._playerHolder, "Label_PlayerPI").GetComponent<UILabel>();
		this._playerPI = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		component6.text = this._playerPI.ToString();
		this._playerTexture = Util.GetObjectExactMatch(this._playerHolder, "Texture_Player").GetComponent<UITexture>();
		this._playerTexturePath = string.Concat(new string[]
		{
			"file://",
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			Profile.Instance.ActiveCarId,
			"_",
			Profile.Instance.Recipe.GetVisualUpgradeString(),
			"_rw.jpg"
		});
		TexturePoolManager.Instance.LoadTexture(this._playerTexturePath, this, new global::EB.Action<Texture2D>(this.OnPlayerTextureLoaded));
		User user = Hub.Instance.UserManager.GetUser(this._opponentInfo.carRecord.ToHashtable() as Hashtable);
		UILabel component7 = Util.GetObjectExactMatch(this._opponentHolder, "Label_OpponentName").GetComponent<UILabel>();
		component7.text = ((user == null || !user.HasName) ? "ID_UI_HUD_OPPONENT" : user.Name);
		UILabel component8 = Util.GetObjectExactMatch(this._opponentHolder, "Label_OpponentCar").GetComponent<UILabel>();
		component8.text = CarDB.GetCarMetaData(this._opponentInfo.carRecord.recipe.Name).friendlyName.ToUpper();
		UILabel component9 = Util.GetObjectExactMatch(this._opponentHolder, "Label_OpponentPI").GetComponent<UILabel>();
		this._opponentPI = this._opponentInfo.opponentPI;
		component9.text = this._opponentPI.ToString();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._opponentHolder, "Sprite_\u0010Nos");
		if (objectExactMatch != null)
		{
			UISprite component10 = objectExactMatch.GetComponent<UISprite>();
			component10.alpha = ((!this._opponentInfo.doubleNOS) ? 0f : 1f);
		}
		this._opponentTexture = Util.GetObjectExactMatch(this._opponentHolder, "Texture_Opponent").GetComponent<UITexture>();
		this._opponentTexturePath = string.Concat(new string[]
		{
			"file://",
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._opponentInfo.carRecord.carId,
			"_",
			this._opponentInfo.carRecord.recipe.GetVisualUpgradeString(),
			"_rw.jpg"
		});
		TexturePoolManager.Instance.LoadTexture(this._opponentTexturePath, this, new global::EB.Action<Texture2D>(this.OnOpponentTextureLoaded));
		UILabel component11 = Util.GetObjectExactMatch(this._raceBtnHolder, "Label_Streak").GetComponent<UILabel>();
		component11.text = Localizer.Format("ID_UI_CHALLENGE_PROGRESS", new object[] { RaceWarsManager.Instance.PlayerInfo.currentStreak % 3 });
		this._nitrousInstalled = Profile.Instance.Recipe._engineUpgradeList[7] != -1;
		this._regularNosBtn = Util.GetObjectExactMatch(this._nitrousHolder, "Button_NOS");
		this._doubleNosBtn = Util.GetObjectExactMatch(this._nitrousHolder, "Button_DoubleNOS");
		this._superNosBtn = Util.GetObjectExactMatch(this._nitrousHolder, "Button_SuperNOS");
		this._streakDisplay = Util.GetObjectExactMatch(this._infoHolder, "StreakDisplay");
		this._raceTypeDisplay = Util.GetObjectExactMatch(this._infoHolder, "RaceTypeDisplay");
		this._rewardDisplay = Util.GetObjectExactMatch(this._infoHolder, "RewardDisplay");
		this._fuelDisplay = Util.GetObjectExactMatch(this._fuelHolder, "FuelDisplay");
		this._jCansDisplay = Util.GetObjectExactMatch(this._fuelHolder, "JerryCanDisplay");
		this._refillBtn = Util.GetObjectExactMatch(this._fuelHolder, "Button_Refill");
		this._headerHolder.transform.localPosition = this._headerHolder.transform.localPosition + Vector3.right * 1000f;
		this._playerHolder.transform.localPosition = this._playerHolder.transform.localPosition + Vector3.left * 1000f;
		this._opponentHolder.transform.localPosition = this._opponentHolder.transform.localPosition + Vector3.right * 1000f;
		this._nitrousHolder.transform.localPosition = this._nitrousHolder.transform.localPosition + Vector3.down * 1000f;
		this._raceBtnHolder.transform.localPosition = this._raceBtnHolder.transform.localPosition + Vector3.right * 1000f;
		this._difficultyHolder.transform.localPosition = this._difficultyHolder.transform.localPosition + Vector3.down * 1000f;
		this._separatorHolder.transform.localPosition = this._separatorHolder.transform.localPosition + Vector3.down * 1000f;
		this._streakDisplay.transform.localPosition = this._streakDisplay.transform.localPosition + Vector3.right * 1000f;
		this._raceTypeDisplay.transform.localPosition = this._raceTypeDisplay.transform.localPosition + Vector3.right * 1000f;
		this._rewardDisplay.transform.localPosition = this._rewardDisplay.transform.localPosition + Vector3.right * 1000f;
		this._fuelDisplay.transform.localPosition = this._fuelDisplay.transform.localPosition + Vector3.left * 1000f;
		this._jCansDisplay.transform.localPosition = this._jCansDisplay.transform.localPosition + Vector3.left * 1000f;
		this._refillBtn.transform.localPosition = this._refillBtn.transform.localPosition + Vector3.left * 1000f;
		this._goalProgressUi = Util.FindComponent<GoalProgressPanel>(ScreenManager.Instance.gameObject);
		this._itemDeliveredUi = Util.FindComponent<ItemDeliveredPanelUI>(ScreenManager.Instance.gameObject);
		if (this._goalProgressUi != null)
		{
			this._goalProgressUi.ToggleProgressUI(false);
		}
		if (this._itemDeliveredUi != null)
		{
			this._itemDeliveredUi.ToggleItemDeliveredUI(false);
		}
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -200f);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsChallengePopupUIStart", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine(this.DoOpenAnimations());
		this._pinkSlipSNOS = Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS);
		this._firstLoad = false;
		this.UpdateScreen(false);
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x00092CD8 File Offset: 0x00090ED8
	private void OnOpenScreen()
	{
		if (!this._firstLoad)
		{
			this.UpdateScreen(false);
		}
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x00092CEC File Offset: 0x00090EEC
	private void Update()
	{
		if (FastGamepad.ActivateButtonPressed())
		{
			this.OnRaceClicked();
		}
		if ((float)this._challengeInfo.GetChallengeTimeRemaining() <= 0f)
		{
			this.Close();
		}
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x00092D28 File Offset: 0x00090F28
	private void UpdateScreen(bool usedJcan = false)
	{
		this.UpdateNitrousDisplay();
		this.UpdateDifficultyDisplay();
		this.UpdateFuelDisplay();
		this.UpdateJerryCanCounter(usedJcan);
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00092D50 File Offset: 0x00090F50
	private void PlayAudioEvent(AudioEvent audioEvent)
	{
		if (this._audioEmitter != null && audioEvent != null)
		{
			this._audioEmitter.Play(audioEvent);
		}
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x00092D88 File Offset: 0x00090F88
	private void ToggleRefillBtn(bool enable)
	{
		enable = enable && !Profile.Instance.IsOnlineFuelFull;
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._fuelHolder, "BG");
		if (objectExactMatch != null)
		{
			UISprite component = objectExactMatch.GetComponent<UISprite>();
			BoxCollider component2 = objectExactMatch.GetComponent<BoxCollider>();
			component.alpha = ((!enable) ? 1f : 0.75f);
			component2.enabled = enable;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._fuelHolder, "Fuel_Icon");
		if (objectExactMatch2 != null)
		{
			UISprite component3 = objectExactMatch2.GetComponent<UISprite>();
			component3.alpha = ((!enable) ? 0.12f : 1f);
		}
		UILabel component4 = Util.GetObjectExactMatch(this._jCansDisplay, "Label_JerryCans").GetComponent<UILabel>();
		if (component4 != null)
		{
			component4.alpha = ((!enable) ? 0.12f : 1f);
		}
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x00092E7C File Offset: 0x0009107C
	private void SetSelectedBonus()
	{
		switch (this._selectedBonus)
		{
		case RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NITROUS:
			RaceManager.Instance.EnableDoubleNOS = true;
			break;
		case RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NITROUS:
			RaceManager.Instance.EnableSuperNOS = true;
			break;
		}
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00092ED4 File Offset: 0x000910D4
	private void OpenWarningPopup()
	{
		GameObject gameObject = ScreenManager.Instance.OpenPopup("RaceWarsWarningUI", true);
		if (gameObject == null)
		{
			base.StartCoroutine(this.DoCloseAnimations(true));
			return;
		}
		RaceWarsWarningUI component = gameObject.GetComponent<RaceWarsWarningUI>();
		if (component == null)
		{
			base.StartCoroutine(this.DoCloseAnimations(true));
			return;
		}
		component.SetParentScreen(base.gameObject);
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00092F3C File Offset: 0x0009113C
	private bool CheckOnlineFuel(int minRequired)
	{
		return Profile.Instance.OnlineFuel >= minRequired;
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00092F50 File Offset: 0x00091150
	public void StartRace()
	{
		if (this._challengeInfo != null)
		{
			this.SetSelectedBonus();
			this._challengeInfo.SetRaceStarted();
			RaceWarsManager.Instance.SetNextRacewarsTrack();
			this.BonusSelectedTelemetry(this._selectedBonus.ToString().ToLower());
			Camera.mainCamera.transform.position = new Vector3(Camera.mainCamera.transform.position.x, 400f, Camera.mainCamera.transform.position.z);
			Camera.mainCamera.transform.eulerAngles = new Vector3(90f, -90f, 0f);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
			ScreenManager.Instance.ClearPersistentScreens();
			ScreenManager.Instance.CloseAllScreens();
		}
		else
		{
			global::EB.Debug.LogError("Start Race failed: _challengeInfo != null = " + (this._challengeInfo != null), new object[0]);
		}
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00093064 File Offset: 0x00091264
	private void OnBackClicked()
	{
		base.StartCoroutine(this.DoCloseAnimations(false));
		if (this._goalProgressUi != null)
		{
			this._goalProgressUi.ToggleProgressUI(true);
		}
		if (this._itemDeliveredUi != null)
		{
			this._itemDeliveredUi.ToggleItemDeliveredUI(true);
		}
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x000930BC File Offset: 0x000912BC
	private void Close()
	{
		ScreenManager.Instance.BroadcastMessage("OnRaceWarsChallengeClosed", SendMessageOptions.DontRequireReceiver);
		GameObject gameObject = ScreenManager.Instance.FindScreen("MapUI", true);
		if (gameObject != null)
		{
			gameObject.GetComponent<MapUI>().IgnoreInput = false;
		}
		UICameraController.Instance.ToggleEnableInput(true);
		ScreenManager.Instance.CloseScreen();
		TexturePoolManager.Instance.ReleaseTexture(this._playerTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._opponentTexturePath);
		if (global::ObjectivesManager.Instance.ShouldShowObjectiveScreen)
		{
			foreach (global::ObjectivesManager.ObjectiveData objectiveData in global::ObjectivesManager.Instance.Objectives)
			{
				if (objectiveData.Objective.IsComplete && !objectiveData.Rewarded)
				{
					ScreenManager.Instance.OpenScreen("DailyGoalUI", true);
					break;
				}
			}
		}
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x000931D0 File Offset: 0x000913D0
	private void BonusSelectedTelemetry(string bonusType)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["streak"] = this._playerInfo.currentStreak;
		hashtable["type"] = this._opponentInfo.raceType.ToString();
		hashtable["carpi"] = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		hashtable["opppi"] = this._opponentInfo.opponentPI;
		hashtable["diff"] = this._challengeDifficulty;
		Telemetry.Event("custom/racewars_" + bonusType, 1, hashtable);
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00093288 File Offset: 0x00091488
	private IEnumerator DoOpenAnimations()
	{
		this._allowInput = false;
		TweenScale faderAnimation = Util.GetObjectExactMatch(base.gameObject, "Fader").GetComponent<TweenScale>();
		faderAnimation.duration = this._animationDuration * 0.3f;
		faderAnimation.Play(true);
		yield return new WaitForSeconds(faderAnimation.duration);
		this.PositionTweener(this._playerHolder, this._playerHolder.transform.localPosition, this._playerHolder.transform.localPosition - Vector3.left * 1000f, 0f, this._animationDuration * 0.375f, true);
		this.PositionTweener(this._opponentHolder, this._opponentHolder.transform.localPosition, this._opponentHolder.transform.localPosition - Vector3.right * 1000f, 0f, this._animationDuration * 0.375f, true);
		yield return new WaitForSeconds(this._animationDuration * 0.375f);
		TweenAlpha vsAlpha = Util.GetObjectExactMatch(base.gameObject, "Panel_VS").GetComponent<TweenAlpha>();
		vsAlpha.duration = this._animationDuration * 0.2f;
		vsAlpha.Play(true);
		TweenScale vsAnimation = Util.GetObjectExactMatch(base.gameObject, "VS_Label").GetComponent<TweenScale>();
		vsAnimation.duration = this._animationDuration * 0.3f;
		vsAnimation.Play(true);
		ParticleSystem particles = Util.GetObjectExactMatch(base.gameObject, "fx_p_racewars").GetComponent<ParticleSystem>();
		if (particles != null)
		{
			NGUITools.SetActive(particles.gameObject, true);
			particles.Play();
		}
		this.PlayAudioEvent(this._challengeAudioEvent);
		yield return new WaitForSeconds(this._animationDelay);
		this.PositionTweener(this._headerHolder, this._headerHolder.transform.localPosition, this._headerHolder.transform.localPosition - Vector3.right * 1000f, 0f, this._animationDuration * 0.25f, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		float footerAnimDuration = this._animationDuration * 0.4f;
		this.PositionTweener(this._fuelDisplay, this._fuelDisplay.transform.localPosition, this._fuelDisplay.transform.localPosition - Vector3.left * 1000f, 0f, footerAnimDuration, true);
		this.PositionTweener(this._streakDisplay, this._streakDisplay.transform.localPosition, this._streakDisplay.transform.localPosition - Vector3.right * 1000f, 0f, footerAnimDuration, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		this.PositionTweener(this._jCansDisplay, this._jCansDisplay.transform.localPosition, this._jCansDisplay.transform.localPosition - Vector3.left * 1000f, 0f, footerAnimDuration, true);
		this.PositionTweener(this._raceTypeDisplay, this._raceTypeDisplay.transform.localPosition, this._raceTypeDisplay.transform.localPosition - Vector3.right * 1000f, 0f, footerAnimDuration, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		this.PositionTweener(this._refillBtn, this._refillBtn.transform.localPosition, this._refillBtn.transform.localPosition - Vector3.left * 1000f, 0f, footerAnimDuration, true);
		this.PositionTweener(this._rewardDisplay, this._rewardDisplay.transform.localPosition, this._rewardDisplay.transform.localPosition - Vector3.right * 1000f, 0f, footerAnimDuration, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		this.PositionTweener(this._difficultyHolder, this._difficultyHolder.transform.localPosition, this._difficultyHolder.transform.localPosition - Vector3.down * 1000f, 0f, footerAnimDuration, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		this.PositionTweener(this._separatorHolder, this._separatorHolder.transform.localPosition, this._separatorHolder.transform.localPosition - Vector3.down * 1000f, 0f, footerAnimDuration, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		this.PositionTweener(this._nitrousHolder, this._nitrousHolder.transform.localPosition, this._nitrousHolder.transform.localPosition - Vector3.down * 1000f, 0f, footerAnimDuration, true);
		this.PositionTweener(this._raceBtnHolder, this._raceBtnHolder.transform.localPosition, this._raceBtnHolder.transform.localPosition - Vector3.right * 1000f, 0f, footerAnimDuration, true);
		yield return new WaitForSeconds(footerAnimDuration);
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			UILabel epRewardLbl = Util.GetObjectExactMatch(this._infoHolder, "Label_Ep").GetComponent<UILabel>();
			int epReward = this._opponentInfo.eventPointScore;
			float eliteMutli = RaceWarsManager.Instance.EliteCarMulti;
			int eliteReward = Mathf.RoundToInt((float)epReward * eliteMutli);
			AnimateText.TextAnimation textAnimation = AnimateText.Do(epRewardLbl, (float)epReward, (float)eliteReward, null, null, AnimateText.Formatting.Int, this._textGlowDurationSecs, 0f, null, null);
			textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
			{
				this.GlowText(epRewardLbl);
				GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Stamp_Elite");
				if (objectExactMatch != null)
				{
					TweenAlpha component = objectExactMatch.GetComponent<TweenAlpha>();
					component.delay = this._animationDelay;
					component.duration = this._animationDuration * 0.3f;
					component.Play(true);
					TweenScale component2 = objectExactMatch.GetComponent<TweenScale>();
					component2.delay = this._animationDelay;
					component2.duration = this._animationDuration * 0.4f;
					component2.Play(true);
				}
				if (this._eliteLabelHolder != null)
				{
					NGUITools.SetActive(this._eliteLabelHolder, true);
					this._eliteLabelHolder.GetComponentInChildren<TweenPosition>().Play(true);
				}
			});
		}
		this._allowInput = true;
		yield break;
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x000932A4 File Offset: 0x000914A4
	private IEnumerator DoCloseAnimations(bool raceStarting = true)
	{
		this._allowInput = false;
		this._animationDuration = 0.25f;
		this.PositionTweener(this._playerHolder, this._playerHolder.transform.localPosition, this._playerHolder.transform.localPosition + Vector3.left * 1000f, 0f, this._animationDuration, true);
		this.PositionTweener(this._opponentHolder, this._opponentHolder.transform.localPosition, this._opponentHolder.transform.localPosition + Vector3.right * 1000f, 0f, this._animationDuration, true);
		GameObject eliteHolder = Util.GetObjectExactMatch(base.gameObject, "Stamp_Elite");
		if (eliteHolder != null)
		{
			NGUITools.SetActive(eliteHolder, false);
		}
		yield return new WaitForSeconds(this._animationDelay);
		TweenAlpha vsAlpha = Util.GetObjectExactMatch(base.gameObject, "Panel_VS").GetComponent<TweenAlpha>();
		vsAlpha.duration = this._animationDuration;
		vsAlpha.Play(false);
		this.PositionTweener(this._headerHolder, this._headerHolder.transform.localPosition, this._headerHolder.transform.localPosition + Vector3.right * 1000f, 0f, this._animationDuration, true);
		yield return new WaitForSeconds(this._animationDelay * 0.5f);
		this.PositionTweener(this._fuelHolder, this._fuelHolder.transform.localPosition, this._fuelHolder.transform.localPosition + Vector3.left * 1000f, 0f, this._animationDuration, true);
		this.PositionTweener(this._infoHolder, this._infoHolder.transform.localPosition, this._infoHolder.transform.localPosition + Vector3.right * 1000f, 0f, this._animationDuration, true);
		this.PositionTweener(this._difficultyHolder, this._difficultyHolder.transform.localPosition, this._difficultyHolder.transform.localPosition + Vector3.down * 1000f, 0f, this._animationDuration, true);
		this.PositionTweener(this._separatorHolder, this._separatorHolder.transform.localPosition, this._separatorHolder.transform.localPosition + Vector3.down * 1000f, 0f, this._animationDuration, true);
		this.PositionTweener(this._nitrousHolder, this._nitrousHolder.transform.localPosition, this._nitrousHolder.transform.localPosition + Vector3.down * 1000f, 0f, this._animationDuration, true);
		this.PositionTweener(this._raceBtnHolder, this._raceBtnHolder.transform.localPosition, this._raceBtnHolder.transform.localPosition + Vector3.right * 1000f, 0f, this._animationDuration, true);
		TweenScale faderAnimation = Util.GetObjectExactMatch(base.gameObject, "Fader").GetComponent<TweenScale>();
		faderAnimation.duration = this._animationDuration;
		faderAnimation.Play(false);
		yield return new WaitForSeconds(this._animationDelay);
		if (raceStarting)
		{
			this.StartRace();
		}
		else
		{
			this.Close();
		}
		yield break;
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x000932D0 File Offset: 0x000914D0
	private void PositionTweener(GameObject target, Vector3 from, Vector3 to, float delay = 0f, float duration = 1f, bool forward = true)
	{
		TweenPosition tweenPosition = target.GetComponent<TweenPosition>();
		if (tweenPosition == null)
		{
			tweenPosition = target.AddComponent<TweenPosition>();
		}
		tweenPosition.from = from;
		tweenPosition.to = to;
		tweenPosition.delay = delay;
		tweenPosition.duration = duration;
		tweenPosition.Play(forward);
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x00093320 File Offset: 0x00091520
	private void GlowText(UILabel label)
	{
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
		tweenScale.from = gameObject2.transform.localScale * this._textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * this._textGlowScaleEnd;
		tweenScale.duration = this._textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = this._textGlowAlphaStart;
		tweenAlpha.to = this._textGlowAlphaEnd;
		tweenAlpha.duration = this._textGlowDurationSecs;
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x00093464 File Offset: 0x00091664
	private void UpdateDifficultyDisplay()
	{
		float num = ((this._opponentInfo.opponentDiff != UserSettings.DIFFICULTY.EXPERT) ? Tuning.Instance.RWHardOpponentDiff : Tuning.Instance.RWExpertOpponentDiff);
		float num2 = (float)this._opponentPI / (float)this._playerPI;
		float num3 = ((this._opponentInfo.raceType != RaceDB.RACE_TYPE.DRAG) ? Tuning.Instance.RWDriftDiff : Tuning.Instance.RWDragDiff);
		float num4 = ((!this._opponentInfo.doubleNOS) ? Tuning.Instance.RWNosDiff : Tuning.Instance.RWDoubleNosDiff);
		float num5;
		switch (this._selectedBonus)
		{
		case RaceWarsChallengePopupUI.SELECTED_BONUS.NITROUS:
			num5 = Tuning.Instance.RWNosDiff;
			break;
		case RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NITROUS:
			num5 = Tuning.Instance.RWDoubleNosDiff;
			break;
		case RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NITROUS:
			num5 = Tuning.Instance.RWSuperNosiff;
			break;
		default:
			num5 = Tuning.Instance.RWNosDiff;
			break;
		}
		float num6 = num * num2 * (num4 / num5) * num3;
		this._challengeDifficulty = (num6 - 0.9f) / 0.2f;
		float num7 = Mathf.Clamp(this._challengeDifficulty * 310f - 155f, -155f, 155f);
		this._difficultyArrow.transform.localPosition = new Vector3(num7, this._difficultyArrow.transform.localPosition.y, this._difficultyArrow.transform.localPosition.z);
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x000935F8 File Offset: 0x000917F8
	private void UpdateJerryCanCounter(bool usedJcan = false)
	{
		UILabel jCansLbl = Util.GetObjectExactMatch(this._fuelHolder, "Label_JerryCans").GetComponent<UILabel>();
		int count = Hub.Instance.InventoryManager.GetCount("jcan");
		UILabel component = Util.GetObjectExactMatch(this._fuelHolder, "Label_UsedJerryCans").GetComponent<UILabel>();
		component.text = ((this._jCansNeeded != 0 && count != 0) ? ("-" + this._jCansNeeded.ToString()) : string.Empty);
		this.ToggleRefillBtn(count > 0);
		if (count + 1 > 0 && usedJcan)
		{
			AnimateText.TextAnimation textAnimation = AnimateText.Do(jCansLbl, (float)(count + 1), (float)count, "x ", null, AnimateText.Formatting.Int, this._textGlowDurationSecs, 0f, null, null);
			textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
			{
				this.GlowText(jCansLbl);
			});
		}
		else
		{
			jCansLbl.text = "x " + count.ToString();
		}
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x00093708 File Offset: 0x00091908
	private void UpdateFuelDisplay()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._fuelHolder, "Fuel_03");
		UISprite uisprite = ((!(objectExactMatch != null)) ? null : objectExactMatch.GetComponent<UISprite>());
		if (uisprite != null)
		{
			if (!Profile.Instance.IsOnlineFuelUpgraded)
			{
				uisprite.spriteName = "Lock";
				uisprite.alpha = 1f;
				uisprite.transform.localScale = new Vector3(32f, 32f, 1f);
			}
			else
			{
				uisprite.spriteName = "white";
				uisprite.alpha = 0.5f;
				uisprite.transform.localScale = new Vector3(16f, 16f, 1f);
			}
		}
		int num = Profile.Instance.OnlineFuel + Hub.Instance.InventoryManager.GetCount("jcan");
		int num2 = ((!Profile.Instance.IsOnlineFuelUpgraded) ? 3 : 4);
		for (int i = 0; i < num2; i++)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._fuelHolder, "Fuel_0" + i.ToString());
			if (objectExactMatch2 != null)
			{
				UISprite uisprite2 = Util.FindComponent<UISprite>(objectExactMatch2);
				uisprite2.color = new Color(0.3f, 0.3f, 0.3f, 1f);
				if (i < Profile.Instance.OnlineFuel)
				{
					uisprite2.color = Color.white;
				}
				if (i < (int)(this._selectedBonus + 1))
				{
					uisprite2.color = ((i >= num) ? this._fuelNotAvailableColor : this._fuelAvailableColor);
				}
			}
		}
		int num3 = this._selectedBonus + 1 - (RaceWarsChallengePopupUI.SELECTED_BONUS)Profile.Instance.OnlineFuel;
		this._jCansNeeded = Mathf.Clamp(0, num3, 3);
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x000938DC File Offset: 0x00091ADC
	private void UpdateNitrousDisplay()
	{
		UILabel component = Util.GetObjectExactMatch(this._nitrousHolder, "Label_NosType").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._nitrousHolder, "Label_NosDescription").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(this._nitrousHolder, "Label_NosCost").GetComponent<UILabel>();
		UISprite component4 = Util.GetObjectExactMatch(this._regularNosBtn, "BG").GetComponent<UISprite>();
		UISprite component5 = Util.GetObjectExactMatch(this._doubleNosBtn, "BG").GetComponent<UISprite>();
		UISprite component6 = Util.GetObjectExactMatch(this._superNosBtn, "BG").GetComponent<UISprite>();
		UISprite component7 = Util.GetObjectExactMatch(this._regularNosBtn, "NOS_Icon").GetComponent<UISprite>();
		UISprite component8 = Util.GetObjectExactMatch(this._doubleNosBtn, "DoubleNOS_Icon").GetComponent<UISprite>();
		UISprite component9 = Util.GetObjectExactMatch(this._superNosBtn, "SuperNOS_Icon").GetComponent<UISprite>();
		UIButton component10 = Util.GetObjectExactMatch(this._regularNosBtn, "BG").GetComponent<UIButton>();
		UIButton component11 = Util.GetObjectExactMatch(this._doubleNosBtn, "BG").GetComponent<UIButton>();
		UIButton component12 = Util.GetObjectExactMatch(this._superNosBtn, "BG").GetComponent<UIButton>();
		if (this._pinkSlipSNOS)
		{
			component.text = "ID_UI_RACEWARS_CHALLENGE_SUPER_NOS";
			component2.text = string.Empty;
			component3.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 1 });
			component4.spriteName = "Customize_Tray_Button";
			component5.spriteName = "Customize_Tray_Button";
			component6.spriteName = "Customize_Tray_Button_Selected";
			component8.alpha = 0.12f;
			component7.alpha = 0.12f;
			component10.isEnabled = false;
			component11.isEnabled = false;
		}
		else if (!this._nitrousInstalled)
		{
			component.text = "ID_UI_RACEWARS_CHALLENGE_DOUBLE_NOS_DISABLED";
			component.color = Color.red;
			component2.text = string.Empty;
			component3.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 1 });
			component4.spriteName = "Customize_Tray_Button";
			component5.spriteName = "Customize_Tray_Button";
			component6.spriteName = "Customize_Tray_Button";
			component7.alpha = 0.12f;
			component8.alpha = 0.12f;
			component9.alpha = 0.12f;
			component10.isEnabled = false;
			component11.isEnabled = false;
			component12.isEnabled = false;
		}
		else
		{
			component4.spriteName = "Customize_Tray_Button";
			component5.spriteName = "Customize_Tray_Button";
			component6.spriteName = "Customize_Tray_Button";
			component7.alpha = 1f;
			component8.alpha = 1f;
			component9.alpha = 1f;
			component10.isEnabled = true;
			component11.isEnabled = true;
			component12.isEnabled = true;
			switch (this._selectedBonus)
			{
			case RaceWarsChallengePopupUI.SELECTED_BONUS.NITROUS:
				component.text = "ID_UI_PERF_UPGRADE_NITROUS";
				component2.text = string.Empty;
				component3.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 1 });
				component4.spriteName = "Customize_Tray_Button_Selected";
				break;
			case RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NITROUS:
				component.text = "ID_UI_RACEWARS_CHALLENGE_DOUBLE_NOS";
				component2.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_NOS_DESCRIPTION", new object[] { 100 });
				component3.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 2 });
				component5.spriteName = "Customize_Tray_Button_Selected";
				break;
			case RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NITROUS:
				component.text = "ID_UI_RACEWARS_CHALLENGE_SUPER_NOS";
				component2.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_NOS_DESCRIPTION", new object[] { 300 });
				component3.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 3 });
				component6.spriteName = "Customize_Tray_Button_Selected";
				break;
			}
		}
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x00093CBC File Offset: 0x00091EBC
	private IEnumerator DoRefillClicked()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		yield return Hub.Instance.InventoryManager.Wait(Hub.Instance.InventoryManager.UseItem("jcan", 1));
		ScreenManager.Instance.HideBlockingOperationUI();
		Profile.Instance.AddOnlineFuel(1);
		Telemetry.Event("custom/racewars_playerRefill", 1, null);
		this.UpdateScreen(true);
		yield break;
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x00093CD8 File Offset: 0x00091ED8
	private void OnRefillClicked()
	{
		if (!this._allowInput || Profile.Instance.OnlineFuel == Profile.Instance.OnlineFuelMax || Hub.Instance.InventoryManager.GetCount("jcan") == 0)
		{
			return;
		}
		base.StartCoroutine(this.DoRefillClicked());
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00093D30 File Offset: 0x00091F30
	private void OnRegularNosClicked(GameObject caller)
	{
		if (!this._allowInput || this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.NITROUS || this._pinkSlipSNOS)
		{
			return;
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.NITROUS;
		this.UpdateScreen(false);
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x00093D70 File Offset: 0x00091F70
	private void OnDoubleNosClicked(GameObject caller)
	{
		if (!this._allowInput || Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS) || this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NITROUS || this._pinkSlipSNOS)
		{
			return;
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NITROUS;
		this.UpdateScreen(false);
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x00093DBC File Offset: 0x00091FBC
	private void OnSuperNosClicked(GameObject caller)
	{
		if (!this._allowInput || Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS) || this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NITROUS || this._pinkSlipSNOS)
		{
			return;
		}
		ParticleSystem component = Util.GetObjectExactMatch(base.gameObject, "fx_p_uisupernos").GetComponent<ParticleSystem>();
		if (component != null)
		{
			NGUITools.SetActive(component.gameObject, true);
			component.Stop();
			component.Play();
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NITROUS;
		this.UpdateScreen(false);
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00093E40 File Offset: 0x00092040
	private void OnRaceClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		int num = (int)(this._selectedBonus + 1);
		int count = Hub.Instance.InventoryManager.GetCount("jcan");
		if (this.CheckOnlineFuel(num))
		{
			Profile.Instance.UseOnlineFuel(num, "racewars", false);
		}
		else
		{
			if (count + Profile.Instance.OnlineFuel < num)
			{
				GameObject gameObject = ScreenManager.Instance.GetScreen("FuelInventoryUI");
				if (gameObject == null)
				{
					gameObject = ScreenManager.Instance.OpenScreen("FuelInventoryUI", false);
				}
				if (gameObject != null)
				{
					FuelInventoryUI component = gameObject.GetComponent<FuelInventoryUI>();
					if (component != null)
					{
						component.SetSource("racewars");
						component.SetDisableBackButtonOnClose(false);
						component.SetTab(FuelInventoryTab.FuelType.PVP);
					}
				}
				return;
			}
			int num2 = num - Profile.Instance.OnlineFuel;
			Hub.Instance.InventoryManager.UseItem("jcan", num2);
			Telemetry.Event("custom/racewars_autoRefill", num2, null);
			Profile.Instance.UseOnlineFuel(Profile.Instance.OnlineFuel, "racewars", false);
		}
		if (!RaceWarsManager.Instance.ShowedDifficultyWarning && this._challengeDifficulty >= Tuning.Instance.RWDifficultyWarning)
		{
			RaceWarsManager.Instance.ShowedDifficultyWarning = true;
			this.OpenWarningPopup();
		}
		else
		{
			base.StartCoroutine(this.DoCloseAnimations(true));
		}
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x00093FB0 File Offset: 0x000921B0
	private void OnPlayerTextureLoaded(Texture2D texture)
	{
		if (this._playerTexture == null)
		{
			return;
		}
		if (texture != null)
		{
			this._playerTexture.mainTexture = texture;
			this._playerTexture.transform.localScale = this._textureScale;
		}
		else
		{
			this._playerTexturePath = "ui_thumbnails/" + Profile.Instance.Recipe.Name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._playerTexturePath, this, new global::EB.Action<Texture2D>(this.OnPlayerStockTextureLoaded));
		}
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00094044 File Offset: 0x00092244
	private void OnPlayerStockTextureLoaded(Texture2D texture)
	{
		if (this._playerTexture == null)
		{
			return;
		}
		if (texture != null)
		{
			this._playerTexture.mainTexture = texture;
			this._playerTexture.transform.localScale = this._textureScale;
		}
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x00094094 File Offset: 0x00092294
	private void OnOpponentTextureLoaded(Texture2D texture)
	{
		if (this._opponentTexture == null)
		{
			return;
		}
		if (texture != null)
		{
			this._opponentTexture.mainTexture = texture;
			this._opponentTexture.transform.localScale = this._textureScale;
		}
		else
		{
			this._opponentTexturePath = "ui_thumbnails/" + this._opponentInfo.carRecord.recipe.Name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._opponentTexturePath, this, new global::EB.Action<Texture2D>(this.OnOpponentStockTextureLoaded));
		}
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x00094130 File Offset: 0x00092330
	private void OnOpponentStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._opponentTexture.mainTexture = texture;
			this._opponentTexture.transform.localScale = this._textureScale;
		}
	}

	// Token: 0x0400162F RID: 5679
	private const string BG_TEXTURE_NAME_SELECTED = "Customize_Tray_Button_Selected";

	// Token: 0x04001630 RID: 5680
	private const string BG_TEXTURE_NAME_UNSELECTED = "Customize_Tray_Button";

	// Token: 0x04001631 RID: 5681
	private const string BG_TEXTURE_NAME_DISABLED = "PerformanceScr_Level_Flipboard";

	// Token: 0x04001632 RID: 5682
	public GameObject _headerHolder;

	// Token: 0x04001633 RID: 5683
	public GameObject _playerHolder;

	// Token: 0x04001634 RID: 5684
	public GameObject _opponentHolder;

	// Token: 0x04001635 RID: 5685
	public GameObject _infoHolder;

	// Token: 0x04001636 RID: 5686
	public GameObject _raceBtnHolder;

	// Token: 0x04001637 RID: 5687
	public GameObject _fuelHolder;

	// Token: 0x04001638 RID: 5688
	public GameObject _nitrousHolder;

	// Token: 0x04001639 RID: 5689
	public GameObject _difficultyHolder;

	// Token: 0x0400163A RID: 5690
	public GameObject _separatorHolder;

	// Token: 0x0400163B RID: 5691
	public GameObject _difficultyArrow;

	// Token: 0x0400163C RID: 5692
	private GameObject _streakDisplay;

	// Token: 0x0400163D RID: 5693
	private GameObject _raceTypeDisplay;

	// Token: 0x0400163E RID: 5694
	private GameObject _rewardDisplay;

	// Token: 0x0400163F RID: 5695
	private GameObject _fuelDisplay;

	// Token: 0x04001640 RID: 5696
	private GameObject _jCansDisplay;

	// Token: 0x04001641 RID: 5697
	private GameObject _refillBtn;

	// Token: 0x04001642 RID: 5698
	private GameObject _eliteLabelHolder;

	// Token: 0x04001643 RID: 5699
	public AudioEvent _challengeAudioEvent;

	// Token: 0x04001644 RID: 5700
	private AudioEmitter _audioEmitter;

	// Token: 0x04001645 RID: 5701
	public Color _fuelAvailableColor;

	// Token: 0x04001646 RID: 5702
	public Color _fuelNotAvailableColor;

	// Token: 0x04001647 RID: 5703
	public float _animationDuration = 1.25f;

	// Token: 0x04001648 RID: 5704
	public float _animationDelay = 0.25f;

	// Token: 0x04001649 RID: 5705
	private Vector3 _textureScale = new Vector3(497f, 248f, 1f);

	// Token: 0x0400164A RID: 5706
	public float _textGlowDurationSecs = 0.3f;

	// Token: 0x0400164B RID: 5707
	public float _textGlowScaleStart = 1f;

	// Token: 0x0400164C RID: 5708
	public float _textGlowScaleEnd = 2f;

	// Token: 0x0400164D RID: 5709
	public float _textGlowAlphaStart = 1f;

	// Token: 0x0400164E RID: 5710
	public float _textGlowAlphaEnd;

	// Token: 0x0400164F RID: 5711
	private RaceWarsChallengePopupUI.SELECTED_BONUS _selectedBonus;

	// Token: 0x04001650 RID: 5712
	private GameObject _regularNosBtn;

	// Token: 0x04001651 RID: 5713
	private GameObject _doubleNosBtn;

	// Token: 0x04001652 RID: 5714
	private GameObject _superNosBtn;

	// Token: 0x04001653 RID: 5715
	private bool _nitrousInstalled;

	// Token: 0x04001654 RID: 5716
	private GoalProgressPanel _goalProgressUi;

	// Token: 0x04001655 RID: 5717
	private ItemDeliveredPanelUI _itemDeliveredUi;

	// Token: 0x04001656 RID: 5718
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001657 RID: 5719
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x04001658 RID: 5720
	private RaceWarsManager.RaceWarsOpponent _opponentInfo;

	// Token: 0x04001659 RID: 5721
	private UITexture _playerTexture;

	// Token: 0x0400165A RID: 5722
	private UITexture _opponentTexture;

	// Token: 0x0400165B RID: 5723
	private string _playerTexturePath;

	// Token: 0x0400165C RID: 5724
	private string _opponentTexturePath;

	// Token: 0x0400165D RID: 5725
	private int _playerPI;

	// Token: 0x0400165E RID: 5726
	private int _opponentPI;

	// Token: 0x0400165F RID: 5727
	private int _jCansNeeded;

	// Token: 0x04001660 RID: 5728
	private float _challengeDifficulty;

	// Token: 0x04001661 RID: 5729
	private bool _allowInput;

	// Token: 0x04001662 RID: 5730
	private bool _firstLoad = true;

	// Token: 0x04001663 RID: 5731
	private bool _pinkSlipSNOS;

	// Token: 0x020002EA RID: 746
	public enum SELECTED_BONUS
	{
		// Token: 0x04001665 RID: 5733
		NITROUS,
		// Token: 0x04001666 RID: 5734
		DOUBLE_NITROUS,
		// Token: 0x04001667 RID: 5735
		SUPER_NITROUS
	}
}
