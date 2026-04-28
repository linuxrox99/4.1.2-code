using System;
using System.Reflection;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000251 RID: 593
public class Tuning : MonoBehaviour
{
	// Token: 0x06001000 RID: 4096 RVA: 0x0005E7EC File Offset: 0x0005C9EC
	public Tuning()
	{
		float[] array = new float[4];
		array[0] = 0.6f;
		array[1] = 0.4f;
		array[2] = 0.1f;
		this.RWOpponentEasyChance = array;
		this.RWMinEBreakValues = new float[] { 0f, 0.09f, 0.18f, 0.27f, 0.36f, 0.45f, 0.54f };
		this.RWMaxEBreakValues = new float[] { 0.089f, 0.0179f, 0.269f, 0.359f, 0.449f, 0.539f, 0.625f };
		this.EventPointsPerTrack = new int[] { 1, 2, 3, 4, 5, 6 };
		this.EventPointsMultipliers = new float[] { 1f, 1.2f, 1.3f, 1.4f, 1.5f, 1.6f };
		this.UnlockMsgBlendSpeed = 1f;
		this.UnlockMsgHoldDuration = 3f;
		this.LockedPriceAlpha = 0.2f;
		this.LockedUpgradeIndex = 1000;
		this.ResultsWidth = 217;
		this.ResultsHeight = 110;
		this.CameraDistanceThreshold = 7f;
		this.ThresholdsForReallyWinning = 3f;
		this.CameraLerpSpeed = 1f;
		this.MapIconAlternateColor = Color.black;
		this.BossPinkSlipMapIconAlternateColor = new Color(0.86f, 0f, 0.1f, 1f);
		this.MapExtentBuffer = 50f;
		this.SonyDeviceKeyName = "SONY";
		this.SamsungDeviceKeyName = "SAMSUNG";
		this.SamsungGalaxyDeviceKeyName = "GT-I9500&SGH-I337&SCH-I545&SPH-L720&GT-I9505&SCH-I959&SCH-R970&SGH-M919&GT-I9502&SHV-E300L&SGH-M919V&SGH-N045&SCH-R970X&GT-I9508&SHV-E300K&SC-04E&GT-I9295&SCH-R343&SHV-E300S&TST_GalaxyJ&SHV-E330K&SHV-E330L&SGH-I537&GT-I9505T&SGH-I337M&GT-I9505X&SCH-R970C&SGH-M919N&GT-I9508C&SHV-E330S";
		this.OtherLevelsChannel = "30c60394576f31d1ceec657440e72e4a";
		this.OtherLevelsAuth = "50967739f3db116faf7d7094138b5298";
		this.WheelBlurSpeed = 15f;
		this.MinLoadingScreenTime = 2f;
		this.RaceXpMultiplier = 1f;
		this.LossXpMultiplier = 0.1f;
		this.CashBonusCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.SoftCurrencyCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.HardCurrencyCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.PUSoftCurCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.PUHardCurCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.PUSoftCurDiscPerCarClass0 = 1f;
		this.PUSoftCurDiscPerCarClass1 = 1f;
		this.PUSoftCurDiscPerCarClass2 = 1f;
		this.PUSoftCurDiscPerCarClass3 = 1f;
		this.PUSoftCurDiscPerCarClass4 = 1f;
		this.PUSoftCurDiscPerCarClass5 = 1f;
		this.PUHardCurDiscPerCarClass0 = 1f;
		this.PUHardCurDiscPerCarClass1 = 1f;
		this.PUHardCurDiscPerCarClass2 = 1f;
		this.PUHardCurDiscPerCarClass3 = 1f;
		this.PUHardCurDiscPerCarClass4 = 1f;
		this.PUHardCurDiscPerCarClass5 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel0 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel1 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel2 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel3 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel4 = 1f;
		this.PUHardCurDiscPerUpgradeLevel0 = 1f;
		this.PUHardCurDiscPerUpgradeLevel1 = 1f;
		this.PUHardCurDiscPerUpgradeLevel2 = 1f;
		this.PUHardCurDiscPerUpgradeLevel3 = 1f;
		this.PUHardCurDiscPerUpgradeLevel4 = 1f;
		this.ShowGachaInfoPopUp = true;
		this.GachaRedWarningTime = 7200f;
		this.GachaYellowWarningTime = 86400f;
		this.BeginnerSaleFreeCarName = "car_attribute_bmw_m3_e30";
		this.BeginnerSaleDuration = 259200;
		this.BeginnerSaleNotificationTime = 86400;
		this.bigarrow_uiAmplitude = 20f;
		this.bigarrow_uiSpeed = 1f;
		this.bigarrow_uiSquish = 1f;
		this.BossPinkSlipRaceTimeLimit = 300;
		this.GarageFrontWheelAngle = 20f;
		this.GarageTrayOpenSeconds = 5f;
		this.ToggleWebViewButtons = true;
		this.MaxClass = MapManager.Class.SIX;
		this.PROMO_TITLE = "ID_UI_MAP_TITLE_BLU_RAY_PRERELEASE";
		this.PROMO_DESCRIPTION = "ID_UI_MAP_DESC_BLU_RAY_PRERELEASE";
		this.PROMO_BUTTON = "ID_UI_MAP_BUTTON_BLU_RAY_PRERELEASE";
		this.PROMO_URL_APPLE = "https://itunes.apple.com/movie/fast-furious-6/id689633519?uo=4&at=10lbQP";
		this.PROMO_URL_GOOGLE = "https://play.google.com/store/search?q=fast+and+furious&c=movies";
		this.URL_MOVIES = "https://itunes.apple.com/WebObjects/MZStore.woa/wa/viewMultiRoom?cc=us&fcId=652146212";
		this.URL_MOVIES_INTERNATIONAL = "https://itunes.apple.com/WebObjects/MZStore.woa/wa/viewMultiRoom?cc=gb&fcId=430376974";
		this.URL_MOVIES_GOOGLE = "https://play.google.com/store/search?q=fast+and+furious&c=movies";
		this.URL_AMC = "http://www.amctheatres.com/movies/fast-furious-6?utm_campaign=fast_furious&utm_medium=banner&utm_source=partner&utm_content=universal";
		this.URL_AMC_GOOGLE = "http://www.amctheatres.com/movies/fast-furious-6?utm_campaign=fast_furious&utm_medium=banner&utm_source=partner&utm_content=universal";
		this.URL_SOUNDTRACK = "https://itunes.apple.com/us/album/rest-my-life-feat.-usher-david/id575411295";
		this.URL_SOUNDTRACK_GOOGLE = "https://play.google.com/store/music/album/Ludacris_Rest_Of_My_Life?id=B3r46m7gbz65255uqa2pefhxgoa&feature=nav_result";
		this.URL_TRAILER = "http://www.youtube.com/watch?feature=player_embedded&v=p1QgNF6J1h0";
		this.URL_TRAILER_GOOGLE = "http://www.youtube.com/watch?feature=player_embedded&v=p1QgNF6J1h0";
		this.URL_PRIVACY = "http://privacy-policy.truste.com/certified-policy/mobile/app/en/fastandfurious6.com/index.html";
		this.StartBonusPerfect = 75;
		this.StartBonusGreat = 25;
		this.ShiftBonusPerfect = 25;
		this.ShiftBonusGreat = 15;
		this.DriftBonusPerfect = 35;
		this.DriftBonusGreat = 20;
		this.DriftBonus90 = 25;
		this.DriftBonus180 = 50;
		this.SkillBonusCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.XpForSoftCurrencyMultiplier = 0.015f;
		this.XpForHardCurrencyMultiplier = 0.02f;
		this.SoftToHardCurrencyConversion = 0.02f;
		this.HardBonusXPMultiplier = 2f;
		this.RaceDifficultyThresholdEasy = -0.025f;
		this.RaceDifficultyThresholdMedium = 0.05f;
		this.RaceDifficultyThresholdHard = 0.125f;
		this.DifficultyThresholdEasy = "-0.2&-0.175&-0.15&-0.125&-0.1";
		this.DifficultyThresholdMedium = "0.025&0.02&0.015&0.01&0";
		this.DifficultyThresholdHard = "0.25&0.2&0.15&0.12&0.1";
		this.DailyRaceAIAddedQMileTime = 0.3f;
		this.RandomPlayerEngineUpgrade = 3;
		this.ToggleDuration = 0.2f;
		this.ToggleTermsOfServicesButton = true;
		this.SoundMaxRadius = 200f;
		this.MinAiEngineSoundModulation = 0.1f;
		this.MaxAiEngineSoundModulation = 0.4f;
		this.MinPlayerEngineSoundModulation = 1f;
		this.MaxPlayerEngineSoundModulation = 1f;
		this.MinCarSFXVolume = 0.1f;
		this.MaxCarSFXVolume = 1f;
		this.PiSuspensionUpgradeMultiplier = 1f;
		this.PiTireUpgradeMultiplier = 1f;
		this.RequiredStorySuspensionClass1 = "-1,-1,-1,-1,-1,-1,-1,-1,-1";
		this.RequiredStorySuspensionClass2 = "-1,-1,-1,-1,-1,-1,-1,-1,-1";
		this.RequiredStorySuspensionClass3 = "-1,-1,-1,-1,-1,-1,-1,-1,-1";
		this.RequiredStorySuspensionClass4 = "-1,-1,-1,-1,-1,-1,-1,-1,-1";
		this.RequiredStorySuspensionClass5 = "-1,-1,-1,-1,-1,-1,-1,-1,-1";
		this.UpgradeDeliveryStartIndex = 3;
		this.UpgradeDeliveryNowCost = 2;
		this.TimeIncrementClass1 = 600;
		this.TimeIncrementClass2 = 600;
		this.TimeIncrementClass3 = 600;
		this.TimeIncrementClass4 = 600;
		this.TimeIncrementClass5 = 600;
		this.TimeIncrementClass6 = 600;
		this.CostPerIncrementClass1 = 1;
		this.CostPerIncrementClass2 = 1;
		this.CostPerIncrementClass3 = 1;
		this.CostPerIncrementClass4 = 1;
		this.CostPerIncrementClass5 = 1;
		this.CostPerIncrementClass6 = 1;
		this.DeliveryCostLevel2 = 5;
		this.DeliveryCostLevel3 = 7;
		this.DeliveryCostLevel4 = 10;
		this.DeliveryCostLevel5 = 15;
		this.DeliveryTimes = new Tuning.DeliveryTimeInfo[]
		{
			new Tuning.DeliveryTimeInfo
			{
				Class = 1,
				DeliverySeconds = new int[] { 0, 900, 1800, 3600, 9000 }
			},
			new Tuning.DeliveryTimeInfo
			{
				Class = 2,
				DeliverySeconds = new int[] { 0, 900, 1800, 3600, 9000 }
			},
			new Tuning.DeliveryTimeInfo
			{
				Class = 3,
				DeliverySeconds = new int[] { 0, 900, 1800, 3600, 9000 }
			},
			new Tuning.DeliveryTimeInfo
			{
				Class = 4,
				DeliverySeconds = new int[] { 0, 900, 1800, 3600, 9000 }
			},
			new Tuning.DeliveryTimeInfo
			{
				Class = 5,
				DeliverySeconds = new int[] { 0, 900, 1800, 3600, 9000 }
			},
			new Tuning.DeliveryTimeInfo
			{
				Class = 6,
				DeliverySeconds = new int[] { 0, 900, 1800, 3600, 9000 }
			}
		};
		this.PopupSequenceData = new Tuning.IntroPopupSequenceData[]
		{
			new Tuning.IntroPopupSequenceData
			{
				PopupName = "MotdPopupUI",
				BGScreenName = "GarageUI",
				ShowOnce = true
			},
			new Tuning.IntroPopupSequenceData
			{
				ConditionClass = PopupSequenceManager.ConditionClassName.ShowDailyReward,
				PopupName = "DailyRewardUI",
				BGScreenName = "GarageUI",
				ShowOnce = true
			},
			new Tuning.IntroPopupSequenceData
			{
				ConditionClass = PopupSequenceManager.ConditionClassName.ShowTournament,
				PopupName = "WebViewPopupUI",
				BGScreenName = "GarageUI",
				ShowOnce = true
			},
			new Tuning.IntroPopupSequenceData
			{
				ConditionClass = PopupSequenceManager.ConditionClassName.ShowFlashSale,
				PopupName = "FlashSaleUI",
				BGScreenName = "GarageUI"
			},
			new Tuning.IntroPopupSequenceData
			{
				ConditionClass = PopupSequenceManager.ConditionClassName.ShowLevelUp,
				PopupName = "LevelUpUI",
				BGScreenName = "GarageUI"
			},
			new Tuning.IntroPopupSequenceData
			{
				ConditionClass = PopupSequenceManager.ConditionClassName.ShowKeyboardControlUI,
				PopupName = "KeyboardControlsUI",
				BGScreenName = "GarageUI"
			},
			new Tuning.IntroPopupSequenceData
			{
				ConditionClass = PopupSequenceManager.ConditionClassName.ShowControlUI,
				PopupName = "ControlsUI",
				BGScreenName = "GarageUI"
			}
		};
		this.SoftCurPrestigeXpRewardPerCarClass = new int[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.HardCurPrestigeXpRewardPerCarClass = new int[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.ForumUrl = "http://community.kabam.com/forums/forumdisplay.php?934-Fast-and-Furious-6-The-Game";
		this.AutoLaunchTime = 1f;
		this.PerfectLaunchBoostTorque = new float[] { 60f, 60f, 60f, 60f, 60f };
		this.PerfectLaunchBoostDuration = 2f;
		float[] array2 = new float[5];
		array2[0] = 0.9f;
		array2[1] = 0.7f;
		array2[2] = 0.4f;
		this.START_SHIFT_TIME_CONSTANTS = array2;
		float[] array3 = new float[5];
		array3[0] = 2.5f;
		array3[1] = 1f;
		array3[2] = 0.3f;
		this.TOTAL_SKIDDING_TIME = array3;
		this.CarsThatWheelie = "2012 DODGE CHALLENGER SRT8";
		this.Left_45_Player_Radius = -45f;
		this.Left_45_AI_Radius = -45f;
		this.Left_66_Player_Radius = -66f;
		this.Left_66_AI_Radius = -66f;
		this.Right_45_Player_Radius = 45f;
		this.Right_45_AI_Radius = 45f;
		this.Right_66_Player_Radius = 45f;
		this.Right_66_AI_Radius = 45f;
		this.Right_180_Player_Radius = 45f;
		this.Right_180_AI_Radius = 45f;
		this.DriftRequiredMinSpeed = 15f;
		this.DriftTimeSinceCompletionStage1 = 115f;
		this.DriftTimeSinceCompletionStage2 = 120f;
		this.DriftEBrakeMultiplierSpeedFactor = 0.05f;
		this.BaseBoostZoneWidth = 80f;
		this.DriftMissCornerPercentToBrake = 10f;
		this.DriftMissCornerPercentToBrake180 = 5f;
		this.DRIFT_90_MULTIPLIER = new float[] { 0.9f, 0.75f, 0.6f, 0.5f, 0.9f, 1.5f };
		this.DRIFT_180_MULTIPLIER = new float[] { 4f, 3f, 2.5f, 2f, 1f, 1.25f };
		this.PerfectDriftBoostTorque = new float[] { 60f, 60f, 60f, 60f, 60f };
		this.DifficultyNoviceShiftRPM = 1800f;
		this.DifficultyEasyShiftRPM = 1500f;
		this.DifficultyMediumShiftRPM = 1000f;
		this.DifficultyNoviceDrift = 75f;
		this.DifficultyEasyDrift = 85f;
		this.DifficultyMediumDrift = 92f;
		this.DifficultyHardDrift = 100f;
		this.FlipCarSuccessSpeedMultiplier = 0.75f;
		this.GachaHardXpRewardPerTable = new int[] { 50, 150, 300, 500 };
		this.GachaIconFadeTime = 0.4f;
		this.GachaAttractImageDisplayTime = 3f;
		this.GachaSpinAnimFastTickIcons = 1;
		this.GachaSpinAnimSlowingTickIcons = 9;
		this.GachaSpinFastTickTime = 0.025f;
		this.GachaSpinFadeTimeRatio = 0.5f;
		this.GachaSpinAnimSlowdownRatio = 1.5f;
		this.GachaSkipSpinAnimations = true;
		this.TestTrackPayoutBox_Class1 = string.Empty;
		this.TestTrackPayoutBox_Class2 = string.Empty;
		this.TestTrackPayoutBox_Class3 = string.Empty;
		this.TestTrackPayoutBox_Class4 = string.Empty;
		this.TestTrackPayoutBox_Class5 = string.Empty;
		this.TestTrackPayoutBox_Class6 = string.Empty;
		this.UserGuideAlwaysPromptUntilRaceId = "e_story_03";
		this.PremiumAccountDuration = 1209600;
		this.PremimumAccountOfferDuration = 7200;
		this.PremiumAccountCost = 10;
		this.PremiumAccountOfferCost = 5;
		this.PremiumAccountIgnoresFuel = true;
		this.PremiumAccountInstantDelivery = true;
		this.PremiumAccountDiscount = 0.1f;
		this.PremiumAccountXpBonus = 0.1f;
		this.PremiumAccountCoinsBonus = 0.1f;
		this.PremiumAccountUseOffer = true;
		this.EliteCarXPBonus = 0.1f;
		this.EliteCarCoinBonus = 0.1f;
		this.EliteCarEventPointBonus = 2f;
		this.EliteCarUpgradeDiscount = 0.1f;
		this.EliteCarTransmissionUpgradePct = new float[6];
		this.EliteRequiredLicensesPerClass = new int[5];
		this.OnlineRaceTotalTime = 86400;
		this.OnlineRaceTierStreakCap = 10;
		this.OnlineRaceMinAwayTime = 18000;
		this.OnlineRaceMaxAwayTime = 86400;
		this.OnlineRaceAvgAwayRaces = 900;
		this.OnlineRaceQMileTotalMatch = 15;
		this.OnlineRaceWinRespectReward = 10;
		this.OnlineRaceWinCurrencyReward = 250;
		this.OnlineRaceLoseRespectReward = 1;
		this.OnlineRaceLoseCurrencyReward = 25;
		this.OnlineRaceRewardMultPerTier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.OnlineRaceQMileRangeVariance = 0.05f;
		this.OnlineRaceMultiplierIncPerWin = 0.2f;
		this.OnlineRaceMultiplierMax = 5f;
		this.OnlineRaceStreakContinue = 2;
		this.OnlineRaceFindCarsRetry = 5;
		this.OnlineRaceAiDifficultyMinChanceForExpert = 0.5f;
		this.OnlineRaceAiDifficultyMaxChanceForExpert = 1f;
		this.EnableFacebookInviteBanner = true;
		this.EnableTrialPay = true;
		this.TrialPayCountries = "all";
		this.TrialPayTime = 604800;
		this.EnableChartboost = true;
		this.OpenXHostNameIOS = "http://ox-d.kabam.com";
		this.OpenXHostNameAndroid = "ox-d.kabam.com";
		this.OpenXAdIdIOSLandscape = "537106284";
		this.OpenXAdIdAndroidLandscape = "537106288";
		this.achievementsToChallenge = "RACE_WITH_14&RACE_WITH_12&RACE_WITH_10&OWN_BMW_5&OWN_FORD_5&OWN_HONDA_4&OWN_DODGE_5&REACH_115&REACH_130&REACH_145&REACH_165&HEIST_STORY_1&HEIST_STORY_2&HEIST_STORY_3&HEIST_STORY_4&HEIST_STORY_5";
		this.StoryRacesWithCarReq = string.Empty;
		this.StoryRacesCarReq = string.Empty;
		this.UseRandomPrestigeTotalCar = 1;
		this.EnableUsedCarPrestige = true;
		this.MyCarsBatchSize = 3;
		this.MyCarsBatchDelay = 0.1f;
		this.MyCarsRepositionDelay = 0.5f;
		this.PinkSlipProbabilityByNumRaces = string.Empty;
		this.RewardMultiplierOnLoss = 0.2f;
		this.HeistRewardMultiplierOnLoss = 0.05f;
		this.FuelInventory_FuelBundle1_Count = 1;
		this.FuelInventory_FuelBundle1_Price_Base = 5;
		this.FuelInventory_FuelBundle1_Price_Current = 5;
		this.FuelInventory_FuelBundle2_Count = 11;
		this.FuelInventory_FuelBundle2_Price_Base = 50;
		this.FuelInventory_FuelBundle2_Price_Current = 50;
		this.FuelInventory_FuelBundle3_Count = 25;
		this.FuelInventory_FuelBundle3_Price_Base = 100;
		this.FuelInventory_FuelBundle3_Price_Current = 100;
		this.FuelInventory_OnlineFuelBundle1_Count = 1;
		this.FuelInventory_OnlineFuelBundle1_Price_Base = 10;
		this.FuelInventory_OnlineFuelBundle1_Price_Current = 10;
		this.FuelInventory_OnlineFuelBundle2_Count = 11;
		this.FuelInventory_OnlineFuelBundle2_Price_Base = 100;
		this.FuelInventory_OnlineFuelBundle2_Price_Current = 100;
		this.FuelInventory_OnlineFuelBundle3_Count = 25;
		this.FuelInventory_OnlineFuelBundle3_Price_Base = 200;
		this.FuelInventory_OnlineFuelBundle3_Price_Current = 200;
		base..ctor();
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06001001 RID: 4097 RVA: 0x0005FA34 File Offset: 0x0005DC34
	// (set) Token: 0x06001002 RID: 4098 RVA: 0x0005FA3C File Offset: 0x0005DC3C
	public static Tuning Instance { get; private set; }

	// Token: 0x06001003 RID: 4099 RVA: 0x0005FA44 File Offset: 0x0005DC44
	private void Awake()
	{
		Tuning.Instance = this;
		for (int i = 0; i < this.Levels.Length; i++)
		{
			this.Levels[i].Level = i + 1;
		}
		this.Lock();
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x0005FA88 File Offset: 0x0005DC88
	public Tuning.LevelInfo GetLevelInfo(int level)
	{
		level = Mathf.Clamp(level - 1, 0, this.Levels.Length - 1);
		return this.Levels[level];
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x0005FAA8 File Offset: 0x0005DCA8
	public float PUSoftCurDiscPerCarClass(int index)
	{
		switch (index)
		{
		case 0:
			return this.PUSoftCurDiscPerCarClass0;
		case 1:
			return this.PUSoftCurDiscPerCarClass1;
		case 2:
			return this.PUSoftCurDiscPerCarClass2;
		case 3:
			return this.PUSoftCurDiscPerCarClass3;
		case 4:
			return this.PUSoftCurDiscPerCarClass4;
		case 5:
			return this.PUSoftCurDiscPerCarClass5;
		default:
			global::EB.Debug.LogError("Unknown car class", new object[0]);
			return 1f;
		}
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x0005FB1C File Offset: 0x0005DD1C
	public float PUHardCurDiscPerCarClass(int index)
	{
		switch (index)
		{
		case 0:
			return this.PUHardCurDiscPerCarClass0;
		case 1:
			return this.PUHardCurDiscPerCarClass1;
		case 2:
			return this.PUHardCurDiscPerCarClass2;
		case 3:
			return this.PUHardCurDiscPerCarClass3;
		case 4:
			return this.PUHardCurDiscPerCarClass4;
		case 5:
			return this.PUHardCurDiscPerCarClass5;
		default:
			global::EB.Debug.LogError("Unknown car class", new object[0]);
			return 1f;
		}
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x0005FB90 File Offset: 0x0005DD90
	public float PUSoftCurDiscPerUpgradeLevel(int upgradeIndex)
	{
		switch (upgradeIndex)
		{
		case 0:
			return this.PUSoftCurDiscPerUpgradeLevel0;
		case 1:
			return this.PUSoftCurDiscPerUpgradeLevel1;
		case 2:
			return this.PUSoftCurDiscPerUpgradeLevel2;
		case 3:
			return this.PUSoftCurDiscPerUpgradeLevel3;
		case 4:
			return this.PUSoftCurDiscPerUpgradeLevel4;
		default:
			global::EB.Debug.LogError("Unknown upgrade level", new object[0]);
			return 1f;
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0005FBF8 File Offset: 0x0005DDF8
	public float PUHardCurDiscPerUpgradeLevel(int upgradeIndex)
	{
		switch (upgradeIndex)
		{
		case 0:
			return this.PUHardCurDiscPerUpgradeLevel0;
		case 1:
			return this.PUHardCurDiscPerUpgradeLevel1;
		case 2:
			return this.PUHardCurDiscPerUpgradeLevel2;
		case 3:
			return this.PUHardCurDiscPerUpgradeLevel3;
		case 4:
			return this.PUHardCurDiscPerUpgradeLevel4;
		default:
			global::EB.Debug.LogError("Unknown upgrade level", new object[0]);
			return 1f;
		}
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x0005FC60 File Offset: 0x0005DE60
	public float GetRespectMultiplier(Tuning.RespectMultiplier[] respectTable, int respect)
	{
		if (respectTable.Length > 0)
		{
			foreach (Tuning.RespectMultiplier respectMultiplier in respectTable)
			{
				if (respect < respectMultiplier.Respect)
				{
					return respectMultiplier.Multiplier;
				}
			}
			return respectTable[respectTable.Length - 1].Multiplier;
		}
		global::EB.Debug.LogError("Invalid respectTable!!!", new object[0]);
		return 1f;
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x0005FCC8 File Offset: 0x0005DEC8
	public int GetOnlineRaceStreakContinueCost(int streak)
	{
		if (this.OnlineRaceStreakContinueCosts != null && this.OnlineRaceStreakContinueCosts.Length > 0)
		{
			foreach (Tuning.OnlineRaceStreakContinueElement onlineRaceStreakContinueElement in this.OnlineRaceStreakContinueCosts)
			{
				if (streak < onlineRaceStreakContinueElement.Streak)
				{
					return onlineRaceStreakContinueElement.ContinueCost;
				}
			}
			return this.OnlineRaceStreakContinueCosts[this.OnlineRaceStreakContinueCosts.Length - 1].ContinueCost;
		}
		global::EB.Debug.LogError("Invalid Online Race Streak Continue Cost table!", new object[0]);
		return Tuning.Instance.OnlineRaceStreakContinue;
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x0005FD54 File Offset: 0x0005DF54
	public float GetRaceDifficultyThreshold(string category, int carClass)
	{
		float num = 0f;
		string[] array;
		switch (category)
		{
		case "easy":
			array = this.DifficultyThresholdEasy.Split(new char[] { '&' });
			if (array.Length <= 0)
			{
				num = this.RaceDifficultyThresholdEasy;
			}
			else
			{
				carClass = Mathf.Clamp(carClass, 0, array.Length - 1);
				float.TryParse(array[carClass], out num);
			}
			return num;
		case "medium":
			array = this.DifficultyThresholdMedium.Split(new char[] { '&' });
			if (array.Length <= 0)
			{
				num = this.RaceDifficultyThresholdMedium;
			}
			else
			{
				carClass = Mathf.Clamp(carClass, 0, array.Length - 1);
				float.TryParse(array[carClass], out num);
			}
			return num;
		case "hard":
			array = this.DifficultyThresholdHard.Split(new char[] { '&' });
			if (array.Length <= 0)
			{
				num = this.RaceDifficultyThresholdHard;
			}
			else
			{
				carClass = Mathf.Clamp(carClass, 0, array.Length - 1);
				float.TryParse(array[carClass], out num);
			}
			return num;
		}
		array = this.DifficultyThresholdMedium.Split(new char[] { '&' });
		if (array.Length <= 0)
		{
			num = this.RaceDifficultyThresholdMedium;
		}
		else
		{
			carClass = Mathf.Clamp(carClass, 0, array.Length - 1);
			float.TryParse(array[carClass], out num);
		}
		return num;
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x0005FF00 File Offset: 0x0005E100
	public void LoadTuningData()
	{
		this.Unlock();
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (FieldInfo fieldInfo in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
		{
			if (fieldInfo.FieldType.IsPrimitive || fieldInfo.FieldType == typeof(string) || fieldInfo.FieldType.IsEnum)
			{
				string text = "tuning." + StringUtil.SafeKey(fieldInfo.Name);
				tuningManager.Apply(this, fieldInfo, text);
			}
			else if (fieldInfo.Name == "Levels")
			{
				string text2 = "levels";
				tuningManager.Apply(this, fieldInfo, text2);
			}
			else if (fieldInfo.Name == "MapIconToggles")
			{
				string text3 = "mapicons";
				tuningManager.Apply(this, fieldInfo, text3);
			}
			else if (fieldInfo.Name == "RespectTableForWin")
			{
				string text4 = "respectTableForWin";
				tuningManager.Apply(this, fieldInfo, text4);
			}
			else if (fieldInfo.Name == "RespectTableForLoss")
			{
				string text5 = "respectTableForLoss";
				tuningManager.Apply(this, fieldInfo, text5);
			}
			else if (fieldInfo.Name == "RespectTableForWhileAwayWin")
			{
				string text6 = "respectTableForWhileAwayWin";
				tuningManager.Apply(this, fieldInfo, text6);
			}
			else if (fieldInfo.Name == "RespectTableForWhileAwayLoss")
			{
				string text7 = "respectTableForWhileAwayLoss";
				tuningManager.Apply(this, fieldInfo, text7);
			}
			else if (fieldInfo.Name == "OnlineRaceStreakContinueCosts")
			{
				string text8 = "olr_continue";
				tuningManager.Apply(this, fieldInfo, text8);
			}
			else if (fieldInfo.Name == "DeliveryTimes")
			{
				string text9 = "deliverytimes";
				tuningManager.Apply(this, fieldInfo, text9);
			}
		}
		this.Lock();
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x000600F8 File Offset: 0x0005E2F8
	private void Lock()
	{
		Memory.Lock(this, true);
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x00060104 File Offset: 0x0005E304
	private void Unlock()
	{
		Memory.Unlock(this);
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x0006010C File Offset: 0x0005E30C
	public int GetDeliveryCost(CarClass.CAR_CLASS carClass, int timeRemainingSeconds)
	{
		int timeIncrementForClass = this.GetTimeIncrementForClass(carClass);
		int costPerIncrementForClass = this.GetCostPerIncrementForClass(carClass);
		return (int)Mathf.Max(Mathf.Ceil((float)timeRemainingSeconds / (float)timeIncrementForClass), 1f) * costPerIncrementForClass;
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x00060144 File Offset: 0x0005E344
	public int GetTimeIncrementForClass(CarClass.CAR_CLASS carClass)
	{
		int num;
		switch (carClass)
		{
		case CarClass.CAR_CLASS.ONE:
			num = this.TimeIncrementClass1;
			break;
		case CarClass.CAR_CLASS.TWO:
			num = this.TimeIncrementClass2;
			break;
		case CarClass.CAR_CLASS.THREE:
			num = this.TimeIncrementClass3;
			break;
		case CarClass.CAR_CLASS.FOUR:
			num = this.TimeIncrementClass4;
			break;
		case CarClass.CAR_CLASS.FIVE:
			num = this.TimeIncrementClass5;
			break;
		case CarClass.CAR_CLASS.SIX:
			num = this.TimeIncrementClass6;
			break;
		default:
			global::EB.Debug.LogError("Invalid car class in GetTimeIncrementForClass", new object[0]);
			num = this.TimeIncrementClass6;
			break;
		}
		return num;
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x000601E0 File Offset: 0x0005E3E0
	public int GetCostPerIncrementForClass(CarClass.CAR_CLASS carClass)
	{
		int num;
		switch (carClass)
		{
		case CarClass.CAR_CLASS.ONE:
			num = this.CostPerIncrementClass1;
			break;
		case CarClass.CAR_CLASS.TWO:
			num = this.CostPerIncrementClass2;
			break;
		case CarClass.CAR_CLASS.THREE:
			num = this.CostPerIncrementClass3;
			break;
		case CarClass.CAR_CLASS.FOUR:
			num = this.CostPerIncrementClass4;
			break;
		case CarClass.CAR_CLASS.FIVE:
			num = this.CostPerIncrementClass5;
			break;
		case CarClass.CAR_CLASS.SIX:
			num = this.CostPerIncrementClass6;
			break;
		default:
			global::EB.Debug.LogError("Invalid car class in GetCostPerIncrementForClass", new object[0]);
			num = this.CostPerIncrementClass6;
			break;
		}
		return num;
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x0006027C File Offset: 0x0005E47C
	public int GetDeliveryTime(CarClass.CAR_CLASS carClass, int level)
	{
		if (PremiumAccountManager.Instance.IsMember() && this.PremiumAccountInstantDelivery)
		{
			return 0;
		}
		if ((CarClass.CAR_CLASS)this.DeliveryTimes.Length <= carClass)
		{
			global::EB.Debug.LogError("Could not get delivery times for car class {0}", new object[] { carClass.ToString() });
			carClass = (CarClass.CAR_CLASS)this.DeliveryTimes.Length - 1;
		}
		Tuning.DeliveryTimeInfo deliveryTimeInfo = this.DeliveryTimes[(int)carClass];
		if (deliveryTimeInfo.DeliverySeconds.Length <= level)
		{
			global::EB.Debug.LogError("Level specified to get delivery time is out of range!", new object[0]);
			level = deliveryTimeInfo.DeliverySeconds.Length - 1;
		}
		return deliveryTimeInfo.DeliverySeconds[level];
	}

	// Token: 0x04000EA1 RID: 3745
	public float TopBarTextAnimDuration = 2f;

	// Token: 0x04000EA2 RID: 3746
	public Tuning.LevelInfo[] Levels = new Tuning.LevelInfo[]
	{
		new Tuning.LevelInfo(),
		new Tuning.LevelInfo
		{
			XP = 1000
		},
		new Tuning.LevelInfo
		{
			XP = 2000
		},
		new Tuning.LevelInfo
		{
			XP = 3000
		},
		new Tuning.LevelInfo
		{
			XP = 4000
		},
		new Tuning.LevelInfo
		{
			XP = 5000
		},
		new Tuning.LevelInfo
		{
			XP = 6000
		},
		new Tuning.LevelInfo
		{
			XP = 7000
		},
		new Tuning.LevelInfo
		{
			XP = 8000
		},
		new Tuning.LevelInfo
		{
			XP = 9000
		},
		new Tuning.LevelInfo
		{
			XP = 10000
		},
		new Tuning.LevelInfo
		{
			XP = 11000
		}
	};

	// Token: 0x04000EA3 RID: 3747
	public Color DefaultCarColor = new Color(1f, 1f, 1f, 0.3f);

	// Token: 0x04000EA4 RID: 3748
	public Color[] TierColors = new Color[]
	{
		new Color(0.969f, 0.788f, 0f, 1f),
		new Color(0f, 1f, 0.557f, 1f),
		new Color(0f, 0.788f, 1f, 1f),
		new Color(1f, 0.306f, 0f, 1f),
		new Color(1f, 0f, 0.282f, 1f),
		new Color(1f, 1f, 1f, 1f)
	};

	// Token: 0x04000EA5 RID: 3749
	public float ButtonDisableAlpha = 0.1f;

	// Token: 0x04000EA6 RID: 3750
	public float MaxGripStatValue = 100f;

	// Token: 0x04000EA7 RID: 3751
	public float MaxPowerStatValue = 1000f;

	// Token: 0x04000EA8 RID: 3752
	public float MinWeightStatValue = 1000f;

	// Token: 0x04000EA9 RID: 3753
	public float MaxWeightStatValue = 2500f;

	// Token: 0x04000EAA RID: 3754
	public float MaxGearBoxStatValue = 100f;

	// Token: 0x04000EAB RID: 3755
	public float MaxSuspensionStatValue = 100f;

	// Token: 0x04000EAC RID: 3756
	public float MaxFlywheelShiftDelay = 1f;

	// Token: 0x04000EAD RID: 3757
	public float EnginePowerMagicMultiplier = 1.1f;

	// Token: 0x04000EAE RID: 3758
	public int SuspensionUIUpgradeMultiplier = 3;

	// Token: 0x04000EAF RID: 3759
	public int DefaultSoftCurrency = 1000;

	// Token: 0x04000EB0 RID: 3760
	public int EnergyRegenTime = 300;

	// Token: 0x04000EB1 RID: 3761
	public int EnergyMax = 7;

	// Token: 0x04000EB2 RID: 3762
	public int EnergyUpgrade = 3;

	// Token: 0x04000EB3 RID: 3763
	public int OnlineFuelRegenTime = 1500;

	// Token: 0x04000EB4 RID: 3764
	public int OnlineFuelMax = 3;

	// Token: 0x04000EB5 RID: 3765
	public int OnlineFuelUpgrade = 1;

	// Token: 0x04000EB6 RID: 3766
	public int FuelCost = 2;

	// Token: 0x04000EB7 RID: 3767
	public int FuelUpgradeCost = 20;

	// Token: 0x04000EB8 RID: 3768
	public int FuelCostSale;

	// Token: 0x04000EB9 RID: 3769
	public int FuelUpgradeCostSale;

	// Token: 0x04000EBA RID: 3770
	public int OnlineFuelCost = 100;

	// Token: 0x04000EBB RID: 3771
	public int OnlineFuelUpgradeCost = 1000;

	// Token: 0x04000EBC RID: 3772
	public int OnlineFuelOneReFillsCost = 5;

	// Token: 0x04000EBD RID: 3773
	public int OnlineFuelThreeReFillsCost = 10;

	// Token: 0x04000EBE RID: 3774
	public int OnlineFuelFiveReFillsCost = 15;

	// Token: 0x04000EBF RID: 3775
	public int OnlineFuelCostSale;

	// Token: 0x04000EC0 RID: 3776
	public int OnlineFuelUpgradeCostSale;

	// Token: 0x04000EC1 RID: 3777
	public bool UseOnlineFuel = true;

	// Token: 0x04000EC2 RID: 3778
	public bool DailyRacesCostFuel = true;

	// Token: 0x04000EC3 RID: 3779
	public float TimeToDisplayStoryPopups = 1.5f;

	// Token: 0x04000EC4 RID: 3780
	public int[] RaceWarsChallengeProbablities = new int[] { 0, 5, 15, 30, 60, 100 };

	// Token: 0x04000EC5 RID: 3781
	public bool RaceWarsToggle;

	// Token: 0x04000EC6 RID: 3782
	public int RaceWarsChallengeTime = 600;

	// Token: 0x04000EC7 RID: 3783
	public int RaceWarsOpponentsPerChallenge = 3;

	// Token: 0x04000EC8 RID: 3784
	public int RaceWarsDoubleNosFuelCost = 3;

	// Token: 0x04000EC9 RID: 3785
	public int RaceWarsBigStreakStep = 6;

	// Token: 0x04000ECA RID: 3786
	public int RaceWarsSmallStreakStep = 3;

	// Token: 0x04000ECB RID: 3787
	public int RaceWarsStreakCap = 21;

	// Token: 0x04000ECC RID: 3788
	public int RaceWarsStepBeforeFinalStreak = 18;

	// Token: 0x04000ECD RID: 3789
	public float RWDifficultyWarning = 0.75f;

	// Token: 0x04000ECE RID: 3790
	public float RWHardOpponentDiff = 1f;

	// Token: 0x04000ECF RID: 3791
	public float RWExpertOpponentDiff = 1.03f;

	// Token: 0x04000ED0 RID: 3792
	public float RWNosDiff = 1f;

	// Token: 0x04000ED1 RID: 3793
	public float RWDoubleNosDiff = 1.022f;

	// Token: 0x04000ED2 RID: 3794
	public float RWSuperNosiff = 1.05f;

	// Token: 0x04000ED3 RID: 3795
	public float RWDragDiff = 1f;

	// Token: 0x04000ED4 RID: 3796
	public float RWDriftDiff = 0.95f;

	// Token: 0x04000ED5 RID: 3797
	public float[] RaceWarsOpponentDoubleNOSChance = new float[] { 0f, 0.25f, 0.5f, 0.8f };

	// Token: 0x04000ED6 RID: 3798
	public float[] RaceWarsOpponentDriftRaceChance = new float[] { 0.1f, 0.2f, 0.35f, 0.5f };

	// Token: 0x04000ED7 RID: 3799
	public float[] RWOpponentHardChance = new float[] { 0f, 0.1f, 0.5f, 0.9f };

	// Token: 0x04000ED8 RID: 3800
	public float[] RWOpponentMediumChance = new float[] { 0.4f, 0.5f, 0.4f, 0.1f };

	// Token: 0x04000ED9 RID: 3801
	public float[] RWOpponentEasyChance;

	// Token: 0x04000EDA RID: 3802
	public float[] RWMinEBreakValues;

	// Token: 0x04000EDB RID: 3803
	public float[] RWMaxEBreakValues;

	// Token: 0x04000EDC RID: 3804
	public int[] EventPointsPerTrack;

	// Token: 0x04000EDD RID: 3805
	public float[] EventPointsMultipliers;

	// Token: 0x04000EDE RID: 3806
	public bool ShowDefaultCarAsOwned;

	// Token: 0x04000EDF RID: 3807
	public float UnlockMsgBlendSpeed;

	// Token: 0x04000EE0 RID: 3808
	public float UnlockMsgHoldDuration;

	// Token: 0x04000EE1 RID: 3809
	public float LockedPriceAlpha;

	// Token: 0x04000EE2 RID: 3810
	public int LockedUpgradeIndex;

	// Token: 0x04000EE3 RID: 3811
	public int ResultsWidth;

	// Token: 0x04000EE4 RID: 3812
	public int ResultsHeight;

	// Token: 0x04000EE5 RID: 3813
	public float CameraDistanceThreshold;

	// Token: 0x04000EE6 RID: 3814
	public float ThresholdsForReallyWinning;

	// Token: 0x04000EE7 RID: 3815
	public float CameraLerpSpeed;

	// Token: 0x04000EE8 RID: 3816
	public Color MapIconAlternateColor;

	// Token: 0x04000EE9 RID: 3817
	public Color BossPinkSlipMapIconAlternateColor;

	// Token: 0x04000EEA RID: 3818
	public float MapExtentBuffer;

	// Token: 0x04000EEB RID: 3819
	public string SonyDeviceKeyName;

	// Token: 0x04000EEC RID: 3820
	public string SamsungDeviceKeyName;

	// Token: 0x04000EED RID: 3821
	public string SamsungGalaxyDeviceKeyName;

	// Token: 0x04000EEE RID: 3822
	public bool OtherLevelsEnabled;

	// Token: 0x04000EEF RID: 3823
	public string OtherLevelsChannel;

	// Token: 0x04000EF0 RID: 3824
	public string OtherLevelsAuth;

	// Token: 0x04000EF1 RID: 3825
	public float WheelBlurSpeed;

	// Token: 0x04000EF2 RID: 3826
	public float MinLoadingScreenTime;

	// Token: 0x04000EF3 RID: 3827
	public float RaceXpMultiplier;

	// Token: 0x04000EF4 RID: 3828
	public float LossXpMultiplier;

	// Token: 0x04000EF5 RID: 3829
	public float[] CashBonusCarClassMultiplier;

	// Token: 0x04000EF6 RID: 3830
	public float[] SoftCurrencyCarClassMultiplier;

	// Token: 0x04000EF7 RID: 3831
	public float[] HardCurrencyCarClassMultiplier;

	// Token: 0x04000EF8 RID: 3832
	public float[] PUSoftCurCarClassMultiplier;

	// Token: 0x04000EF9 RID: 3833
	public float[] PUHardCurCarClassMultiplier;

	// Token: 0x04000EFA RID: 3834
	public float PUSoftCurDiscPerCarClass0;

	// Token: 0x04000EFB RID: 3835
	public float PUSoftCurDiscPerCarClass1;

	// Token: 0x04000EFC RID: 3836
	public float PUSoftCurDiscPerCarClass2;

	// Token: 0x04000EFD RID: 3837
	public float PUSoftCurDiscPerCarClass3;

	// Token: 0x04000EFE RID: 3838
	public float PUSoftCurDiscPerCarClass4;

	// Token: 0x04000EFF RID: 3839
	public float PUSoftCurDiscPerCarClass5;

	// Token: 0x04000F00 RID: 3840
	public float PUHardCurDiscPerCarClass0;

	// Token: 0x04000F01 RID: 3841
	public float PUHardCurDiscPerCarClass1;

	// Token: 0x04000F02 RID: 3842
	public float PUHardCurDiscPerCarClass2;

	// Token: 0x04000F03 RID: 3843
	public float PUHardCurDiscPerCarClass3;

	// Token: 0x04000F04 RID: 3844
	public float PUHardCurDiscPerCarClass4;

	// Token: 0x04000F05 RID: 3845
	public float PUHardCurDiscPerCarClass5;

	// Token: 0x04000F06 RID: 3846
	public float PUSoftCurDiscPerUpgradeLevel0;

	// Token: 0x04000F07 RID: 3847
	public float PUSoftCurDiscPerUpgradeLevel1;

	// Token: 0x04000F08 RID: 3848
	public float PUSoftCurDiscPerUpgradeLevel2;

	// Token: 0x04000F09 RID: 3849
	public float PUSoftCurDiscPerUpgradeLevel3;

	// Token: 0x04000F0A RID: 3850
	public float PUSoftCurDiscPerUpgradeLevel4;

	// Token: 0x04000F0B RID: 3851
	public float PUHardCurDiscPerUpgradeLevel0;

	// Token: 0x04000F0C RID: 3852
	public float PUHardCurDiscPerUpgradeLevel1;

	// Token: 0x04000F0D RID: 3853
	public float PUHardCurDiscPerUpgradeLevel2;

	// Token: 0x04000F0E RID: 3854
	public float PUHardCurDiscPerUpgradeLevel3;

	// Token: 0x04000F0F RID: 3855
	public float PUHardCurDiscPerUpgradeLevel4;

	// Token: 0x04000F10 RID: 3856
	public bool StoreCurrencyBonusInPercentage;

	// Token: 0x04000F11 RID: 3857
	public bool ShowGachaInfoPopUp;

	// Token: 0x04000F12 RID: 3858
	public bool ShowGachaConfirmationPopUp;

	// Token: 0x04000F13 RID: 3859
	public bool ShowGachaVIPBonus;

	// Token: 0x04000F14 RID: 3860
	public float GachaRedWarningTime;

	// Token: 0x04000F15 RID: 3861
	public float GachaYellowWarningTime;

	// Token: 0x04000F16 RID: 3862
	public string BeginnerSaleFreeCarName;

	// Token: 0x04000F17 RID: 3863
	public int BeginnerSaleDuration;

	// Token: 0x04000F18 RID: 3864
	public int BeginnerSaleNotificationTime;

	// Token: 0x04000F19 RID: 3865
	public float bigarrow_uiAmplitude;

	// Token: 0x04000F1A RID: 3866
	public float bigarrow_uiSpeed;

	// Token: 0x04000F1B RID: 3867
	public float bigarrow_uiSquish;

	// Token: 0x04000F1C RID: 3868
	public int BossPinkSlipRaceTimeLimit;

	// Token: 0x04000F1D RID: 3869
	public float GarageFrontWheelAngle;

	// Token: 0x04000F1E RID: 3870
	public float GarageTrayOpenSeconds;

	// Token: 0x04000F1F RID: 3871
	public bool GarageShowPUSaleFlag;

	// Token: 0x04000F20 RID: 3872
	public bool GarageShowVUSaleFlag;

	// Token: 0x04000F21 RID: 3873
	public bool GarageShowGachaSaleFlag;

	// Token: 0x04000F22 RID: 3874
	public bool GarageShowCarSaleFlag;

	// Token: 0x04000F23 RID: 3875
	public bool GarageShowNewCarFlag;

	// Token: 0x04000F24 RID: 3876
	public bool ToggleWebViewButtons;

	// Token: 0x04000F25 RID: 3877
	public bool TopBarShowBonusFlag;

	// Token: 0x04000F26 RID: 3878
	public bool GrantFuelOnLevelup;

	// Token: 0x04000F27 RID: 3879
	public MapManager.Class MaxClass;

	// Token: 0x04000F28 RID: 3880
	public Tuning.MapIconToggle[] MapIconToggles;

	// Token: 0x04000F29 RID: 3881
	public Tuning.RespectMultiplier[] RespectTableForWin;

	// Token: 0x04000F2A RID: 3882
	public Tuning.RespectMultiplier[] RespectTableForLoss;

	// Token: 0x04000F2B RID: 3883
	public Tuning.RespectMultiplier[] RespectTableForWhileAwayWin;

	// Token: 0x04000F2C RID: 3884
	public Tuning.RespectMultiplier[] RespectTableForWhileAwayLoss;

	// Token: 0x04000F2D RID: 3885
	public Tuning.OnlineRaceStreakContinueElement[] OnlineRaceStreakContinueCosts;

	// Token: 0x04000F2E RID: 3886
	public string PROMO_TITLE;

	// Token: 0x04000F2F RID: 3887
	public string PROMO_DESCRIPTION;

	// Token: 0x04000F30 RID: 3888
	public string PROMO_BUTTON;

	// Token: 0x04000F31 RID: 3889
	public string PROMO_URL_APPLE;

	// Token: 0x04000F32 RID: 3890
	public string PROMO_URL_GOOGLE;

	// Token: 0x04000F33 RID: 3891
	public string URL_MOVIES;

	// Token: 0x04000F34 RID: 3892
	public string URL_MOVIES_INTERNATIONAL;

	// Token: 0x04000F35 RID: 3893
	public string URL_MOVIES_GOOGLE;

	// Token: 0x04000F36 RID: 3894
	public string URL_AMC;

	// Token: 0x04000F37 RID: 3895
	public string URL_AMC_GOOGLE;

	// Token: 0x04000F38 RID: 3896
	public string URL_SOUNDTRACK;

	// Token: 0x04000F39 RID: 3897
	public string URL_SOUNDTRACK_GOOGLE;

	// Token: 0x04000F3A RID: 3898
	public string URL_TRAILER;

	// Token: 0x04000F3B RID: 3899
	public string URL_TRAILER_GOOGLE;

	// Token: 0x04000F3C RID: 3900
	public string URL_PRIVACY;

	// Token: 0x04000F3D RID: 3901
	public Tuning.DailyRewardInfo[] DailyRewards;

	// Token: 0x04000F3E RID: 3902
	public int StartBonusPerfect;

	// Token: 0x04000F3F RID: 3903
	public int StartBonusGreat;

	// Token: 0x04000F40 RID: 3904
	public int ShiftBonusPerfect;

	// Token: 0x04000F41 RID: 3905
	public int ShiftBonusGreat;

	// Token: 0x04000F42 RID: 3906
	public int DriftBonusPerfect;

	// Token: 0x04000F43 RID: 3907
	public int DriftBonusGreat;

	// Token: 0x04000F44 RID: 3908
	public int DriftBonus90;

	// Token: 0x04000F45 RID: 3909
	public int DriftBonus180;

	// Token: 0x04000F46 RID: 3910
	public float[] SkillBonusCarClassMultiplier;

	// Token: 0x04000F47 RID: 3911
	public float XpForSoftCurrencyMultiplier;

	// Token: 0x04000F48 RID: 3912
	public float XpForHardCurrencyMultiplier;

	// Token: 0x04000F49 RID: 3913
	public float SoftToHardCurrencyConversion;

	// Token: 0x04000F4A RID: 3914
	public float HardBonusXPMultiplier;

	// Token: 0x04000F4B RID: 3915
	public float RaceDifficultyThresholdEasy;

	// Token: 0x04000F4C RID: 3916
	public float RaceDifficultyThresholdMedium;

	// Token: 0x04000F4D RID: 3917
	public float RaceDifficultyThresholdHard;

	// Token: 0x04000F4E RID: 3918
	public string DifficultyThresholdEasy;

	// Token: 0x04000F4F RID: 3919
	public string DifficultyThresholdMedium;

	// Token: 0x04000F50 RID: 3920
	public string DifficultyThresholdHard;

	// Token: 0x04000F51 RID: 3921
	public float DailyRaceAIAddedQMileTime;

	// Token: 0x04000F52 RID: 3922
	public int RandomPlayerEngineUpgrade;

	// Token: 0x04000F53 RID: 3923
	public float ToggleDuration;

	// Token: 0x04000F54 RID: 3924
	public float ToggleDelay;

	// Token: 0x04000F55 RID: 3925
	public bool ToggleTermsOfServicesButton;

	// Token: 0x04000F56 RID: 3926
	public float SoundMinRadius;

	// Token: 0x04000F57 RID: 3927
	public float SoundMaxRadius;

	// Token: 0x04000F58 RID: 3928
	public float MinAiEngineSoundModulation;

	// Token: 0x04000F59 RID: 3929
	public float MaxAiEngineSoundModulation;

	// Token: 0x04000F5A RID: 3930
	public float MinPlayerEngineSoundModulation;

	// Token: 0x04000F5B RID: 3931
	public float MaxPlayerEngineSoundModulation;

	// Token: 0x04000F5C RID: 3932
	public float MinCarSFXVolume;

	// Token: 0x04000F5D RID: 3933
	public float MaxCarSFXVolume;

	// Token: 0x04000F5E RID: 3934
	public float PiSuspensionUpgradeMultiplier;

	// Token: 0x04000F5F RID: 3935
	public float PiTireUpgradeMultiplier;

	// Token: 0x04000F60 RID: 3936
	public string RequiredStorySuspensionClass1;

	// Token: 0x04000F61 RID: 3937
	public string RequiredStorySuspensionClass2;

	// Token: 0x04000F62 RID: 3938
	public string RequiredStorySuspensionClass3;

	// Token: 0x04000F63 RID: 3939
	public string RequiredStorySuspensionClass4;

	// Token: 0x04000F64 RID: 3940
	public string RequiredStorySuspensionClass5;

	// Token: 0x04000F65 RID: 3941
	public int UpgradeDeliveryStartIndex;

	// Token: 0x04000F66 RID: 3942
	public int UpgradeDeliveryNowCost;

	// Token: 0x04000F67 RID: 3943
	public int TimeIncrementClass1;

	// Token: 0x04000F68 RID: 3944
	public int TimeIncrementClass2;

	// Token: 0x04000F69 RID: 3945
	public int TimeIncrementClass3;

	// Token: 0x04000F6A RID: 3946
	public int TimeIncrementClass4;

	// Token: 0x04000F6B RID: 3947
	public int TimeIncrementClass5;

	// Token: 0x04000F6C RID: 3948
	public int TimeIncrementClass6;

	// Token: 0x04000F6D RID: 3949
	public int CostPerIncrementClass1;

	// Token: 0x04000F6E RID: 3950
	public int CostPerIncrementClass2;

	// Token: 0x04000F6F RID: 3951
	public int CostPerIncrementClass3;

	// Token: 0x04000F70 RID: 3952
	public int CostPerIncrementClass4;

	// Token: 0x04000F71 RID: 3953
	public int CostPerIncrementClass5;

	// Token: 0x04000F72 RID: 3954
	public int CostPerIncrementClass6;

	// Token: 0x04000F73 RID: 3955
	public int DeliveryCostLevel1;

	// Token: 0x04000F74 RID: 3956
	public int DeliveryCostLevel2;

	// Token: 0x04000F75 RID: 3957
	public int DeliveryCostLevel3;

	// Token: 0x04000F76 RID: 3958
	public int DeliveryCostLevel4;

	// Token: 0x04000F77 RID: 3959
	public int DeliveryCostLevel5;

	// Token: 0x04000F78 RID: 3960
	public Tuning.DeliveryTimeInfo[] DeliveryTimes;

	// Token: 0x04000F79 RID: 3961
	public Tuning.IntroPopupSequenceData[] PopupSequenceData;

	// Token: 0x04000F7A RID: 3962
	public int[] SoftCurPrestigeXpRewardPerCarClass;

	// Token: 0x04000F7B RID: 3963
	public int[] HardCurPrestigeXpRewardPerCarClass;

	// Token: 0x04000F7C RID: 3964
	public string ForumUrl;

	// Token: 0x04000F7D RID: 3965
	[HideInInspector]
	public float AutoLaunchTime;

	// Token: 0x04000F7E RID: 3966
	[HideInInspector]
	public float[] PerfectLaunchBoostTorque;

	// Token: 0x04000F7F RID: 3967
	[HideInInspector]
	public float PerfectLaunchBoostDuration;

	// Token: 0x04000F80 RID: 3968
	[HideInInspector]
	public float[] START_SHIFT_TIME_CONSTANTS;

	// Token: 0x04000F81 RID: 3969
	[HideInInspector]
	public float[] TOTAL_SKIDDING_TIME;

	// Token: 0x04000F82 RID: 3970
	public string CarsThatWheelie;

	// Token: 0x04000F83 RID: 3971
	[HideInInspector]
	public float Left_45_Player_Radius;

	// Token: 0x04000F84 RID: 3972
	[HideInInspector]
	public float Left_45_AI_Radius;

	// Token: 0x04000F85 RID: 3973
	[HideInInspector]
	public float Left_66_Player_Radius;

	// Token: 0x04000F86 RID: 3974
	[HideInInspector]
	public float Left_66_AI_Radius;

	// Token: 0x04000F87 RID: 3975
	[HideInInspector]
	public float Right_45_Player_Radius;

	// Token: 0x04000F88 RID: 3976
	[HideInInspector]
	public float Right_45_AI_Radius;

	// Token: 0x04000F89 RID: 3977
	[HideInInspector]
	public float Right_66_Player_Radius;

	// Token: 0x04000F8A RID: 3978
	[HideInInspector]
	public float Right_66_AI_Radius;

	// Token: 0x04000F8B RID: 3979
	[HideInInspector]
	public float Right_180_Player_Radius;

	// Token: 0x04000F8C RID: 3980
	[HideInInspector]
	public float Right_180_AI_Radius;

	// Token: 0x04000F8D RID: 3981
	[HideInInspector]
	public float DriftRequiredMinSpeed;

	// Token: 0x04000F8E RID: 3982
	[HideInInspector]
	public float DriftTimeSinceCompletionStage1;

	// Token: 0x04000F8F RID: 3983
	[HideInInspector]
	public float DriftTimeSinceCompletionStage2;

	// Token: 0x04000F90 RID: 3984
	[HideInInspector]
	public float DriftEBrakeMultiplierSpeedFactor;

	// Token: 0x04000F91 RID: 3985
	[HideInInspector]
	public float BaseBoostZoneWidth;

	// Token: 0x04000F92 RID: 3986
	[HideInInspector]
	public float DriftMissCornerPercentToBrake;

	// Token: 0x04000F93 RID: 3987
	[HideInInspector]
	public float DriftMissCornerPercentToBrake180;

	// Token: 0x04000F94 RID: 3988
	[HideInInspector]
	public float[] DRIFT_90_MULTIPLIER;

	// Token: 0x04000F95 RID: 3989
	[HideInInspector]
	public float[] DRIFT_180_MULTIPLIER;

	// Token: 0x04000F96 RID: 3990
	[HideInInspector]
	public float[] PerfectDriftBoostTorque;

	// Token: 0x04000F97 RID: 3991
	[HideInInspector]
	public float DifficultyNoviceShiftRPM;

	// Token: 0x04000F98 RID: 3992
	[HideInInspector]
	public float DifficultyEasyShiftRPM;

	// Token: 0x04000F99 RID: 3993
	[HideInInspector]
	public float DifficultyMediumShiftRPM;

	// Token: 0x04000F9A RID: 3994
	[HideInInspector]
	public float DifficultyHardShiftRPM;

	// Token: 0x04000F9B RID: 3995
	[HideInInspector]
	public float DifficultyNoviceDrift;

	// Token: 0x04000F9C RID: 3996
	[HideInInspector]
	public float DifficultyEasyDrift;

	// Token: 0x04000F9D RID: 3997
	[HideInInspector]
	public float DifficultyMediumDrift;

	// Token: 0x04000F9E RID: 3998
	[HideInInspector]
	public float DifficultyHardDrift;

	// Token: 0x04000F9F RID: 3999
	public Color DriftPerfectColor;

	// Token: 0x04000FA0 RID: 4000
	public Color DriftPerfectGateColor;

	// Token: 0x04000FA1 RID: 4001
	public Color DriftGreatColor;

	// Token: 0x04000FA2 RID: 4002
	public Color DriftGreatGateColor;

	// Token: 0x04000FA3 RID: 4003
	public Color DriftGoodColor;

	// Token: 0x04000FA4 RID: 4004
	public Color DriftGoodGateColor;

	// Token: 0x04000FA5 RID: 4005
	public Color DriftEarlyColor;

	// Token: 0x04000FA6 RID: 4006
	public Color DriftEarlyGateColor;

	// Token: 0x04000FA7 RID: 4007
	public Color DriftMissColor;

	// Token: 0x04000FA8 RID: 4008
	public Color DriftMissGateColor;

	// Token: 0x04000FA9 RID: 4009
	public float FlipCarSuccessSpeedMultiplier;

	// Token: 0x04000FAA RID: 4010
	public int[] GachaHardXpRewardPerTable;

	// Token: 0x04000FAB RID: 4011
	public float GachaIconFadeTime;

	// Token: 0x04000FAC RID: 4012
	public float GachaAttractImageDisplayTime;

	// Token: 0x04000FAD RID: 4013
	public int GachaSpinAnimFastTickIcons;

	// Token: 0x04000FAE RID: 4014
	public int GachaSpinAnimSlowingTickIcons;

	// Token: 0x04000FAF RID: 4015
	public float GachaSpinFastTickTime;

	// Token: 0x04000FB0 RID: 4016
	public float GachaSpinFadeTimeRatio;

	// Token: 0x04000FB1 RID: 4017
	public float GachaSpinAnimSlowdownRatio;

	// Token: 0x04000FB2 RID: 4018
	public bool GachaSkipSpinAnimations;

	// Token: 0x04000FB3 RID: 4019
	public int TestTrackPayoutTableId_Class1;

	// Token: 0x04000FB4 RID: 4020
	public int TestTrackPayoutTableId_Class2;

	// Token: 0x04000FB5 RID: 4021
	public int TestTrackPayoutTableId_Class3;

	// Token: 0x04000FB6 RID: 4022
	public int TestTrackPayoutTableId_Class4;

	// Token: 0x04000FB7 RID: 4023
	public int TestTrackPayoutTableId_Class5;

	// Token: 0x04000FB8 RID: 4024
	public int TestTrackPayoutTableId_Class6;

	// Token: 0x04000FB9 RID: 4025
	public string TestTrackPayoutBox_Class1;

	// Token: 0x04000FBA RID: 4026
	public string TestTrackPayoutBox_Class2;

	// Token: 0x04000FBB RID: 4027
	public string TestTrackPayoutBox_Class3;

	// Token: 0x04000FBC RID: 4028
	public string TestTrackPayoutBox_Class4;

	// Token: 0x04000FBD RID: 4029
	public string TestTrackPayoutBox_Class5;

	// Token: 0x04000FBE RID: 4030
	public string TestTrackPayoutBox_Class6;

	// Token: 0x04000FBF RID: 4031
	public bool UserGuideEnabled;

	// Token: 0x04000FC0 RID: 4032
	public int UserGuideTotalLossOnRestart;

	// Token: 0x04000FC1 RID: 4033
	public int UserGuideTotalLossOnNext;

	// Token: 0x04000FC2 RID: 4034
	public int UserGuideTotalWonOnNext;

	// Token: 0x04000FC3 RID: 4035
	public string UserGuideAlwaysPromptUntilRaceId;

	// Token: 0x04000FC4 RID: 4036
	public CarDB.ENGINE_UPGRADE_CATEGORY[] UserGuideDragUpgradeParts;

	// Token: 0x04000FC5 RID: 4037
	public CarDB.ENGINE_UPGRADE_CATEGORY[] UserGuideDriftUpgradeParts;

	// Token: 0x04000FC6 RID: 4038
	public CarDB.ENGINE_UPGRADE_CATEGORY[] UserGuideOveralPartPriorityOrder;

	// Token: 0x04000FC7 RID: 4039
	public int PremiumAccountDuration;

	// Token: 0x04000FC8 RID: 4040
	public int PremimumAccountOfferDuration;

	// Token: 0x04000FC9 RID: 4041
	public int PremiumAccountCost;

	// Token: 0x04000FCA RID: 4042
	public int PremiumAccountOfferCost;

	// Token: 0x04000FCB RID: 4043
	public bool PremiumAccountIgnoresFuel;

	// Token: 0x04000FCC RID: 4044
	public bool PremiumAccountInstantDelivery;

	// Token: 0x04000FCD RID: 4045
	public float PremiumAccountDiscount;

	// Token: 0x04000FCE RID: 4046
	public float PremiumAccountXpBonus;

	// Token: 0x04000FCF RID: 4047
	public float PremiumAccountCoinsBonus;

	// Token: 0x04000FD0 RID: 4048
	public bool PremiumAccountOn;

	// Token: 0x04000FD1 RID: 4049
	public bool PremiumAccountUseOffer;

	// Token: 0x04000FD2 RID: 4050
	public float EliteCarXPBonus;

	// Token: 0x04000FD3 RID: 4051
	public float EliteCarCoinBonus;

	// Token: 0x04000FD4 RID: 4052
	public float EliteCarEventPointBonus;

	// Token: 0x04000FD5 RID: 4053
	public float EliteCarUpgradeDiscount;

	// Token: 0x04000FD6 RID: 4054
	public float[] EliteCarTransmissionUpgradePct;

	// Token: 0x04000FD7 RID: 4055
	public int[] EliteRequiredLicensesPerClass;

	// Token: 0x04000FD8 RID: 4056
	public int OnlineRaceTotalTime;

	// Token: 0x04000FD9 RID: 4057
	public int OnlineRaceTierStreakCap;

	// Token: 0x04000FDA RID: 4058
	public int OnlineRaceMinAwayTime;

	// Token: 0x04000FDB RID: 4059
	public int OnlineRaceMaxAwayTime;

	// Token: 0x04000FDC RID: 4060
	public int OnlineRaceAvgAwayRaces;

	// Token: 0x04000FDD RID: 4061
	public int OnlineRaceQMileTotalMatch;

	// Token: 0x04000FDE RID: 4062
	public int OnlineRaceWinRespectReward;

	// Token: 0x04000FDF RID: 4063
	public int OnlineRaceWinCurrencyReward;

	// Token: 0x04000FE0 RID: 4064
	public int OnlineRaceLoseRespectReward;

	// Token: 0x04000FE1 RID: 4065
	public int OnlineRaceLoseCurrencyReward;

	// Token: 0x04000FE2 RID: 4066
	public float[] OnlineRaceRewardMultPerTier;

	// Token: 0x04000FE3 RID: 4067
	public float OnlineRaceQMileRangeVariance;

	// Token: 0x04000FE4 RID: 4068
	public float OnlineRaceMultiplierIncPerWin;

	// Token: 0x04000FE5 RID: 4069
	public Tuning.OnlineRaceAiQuarterMileTime[] OnlineRaceQuarterMileTimePerTier;

	// Token: 0x04000FE6 RID: 4070
	public float OnlineRaceMultiplierMax;

	// Token: 0x04000FE7 RID: 4071
	public int OnlineRaceStreakContinue;

	// Token: 0x04000FE8 RID: 4072
	public int OnlineRaceFindCarsRetry;

	// Token: 0x04000FE9 RID: 4073
	public float OnlineRaceAiDifficultyMinChanceForExpert;

	// Token: 0x04000FEA RID: 4074
	public float OnlineRaceAiDifficultyMaxChanceForExpert;

	// Token: 0x04000FEB RID: 4075
	public bool EnableFacebookPhotoShare;

	// Token: 0x04000FEC RID: 4076
	public bool EnableFacebookInviteBanner;

	// Token: 0x04000FED RID: 4077
	public bool EnableTrialPay;

	// Token: 0x04000FEE RID: 4078
	public string TrialPayCountries;

	// Token: 0x04000FEF RID: 4079
	public int TrialPayTime;

	// Token: 0x04000FF0 RID: 4080
	public bool EnableChartboost;

	// Token: 0x04000FF1 RID: 4081
	public string OpenXHostNameIOS;

	// Token: 0x04000FF2 RID: 4082
	public string OpenXHostNameAndroid;

	// Token: 0x04000FF3 RID: 4083
	public string OpenXAdIdIOSLandscape;

	// Token: 0x04000FF4 RID: 4084
	public string OpenXAdIdAndroidLandscape;

	// Token: 0x04000FF5 RID: 4085
	public string achievementsToChallenge;

	// Token: 0x04000FF6 RID: 4086
	public string StoryRacesWithCarReq;

	// Token: 0x04000FF7 RID: 4087
	public string StoryRacesCarReq;

	// Token: 0x04000FF8 RID: 4088
	public int UseRandomPrestigeTotalCar;

	// Token: 0x04000FF9 RID: 4089
	public bool EnableUsedCarPrestige;

	// Token: 0x04000FFA RID: 4090
	public int MyCarsBatchSize;

	// Token: 0x04000FFB RID: 4091
	public float MyCarsBatchDelay;

	// Token: 0x04000FFC RID: 4092
	public float MyCarsRepositionDelay;

	// Token: 0x04000FFD RID: 4093
	public string PinkSlipProbabilityByNumRaces;

	// Token: 0x04000FFE RID: 4094
	public float RewardMultiplierOnLoss;

	// Token: 0x04000FFF RID: 4095
	public float HeistRewardMultiplierOnLoss;

	// Token: 0x04001000 RID: 4096
	public int FuelInventory_FuelBundle1_Count;

	// Token: 0x04001001 RID: 4097
	public int FuelInventory_FuelBundle1_Price_Base;

	// Token: 0x04001002 RID: 4098
	public int FuelInventory_FuelBundle1_Price_Current;

	// Token: 0x04001003 RID: 4099
	public bool FuelInventory_FuelBundle1_OnSale;

	// Token: 0x04001004 RID: 4100
	public int FuelInventory_FuelBundle2_Count;

	// Token: 0x04001005 RID: 4101
	public int FuelInventory_FuelBundle2_Price_Base;

	// Token: 0x04001006 RID: 4102
	public int FuelInventory_FuelBundle2_Price_Current;

	// Token: 0x04001007 RID: 4103
	public bool FuelInventory_FuelBundle2_OnSale;

	// Token: 0x04001008 RID: 4104
	public int FuelInventory_FuelBundle3_Count;

	// Token: 0x04001009 RID: 4105
	public int FuelInventory_FuelBundle3_Price_Base;

	// Token: 0x0400100A RID: 4106
	public int FuelInventory_FuelBundle3_Price_Current;

	// Token: 0x0400100B RID: 4107
	public bool FuelInventory_FuelBundle3_OnSale;

	// Token: 0x0400100C RID: 4108
	public int FuelInventory_OnlineFuelBundle1_Count;

	// Token: 0x0400100D RID: 4109
	public int FuelInventory_OnlineFuelBundle1_Price_Base;

	// Token: 0x0400100E RID: 4110
	public int FuelInventory_OnlineFuelBundle1_Price_Current;

	// Token: 0x0400100F RID: 4111
	public bool FuelInventory_OnlineFuelBundle1_OnSale;

	// Token: 0x04001010 RID: 4112
	public int FuelInventory_OnlineFuelBundle2_Count;

	// Token: 0x04001011 RID: 4113
	public int FuelInventory_OnlineFuelBundle2_Price_Base;

	// Token: 0x04001012 RID: 4114
	public int FuelInventory_OnlineFuelBundle2_Price_Current;

	// Token: 0x04001013 RID: 4115
	public bool FuelInventory_OnlineFuelBundle2_OnSale;

	// Token: 0x04001014 RID: 4116
	public int FuelInventory_OnlineFuelBundle3_Count;

	// Token: 0x04001015 RID: 4117
	public int FuelInventory_OnlineFuelBundle3_Price_Base;

	// Token: 0x04001016 RID: 4118
	public int FuelInventory_OnlineFuelBundle3_Price_Current;

	// Token: 0x04001017 RID: 4119
	public bool FuelInventory_OnlineFuelBundle3_OnSale;

	// Token: 0x02000252 RID: 594
	[global::EB.Serializable(Tag = "levelinfo")]
	[global::System.Serializable]
	public class LevelInfo
	{
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x00060320 File Offset: 0x0005E520
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x00060328 File Offset: 0x0005E528
		public int Level { get; set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x00060334 File Offset: 0x0005E534
		public string Name
		{
			get
			{
				return this.Level.ToString();
			}
		}

		// Token: 0x0400101A RID: 4122
		[global::EB.Serializable(Tag = "x")]
		public int XP;

		// Token: 0x0400101B RID: 4123
		[global::EB.Serializable(Tag = "r")]
		public int Reward;

		// Token: 0x0400101C RID: 4124
		[global::EB.Serializable(Tag = "ctr")]
		public int CarTokenReward;
	}

	// Token: 0x02000253 RID: 595
	[global::EB.Serializable(Tag = "mapicontoggle")]
	[global::System.Serializable]
	public class MapIconToggle
	{
		// Token: 0x0400101E RID: 4126
		[global::EB.Serializable(Tag = "m")]
		public string MapID;

		// Token: 0x0400101F RID: 4127
		[global::EB.Serializable(Tag = "a")]
		public bool IsActive;

		// Token: 0x04001020 RID: 4128
		[global::EB.Serializable(Tag = "u")]
		public bool USA_Only;
	}

	// Token: 0x02000254 RID: 596
	[global::EB.Serializable(Tag = "respectmult")]
	[global::System.Serializable]
	public class RespectMultiplier
	{
		// Token: 0x04001021 RID: 4129
		[global::EB.Serializable(Tag = "rspct")]
		public int Respect;

		// Token: 0x04001022 RID: 4130
		[global::EB.Serializable(Tag = "rwrd")]
		public float Multiplier = 1f;
	}

	// Token: 0x02000255 RID: 597
	[global::EB.Serializable(Tag = "olrs_cont")]
	[global::System.Serializable]
	public class OnlineRaceStreakContinueElement
	{
		// Token: 0x04001023 RID: 4131
		[global::EB.Serializable(Tag = "s")]
		public int Streak;

		// Token: 0x04001024 RID: 4132
		[global::EB.Serializable(Tag = "c")]
		public int ContinueCost = 2;
	}

	// Token: 0x02000256 RID: 598
	[global::EB.Serializable(Tag = "dailyrewardinfo")]
	[global::System.Serializable]
	public class DailyRewardInfo
	{
		// Token: 0x04001025 RID: 4133
		[global::EB.Serializable(Tag = "r")]
		public int[] Reward;
	}

	// Token: 0x02000257 RID: 599
	[global::EB.Serializable(Tag = "deliverytimeinfo")]
	[global::System.Serializable]
	public class DeliveryTimeInfo
	{
		// Token: 0x04001026 RID: 4134
		[global::EB.Serializable(Tag = "cls")]
		public int Class;

		// Token: 0x04001027 RID: 4135
		[global::EB.Serializable(Tag = "ds")]
		public int[] DeliverySeconds;
	}

	// Token: 0x02000258 RID: 600
	[global::EB.Serializable(Tag = "intropopupseqdata")]
	[global::System.Serializable]
	public class IntroPopupSequenceData
	{
		// Token: 0x04001028 RID: 4136
		[global::EB.Serializable(Tag = "ccn")]
		public PopupSequenceManager.ConditionClassName ConditionClass;

		// Token: 0x04001029 RID: 4137
		[global::EB.Serializable(Tag = "pn")]
		public string PopupName;

		// Token: 0x0400102A RID: 4138
		[global::EB.Serializable(Tag = "bgs")]
		public string BGScreenName;

		// Token: 0x0400102B RID: 4139
		[global::EB.Serializable(Tag = "so")]
		public bool ShowOnce;
	}

	// Token: 0x02000259 RID: 601
	[global::EB.Serializable(Tag = "onlineqmiletime")]
	[global::System.Serializable]
	public class OnlineRaceAiQuarterMileTime
	{
		// Token: 0x0400102C RID: 4140
		[global::EB.Serializable(Tag = "min")]
		public float Min;

		// Token: 0x0400102D RID: 4141
		[global::EB.Serializable(Tag = "max")]
		public float Max;
	}
}
