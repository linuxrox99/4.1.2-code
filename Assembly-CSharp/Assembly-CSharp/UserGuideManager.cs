using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200020C RID: 524
public class UserGuideManager : MonoBehaviour
{
	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00050394 File Offset: 0x0004E594
	// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x0005039C File Offset: 0x0004E59C
	public static UserGuideManager Instance { get; private set; }

	// Token: 0x06000DA4 RID: 3492 RVA: 0x000503A4 File Offset: 0x0004E5A4
	public void Awake()
	{
		UserGuideManager.Instance = this;
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x000503AC File Offset: 0x0004E5AC
	private void Start()
	{
		this.UpdateRacesPlayedAtLastSuggestion();
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x000503B4 File Offset: 0x0004E5B4
	// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x000503BC File Offset: 0x0004E5BC
	public bool CanDisplay
	{
		get
		{
			return this._canDisplay;
		}
		set
		{
			this._canDisplay = value;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x000503C8 File Offset: 0x0004E5C8
	// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x000503E0 File Offset: 0x0004E5E0
	public bool ShouldStayInGarage
	{
		get
		{
			if (this._stayInGarage)
			{
				this._stayInGarage = false;
				return true;
			}
			return false;
		}
		set
		{
			this._stayInGarage = value;
		}
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x000503EC File Offset: 0x0004E5EC
	public bool StartGuideOnLossRestart(global::EB.Action del)
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		if (Profile.Instance.Energy <= 0)
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		bool flag;
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			if (!flag)
			{
				flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			}
		}
		else
		{
			flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			if (!flag)
			{
				flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			}
		}
		if (flag)
		{
			this._onLossRestartCancel = del;
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x00050528 File Offset: 0x0004E728
	private bool GetRecommendedUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY[] userGuideUpgradeParts, ref CarDB.ENGINE_UPGRADE_CATEGORY recommendedUpgrade, ref int nextUpgradeLevel)
	{
		recommendedUpgrade = userGuideUpgradeParts[0];
		bool flag = false;
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in userGuideUpgradeParts)
		{
			int upgrade = Profile.Instance.Recipe.GetUpgrade(engine_UPGRADE_CATEGORY);
			if (upgrade < CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				if (!this.AlreadyDisplayedGuide(engine_UPGRADE_CATEGORY, upgrade + 1))
				{
					if (this.IsUnlocked(engine_UPGRADE_CATEGORY, upgrade + 1))
					{
						if (!this.IsWaitingForDelivery(engine_UPGRADE_CATEGORY))
						{
							if (engine_UPGRADE_CATEGORY == recommendedUpgrade)
							{
								flag = true;
								nextUpgradeLevel = Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1;
							}
							if (upgrade < Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) || this.AlreadyDisplayedGuide(recommendedUpgrade, Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1) || !this.IsUnlocked(recommendedUpgrade, Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1))
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1;
								flag = true;
							}
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x00050648 File Offset: 0x0004E848
	private bool GetAffordedRecommendedUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY[] userGuideUpgradeParts, CarEngineUpgrade carEngineUpgrade, int minUpgradeLevel, ref CarDB.ENGINE_UPGRADE_CATEGORY recommendedUpgrade, ref int nextUpgradeLevel)
	{
		recommendedUpgrade = userGuideUpgradeParts[0];
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in userGuideUpgradeParts)
		{
			int upgrade = Profile.Instance.Recipe.GetUpgrade(engine_UPGRADE_CATEGORY);
			if (upgrade < CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL && upgrade >= minUpgradeLevel)
			{
				if (!this.AlreadyDisplayedGuide(engine_UPGRADE_CATEGORY, upgrade + 1))
				{
					if (this.IsUnlocked(engine_UPGRADE_CATEGORY, upgrade + 1))
					{
						if (!this.IsWaitingForDelivery(engine_UPGRADE_CATEGORY))
						{
							CarEngineUpgrade.UpgradeAttributes upgradeAttributes = carEngineUpgrade.GetUpgradeDetails(engine_UPGRADE_CATEGORY, upgrade + 1) as CarEngineUpgrade.UpgradeAttributes;
							int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, upgrade + 1, 0f);
							int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, upgrade + 1, 0f);
							if (upgradeAttributes.BaseSoftCurrency != -1f && Profile.Instance.SoftCurrency >= softCurrency)
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = upgrade + 1;
								return true;
							}
							if (upgradeAttributes.BaseHardCurrency != -1f && Profile.Instance.HardCurrency >= hardCurrency)
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = upgrade + 1;
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x00050784 File Offset: 0x0004E984
	public bool StartGuideInGarage()
	{
		if (RaceManager.Instance == null)
		{
			return false;
		}
		this._onLossRestartCancel = null;
		if (RaceManager.Instance.HasPlayerWon())
		{
			return this.StartGuideOnWon();
		}
		return this.StartGuideOnLoss();
	}

	// Token: 0x06000DAE RID: 3502 RVA: 0x000507C8 File Offset: 0x0004E9C8
	private bool StartGuideOnLoss()
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return false;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		bool flag = false;
		if (raceDB != null)
		{
			if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				if (!flag)
				{
					flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				}
			}
			else
			{
				flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				if (!flag)
				{
					flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				}
			}
		}
		if (flag)
		{
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x0005092C File Offset: 0x0004EB2C
	private bool StartGuideOnWon()
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (!RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		if (this.BossPinkSlipRaceAvailable())
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return false;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		int num2 = ((!Profile.Instance.IsRaceWon(Tuning.Instance.UserGuideAlwaysPromptUntilRaceId)) ? (-1) : 0);
		bool affordedRecommendedUpgrade = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideOveralPartPriorityOrder, componentInChildren, num2, ref engine_UPGRADE_CATEGORY, ref num);
		if (affordedRecommendedUpgrade)
		{
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x00050A54 File Offset: 0x0004EC54
	private bool BossPinkSlipRaceAvailable()
	{
		foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
		{
			MapManager.Class @class = (MapManager.Class)((int)obj);
			if ((float)(Profile.Instance.GetBossPinkSlipExpiryTime(@class) - global::EB.Time.Now) > 0f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x00050AEC File Offset: 0x0004ECEC
	public void ResetDisplayedGuideList()
	{
		this._displayedGuide.Clear();
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x00050AFC File Offset: 0x0004ECFC
	private bool AlreadyDisplayedGuide(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return this._displayedGuide.Contains(this.GetDisplayedGuideText(category, upgradeLevel));
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x00050B14 File Offset: 0x0004ED14
	private string GetDisplayedGuideText(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return string.Concat(new object[]
		{
			CarDB.GetCarMetaData(Profile.Instance.ActiveRecipeHash).name,
			"_",
			category,
			"_",
			upgradeLevel
		});
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x00050B68 File Offset: 0x0004ED68
	private bool IsUnlocked(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return upgradeLevel < Tuning.Instance.LockedUpgradeIndex || UnlocksManager.Instance.IsUnlocked("ID_UI_REWARD_" + category.ToString() + "_UPGRADE_" + (upgradeLevel + 1).ToString());
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x00050BB8 File Offset: 0x0004EDB8
	private void AddDisplayedGuideText(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		if (this.AlreadyDisplayedGuide(category, upgradeLevel))
		{
			return;
		}
		this._displayedGuide.Add(this.GetDisplayedGuideText(category, upgradeLevel));
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x00050BDC File Offset: 0x0004EDDC
	private void DisplayPopup(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel, UserGuideManager.PromptType promptType)
	{
		UserGuideUpgradeUI component = ScreenManager.Instance.OpenPopup("UserGuideUpgradeUI", true).GetComponent<UserGuideUpgradeUI>();
		if (component != null)
		{
			string @string = Localizer.GetString("ID_UI_PERF_UPGRADE_" + category.ToString());
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (promptType == UserGuideManager.PromptType.HavingTrouble)
			{
				text = "ID_UI_GUIDE_SHOULD_UPGRADE";
				text3 = "ID_UI_PURCHASE_CONFIRM_DELIVER_DELIVERED_SHOW";
				string text4 = string.Empty;
				RaceDB.RACE_TYPE raceType = RaceManager.Instance.RaceData.RaceType;
				if (raceType != RaceDB.RACE_TYPE.DRAG)
				{
					if (raceType != RaceDB.RACE_TYPE.DRIFT)
					{
						text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE");
					}
					else
					{
						text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE_DRIFT");
					}
				}
				else
				{
					text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE_DRAG");
				}
				text2 = Localizer.Format(text, new object[]
				{
					text4,
					@string,
					this.GetPartDescription(category)
				});
			}
			else if (promptType == UserGuideManager.PromptType.YouCanAfford)
			{
				text = "ID_UI_GUIDE_SHOULD_AFFORD";
				text3 = "ID_UI_GARAGE_PARTS";
				text2 = Localizer.Format(text, new object[]
				{
					@string,
					this.GetPartDescription(category)
				});
			}
			component.SetUpgradeLevel(true, upgradeLevel);
			component.SetParameters("ID_UI_UPGRADE", @string, text2, this.GetThumbnailPath(category), 0, PopupScript.POPUP_TYPE.OK_CANCEL, text3, "ID_UI_BEGINNERSALE_NO_THANKS", delegate(PopupScript.CALLBACK_BUTTON pressedButton)
			{
				if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this._mustLoadPerformanceUpgradeScreen = true;
					this._recommendedEngineUpgrade = category;
					if (ScreenManager.Instance.IsScreenOpen("GarageUI"))
					{
						ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
						UICameraController.Instance.SelectionMade("PERFORMANCE");
					}
					else
					{
						Setup.Instance.LoadMainScene();
					}
				}
				else if (this._onLossRestartCancel != null)
				{
					this._onLossRestartCancel();
				}
			});
		}
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x00050D64 File Offset: 0x0004EF64
	public void SetPerformanceUpgradeScreenLoaded()
	{
		this._mustLoadPerformanceUpgradeScreen = false;
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x00050D70 File Offset: 0x0004EF70
	public bool MustLoadPerformanceUpgrade()
	{
		return this._mustLoadPerformanceUpgradeScreen;
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x00050D78 File Offset: 0x0004EF78
	public CarDB.ENGINE_UPGRADE_CATEGORY GetRecommendedEngineUpgrade()
	{
		return this._recommendedEngineUpgrade;
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x00050D80 File Offset: 0x0004EF80
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x06000DBB RID: 3515 RVA: 0x00050DBC File Offset: 0x0004EFBC
	private bool IsWaitingForDelivery(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = Profile.Instance.Recipe._upgradeTimesList[(int)engineUpgradeCategory];
		return num != 0 && global::EB.Time.Now < num;
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x00050DEC File Offset: 0x0004EFEC
	private string GetPartDescription(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return Localizer.GetString("ID_UI_GUIDE_ENGINE");
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return Localizer.GetString("ID_UI_GUIDE_INTAKE");
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return Localizer.GetString("ID_UI_GUIDE_EXHAUST");
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return Localizer.GetString("ID_UI_GUIDE_GEARBOX");
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return Localizer.GetString("ID_UI_GUIDE_FLYWHEEL");
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return Localizer.GetString("ID_UI_GUIDE_TIRES");
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return Localizer.GetString("ID_UI_GUIDE_BODY");
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return Localizer.GetString("ID_UI_GUIDE_NITROUS");
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return Localizer.GetString("ID_UI_GUIDE_SUSPENSION");
		default:
			global::EB.Debug.LogError("Could not find string ID for category {0}!", new object[] { category.ToString() });
			return string.Empty;
		}
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x00050EB0 File Offset: 0x0004F0B0
	private bool CurrentPhaseConditionsAreMet(out UserGuideManager.PromptType promptType)
	{
		promptType = UserGuideManager.PromptType.Null;
		if (this.DoFirstDragLossPrompt() || this.DoFirstDriftLossPrompt())
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		switch (this.GetCurrentPhase())
		{
		case 0:
			return this.PhaseZeroConditions(ref promptType);
		case 1:
			return this.PhaseOneConditions(ref promptType);
		case 2:
			return this.PhaseTwoConditions(ref promptType);
		case 3:
			return this.PhaseThreeConditions(ref promptType);
		default:
			return false;
		}
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x00050F20 File Offset: 0x0004F120
	private bool PhaseZeroConditions(ref UserGuideManager.PromptType promptType)
	{
		if (this.GetRacesSinceLastSuggestion() == 2)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x00050F34 File Offset: 0x0004F134
	private bool PhaseOneConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.STORY && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSSES) % 2f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 3)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x00050F98 File Offset: 0x0004F198
	private bool PhaseTwoConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 3f == 0f)
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 2f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 4)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x00051018 File Offset: 0x0004F218
	private bool PhaseThreeConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 5f == 0f)
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 3f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 6)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x00051098 File Offset: 0x0004F298
	private bool DoFirstDragLossPrompt()
	{
		if (!UnlocksManager.Instance.IsUnlocked("tutorial_drag_upgrade"))
		{
			RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
			if (raceData != null && !RaceManager.Instance.HasPlayerWon() && raceData.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				UnlocksManager.Instance.Unlock("tutorial_drag_upgrade");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x000510F8 File Offset: 0x0004F2F8
	private bool DoFirstDriftLossPrompt()
	{
		if (!UnlocksManager.Instance.IsUnlocked("tutorial_drift_upgrade"))
		{
			RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
			if (raceData != null && !RaceManager.Instance.HasPlayerWon() && raceData.RaceType == RaceDB.RACE_TYPE.DRIFT)
			{
				UnlocksManager.Instance.Unlock("tutorial_drift_upgrade");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x00051158 File Offset: 0x0004F358
	private int GetCurrentPhase()
	{
		if (StatManager.Instance.GetStat(StatManager.STAT_TYPE.WINS) < 7f)
		{
			return 0;
		}
		if (!Profile.Instance.IsRaceWon("e_story_06"))
		{
			return 1;
		}
		if (!Profile.Instance.IsRaceWon("d_story_01"))
		{
			return 2;
		}
		return 3;
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x000511AC File Offset: 0x0004F3AC
	private void UpdateRacesPlayedAtLastSuggestion()
	{
		this._racesPlayedAtLastSuggestion = (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED);
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x000511C0 File Offset: 0x0004F3C0
	private int GetRacesSinceLastSuggestion()
	{
		return (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED) - this._racesPlayedAtLastSuggestion;
	}

	// Token: 0x04000C47 RID: 3143
	private List<string> _displayedGuide = new List<string>();

	// Token: 0x04000C48 RID: 3144
	private bool _canDisplay;

	// Token: 0x04000C49 RID: 3145
	private bool _mustLoadPerformanceUpgradeScreen;

	// Token: 0x04000C4A RID: 3146
	private CarDB.ENGINE_UPGRADE_CATEGORY _recommendedEngineUpgrade;

	// Token: 0x04000C4B RID: 3147
	private global::EB.Action _onLossRestartCancel;

	// Token: 0x04000C4C RID: 3148
	private int _racesPlayedAtLastSuggestion;

	// Token: 0x04000C4D RID: 3149
	private bool _stayInGarage;

	// Token: 0x0200020D RID: 525
	private enum PromptType
	{
		// Token: 0x04000C50 RID: 3152
		Null,
		// Token: 0x04000C51 RID: 3153
		HavingTrouble,
		// Token: 0x04000C52 RID: 3154
		YouCanAfford
	}
}
