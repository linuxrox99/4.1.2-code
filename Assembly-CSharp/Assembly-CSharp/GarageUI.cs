using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using GooglePlayGames;
using UnityEngine;

// Token: 0x0200029F RID: 671
public class GarageUI : MonoBehaviour
{
	// Token: 0x060012BC RID: 4796 RVA: 0x000722AC File Offset: 0x000704AC
	private void Awake()
	{
		ScreenManager.Instance.AddPersistentScreen("ItemDeliveredPanelUI", 0f);
		ScreenManager.Instance.AddPersistentScreen("GoalProgressPanelUI", 0f);
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		AudioControl.EnableJukebox(true);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TrialPay_btn");
		this._trialSliderGameObj = Util.GetObjectExactMatch(objectExactMatch, "Content");
		this._trialSliderGameObj.transform.localPosition = this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.HIDE];
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		this._gachaIconTexture = Util.GetObjectExactMatch(objectExactMatch2, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "DailyGoal_btn");
		this._dailyGoalTexture = Util.GetObjectExactMatch(objectExactMatch3, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_btn");
		this._trayMenuIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "MainBadgeHolder");
		this._mainTrayBadge = Util.FindComponent<NotificationBadge>(objectExactMatch5);
		this._motdIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Motd_icon").GetComponent<UITexture>();
		this._tournamentButton = Util.GetObjectExactMatch(objectExactMatch4, "Tournment_btn").GetComponent<UIButton>();
		this._tournamentIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Tournment_icon").GetComponent<UITexture>();
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "TournmentBadgeHolder");
		this._tournmentBadge = Util.FindComponent<NotificationBadge>(objectExactMatch6);
		this._prizeButton = Util.GetObjectExactMatch(objectExactMatch4, "Prize_btn").GetComponent<UIButton>();
		this._prizeIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Prize_icon").GetComponent<UITexture>();
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "PrizeBadgeHolder");
		this._prizeBadge = Util.FindComponent<NotificationBadge>(objectExactMatch7);
		this._messageButton = Util.GetObjectExactMatch(objectExactMatch4, "Message_btn").GetComponent<UIButton>();
		this._messageIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Message_icon").GetComponent<UITexture>();
		this._loginRewardButton = Util.GetObjectExactMatch(objectExactMatch4, "LoginReward_btn").GetComponent<UIButton>();
		this._loginRewardIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "LoginReward_icon").GetComponent<UITexture>();
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "MessageBadgeHolder");
		this._messageBadge = Util.FindComponent<NotificationBadge>(objectExactMatch8);
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_btn");
		this._gamecenterIconTexture = Util.GetObjectExactMatch(objectExactMatch9, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "Leaderboards_btn");
		this._leaderboardsIconTexture = Util.GetObjectExactMatch(objectExactMatch10, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "Achievements_btn");
		this._achievementsIconTexture = Util.GetObjectExactMatch(objectExactMatch11, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "Challenges_btn");
		this._challengesIconTexture = Util.GetObjectExactMatch(objectExactMatch12, "Background").GetComponent<UITexture>();
		NGUITools.SetActive(objectExactMatch9, false);
		this.InitFlag("Cars_btn", "SaleBanner", Tuning.Instance.GarageShowCarSaleFlag);
		this.InitFlag("Cars_btn", "NewBanner", !Tuning.Instance.GarageShowCarSaleFlag && Tuning.Instance.GarageShowNewCarFlag);
		this.InitFlag("Gacha_btn", "SaleBanner", Tuning.Instance.GarageShowGachaSaleFlag);
		this.InitFlag("Parts_btn", "SaleBanner", Tuning.Instance.GarageShowPUSaleFlag);
		this.InitFlag("Style_btn", "SaleBanner", Tuning.Instance.GarageShowVUSaleFlag);
		if (!Setup.Instance.loginListener.JustLoggedIn && !GarageUI._initialLoad && TutorialManager.Instance.IsTutorialCompleted() && !FlashSaleManager.Instance.ActiveSale.IsActive)
		{
			this._shouldGoToMap = true;
		}
		this.SetTournmentIcon();
		RaceWarsManager.Instance.Refresh();
		if (TutorialManager.Instance.IsTutorialCompleted() && !UnlocksManager.Instance.IsUnlocked("hol_dec"))
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-1444774063));
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-1444774062));
			UnlocksManager.Instance.Unlock("hol_dec");
		}
		if (Device.MobilePlatform != "amazonapp")
		{
			PlayGamesPlatform.Instance.RegisterRevokeCallback(new global::System.Action(this.OnGooglePlayRevokePermissions));
		}
		OpenXManager.Instance.UserLevel = Profile.Instance.Level;
		OpenXManager.Instance.TutorialComplete = TutorialManager.Instance.IsTutorialCompleted();
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"Setting OpenX Level and Tutorial Complete to = ",
			OpenXManager.Instance.UserLevel,
			", ",
			OpenXManager.Instance.TutorialComplete
		}), new object[0]);
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x00072798 File Offset: 0x00070998
	private void InitFlag(string buttonName, string flagName, bool show)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, buttonName);
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, flagName);
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, show);
			}
		}
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x000727DC File Offset: 0x000709DC
	private void Start()
	{
		if (!Tuning.Instance.ToggleWebViewButtons)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Prize_btn");
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Tournment_btn");
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			this.trayMenuDeltaY = 320f;
		}
		if (GarageUI._initialLoad)
		{
			base.StartCoroutine(this.OpenTrayOnFirstLoad());
		}
		this._raceWarsTimerObj = Util.GetObjectExactMatch(base.gameObject, "RaceWarsChallengeTimer");
		Profile.Instance.GrantAllCachedRewards();
		RaceManager.Instance.IsOnlineOpponent = false;
		ScreenManager.Instance.BroadcastMessage("ShowBackButton", false, SendMessageOptions.DontRequireReceiver);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Options_btn");
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnOptionsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Parts_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnPartsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Style_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnStyleClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Cars_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnCarsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._nextBtn = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		this._nextBtn.onButtonClick += this.OnNextClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Cars_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnCarsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnGachaClicked;
		this._gachaArrow = gameObject.GetComponent<UITutorialArrow>();
		gameObject = Util.GetObjectExactMatch(base.gameObject, "DailyGoal_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnDailyGoalClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TrialPay_btn");
		if (this.ShouldShowTrialPay())
		{
			if (CheckForSale.SaleOn())
			{
				AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.SHOW_SALE_ON], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
			}
			else
			{
				AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.SHOW], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
			}
		}
		else
		{
			AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.HIDE], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
		}
		if (Device.MobilePlatform != "amazonapp")
		{
			gameObject = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_btn");
			uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
			uibuttonTextureOnClick.onButtonClick += this.OnGameCenterClicked;
			NGUITools.SetActive(gameObject, true);
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		NGUITools.SetActive(gameObject, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Achievements_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnAchievementClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Leaderboards_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnLeaderboardClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Challenges_btn");
		NGUITools.SetActive(gameObject, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			NGUITools.SetActive(gameObject, false);
		}
		this._badgeObj = Util.GetObjectExactMatch(base.gameObject, "badge");
		NGUITools.SetActive(this._badgeObj, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnTrayMenuClicked;
		MapManager.Instance.ShowMap(false);
		if (Hub.Instance.LoginManager.LoginState == LoginState.Disconnected)
		{
			Setup.Instance.Login(false);
		}
		else if (!Hub.Instance.LoginManager.LocalUser.HasName && Profile.Instance.LastCompletedTutorialId >= 17)
		{
			Hub.Instance.LoginManager.ChangeName();
		}
		global::EB.Debug.Log("isActive = " + base.gameObject.activeSelf, new object[0]);
		base.StartCoroutine(this.CheckUpgrades());
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageStart", typeof(SequenceEvent_GameEvent));
		UserGuideManager.Instance.StartGuideInGarage();
		this.LoadMiscTextures();
		string text = "ui_gacha/Gacha_Box_3";
		this.texturesLoaded.Add(text);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGachaTextureLoaded));
		if (this.ShouldShowChartboost())
		{
			OpenXManager.Instance.ShowInterstitial();
		}
		if (RaceWarsManager.Instance.ShouldDisplayInfoTab())
		{
			if (RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
			{
				NGUITools.SetActive(this._raceWarsTimerObj, true);
			}
			else
			{
				NGUITools.SetActive(this._raceWarsTimerObj, false);
			}
		}
		else
		{
			NGUITools.SetActive(this._raceWarsTimerObj, false);
		}
		GarageUI._initialLoad = false;
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x00072D50 File Offset: 0x00070F50
	private void OnApplicationFocus()
	{
		this.DoTournamentRefresh();
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x00072D58 File Offset: 0x00070F58
	private void OnWebViewClosed()
	{
		this.DoTournamentRefresh();
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x00072D60 File Offset: 0x00070F60
	private void DoTournamentRefresh()
	{
		TournamentManager.Instance.Fetch(true, SafeAction.Wrap(this, delegate
		{
			this.OnTournamentFetch();
			this.SetTrayNotifications();
		}));
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x00072D80 File Offset: 0x00070F80
	private void Update()
	{
		this.ManageRWChallengeTimeOut();
		if (this._nextBtn != null)
		{
			BoxCollider componentInChildren = this._nextBtn.gameObject.GetComponentInChildren<BoxCollider>();
			if (componentInChildren != null && componentInChildren.enabled && FastGamepad.ActivateButtonPressed() && ScreenManager.Instance.GetActivePopup() == null && ScreenManager.Instance.GetActiveScreen() == base.gameObject)
			{
				this.OnNextClicked(base.gameObject);
			}
		}
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x00072E14 File Offset: 0x00071014
	private bool CheckForClassComplete()
	{
		string justFinishedRaceId = Profile.Instance.JustFinishedRaceId;
		if (justFinishedRaceId == null || justFinishedRaceId == string.Empty)
		{
			return false;
		}
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(justFinishedRaceId);
		if (raceMode != RaceDB.RACE_MODE.STORY)
		{
			return false;
		}
		string mapId = MapManager.GetMapId(RaceDB.GetClass(justFinishedRaceId), raceMode, RaceDB.RACE_TYPE.DRAG);
		bool flag = Profile.Instance.IsRaceWon(justFinishedRaceId);
		int raceIndex = MapManager.Instance.GetRaceIndex(justFinishedRaceId);
		int mapRaceCount = MapManager.Instance.GetMapRaceCount(mapId);
		return mapRaceCount > 1 && flag && raceIndex >= mapRaceCount - 1;
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x00072EAC File Offset: 0x000710AC
	private bool CheckForRacewarsFTE()
	{
		return RaceWarsManager.Instance.RaceWarsOn && !RaceWarsManager.Instance.CompletedFTE && RaceWarsManager.Instance.RuningLastTutorial;
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x00072EE4 File Offset: 0x000710E4
	private void ManageRWChallengeTimeOut()
	{
		if (!Tuning.Instance.RaceWarsToggle || !RaceWarsManager.Instance.RaceWarsOn || ScreenManager.Instance.PopupOpen)
		{
			return;
		}
		if ((float)RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() < 0f && !RaceWarsTimeExpiredPopupUI._timeoutOpen && RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
		{
			RaceWarsTimeExpiredPopupUI._timeoutOpen = true;
			ScreenManager.Instance.OpenPopup("RaceWarsTimeExpiredPopupUI", true);
			NGUITools.SetActive(this._raceWarsTimerObj, false);
		}
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x00072F7C File Offset: 0x0007117C
	private void LoadMiscTextures()
	{
		string text = ((TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.isTestTrackEvent) ? "ui_misc/tournament_icon" : "ui_misc/test_track_banner_icon");
		string text2 = "ui_misc/prize_icon";
		string text3 = "ui_misc/message_icon";
		string text4 = "ui_misc/motd_icon";
		string text5 = "ui_misc/tray_icon";
		string text6 = "ui_misc/daily_login_reward_icon";
		string text7 = string.Empty;
		string text8 = "ui_misc/gc_leaderboards";
		string text9 = "ui_misc/gc_achievements";
		string text10 = "ui_misc/daily_goals_icon";
		string text11 = "ui_misc/daily_goals_icon_completed";
		this.texturesLoaded.Add(text);
		this.texturesLoaded.Add(text2);
		this.texturesLoaded.Add(text3);
		this.texturesLoaded.Add(text4);
		this.texturesLoaded.Add(text6);
		this.texturesLoaded.Add(text5);
		this.texturesLoaded.Add(text9);
		this.texturesLoaded.Add(text8);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTournamentIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnPrizeIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text3, this, new global::EB.Action<Texture2D>(this.OnMessageIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnMessageOfTheDayTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text6, this, new global::EB.Action<Texture2D>(this.OnLoginRewardTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text5, this, new global::EB.Action<Texture2D>(this.OnTrayMenuTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text8, this, new global::EB.Action<Texture2D>(this.OnLeaderboardsTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text9, this, new global::EB.Action<Texture2D>(this.OnAchievementsTextureLoaded));
		text7 = ((!PlayGamesPlatform.Instance.IsAuthenticated()) ? "ui_misc/googleplus_icon" : "ui_misc/googleplay_icon");
		this.texturesLoaded.Add(text7);
		TexturePoolManager.Instance.LoadTexture(text7, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
		if (global::ObjectivesManager.Instance.AllObjectivesComplete())
		{
			this.texturesLoaded.Add(text11);
			TexturePoolManager.Instance.LoadTexture(text11, this, new global::EB.Action<Texture2D>(this.OnDailyGoalTextureLoaded));
		}
		else
		{
			this.texturesLoaded.Add(text10);
			TexturePoolManager.Instance.LoadTexture(text10, this, new global::EB.Action<Texture2D>(this.OnDailyGoalTextureLoaded));
		}
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x000731D4 File Offset: 0x000713D4
	private void OnTournamentIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent)
			{
				this._tournamentIconTexture.gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
				this._tournamentIconTexture.gameObject.transform.localScale = new Vector3(52f, 52f, 1f);
			}
			this._tournamentIconTexture.mainTexture = texture;
		}
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x00073274 File Offset: 0x00071474
	private void OnPrizeIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._prizeIconTexture.mainTexture = texture;
			this._prizeIconTexture.transform.localScale = new Vector3(112f, 112f, 1f);
		}
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x000732C0 File Offset: 0x000714C0
	private void OnMessageIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._messageIconTexture.mainTexture = texture;
			this._messageIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x000732E8 File Offset: 0x000714E8
	private void OnMessageOfTheDayTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._motdIconTexture.mainTexture = texture;
			this._motdIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x00073310 File Offset: 0x00071510
	private void OnLoginRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._loginRewardIconTexture.mainTexture = texture;
			this._loginRewardIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x00073338 File Offset: 0x00071538
	private void OnTrayMenuTextureLoaded(Texture2D texture)
	{
		this._trayMenuIconTexture.mainTexture = texture;
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x00073348 File Offset: 0x00071548
	private void OnGamecenterTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gamecenterIconTexture.mainTexture = texture;
			this._gamecenterIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x00073370 File Offset: 0x00071570
	private void OnLeaderboardsTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._leaderboardsIconTexture.mainTexture = texture;
			this._leaderboardsIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x00073398 File Offset: 0x00071598
	private void OnAchievementsTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._achievementsIconTexture.mainTexture = texture;
			this._achievementsIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x000733C0 File Offset: 0x000715C0
	private void OnChallengesTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._challengesIconTexture.mainTexture = texture;
			this._challengesIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x000733E8 File Offset: 0x000715E8
	private void OnGachaTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaIconTexture.mainTexture = texture;
		}
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x00073404 File Offset: 0x00071604
	private void OnDailyGoalTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._dailyGoalTexture.mainTexture = texture;
			this._dailyGoalTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x0007342C File Offset: 0x0007162C
	private void OnOpenScreen()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false, SendMessageOptions.DontRequireReceiver);
		base.gameObject.BroadcastMessage("Init");
		global::EB.Debug.Log("isActive = " + base.gameObject.activeSelf, new object[0]);
		if (OnlineRaceManager.Instance.ShouldDisplayWhileAwayRewardScreen())
		{
			ScreenManager.Instance.QueuePopup("OnlineRaceWhileAwayUI", true, null);
		}
		else
		{
			OnlineRaceManager.Instance.SetWhileAwayRewardScreenDisplayed();
		}
		this.UpdateDailyGoalBadge();
		GameCenterChallengeManager.Instance.RefreshReceivedChallenges();
		GameCenterChallengeManager.Instance.GameCenterChallengeDisplayUI();
		if (this._shouldGoToMap)
		{
			this._shouldGoToMap = false;
			if (UserGuideManager.Instance.ShouldStayInGarage || this.CheckForRacewarsFTE() || this.CheckForClassComplete())
			{
				this.OnGarageReady();
				ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
			}
			else
			{
				this.OnNextClicked(base.gameObject);
			}
		}
		else
		{
			if (!this.CheckForRacewarsFTE() && TutorialManager.Instance.IsTutorialCompleted() && ((GarageUI._initialLoad && global::ObjectivesManager.Instance.Objectives.Count > 0) || global::ObjectivesManager.Instance.AnyObjectiveComplete(true)))
			{
				this._shouldShowObjectives = true;
			}
			this.SetupMOTDButton();
			this.OnGarageReady();
		}
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x000735A0 File Offset: 0x000717A0
	private IEnumerator CheckUpgrades()
	{
		for (;;)
		{
			bool noPopupOpen = ScreenManager.Instance.GetActivePopup() == null;
			if (noPopupOpen)
			{
				Profile.Instance.Recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x000735BC File Offset: 0x000717BC
	private void OnNextClicked(GameObject caller)
	{
		if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters("ID_UI_UNLOCK_REQUIRED_TITLE", "ID_UI_UNLOCK_REQUIRED_BODY", PopupScript.POPUP_TYPE.OK, "ID_UI_COMMON_OK", string.Empty, null);
			}
		}
		else
		{
			ScreenManager.Instance.OpenScreen("MapUI", false);
			UICameraController.Instance.SendMessage("NextSelected");
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageNextClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x0007367C File Offset: 0x0007187C
	private bool ShouldOpenAndroidRewardScreen()
	{
		return false;
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00073680 File Offset: 0x00071880
	private void OnBackClicked()
	{
		ScreenManager.Instance.OpenPopup("BackConfirmationUI", true);
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x00073694 File Offset: 0x00071894
	private void OnCameraClicked()
	{
		ScreenManager.Instance.OpenScreen("CameraUI", false);
		UICameraController.Instance.SelectionMade("CAMERA");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x000736D8 File Offset: 0x000718D8
	private void OnFBClicked()
	{
		if (!Hub.Instance.FacebookManager.IsLoggedIn)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			Hub.Instance.LoginManager.LoginFacebook();
		}
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x00073720 File Offset: 0x00071920
	private void OnStyleClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("VisualUpgradeUI", false);
		UICameraController.Instance.SelectionMade("VISUAL");
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnStyleClicked", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0007378C File Offset: 0x0007198C
	private void OnPartsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		UICameraController.Instance.SelectionMade("PERFORMANCE");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGaragePartsClicked", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x000737E8 File Offset: 0x000719E8
	private void OnCarsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("MyCarsUI", false);
		UICameraController.Instance.SelectionMade("MY_CARS");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x0007382C File Offset: 0x00071A2C
	private void OnGachaClicked(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(null, "OnGachaClicked", typeof(SequenceEvent_GameEvent));
		bool flag = true;
		if (this._gachaArrow != null && this._gachaArrow.isArrowActive)
		{
			flag = false;
		}
		if (flag)
		{
			ScreenManager.Instance.OpenScreen("NewGachaUI", false);
		}
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x000738A0 File Offset: 0x00071AA0
	private void OnDailyGoalClicked(GameObject caller)
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("DailyGoalUI", true);
		gameObject.GetComponent<DailyGoalUI>().OnClose = new global::EB.Action(this.UpdateDailyGoalBadge);
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x000738D8 File Offset: 0x00071AD8
	private void OnMotdClicked(GameObject caller)
	{
		global::EB.Debug.LogWarning("OnMotdClicked", new object[0]);
		ScreenManager.Instance.OpenPopup("MotdPopupUI", true);
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x000738FC File Offset: 0x00071AFC
	private void OnTrialPayClicked(GameObject caller)
	{
		string text = "TrialPay_Android";
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.WalletManager.GetOfferUrl(text, SafeAction.Wrap<string, string>(this, delegate(string err, string url)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (!string.IsNullOrEmpty(url))
			{
				Application.OpenURL(url);
			}
		}));
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x00073958 File Offset: 0x00071B58
	private void OnOptionsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("OptionsUI", false);
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x0007398C File Offset: 0x00071B8C
	private void OnTrayMenuClicked(GameObject caller)
	{
		this._trayMenuOpen = !this._trayMenuOpen;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Tray_menu");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_arrow");
		float num = this.trayMenuDeltaY;
		if (objectExactMatch != null)
		{
			LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch);
			if (!lerpAnimation.IsAnimating())
			{
				lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
				lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
				lerpAnimation.BeginAnimation();
			}
		}
		if (objectExactMatch2 != null)
		{
			LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch2);
			if (!lerpRotationAnimation.IsAnimating())
			{
				lerpRotationAnimation.startPoint = objectExactMatch2.transform.eulerAngles;
				lerpRotationAnimation.endPoint = objectExactMatch2.transform.eulerAngles - new Vector3(0f, 0f, 180f);
				lerpRotationAnimation.BeginAnimation();
			}
		}
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x00073A88 File Offset: 0x00071C88
	private void OnControlsClicked()
	{
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("ControlsUI", true);
		}
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x00073ACC File Offset: 0x00071CCC
	private void OnGameCenterClicked(GameObject caller)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_options");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		float num = this.gameCenterDeltaY_Android;
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			PlayGamesPlatform.Instance.Authenticate(delegate(bool success)
			{
				ScreenManager.Instance.HideBlockingOperationUI();
				if (success)
				{
					this.OnGpgConnected();
					this.OnGameCenterClicked(base.gameObject);
				}
			});
			return;
		}
		if (objectExactMatch != null)
		{
			LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch);
			if (!lerpAnimation.IsAnimating())
			{
				lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
				lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
				lerpAnimation.BeginAnimation();
			}
		}
		if (objectExactMatch2 != null)
		{
			LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch2);
			if (!lerpRotationAnimation.IsAnimating())
			{
				lerpRotationAnimation.startPoint = objectExactMatch2.transform.eulerAngles;
				lerpRotationAnimation.endPoint = objectExactMatch2.transform.eulerAngles - new Vector3(0f, 0f, 180f);
				lerpRotationAnimation.BeginAnimation();
			}
		}
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x00073BFC File Offset: 0x00071DFC
	private void OnGooglePlayRevokePermissions()
	{
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			global::EB.Debug.LogWarning("Google Play Games is not authenticated!", new object[0]);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
			NGUITools.SetActive(objectExactMatch, false);
			string text = "ui_misc/googleplus_icon";
			if (!this.texturesLoaded.Contains(text))
			{
				this.texturesLoaded.Add(text);
			}
			TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_options");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
			float num = this.gameCenterDeltaY_Android;
			if (objectExactMatch2 != null)
			{
				LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch2);
				if (!lerpAnimation.IsAnimating())
				{
					lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
					lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
					lerpAnimation.BeginAnimation();
				}
			}
			if (objectExactMatch3 != null)
			{
				LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch3);
				if (!lerpRotationAnimation.IsAnimating())
				{
					lerpRotationAnimation.startPoint = objectExactMatch3.transform.eulerAngles;
					lerpRotationAnimation.endPoint = objectExactMatch3.transform.eulerAngles - new Vector3(0f, 0f, 180f);
					lerpRotationAnimation.BeginAnimation();
				}
			}
		}
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x00073D6C File Offset: 0x00071F6C
	private void OnGpgConnected()
	{
		string text = "ui_misc/googleplay_icon";
		if (!this.texturesLoaded.Contains(text))
		{
			this.texturesLoaded.Add(text);
		}
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, true);
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x00073DD8 File Offset: 0x00071FD8
	private void OnAchievementClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.ShowAchievementsUI();
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x00073DEC File Offset: 0x00071FEC
	private void OnChallengeClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.DisplayGcChallengeUI();
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x00073E00 File Offset: 0x00072000
	private void OnLeaderboardClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.ShowLeaderboardUI();
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x00073E14 File Offset: 0x00072014
	private void SetupMOTDButton()
	{
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			this._motdIconTexture.gameObject.collider.enabled = false;
			this._motdIconTexture.alpha = 0.3f;
			return;
		}
		if (Hub.Instance.MOTDManager.Templates.Count == 0)
		{
			this._motdIconTexture.gameObject.collider.enabled = false;
			this._motdIconTexture.alpha = 0.3f;
		}
		GameObject gameObject = GameObject.Find("GoalProgressPanelUI");
		if (gameObject != null)
		{
			gameObject.GetComponent<GoalProgressPanel>().ShowProgress();
		}
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00073EB8 File Offset: 0x000720B8
	private void OnGarageReady()
	{
		global::EB.Debug.Log("Daily reward not shown, firing OnGarageReady", new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageReady", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x00073EF0 File Offset: 0x000720F0
	private bool WillShowNewTournamentPopup()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return false;
		}
		int num = latest.ends - global::EB.Time.Now;
		return num > 0 && latest.SeenStatus == TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.NOT_SEEN;
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x00073F34 File Offset: 0x00072134
	private GarageUI.TOURNAMENT_STATUS GetTournamentStatus()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return GarageUI.TOURNAMENT_STATUS.NONE;
		}
		int num = latest.ends - global::EB.Time.Now;
		if (num > 0)
		{
			return GarageUI.TOURNAMENT_STATUS.LIVE;
		}
		if (!latest.ended)
		{
			return GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS;
		}
		if (latest.rank == -1)
		{
			return GarageUI.TOURNAMENT_STATUS.ENDED;
		}
		return GarageUI.TOURNAMENT_STATUS.ENDED;
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x00073F88 File Offset: 0x00072188
	private void UpdateDailyGoalBadge()
	{
		int num = global::ObjectivesManager.Instance.GetCompletedCount() - Profile.Instance.NewGoalsCompleted;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DailyGoal_badge");
		UIPanel component = objectExactMatch.GetComponent<UIPanel>();
		UILabel component2 = Util.GetObjectExactMatch(objectExactMatch, "label_circle").GetComponent<UILabel>();
		component2.text = num.ToString();
		component.alpha = ((num <= 0) ? 0f : 1f);
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x00074000 File Offset: 0x00072200
	private void UpdateTournamentCounter()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest != null)
		{
			int num = Mathf.Max(0, latest.ends - global::EB.Time.Now);
			this._tournamentDescLabel.text = Localizer.FormatTime(num, true);
		}
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00074044 File Offset: 0x00072244
	private GarageUI.MESSAGE_STATUS GetMessageStatus()
	{
		if (TournamentManager.Instance.MessageCount > 0)
		{
			return GarageUI.MESSAGE_STATUS.MESSAGE;
		}
		return GarageUI.MESSAGE_STATUS.NONE;
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x0007405C File Offset: 0x0007225C
	private void SetPrizeIcon()
	{
		int prizeDisplayCount = 0;
		int unclaimedPrizes = 0;
		int unseenTickets = 0;
		GarageUI.PRIZE_STATUS status = GarageUI.PRIZE_STATUS.NONE;
		this._forceUpdate = true;
		this.PrizesManager.Refresh(SafeAction.Wrap<bool>(this, delegate(bool prizes)
		{
			foreach (PrizeBox prizeBox in this.PrizesManager.Prizes)
			{
				foreach (RedeemerItem redeemerItem in prizeBox.Items)
				{
					if (redeemerItem.Data == "raffle_ticket" && Profile.Instance.LastPrizeCheckTime < prizeBox.Received)
					{
						unseenTickets++;
					}
					else if (prizeBox.Claimed == -1)
					{
						unclaimedPrizes++;
					}
				}
			}
			prizeDisplayCount = unclaimedPrizes + unseenTickets;
			if (prizeDisplayCount > 0)
			{
				status = GarageUI.PRIZE_STATUS.PRIZE;
			}
			if (status == GarageUI.PRIZE_STATUS.PRIZE)
			{
				this._prizeBadge.Notifications = prizeDisplayCount;
				this._prizeIconTexture.alpha = 1f;
				this._prizeIconTexture.gameObject.collider.enabled = true;
			}
			else
			{
				this._prizeBadge.Notifications = 0;
				this._prizeIconTexture.alpha = 0.3f;
				this._prizeIconTexture.gameObject.collider.enabled = false;
			}
			this.SetMessageIcon();
			this.SetTrayNotifications();
		}));
		this._forceUpdate = false;
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x000740C0 File Offset: 0x000722C0
	private void SetMessageIcon()
	{
		GarageUI.MESSAGE_STATUS messageStatus = this.GetMessageStatus();
		this._messageBadge.Notifications = TournamentManager.Instance.MessageCount;
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x000740EC File Offset: 0x000722EC
	private void SetTournmentIcon()
	{
		TournamentManager.Instance.Fetch(this._forceUpdate, SafeAction.Wrap(this, new global::EB.Action(this.OnTournamentFetch)));
		this._forceUpdate = false;
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x00074118 File Offset: 0x00072318
	private void OnTournamentFetch()
	{
		Coroutines.ClearInterval(GarageUI._tournamentUpdate);
		GarageUI.TOURNAMENT_STATUS tournamentStatus = this.GetTournamentStatus();
		if (GarageUI._tournmentStatus != tournamentStatus)
		{
			GarageUI._tournmentStatus = tournamentStatus;
			switch (GarageUI._tournmentStatus)
			{
			case GarageUI.TOURNAMENT_STATUS.NONE:
				this._tournmentBadge.Notifications = 0;
				this._tournamentIconTexture.gameObject.collider.enabled = false;
				this._tournamentIconTexture.alpha = 0.3f;
				break;
			case GarageUI.TOURNAMENT_STATUS.LIVE:
				this._tournmentBadge.Notifications = 1;
				this._tournamentIconTexture.gameObject.collider.enabled = true;
				this._tournamentIconTexture.alpha = 1f;
				break;
			case GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS:
				this._tournmentBadge.Notifications = 1;
				this._tournamentIconTexture.gameObject.collider.enabled = true;
				this._tournamentIconTexture.alpha = 1f;
				break;
			case GarageUI.TOURNAMENT_STATUS.ENDED:
				this._tournmentBadge.Notifications = 0;
				this._tournamentIconTexture.gameObject.collider.enabled = true;
				this._tournamentIconTexture.alpha = 1f;
				break;
			}
		}
		this.SetPrizeIcon();
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x0007424C File Offset: 0x0007244C
	private void OnTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, false);
		this._tournmentBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x00074288 File Offset: 0x00072488
	private void OnPrizeTabClicked(GameObject caller)
	{
		Profile.Instance.SetLastPrizeCheckTimeNow();
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.Prizes, false);
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x000742BC File Offset: 0x000724BC
	private void OnMessageTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.Messages, false);
		this._messageBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x000742F8 File Offset: 0x000724F8
	private void OnDailyRewardTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.Instance.OpenPopup("DailyRewardUI", true);
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x0007432C File Offset: 0x0007252C
	private void OnRaceWarsChallengeClosed()
	{
		NGUITools.SetActive(this._raceWarsTimerObj, true);
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x0007433C File Offset: 0x0007253C
	private void ReleaseTexture()
	{
		foreach (string text in this.texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x000743A8 File Offset: 0x000725A8
	private void OnDestroy()
	{
		Coroutines.ClearInterval(GarageUI._tournamentUpdate);
		this.ReleaseTexture();
		if (Device.MobilePlatform != "amazonapp")
		{
			PlayGamesPlatform.Instance.UnregisterRevokeCallback();
		}
		OpenXManager.Instance.CreateInterstitial(Tuning.Instance.OpenXHostNameAndroid, Tuning.Instance.OpenXAdIdAndroidLandscape, Tuning.Instance.OpenXAdIdAndroidLandscape, 0.6f, ClosePosition.SCREEN_TOP_RIGHT);
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x00074414 File Offset: 0x00072614
	private void UpdateMessageBadge()
	{
		int num = GameCenterChallengeManager.Instance.ActiveChallengeData.Count;
		if (num > 0)
		{
			NGUITools.SetActive(this._badgeObj, true);
			num = Mathf.Min(99, num);
			UIUtils.SetLabelContents(this._badgeObj, "label_circle", num.ToString());
		}
		else
		{
			NGUITools.SetActive(this._badgeObj, false);
		}
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x00074478 File Offset: 0x00072678
	private void OnInboxClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("GameCenterChallengeActiveChallengesUI", true);
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x0007448C File Offset: 0x0007268C
	private bool ShouldShowTrialPay()
	{
		return (Tuning.Instance.EnableTrialPay && this.TrialPayCheckRevenue() && this.TrialPayCheckCohortDate() && this.TrialPayCheckCountry() && TutorialManager.Instance.IsTutorialCompleted()) || GarageUI.debugForceShowTrialPay;
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x000744E8 File Offset: 0x000726E8
	private void ShowControls()
	{
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("ControlsUI", true);
		}
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x0007452C File Offset: 0x0007272C
	private bool TrialPayCheckRevenue()
	{
		return Hub.Instance.LoginManager.LocalUser.Revenue == 0;
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x00074550 File Offset: 0x00072750
	private bool TrialPayCheckCountry()
	{
		string text = global::EB.Version.GetCountry().ToString().ToLower();
		char[] array = new char[] { ',' };
		string[] array2 = Tuning.Instance.TrialPayCountries.Split(array, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text2 in array2)
		{
			if (text2.ToLower().Equals("all") || text2.ToLower().Equals(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x000745DC File Offset: 0x000727DC
	private bool TrialPayCheckCohortDate()
	{
		return global::EB.Time.Now - Hub.Instance.LoginManager.LocalUser.CohortDate > Tuning.Instance.TrialPayTime;
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x00074610 File Offset: 0x00072810
	private bool ShouldShowChartboost()
	{
		return Tuning.Instance.EnableChartboost && !GarageUI._initialLoad && TutorialManager.Instance.IsTutorialCompleted();
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x00074644 File Offset: 0x00072844
	private void SetTrayNotifications()
	{
		this._mainTrayBadge.Notifications = this._messageBadge.Notifications;
		if (Tuning.Instance.ToggleWebViewButtons)
		{
			this._mainTrayBadge.Notifications += this._prizeBadge.Notifications + this._tournmentBadge.Notifications;
		}
		NGUITools.SetActive(this._mainTrayBadge.gameObject, this._mainTrayBadge.Notifications > 0);
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x000746C0 File Offset: 0x000728C0
	private IEnumerator OpenTrayOnFirstLoad()
	{
		this.OnTrayMenuClicked(base.gameObject);
		yield return new WaitForSeconds(Tuning.Instance.GarageTrayOpenSeconds);
		if (this._trayMenuOpen)
		{
			this.OnTrayMenuClicked(base.gameObject);
		}
		yield break;
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x000746DC File Offset: 0x000728DC
	private void EnableGlow(GameObject parent)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(parent, "glow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, true);
		}
		base.StartCoroutine(this.DisableAfterSeconds(objectExactMatch, 1f));
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x0007471C File Offset: 0x0007291C
	private IEnumerator DisableAfterSeconds(GameObject aGameObject, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (aGameObject != null)
		{
			NGUITools.SetActive(aGameObject, false);
		}
		yield break;
	}

	// Token: 0x040012B9 RID: 4793
	private const int HOLIDAY_HOOD_DECAL_HASH = -1444774063;

	// Token: 0x040012BA RID: 4794
	private const int HOLIDAY_BODY_DECAL_HASH = -1444774062;

	// Token: 0x040012BB RID: 4795
	private Dictionary<GarageUI.TOURNAMENT_STATUS, Vector3> _tournamentTabLocations = new Dictionary<GarageUI.TOURNAMENT_STATUS, Vector3>
	{
		{
			GarageUI.TOURNAMENT_STATUS.NONE,
			new Vector3(210f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.LIVE,
			new Vector3(-35f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS,
			new Vector3(-156f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.ENDED,
			new Vector3(70f, 36f, 0f)
		}
	};

	// Token: 0x040012BC RID: 4796
	private GameObject _tournamentSliderGameObj;

	// Token: 0x040012BD RID: 4797
	private GameObject _tournamentTabGameObj;

	// Token: 0x040012BE RID: 4798
	private GameObject _trialSliderGameObj;

	// Token: 0x040012BF RID: 4799
	private UIButton _tournamentButton;

	// Token: 0x040012C0 RID: 4800
	private UITexture _tournamentBgTexture;

	// Token: 0x040012C1 RID: 4801
	private UITexture _tournamentIconTexture;

	// Token: 0x040012C2 RID: 4802
	private UILabel _tournamentTitleLabel;

	// Token: 0x040012C3 RID: 4803
	private UILabel _tournamentDescLabel;

	// Token: 0x040012C4 RID: 4804
	private Dictionary<GarageUI.PRIZE_STATUS, Vector3> _prizeTabLocations = new Dictionary<GarageUI.PRIZE_STATUS, Vector3>
	{
		{
			GarageUI.PRIZE_STATUS.NONE,
			new Vector3(210f, 110f, 0f)
		},
		{
			GarageUI.PRIZE_STATUS.PRIZE,
			new Vector3(70f, 110f, 0f)
		}
	};

	// Token: 0x040012C5 RID: 4805
	private Dictionary<GarageUI.MESSAGE_STATUS, Vector3> _messageTabLocations = new Dictionary<GarageUI.MESSAGE_STATUS, Vector3>
	{
		{
			GarageUI.MESSAGE_STATUS.NONE,
			new Vector3(210f, 184f, 0f)
		},
		{
			GarageUI.MESSAGE_STATUS.MESSAGE,
			new Vector3(70f, 184f, 0f)
		}
	};

	// Token: 0x040012C6 RID: 4806
	private Dictionary<GarageUI.TRIAL_PLAY_STATUS, Vector3> _trialTabLocations = new Dictionary<GarageUI.TRIAL_PLAY_STATUS, Vector3>
	{
		{
			GarageUI.TRIAL_PLAY_STATUS.HIDE,
			new Vector3(220f, 0f, 0f)
		},
		{
			GarageUI.TRIAL_PLAY_STATUS.SHOW,
			new Vector3(-95f, 0f, 0f)
		},
		{
			GarageUI.TRIAL_PLAY_STATUS.SHOW_SALE_ON,
			new Vector3(-95f, -45f, 0f)
		}
	};

	// Token: 0x040012C7 RID: 4807
	private UIButton _prizeButton;

	// Token: 0x040012C8 RID: 4808
	private UITexture _prizeIconTexture;

	// Token: 0x040012C9 RID: 4809
	private UIButton _messageButton;

	// Token: 0x040012CA RID: 4810
	private UITexture _messageIconTexture;

	// Token: 0x040012CB RID: 4811
	private UITexture _motdIconTexture;

	// Token: 0x040012CC RID: 4812
	private UITexture _gamecenterIconTexture;

	// Token: 0x040012CD RID: 4813
	private UITexture _leaderboardsIconTexture;

	// Token: 0x040012CE RID: 4814
	private UITexture _achievementsIconTexture;

	// Token: 0x040012CF RID: 4815
	private UITexture _challengesIconTexture;

	// Token: 0x040012D0 RID: 4816
	private UITexture _gachaIconTexture;

	// Token: 0x040012D1 RID: 4817
	private UITexture _trayMenuIconTexture;

	// Token: 0x040012D2 RID: 4818
	private UITexture _dailyGoalTexture;

	// Token: 0x040012D3 RID: 4819
	private UIButton _loginRewardButton;

	// Token: 0x040012D4 RID: 4820
	private UITexture _loginRewardIconTexture;

	// Token: 0x040012D5 RID: 4821
	private GameObject _badgeObj;

	// Token: 0x040012D6 RID: 4822
	private GameObject _raceWarsInfoTab;

	// Token: 0x040012D7 RID: 4823
	private GameObject _raceWarsTimerObj;

	// Token: 0x040012D8 RID: 4824
	private UITutorialArrow _gachaArrow;

	// Token: 0x040012D9 RID: 4825
	private bool _trayMenuOpen;

	// Token: 0x040012DA RID: 4826
	private NotificationBadge _messageBadge;

	// Token: 0x040012DB RID: 4827
	private NotificationBadge _prizeBadge;

	// Token: 0x040012DC RID: 4828
	private NotificationBadge _tournmentBadge;

	// Token: 0x040012DD RID: 4829
	private NotificationBadge _mainTrayBadge;

	// Token: 0x040012DE RID: 4830
	private List<string> texturesLoaded = new List<string>();

	// Token: 0x040012DF RID: 4831
	private bool _motdOnDemand;

	// Token: 0x040012E0 RID: 4832
	public static bool debugForceShowTrialPay;

	// Token: 0x040012E1 RID: 4833
	private static bool _initialLoad = true;

	// Token: 0x040012E2 RID: 4834
	private bool _shouldGoToMap;

	// Token: 0x040012E3 RID: 4835
	private bool _shouldShowObjectives;

	// Token: 0x040012E4 RID: 4836
	private PrizesManager PrizesManager = Hub.Instance.PrizesManager;

	// Token: 0x040012E5 RID: 4837
	private static GarageUI.TOURNAMENT_STATUS _tournmentStatus;

	// Token: 0x040012E6 RID: 4838
	private float trayMenuDeltaY = 460f;

	// Token: 0x040012E7 RID: 4839
	public float gameCenterDeltaY_iOS = 290f;

	// Token: 0x040012E8 RID: 4840
	public float gameCenterDeltaY_Android = 220f;

	// Token: 0x040012E9 RID: 4841
	private UIButtonTextureOnClick _nextBtn;

	// Token: 0x040012EA RID: 4842
	private static object _tournamentUpdate;

	// Token: 0x040012EB RID: 4843
	private bool _forceUpdate;

	// Token: 0x020002A0 RID: 672
	public enum TOURNAMENT_STATUS
	{
		// Token: 0x040012EE RID: 4846
		NONE,
		// Token: 0x040012EF RID: 4847
		LIVE,
		// Token: 0x040012F0 RID: 4848
		CALCULATING_RESULTS,
		// Token: 0x040012F1 RID: 4849
		ENDED
	}

	// Token: 0x020002A1 RID: 673
	public enum PRIZE_STATUS
	{
		// Token: 0x040012F3 RID: 4851
		NONE,
		// Token: 0x040012F4 RID: 4852
		PRIZE
	}

	// Token: 0x020002A2 RID: 674
	public enum MESSAGE_STATUS
	{
		// Token: 0x040012F6 RID: 4854
		NONE,
		// Token: 0x040012F7 RID: 4855
		MESSAGE
	}

	// Token: 0x020002A3 RID: 675
	public enum TRIAL_PLAY_STATUS
	{
		// Token: 0x040012F9 RID: 4857
		HIDE,
		// Token: 0x040012FA RID: 4858
		SHOW,
		// Token: 0x040012FB RID: 4859
		SHOW_SALE_ON
	}
}
