using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002BD RID: 701
public class MapUI : MonoBehaviour
{
	// Token: 0x170002DA RID: 730
	// (get) Token: 0x06001428 RID: 5160 RVA: 0x0007D840 File Offset: 0x0007BA40
	public static MapUI Instance
	{
		get
		{
			return MapUI._instance;
		}
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06001429 RID: 5161 RVA: 0x0007D848 File Offset: 0x0007BA48
	// (set) Token: 0x0600142A RID: 5162 RVA: 0x0007D850 File Offset: 0x0007BA50
	public bool IgnoreInput
	{
		get
		{
			return this._ignoreInput;
		}
		set
		{
			this._ignoreInput = value;
			if (this._tournamentInfoTab != null)
			{
				this._tournamentInfoTab.GetComponent<TournamentInfoTab>()._allowInput = !this._ignoreInput;
			}
			if (this._raceWarsInfoTab != null)
			{
				this._raceWarsInfoTab.GetComponent<RaceWarsInfoTab>()._allowInput = !this._ignoreInput;
			}
		}
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x0007D8B8 File Offset: 0x0007BAB8
	private void Awake()
	{
		MapUI._instance = this;
		this.OrigLabelColor = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[0], "Label")).color;
		this._transitioning = false;
		this.IgnoreInput = false;
		this._pinkSlipRaceClicked = false;
		this._emitter = base.GetComponent<AudioEmitter>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "MapTopBarUI");
		if (objectExactMatch != null)
		{
			this._mapTopUI = objectExactMatch.GetComponent<MapTopBarUI>();
		}
		this._rwChallengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x0007D94C File Offset: 0x0007BB4C
	private void Start()
	{
		this.IgnoreInput = true;
		this._raceCompletedFlagGameObj = Util.GetObjectExactMatch(base.gameObject, "RaceCompletedFlag");
		this._BGSelected = Util.GetObjectExactMatch(this._raceSelector, "BG_Selected");
		this._heistHardRewardGameObj = Util.GetObjectExactMatch(base.gameObject, "heistHardReward");
		this._tournamentInfoTab = Util.GetObjectExactMatch(base.gameObject, "TournamentInfoTab");
		this._raceWarsInfoTab = Util.GetObjectExactMatch(base.gameObject, "RaceWarsInfoTab");
		if (RaceWarsManager.Instance.ShouldDisplayInfoTab())
		{
			OnlineRaceManager.Instance.ResetTimer();
			NGUITools.SetActive(this._raceWarsInfoTab, true);
		}
		else
		{
			NGUITools.SetActive(this._raceWarsInfoTab, false);
		}
		this._zoomIcon = this._zoomButton.GetComponentInChildren<UISprite>();
		this._infoPanel.GetComponent<UIAnchor>().enabled = false;
		this._infoPanelOrigLoc = this._infoPanel.transform.localPosition;
		this._infoPanel.transform.localPosition = new Vector3(0f, -784f, 0f);
		foreach (MapIcon mapIcon in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			mapIcon.Initialize();
		}
		MapManager.Instance.LerpRegionColors(false, 1f);
		MapManager.Instance.CalculateMapBounds();
		NGUITools.SetActive(this._overlayPanel, false);
		NGUITools.SetActive(this._heistHardRewardGameObj, false);
		this.SetInitialColor();
		this._zoomIcon.enabled = false;
		NGUITools.SetActive(this._raceCompletedFlagGameObj, false);
		global::EB.Sequence.Component.Activate(base.gameObject, "MapUIOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine(this.WaitToAnimateIn(2f));
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x0007DB08 File Offset: 0x0007BD08
	private void Update()
	{
		this.ManageRWChallengeTimeOut();
		if (!this._ignoreInput && this._currentMapInfo != null && this._currentRace != null && ScreenManager.Instance.GetActivePopup() == null && FastGamepad.ActivateButtonPressed() && ScreenManager.Instance.GetActiveScreen() == base.gameObject)
		{
			this.OnRaceClicked();
		}
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x0007DB7C File Offset: 0x0007BD7C
	private void ManageRWChallengeTimeOut()
	{
		if (!Tuning.Instance.RaceWarsToggle || !RaceWarsManager.Instance.RaceWarsOn)
		{
			return;
		}
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x0007DBA0 File Offset: 0x0007BDA0
	public bool ShouldDisplayRaceWarsChallenge()
	{
		return RaceWarsManager.Instance.RaceWarsOn && this._rwChallengeInfo != null && this._rwChallengeInfo.challengeActive && !this._rwChallengeInfo.wasChallengeDisplayed;
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x0007DBE0 File Offset: 0x0007BDE0
	private IEnumerator WaitToAnimateIn(float delay)
	{
		this._transitioning = false;
		yield return new WaitForEndOfFrame();
		foreach (MapIcon mi in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			mi.transform.localScale = Vector3.zero;
		}
		this._zoomButtonOrigLoc = this._zoomButton.transform.localPosition;
		this._zoomButton.GetComponent<UIAnchor>().enabled = false;
		this._zoomButton.transform.localPosition = new Vector3(this._zoomButtonOrigLoc.x - 300f, this._zoomButtonOrigLoc.y, this._zoomButtonOrigLoc.z);
		this.ToggleZoomButton(false);
		this.Show(delay);
		yield return new WaitForSeconds(1f);
		if (ScreenManager.Instance.IsLoadingScreenOn())
		{
			ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
		}
		yield return new WaitForSeconds(1f);
		if (this._mapTopUI != null)
		{
			this._mapTopUI.Initialize();
		}
		yield break;
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x0007DC0C File Offset: 0x0007BE0C
	public void Show(float delay)
	{
		AnimatePosition.Do(this._zoomButton, EZAnimation.ANIM_MODE.To, this._zoomButtonOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay + 0.25f, null, null);
		AnimatePosition.Do(this._infoPanel, EZAnimation.ANIM_MODE.To, this._infoPanelOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, delegate(EZAnimation obj)
		{
			bool flag = RaceWarsManager.Instance.RaceWarsOn && !RaceWarsManager.Instance.RWChallengeInfo.challengeActive && Profile.Instance.IsRaceWon("e_story_06") && Profile.Instance.OnlineFuel > 0;
			if (global::ObjectivesManager.Instance.ShouldShowObjectiveScreen && TutorialManager.Instance.IsTutorialCompleted() && (!flag || RaceWarsManager.Instance.CompletedFTE))
			{
				foreach (global::ObjectivesManager.ObjectiveData objectiveData in global::ObjectivesManager.Instance.Objectives)
				{
					if (objectiveData.Objective.IsComplete && !objectiveData.Rewarded && !this.ShouldDisplayRaceWarsChallenge())
					{
						ScreenManager.Instance.OpenScreen("DailyGoalUI", true);
						break;
					}
				}
			}
			if (this._tournamentInfoTab != null && TutorialManager.Instance.IsTutorialCompleted())
			{
				TournamentInfoTab component = this._tournamentInfoTab.GetComponent<TournamentInfoTab>();
				component.DisplayTournamentInfo();
			}
		});
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x0007DC78 File Offset: 0x0007BE78
	public void Hide(float delay)
	{
		AnimatePosition.Do(this._infoPanel, EZAnimation.ANIM_MODE.By, new Vector3(0f, -400f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
		AnimatePosition.Do(this._zoomButton, EZAnimation.ANIM_MODE.To, new Vector3(this._zoomButtonOrigLoc.x - 300f, this._zoomButtonOrigLoc.y, this._zoomButtonOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x0007DD08 File Offset: 0x0007BF08
	public IEnumerator DisplayMapElements(bool show)
	{
		global::EB.Debug.LogWarning("DisplayMapElements: " + show, new object[0]);
		float delay = 0f;
		float duration = 0f;
		this._mapTopUI.ToggleInput(false);
		yield return new WaitForEndOfFrame();
		foreach (GameObject mapElement in GameObject.FindGameObjectsWithTag("MapElement"))
		{
			Vector3 selectedScale = ((!show) ? (Vector3.one * 0.001f) : new Vector3(150f, 150f, 1f));
			Vector3 notSelectedScale = ((!show) ? (Vector3.one * 0.001f) : new Vector3(150f, 150f, 1f));
			Vector3 vector = ((!show) ? (Vector3.up * 100f) : (Vector3.up * -100f));
			if (show)
			{
				mapElement.transform.localScale = Vector3.zero;
				delay = 0.3f;
				duration = 0.5f;
				string mapId = mapElement.GetComponent<MapIcon>().Parent._mapId;
				if (mapId.StartsWith(MapManager.GetClassPrefix(this._mapTopUI._currentClass)) && MapManager.Instance.IsMapIDEnabled(mapId))
				{
					MapManager.Instance.ShowOnMap(mapId);
					mapElement.GetComponent<MapIcon>().CheckNewMissionConditions();
					if (mapElement.GetComponent<MapIcon>().IsSelected)
					{
						AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, selectedScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), global::UnityEngine.Random.Range(delay, duration), global::UnityEngine.Random.Range(0f, delay), null, null);
					}
					else
					{
						AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, notSelectedScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), global::UnityEngine.Random.Range(delay, duration), global::UnityEngine.Random.Range(0f, delay), null, null);
					}
				}
				else
				{
					MapManager.Instance.HideOnMap(mapId);
				}
			}
			else
			{
				mapElement.GetComponent<MapIcon>().Select(false);
				mapElement.GetComponent<MapIcon>().ToggleNewMissionMessage(false);
				mapElement.transform.localScale = new Vector3(150f, 150f, 1f);
				delay = 0.15f;
				duration = 0.35f;
				if (mapElement.GetComponent<MapIcon>().IsSelected)
				{
					AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, selectedScale, new EZAnimation.Interpolator(EZAnimation.linear), duration, delay, null, null);
				}
				else
				{
					AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, notSelectedScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), duration, delay, null, null);
				}
			}
		}
		if (show)
		{
			yield return new WaitForSeconds(delay + duration);
			yield return new WaitForEndOfFrame();
			this._mapTopUI.ToggleInput(true);
			global::EB.Sequence.Component.Activate(base.gameObject, "MapUIReady", typeof(SequenceEvent_GameEvent));
			if (RaceWarsManager.Instance.RaceWarsOn && this._raceWarsInfoTab != null && this._raceWarsInfoTab.activeInHierarchy)
			{
				GameObject rwInfoHolder = Util.GetObjectExactMatch(this._raceWarsInfoTab, "GlobalHolder");
				if (rwInfoHolder != null)
				{
					TweenPosition tween = rwInfoHolder.GetComponent<TweenPosition>();
					tween.Play(true);
				}
			}
			if (this.ShouldDisplayRaceWarsChallenge())
			{
				this._ignoreInput = false;
				this.OnRaceClicked();
				yield break;
			}
		}
		this.IgnoreInput = false;
		yield break;
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x0007DD34 File Offset: 0x0007BF34
	private void OnOpenScreen()
	{
		if (this.ShouldDisplayRaceWarsChallenge())
		{
			this._mapTopUI._currentClass = MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass);
		}
	}

	// Token: 0x06001435 RID: 5173 RVA: 0x0007DD68 File Offset: 0x0007BF68
	public void OnInfoTabToggled(bool isInfoOpen)
	{
		this._tournamentInfoTab.GetComponent<TournamentInfoTab>().DisplayTournamentInfo();
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x0007DD7C File Offset: 0x0007BF7C
	private void OnRaceClicked()
	{
		if (this._ignoreInput)
		{
			return;
		}
		Telemetry.Event("map/" + this._currentMapInfo.mapId, 1, null);
		if (this._currentMapInfo.raceType == MapDBObject.RaceType.NonRaceExternalLink)
		{
			this.ProcessLink(this._currentMapInfo);
			return;
		}
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		int @class = (int)MapManager.GetClass(this._currentMapInfo.mapId);
		bool flag = num == @class;
		bool flag2 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS;
		if (!flag2)
		{
			bool flag3 = this._currentRace != null && this._currentRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK;
			if (flag3)
			{
				if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && flag)
				{
					ScreenManager.Instance.OpenScreen("MyCarsUI", false);
					UICameraController.Instance.SelectionMade("MY_CARS");
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
					return;
				}
				if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
				{
					global::EB.Debug.Log("Trials not active. Opening Tournament page", new object[0]);
					ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, false);
					return;
				}
			}
			bool flag4 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.DAILY;
			if (num != @class && !flag4 && !flag2)
			{
				ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format((@class != 6) ? "ID_UI_MAP_CAR_REQUIRED_DESC" : "ID_UI_MAP_PROMOTE_REQUIRED_DESC", new object[] { @class }), true, null);
			}
			else
			{
				if (this._currentRace.raceMode == RaceDB.RACE_MODE.STORY && (!RaceDB.IsPIRequirementMet(this._currentRace) || !RaceDB.IsSuspensionRequirementMet(this._currentRace)))
				{
					ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
					UICameraController.Instance.SelectionMade("PERFORMANCE");
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
					return;
				}
				if (!flag2)
				{
					CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(Profile.Instance.CurrentRaceId);
					CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.ActiveRecipeHash);
					global::EB.Debug.LogWarning("requiredCar is " + ((storyCar == null) ? "none" : storyCar.name), new object[0]);
					string text = ((!string.IsNullOrEmpty(carMetaData.unlockName)) ? carMetaData.unlockName : string.Empty);
					if (storyCar != null && carMetaData != null && !text.Equals(storyCar.name) && !carMetaData.name.Equals(storyCar.name))
					{
						ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format("ID_UI_MAP_STORY_CAR_REQUIRED_DESC", new object[] { storyCar.friendlyName }), true, null);
					}
					else
					{
						bool flag5 = RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.ONLINE;
						bool flag6 = ((!flag5 || !Tuning.Instance.UseOnlineFuel) ? (Profile.Instance.Energy > 0) : (Profile.Instance.OnlineFuel > 0));
						if (!Tuning.Instance.DailyRacesCostFuel && flag4)
						{
							flag6 = true;
						}
						if (flag6)
						{
							this.IgnoreInput = true;
							this.Hide(0f);
							base.StartCoroutine(this.DisplayMapElements(false));
							if (Hub.Instance.LoginManager.LoginState == LoginState.LoggedIn && flag5)
							{
								base.StartCoroutine(this.GetOnlineRecipes());
							}
							else if (RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
							{
								this._pinkSlipRaceClicked = true;
								global::EB.Sequence.Component.Activate(base.gameObject, "StartBossPinkSlipSequence", typeof(SequenceEvent_GameEvent));
							}
							else
							{
								global::EB.Sequence.Component.Activate(base.gameObject, "OnMapRaceClicked", typeof(SequenceEvent_GameEvent));
								this.StartRace();
							}
						}
						else
						{
							AudioControl.PlayOutOfFuel();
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
									component.SetSource(Profile.Instance.CurrentRaceId);
									component.SetDisableBackButtonOnClose(false);
									if (flag5)
									{
										component.SetTab(FuelInventoryTab.FuelType.PVP);
									}
									else
									{
										component.SetTab(FuelInventoryTab.FuelType.PVE);
									}
								}
							}
						}
					}
				}
			}
			return;
		}
		if (CarManager.Instance.OwnedCarsInClass(MapManager.GetCarClassFromRaceClass(MapManager.GetClass(this._currentMapInfo.mapId))).Count <= 0)
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format((@class != 6) ? "ID_UI_MAP_CAR_REQUIRED_DESC" : "ID_UI_MAP_PROMOTE_REQUIRED_DESC", new object[] { @class }), true, null);
			return;
		}
		MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass);
		if (RaceWarsManager.Instance.RWChallengeInfo.challengeActive && raceClassFromCarClass != (MapManager.Class)@class)
		{
			this._raceWarsChallengeRedirect = true;
			this.IgnoreInput = true;
			this._mapTopUI.OnClassSelected(MapManager.GetRaceClassFromCarClass(RaceWarsManager.Instance.RWChallengeInfo.carClass), true, true, false);
			return;
		}
		MapManager.Class class2 = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string mapId = MapManager.GetMapId(class2, RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG);
		this.SetRaceBtnLabel("ID_UI_MAP_SEARCH_RACEWARS");
		if (this._rwChallengeInfo.currOpponents == null || this._rwChallengeInfo.currOpponents.Count == 0)
		{
			base.StartCoroutine(RaceWarsManager.Instance.PrepareRaceWarsChallenge(mapId, true));
		}
		else
		{
			base.StartCoroutine(RaceWarsManager.Instance.PrepareRaceWarsChallenge(mapId, false));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnChallengeClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x0007E384 File Offset: 0x0007C584
	private void ProcessLink(MapDBObject.MapInfo _mapInfo)
	{
		if (_mapInfo.mapId == "special_movies")
		{
			Application.OpenURL(Tuning.Instance.PROMO_URL_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_trailer")
		{
			Application.OpenURL(Tuning.Instance.URL_TRAILER_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_soundtrack")
		{
			Application.OpenURL(Tuning.Instance.URL_SOUNDTRACK_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_amc")
		{
			Application.OpenURL(Tuning.Instance.URL_AMC_GOOGLE);
		}
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x0007E430 File Offset: 0x0007C630
	private void StartRace()
	{
		bool flag = RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.ONLINE;
		bool flag2 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.DAILY;
		bool flag3;
		if (flag2 && !Tuning.Instance.DailyRacesCostFuel)
		{
			flag3 = true;
		}
		else if (flag)
		{
			flag3 = Profile.Instance.UseOnlineFuel(1, Profile.Instance.CurrentRaceId, false);
			OnlineRaceManager.Instance.ResetTimer();
			OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
			int num = Mathf.RoundToInt((float)RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
			if (num < 0)
			{
				num += Mathf.RoundToInt((float)num * OnlineRaceManager.Instance.Multiplier);
				Profile.Instance.AddFailsafeRespect(num);
			}
		}
		else
		{
			flag3 = Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId, false, false);
		}
		if (flag3)
		{
			if (this._raceWarsInfoTab != null)
			{
				NGUITools.SetActive(this._raceWarsInfoTab, false);
			}
			if (this._tournamentInfoTab != null)
			{
				NGUITools.SetActive(this._tournamentInfoTab, false);
			}
			if (this._mapTopUI != null)
			{
				NGUITools.SetActive(this._mapTopUI.gameObject, false);
			}
			UICameraController.Instance.RaceHit();
			ScreenManager.Instance.ClearPersistentScreens();
			if (Tuning.Instance.RaceWarsToggle && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.IsRaceWon("e_story_06"))
			{
				this._rwChallengeInfo.racesBeforeChallenge++;
			}
		}
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x0007E5F0 File Offset: 0x0007C7F0
	private IEnumerator GetOnlineRecipes()
	{
		RaceDB.RaceData raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		yield return OnlineRaceManager.Instance.FindCar(MapManager.GetCarClassFromRaceClass(raceData.raceClass), delegate(CarManager.CarRecord selectedRecord)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (selectedRecord != null)
			{
				selectedRecord.recipe.SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION));
				selectedRecord.recipe.SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
				selectedRecord.recipe.SanitizeRecipe();
				CarManager.Instance.OnlinePlayerRecord = selectedRecord;
				bool flag = false;
				if (OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0)
				{
					int num = OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now;
					flag = num <= 0 || OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST;
				}
				if (flag)
				{
					GameObject gameObject = ScreenManager.Instance.OpenPopup("StreakEndedUI", true);
					StreakEndedUI component = gameObject.GetComponent<StreakEndedUI>();
					component.SetCallback(delegate(PopupScript.CALLBACK_BUTTON cbButton)
					{
						global::EB.Debug.Log("streak ended UI callback: " + cbButton.ToString(), new object[0]);
						if (cbButton != PopupScript.CALLBACK_BUTTON.CLOSE)
						{
							this.StartRace();
						}
						else
						{
							this.Show(0f);
							base.StartCoroutine(this.DisplayMapElements(true));
							this.IgnoreInput = false;
						}
					});
				}
				else
				{
					this.StartRace();
				}
			}
			else
			{
				this.IgnoreInput = false;
				global::EB.Debug.LogWarning("No player recipes found that matches quartermile times", new object[0]);
				ScreenManager.Instance.ShowError("ID_UI_ERROR_ONLINE_RECIPE", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					this.Show(0f);
					base.StartCoroutine(this.DisplayMapElements(true));
				});
			}
		});
		yield break;
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x0007E60C File Offset: 0x0007C80C
	public void LoadRace()
	{
		ScreenManager.Instance.CloseAllScreens();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x0007E640 File Offset: 0x0007C840
	public void UpdateInfoPanel(MapDBObject.MapInfo selectedMap, MapSubIcon subIcon = null)
	{
		this._currentRace = this.GetCurrentRace(selectedMap, subIcon);
		if (selectedMap.raceType == MapDBObject.RaceType.NonRaceExternalLink)
		{
			this.UpdateNonRaceInfo(this._currentRace);
			return;
		}
		this.UpdateRaceInfo(this._currentRace);
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x0007E678 File Offset: 0x0007C878
	public void SetRaceBtnLabel(string label)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		if (objectExactMatch != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(objectExactMatch, "Label"));
			if (uilabel != null)
			{
				uilabel.text = label;
			}
		}
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x0007E6C8 File Offset: 0x0007C8C8
	public void UpdateNonRaceInfo(RaceDB.RaceData selectedRace)
	{
		global::EB.Debug.Log("UPDATING NON RACE INFO", new object[0]);
		NGUITools.SetActive(this._raceCompletedFlagGameObj, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		if (selectedRace.raceID.Equals("special_soundtrack"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_LISTEN";
		}
		else if (selectedRace.raceID.Equals("special_movies"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = Localizer.GetString(Tuning.Instance.PROMO_BUTTON);
		}
		else if (selectedRace.raceID.Equals("special_amc"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_GO";
		}
		else if (selectedRace.raceID.Equals("special_trailer"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_WATCH";
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "RewardOnline"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "FLAG_scale"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "StreakEnded"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "STREAK"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		Util.GetObjectExactMatch(base.gameObject, "DETAILED_DESCRIPTION").transform.localPosition = new Vector3(-284f, 151f, 0f);
		this._selectorBack_btn.isEnabled = false;
		this._selectorNext_btn.isEnabled = false;
		this._classFlag.color = Color.clear;
		this._classTitle.text = string.Empty;
		if (selectedRace.raceID.Equals("special_movies"))
		{
			this._description.text = Localizer.GetString(Tuning.Instance.PROMO_TITLE);
			this._detailedDescription.text = Localizer.GetString(Tuning.Instance.PROMO_DESCRIPTION);
		}
		else
		{
			this._description.text = selectedRace.title;
			this._detailedDescription.text = Localizer.GetString("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION");
		}
		if (!this._usedRaceThumbnails.Contains(selectedRace.raceIcon))
		{
			this._usedRaceThumbnails.Add(selectedRace.raceIcon);
		}
		global::EB.Debug.Log("Loading thumbnail: " + selectedRace.raceIcon, new object[0]);
		TexturePoolManager.Instance.LoadTexture(selectedRace.raceIcon, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
		this._raceSelector.SetActive(false);
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = false;
		this._softReward.text = string.Empty;
		this._hardReward.text = string.Empty;
		this.SetDifficulty(0);
		this.SetClass(RaceDB.GetRaceDB(selectedRace.raceID).raceClass);
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x0007EA20 File Offset: 0x0007CC20
	public void UpdateRaceInfo(RaceDB.RaceData selectedRace)
	{
		if (selectedRace == null)
		{
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		if (objectExactMatch != null)
		{
			AudioEmitter component = objectExactMatch.GetComponent<AudioEmitter>();
			if (component != null)
			{
				if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					component.enabled = false;
				}
				else
				{
					component.enabled = true;
				}
			}
		}
		bool flag = MapManager.Instance.IsSeriesCompleted(selectedRace);
		NGUITools.SetActive(this._raceCompletedFlagGameObj, Profile.Instance.IsRaceWon(selectedRace.raceID));
		global::EB.Debug.Log("UPDATING RACE INFO", new object[0]);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		NGUITools.SetActive(objectExactMatch2, !flag);
		UILabel component2 = Util.GetObjectExactMatch(objectExactMatch2, "Label").GetComponent<UILabel>();
		component2.text = "ID_UI_MAP_RACE";
		component2.MakePixelPerfect();
		if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			component2.text = "ID_UI_MAP_CHALLENGE";
			if (NGUIMath.CalculateAbsoluteWidgetBounds(component2.transform).size.x > 0.5f)
			{
				component2.transform.localScale = new Vector3(28f, 28f, 1f);
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "RewardOnline");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "STREAK");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "StreakEnded");
		bool flag2 = false;
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		int @class = (int)MapManager.GetClass(this._currentMapInfo.mapId);
		bool flag3 = num == @class;
		bool flag4 = selectedRace.AiCarType == RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS || selectedRace.AiCarType == RaceDB.CAR_TYPE.PINK_SLIP_MATCHED;
		int difficulty = this.GetDifficulty(selectedRace, flag4);
		if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch5, false);
		}
		else if (selectedRace.raceMode != RaceDB.RACE_MODE.ONLINE)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), !flag);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch5, false);
		}
		else
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
			NGUITools.SetActive(objectExactMatch3, true);
			NGUITools.SetActive(objectExactMatch4, true);
			bool flag5 = (OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST || OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now <= 0) && OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0;
			NGUITools.SetActive(objectExactMatch5, flag5);
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			flag2 = TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId);
			this._showRaceSelector = false;
			bool flag6 = flag2 && TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && flag3;
			NGUITools.SetActive(this._raceCompletedFlagGameObj, flag6);
			if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
			{
				this.SetupClosedTestTrack();
			}
			else if (!flag2 || !flag3)
			{
				this.SetupActiveTestTrack(selectedRace);
			}
			else
			{
				this.SetupCompletedTestTrack();
			}
		}
		else
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		}
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "RequiredPI");
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "Suspension_Req");
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Reward");
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "LockIcon");
		if (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && !flag)
		{
			Color color = new Color(0.11f, 0.72f, 0.03f, 1f);
			UILabel component3 = Util.GetObjectExactMatch(objectExactMatch6, "PI_Label").GetComponent<UILabel>();
			UILabel component4 = Util.GetObjectExactMatch(objectExactMatch7, "Req_Label").GetComponent<UILabel>();
			CheckboxWidget component5 = Util.GetObjectExactMatch(objectExactMatch6, "CheckBox_PI").GetComponent<CheckboxWidget>();
			CheckboxWidget component6 = Util.GetObjectExactMatch(objectExactMatch7, "CheckBox_Sus").GetComponent<CheckboxWidget>();
			GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "PI_Icon");
			Color color2 = Tuning.Instance.TierColors[(int)Profile.Instance.Recipe.CarClass];
			int requiredPI = selectedRace.GetRequiredPI();
			int num2 = selectedRace.GetRequiredSuspensionLevel() + 1;
			if (RaceDB.IsPIRequirementMet(selectedRace))
			{
				component5.Check();
				component3.color = color;
			}
			else
			{
				component5.UnCheck();
				component3.color = Color.white;
			}
			if (RaceDB.IsSuspensionRequirementMet(selectedRace))
			{
				component6.Check();
				component4.color = color;
			}
			else
			{
				component6.UnCheck();
				component4.color = Color.white;
			}
			if (!RaceDB.IsSuspensionRequirementMet(selectedRace) || !RaceDB.IsPIRequirementMet(selectedRace))
			{
				Util.GetObjectExactMatch(objectExactMatch2, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_UPGRADE";
				NGUITools.SetActive(objectExactMatch9, !flag);
			}
			else
			{
				Util.GetObjectExactMatch(objectExactMatch2, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_RACE";
				NGUITools.SetActive(objectExactMatch9, false);
			}
			UIUtils.SetWidgetColor(objectExactMatch10, color2);
			NGUITools.SetActive(objectExactMatch6, true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
			component3.text = Localizer.FormatNumber((float)requiredPI, true);
			component4.text = Localizer.Format("ID_UI_MAP_SUSPENSION_REQ", new object[] { num2 });
			objectExactMatch8.transform.localPosition = new Vector3(145f, objectExactMatch8.transform.localPosition.y, objectExactMatch8.transform.localPosition.z);
			GameObject objectExactMatch11 = Util.GetObjectExactMatch(objectExactMatch8, "heistHardReward");
			objectExactMatch11.transform.localPosition = new Vector3(-10f, objectExactMatch11.transform.localPosition.y, objectExactMatch11.transform.localPosition.z);
			if (!this._usedRaceThumbnails.Contains("ui_misc/icon_lock3d"))
			{
				this._usedRaceThumbnails.Add("ui_misc/icon_lock3d");
				TexturePoolManager.Instance.LoadTexture("ui_misc/icon_lock3d", this, new global::EB.Action<Texture2D>(this.OnLockIconLoaded));
			}
		}
		else
		{
			NGUITools.SetActive(objectExactMatch9, false);
			objectExactMatch8.transform.localPosition = new Vector3(0f, objectExactMatch8.transform.localPosition.y, objectExactMatch8.transform.localPosition.z);
			NGUITools.SetActive(objectExactMatch6, false);
			if ((selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && (!flag2 || !flag3) && TournamentManager.Instance.Latest.IsActive()) || selectedRace.raceMode != RaceDB.RACE_MODE.TEST_TRACK)
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), true);
			}
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "FLAG_scale"), true);
		Util.GetObjectExactMatch(base.gameObject, "DETAILED_DESCRIPTION").transform.localPosition = new Vector3(-239f, 151f, 0f);
		this._selectorBack_btn.isEnabled = false;
		this._selectorNext_btn.isEnabled = false;
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorBack_btn.gameObject, "Background"));
		UISlicedSprite uislicedSprite2 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorBack_btn.gameObject, "Arrow"));
		if (uislicedSprite != null && uislicedSprite2 != null)
		{
			uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 0.25f);
			uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0.12f);
		}
		UISlicedSprite uislicedSprite3 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Background"));
		UISlicedSprite uislicedSprite4 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Arrow"));
		if (uislicedSprite3 != null && uislicedSprite4 != null)
		{
			uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 0.25f);
			uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 0.12f);
		}
		this._classFlag.color = Tuning.Instance.TierColors[Mathf.Clamp(selectedRace.raceClass - MapManager.Class.ONE, 0, 10)];
		UILabel classTitle = this._classTitle;
		int raceClass = (int)selectedRace.raceClass;
		classTitle.text = raceClass.ToString();
		this._description.text = selectedRace.title;
		CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(selectedRace.raceID);
		if (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && (!RaceDB.IsPIRequirementMet(selectedRace) || !RaceDB.IsSuspensionRequirementMet(selectedRace)))
		{
			this._detailedDescription.text = Localizer.GetString("ID_UI_MAP_LOCKED_RACE_DESCRIPTION");
		}
		else if (storyCar == null)
		{
			this._detailedDescription.text = Localizer.GetString("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION");
		}
		else
		{
			this._detailedDescription.text = Localizer.Format("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION", new object[] { storyCar.friendlyName });
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && flag3)
		{
			this._detailedDescription.text = "ID_UI_MAP_SUCCESSFULLY_COMPLETED";
		}
		else if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && !TournamentManager.Instance.Latest.IsActive())
		{
			UIUtils.SetLabelContents(this._detailedDescription.gameObject, "ID_UI_MAP_TEST_TRACK_CLOSED");
		}
		if (flag)
		{
			this._detailedDescription.text = "ID_UI_MAP_SERIES_COMPLETE";
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			if (selectedRace.raceID == "d_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_E_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "c_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_D_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "b_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_C_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "a_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_B_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "a_boss_pink_slip_02")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_A_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else
			{
				global::EB.Debug.LogError("Current RaceID does not match any valid pink slip race ID! RaceID = {0}", new object[] { selectedRace.raceID });
			}
		}
		if (!this._usedRaceThumbnails.Contains(selectedRace.raceIcon))
		{
			this._usedRaceThumbnails.Add(selectedRace.raceIcon);
		}
		TexturePoolManager.Instance.LoadTexture(selectedRace.raceIcon, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
		if (this._showRaceSelector)
		{
			List<string> list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			this._raceSelector.SetActive(true);
			if (this._showRaceSelectorArrows)
			{
				if (this._currentRaceIndex == 0)
				{
					if (list.Count > 1 && (Profile.Instance.IsRaceWon(RaceDB.GetRaceDB(list[this._currentRaceIndex]).raceID) || selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE))
					{
						this._selectorNext_btn.isEnabled = true;
						uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 1f);
						uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 1f);
					}
				}
				else if (this._currentRaceIndex > 0 && this._currentRaceIndex < list.Count - 1)
				{
					this._selectorBack_btn.isEnabled = true;
					uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 1f);
					if (Profile.Instance.IsRaceWon(RaceDB.GetRaceDB(list[this._currentRaceIndex]).raceID) || selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE)
					{
						this._selectorNext_btn.isEnabled = true;
						uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 1f);
						uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 1f);
					}
				}
				else
				{
					this._selectorBack_btn.isEnabled = true;
					uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 1f);
				}
				this._prevRaceBtnColor = uislicedSprite.color;
				this._nextRaceBtnColor = uislicedSprite3.color;
			}
			else
			{
				this._selectorNext_btn.isEnabled = false;
				this._selectorBack_btn.isEnabled = false;
			}
		}
		else
		{
			this.TurnOffRaceSelector();
		}
		if (this._raceSelector.activeSelf)
		{
			List<string> list2 = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			if (this._currentRaceIndex == list2.Count)
			{
				this._currentRaceIndex--;
			}
			Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[this._LastIndex], "Label")).color = this.OrigLabelColor;
			this._LastIndex = this._currentRaceIndex;
			if (this._BGSelectedAnim != null)
			{
				this._BGSelectedAnim.End();
			}
			int count = list2.Count;
			this.newestRaceIndex = 0;
			int num3 = 0;
			for (int i = 0; i < this._raceSelectorContainers.Count; i++)
			{
				if (count < i + 1)
				{
					this._raceSelectorContainers[i].SetActive(false);
				}
				else
				{
					num3++;
					this._raceSelectorContainers[i].SetActive(true);
					if (selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE)
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(false);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(true);
					}
					else if (this._currentRaceIndex > i)
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(false);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(true);
						this.newestRaceIndex = i + 1;
					}
					else if (!Profile.Instance.IsRaceWon(selectedRace.raceID))
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(true);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(false);
					}
				}
			}
			Util.GetObjectExactMatch(this._raceSelectorContainers[this.newestRaceIndex], "Locked").SetActive(false);
			Util.GetObjectExactMatch(this._raceSelectorContainers[this.newestRaceIndex], "Label").SetActive(true);
			int num4 = Mathf.Min(this._currentRaceIndex + 1, count);
			this._BGSelected.transform.parent = this._raceSelectorContainers[this._currentRaceIndex].transform;
			this._BGSelectedAnim = AnimatePosition.Do(this._BGSelected, EZAnimation.ANIM_MODE.FromTo, new Vector3(-1.86f, 1.4f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
			{
				this._currentRaceIndex = ((this._raceSelectorContainers.Count > this._currentRaceIndex) ? this._currentRaceIndex : (this._raceSelectorContainers.Count - 1));
				Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[this._currentRaceIndex], "Label")).color = Color.black;
			}));
			this.PositionRaceSelector(num3);
		}
		int num5 = ((!Profile.Instance.IsRaceWon(selectedRace.raceID)) ? selectedRace.softReward : selectedRace.softReward2);
		if (num5 < 10000)
		{
			this._softReward.text = num5.ToString("###,##0");
		}
		else
		{
			this._softReward.text = Localizer.Format("ID_UI_MAP_RACE_REWARD_THOUSANDS", new object[] { num5 / 1000 });
		}
		if (selectedRace.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			string mapId = MapManager.GetMapId(selectedRace.raceClass, RaceDB.RACE_MODE.STORY, RaceDB.RACE_TYPE.DRAG);
			int raceIndex = MapManager.Instance.GetRaceIndex(selectedRace.raceID);
			int mapRaceCount = MapManager.Instance.GetMapRaceCount(mapId);
			if (raceIndex + 1 >= mapRaceCount && selectedRace.raceClass != MapManager.Class.FIVE)
			{
				GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "FreeCarLabel");
				NGUITools.SetActive(objectExactMatch12, true);
				objectExactMatch12.GetComponent<UILabel>().text = Localizer.Format("ID_UI_MAP_FREE_CAR", new object[] { (int)(selectedRace.raceClass + 1) });
				NGUITools.SetActive(this._heistHardRewardGameObj, false);
				NGUITools.SetActive(this._softReward.gameObject, false);
				NGUITools.SetActive(this._hardReward.gameObject, false);
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CoinIcon"), false);
			}
			else
			{
				NGUITools.SetActive(this._softReward.gameObject, true);
				GameObject objectExactMatch13 = Util.GetObjectExactMatch(base.gameObject, "FreeCarLabel");
				NGUITools.SetActive(objectExactMatch13, false);
				int num6 = 0;
				if (!int.TryParse(selectedRace.heistReward, out num6))
				{
					num6 = 0;
				}
				int num7 = 0;
				if (!Profile.Instance.IsRaceWon(selectedRace.raceID) && int.TryParse(selectedRace.heistHardCurrencyReward, out num7))
				{
					this._hardReward.text = num7.ToString("###,##0");
					NGUITools.SetActive(this._hardReward.gameObject, true);
				}
				NGUITools.SetActive(this._heistHardRewardGameObj, num7 != 0);
			}
		}
		else
		{
			NGUITools.SetActive(this._heistHardRewardGameObj, false);
			NGUITools.SetActive(this._softReward.gameObject, true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CoinIcon"), true);
			GameObject objectExactMatch14 = Util.GetObjectExactMatch(base.gameObject, "FreeCarLabel");
			NGUITools.SetActive(objectExactMatch14, false);
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			UIUtils.SetLabelContents(objectExactMatch4, Localizer.Format("ID_UI_MAP_CURRENT_STREAK", new object[] { OnlineRaceManager.Instance.GetOnlineRaceTotalStreak().ToString("###,##0") }));
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch3, "Bonus"), Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetDisplayBonusForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() + 1) }));
			float multiplierForStreak = OnlineRaceUIHelper.GetMultiplierForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() + 1);
			float num8 = (float)((Profile.Instance.TotalWon(selectedRace.raceID) <= 0) ? selectedRace.xpReward : selectedRace.xpReward2);
			num8 *= Tuning.Instance.RaceXpMultiplier;
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch3, "TotalXp"), Mathf.RoundToInt(num8 * multiplierForStreak).ToString("###,##0"));
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch3, "TotalRespect"), Mathf.RoundToInt((float)selectedRace.respectReward * multiplierForStreak).ToString("###,##0"));
		}
		this._playerQuartermileTime = Profile.Instance.QuarterMileTime;
		GameObject objectExactMatch15 = Util.GetObjectExactMatch(base.gameObject, "Difficulty");
		GameObject objectExactMatch16 = Util.GetObjectExactMatch(base.gameObject, "RaceWarsChallenge");
		if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			this._description.text = "ID_UI_MAP_TITLE_RACEWARS";
			MapManager.Class class2 = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
			MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass);
			if (this._rwChallengeInfo.challengeActive && raceClassFromCarClass != class2)
			{
				Util.GetObjectExactMatch(objectExactMatch2, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_GO";
				UILabel detailedDescription = this._detailedDescription;
				string text = "ID_UI_MAP_CHALLENGE_ACTIVE";
				object[] array = new object[1];
				int num9 = 0;
				int num10 = (int)raceClassFromCarClass;
				array[num9] = num10.ToString();
				detailedDescription.text = Localizer.Format(text, array);
			}
			else
			{
				this._detailedDescription.text = "ID_UI_MAP_DESC_RACEWARS";
			}
			int num11 = RaceWarsManager.Instance.PlayerInfo.currentStreak % 3;
			if (objectExactMatch16 != null)
			{
				NGUITools.SetActive(objectExactMatch16, true);
			}
			if (objectExactMatch15 != null)
			{
				NGUITools.SetActive(objectExactMatch15, false);
			}
			this.SetRWStreakProgress(num11);
		}
		else if (selectedRace.raceMode != RaceDB.RACE_MODE.STORY)
		{
			if (objectExactMatch16 != null)
			{
				NGUITools.SetActive(objectExactMatch16, false);
			}
			if (objectExactMatch15 != null)
			{
				NGUITools.SetActive(objectExactMatch15, true);
			}
			this.SetDifficulty(difficulty);
		}
		else
		{
			if (objectExactMatch16 != null)
			{
				NGUITools.SetActive(objectExactMatch16, false);
			}
			if (objectExactMatch15 != null)
			{
				NGUITools.SetActive(objectExactMatch15, false);
			}
		}
		this.SetClass(RaceDB.GetRaceDB(selectedRace.raceID).raceClass);
		global::EB.Sequence.Component.Activate(base.gameObject, selectedRace.raceID, typeof(SequenceEvent_OnRaceSelected));
		if (this._currentRace.raceMode == RaceDB.RACE_MODE.RACE_WARS && this._raceWarsChallengeRedirect && MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass) == (MapManager.Class)@class)
		{
			this._raceWarsChallengeRedirect = false;
			this._ignoreInput = false;
			this.OnRaceClicked();
		}
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x000801F0 File Offset: 0x0007E3F0
	private void SetupActiveTestTrack(RaceDB.RaceData selectedRace)
	{
		this._currentRaceIndex = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TestTrackReward");
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(objectExactMatch, true);
		int count = this._currentMapInfo.raceIDList.Count;
		int carProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "ProgressDisplay");
		int epforTestTrack = TournamentManager.Instance.GetEPForTestTrack(RaceDB.GetRaceDB(selectedRace.raceID).raceClass, this._currentRaceIndex);
		UIUtils.SetLabelContents(objectExactMatch2, Localizer.FormatNumber((float)epforTestTrack, true));
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x000802A8 File Offset: 0x0007E4A8
	private void SetupCompletedTestTrack()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TestTrackReward");
		this.TurnOffRaceSelector();
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(objectExactMatch, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ProgressDisplay");
		this._detailedDescription.text = "ID_UI_MAP_SUCCESSFULLY_COMPLETED";
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch3, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_CHOOSE_CAR";
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x0008034C File Offset: 0x0007E54C
	private void SetupClosedTestTrack()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		UIUtils.SetLabelContents(this._detailedDescription.gameObject, "ID_UI_MAP_TEST_TRACK_CLOSED");
		this.TurnOffRaceSelector();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_INFO";
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x000803E4 File Offset: 0x0007E5E4
	private void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._raceThumbnail.mainTexture = texture;
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x00080400 File Offset: 0x0007E600
	private void OnLockIconLoaded(Texture2D t)
	{
		if (t != null)
		{
			Util.GetObjectExactMatch(base.gameObject, "LockIcon").GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x00080434 File Offset: 0x0007E634
	private void PositionRaceSelector(int visibleRaces)
	{
		int num = visibleRaces / 2;
		this._raceSelectorContainers[num].transform.localPosition = new Vector3(0f, this._raceSelectorContainers[num].transform.localPosition.y, 0f);
		Vector3 vector = this._raceSelectorContainers[num].transform.localPosition;
		for (int i = num + 1; i < visibleRaces; i++)
		{
			this._raceSelectorContainers[i].transform.localPosition = vector + new Vector3(44.1f, 0f, 0f);
			vector = this._raceSelectorContainers[i].transform.localPosition;
		}
		vector = this._raceSelectorContainers[num].transform.localPosition;
		for (int j = num - 1; j >= 0; j--)
		{
			this._raceSelectorContainers[j].transform.localPosition = vector + new Vector3(-44.1f, 0f, 0f);
			vector = this._raceSelectorContainers[j].transform.localPosition;
		}
		this._selectorBack_btn.transform.localPosition = this._raceSelectorContainers[0].transform.localPosition + new Vector3(-62.5f, 0f, 0f);
		this._selectorNext_btn.transform.localPosition = this._raceSelectorContainers[visibleRaces - 1].transform.localPosition + new Vector3(59.5f, 0f, 0f);
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Background"));
		Camera camera = Util.FindComponent<Camera>(Util.GetObjectExactMatch(base.transform.root.gameObject, "Camera"));
		Vector3 vector2 = camera.WorldToScreenPoint(this._selectorNext_btn.transform.position) + new Vector3(uislicedSprite.transform.localScale.x / 3f, 0f, 0f);
		Vector3 vector3 = camera.WorldToScreenPoint(this._selectorBack_btn.transform.position) + new Vector3(-uislicedSprite.transform.localScale.x / 3f, 0f, 0f);
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = true;
		uicameraController._mapNextButtonPositionX = vector2.x;
		uicameraController._mapPrevButtonPositionX = vector3.x;
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x000806F0 File Offset: 0x0007E8F0
	public int GetDifficulty(RaceDB.RaceData selectedRace, bool matchPlayer)
	{
		float num = selectedRace.aiTargetTime;
		float num2;
		if (selectedRace.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			CarClass.CAR_CLASS carClassFromMapClass = this.GetCarClassFromMapClass(selectedRace.raceClass);
			num = OnlineRaceManager.Instance.GetCurOnlineRaceAiQuarterMileTime(carClassFromMapClass);
			num2 = this._playerQuartermileTime - num;
		}
		else if (selectedRace.RaceType == RaceDB.RACE_TYPE.DRAG || selectedRace.RaceType == RaceDB.RACE_TYPE.DRIFT)
		{
			num2 = this._playerQuartermileTime - CarStatsDisplayHelper.Instance.GetAdjustedQuarterMileTime(null, selectedRace);
		}
		else
		{
			num2 = this._playerQuartermileTime - num;
		}
		int carClass = (int)Profile.Instance.Recipe.CarClass;
		int num3;
		if (num == -1f || matchPlayer)
		{
			num3 = 2;
		}
		else if (num2 < Tuning.Instance.GetRaceDifficultyThreshold("easy", carClass))
		{
			num3 = 1;
		}
		else if (num2 < Tuning.Instance.GetRaceDifficultyThreshold("medium", carClass))
		{
			num3 = 2;
		}
		else if (num2 < Tuning.Instance.GetRaceDifficultyThreshold("hard", carClass))
		{
			num3 = 3;
		}
		else
		{
			num3 = 4;
		}
		return num3;
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x00080800 File Offset: 0x0007EA00
	public void SetRWStreakProgress(int prog)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Won_1");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Won_2");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Won_3");
		switch (prog)
		{
		case 0:
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			break;
		case 1:
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			break;
		case 2:
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, false);
			break;
		case 3:
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, true);
			break;
		}
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x000808C8 File Offset: 0x0007EAC8
	public void SetDifficulty(int diff)
	{
		if (diff == 0)
		{
			this._difficulty[0].enabled = false;
			this._difficulty[1].enabled = false;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
		}
		else if (diff == 1)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = false;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_easy";
		}
		else if (diff == 2)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_medium";
			this._difficulty[1].spriteName = "difficulty_medium";
		}
		else if (diff == 3)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = true;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_hard";
			this._difficulty[1].spriteName = "difficulty_hard";
			this._difficulty[2].spriteName = "difficulty_hard";
		}
		else if (diff == 4)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = true;
			this._difficulty[3].enabled = true;
			this._difficulty[0].spriteName = "difficulty_harder";
			this._difficulty[1].spriteName = "difficulty_harder";
			this._difficulty[2].spriteName = "difficulty_harder";
			this._difficulty[3].spriteName = "difficulty_harder";
		}
		this._difficulty[0].MakePixelPerfect();
		this._difficulty[1].MakePixelPerfect();
		this._difficulty[2].MakePixelPerfect();
		this._difficulty[3].MakePixelPerfect();
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x00080B0C File Offset: 0x0007ED0C
	private void OnBackClicked()
	{
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null)
		{
			TopBarUI component = gameObject.GetComponent<TopBarUI>();
			if (component != null && !component.BackButtonEnabled)
			{
				return;
			}
		}
		if (UICameraController.Instance.CameraTransitionProgress != 1f || UICameraController.Instance.ZoomProgress != 1f)
		{
			return;
		}
		if (!this._zoomedOut)
		{
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
		else if (!this._transitioning)
		{
			MapManager.Class @class = MapManager.Class.ONE;
			if (!Profile.Instance.CurrentMapId.StartsWith("special"))
			{
				@class = MapManager.GetClass(Profile.Instance.CurrentMapId);
			}
			this.ZoomIn(@class);
		}
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x00080BE0 File Offset: 0x0007EDE0
	private void OnNextRaceClicked()
	{
		if (this._nextRaceBtnColor.a == 1f)
		{
			this._currentRaceIndex++;
			List<string> list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			if (this._currentRaceIndex < list.Count)
			{
				string text = list[this._currentRaceIndex];
				if (list.Contains(text))
				{
					Profile.Instance.CurrentRaceId = text;
					this._currentRace = RaceDB.GetRaceDB(text);
					this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
				}
			}
		}
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x00080C7C File Offset: 0x0007EE7C
	private void OnPrevRaceClicked()
	{
		if (this._prevRaceBtnColor.a == 1f)
		{
			this._currentRaceIndex = ((this._currentRaceIndex < 0) ? 0 : (this._currentRaceIndex - 1));
			List<string> list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			if (this._currentRaceIndex < list.Count)
			{
				string text = list[this._currentRaceIndex];
				if (list.Contains(text))
				{
					Profile.Instance.CurrentRaceId = text;
					this._currentRace = RaceDB.GetRaceDB(text);
					this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
				}
			}
		}
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x00080D28 File Offset: 0x0007EF28
	private void OnRaceSelectorClicked(GameObject caller)
	{
		if (this._currentRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			return;
		}
		string text = caller.name.Remove(0, 9);
		int num = 0;
		if (int.TryParse(text, out num))
		{
			string text2 = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType)[num];
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text2);
			if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE || num == 0)
			{
				this.OnSetRace(num);
			}
			else
			{
				string text3 = this._currentMapInfo.raceIDList[num - 1];
				if (Profile.Instance.IsRaceWon(text3))
				{
					this.OnSetRace(num);
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Could not parse an int from the name of the button pressed to call 'OnRaceSelectorClicked'. Is it named in the format 'Container##'?", new object[0]);
		}
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x00080DF0 File Offset: 0x0007EFF0
	private void OnSetRace(int index)
	{
		index = Mathf.Min(index, this._currentMapInfo.raceIDList.Count - 1);
		this._currentRaceIndex = index;
		string text = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType)[this._currentRaceIndex];
		Profile.Instance.CurrentRaceId = text;
		this._currentRace = RaceDB.GetRaceDB(text);
		this.UpdateRaceInfo(this._currentRace);
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x00080E6C File Offset: 0x0007F06C
	private List<string> FilterRaceIdList(List<string> idList, RaceDB.RACE_TYPE raceType)
	{
		List<string> list = new List<string>();
		foreach (string text in idList)
		{
			if (text.Contains("story") || text.Contains(raceType.ToString().ToLower()))
			{
				list.Add(text);
			}
		}
		return list;
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x00080F00 File Offset: 0x0007F100
	public RaceDB.RaceData GetCurrentRace(MapDBObject.MapInfo selectedMap, MapSubIcon subIcon = null)
	{
		this._currentMapInfo = selectedMap;
		this._currentRaceIndex = 0;
		string text = selectedMap.raceIDList[this._currentRaceIndex];
		this._showRaceSelector = false;
		this._showRaceSelectorArrows = false;
		switch (selectedMap.raceType)
		{
		case MapDBObject.RaceType.Ladder:
		{
			List<string> list;
			if (subIcon != null)
			{
				list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, subIcon._raceType);
			}
			else
			{
				list = this._currentMapInfo.raceIDList;
			}
			foreach (string text2 in list)
			{
				if (!Profile.Instance.IsRaceWon(text2))
				{
					break;
				}
				this._currentRaceIndex++;
			}
			this._currentRaceIndex = ((this._currentRaceIndex < list.Count) ? this._currentRaceIndex : (this._currentRaceIndex - 1));
			text = list[this._currentRaceIndex];
			break;
		}
		case MapDBObject.RaceType.Story:
			this._showRaceSelector = false;
			this._showRaceSelectorArrows = false;
			foreach (string text3 in selectedMap.raceIDList)
			{
				if (!Profile.Instance.IsRaceWon(text3))
				{
					text = text3;
					break;
				}
				if (this._currentRaceIndex == selectedMap.raceIDList.Count - 1)
				{
					text = text3;
				}
				this._currentRaceIndex++;
			}
			break;
		case MapDBObject.RaceType.Challenge:
		{
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = true;
			this._playerQuartermileTime = Profile.Instance.QuarterMileTime;
			List<string> list2;
			if (subIcon != null)
			{
				list2 = this.FilterRaceIdList(this._currentMapInfo.raceIDList, subIcon._raceType);
			}
			else
			{
				list2 = this._currentMapInfo.raceIDList;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				string text4 = list2[i];
				RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text4);
				if (this.GetDifficulty(raceDB, false) < 3)
				{
					this._currentRaceIndex = i;
				}
			}
			text = list2[this._currentRaceIndex];
			break;
		}
		case MapDBObject.RaceType.DailyRace:
			text = DailyRaceManager.Instance.GetNextDailyRace();
			this._currentRaceIndex = DailyRaceManager.Instance.GetNextDailyRaceIndex();
			break;
		case MapDBObject.RaceType.TestTrack:
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = false;
			this._currentRaceIndex = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
			if (this._currentRaceIndex >= selectedMap.raceIDList.Count - 1)
			{
				this._currentRaceIndex = selectedMap.raceIDList.Count - 1;
			}
			text = selectedMap.raceIDList[this._currentRaceIndex];
			break;
		}
		Profile.Instance.CurrentRaceId = text;
		return RaceDB.GetRaceDB(text);
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x00081250 File Offset: 0x0007F450
	private void TurnOffRaceSelector()
	{
		this._raceSelector.SetActive(false);
		this._showRaceSelector = false;
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = false;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x00081288 File Offset: 0x0007F488
	public void ToggleZoomButton(bool enable)
	{
		if (this._zoomButton != null)
		{
			NGUITools.SetActive(this._zoomButton, enable);
		}
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x000812A8 File Offset: 0x0007F4A8
	private void OnZoomOut(GameObject caller)
	{
		if (!this._transitioning)
		{
			this._zoomedOut = true;
			this._transitioning = true;
			this.Hide(0f);
			UICameraController.Instance.ZoomOut();
			base.StartCoroutine(this.DisplayMapElements(false));
			NGUITools.SetActive(this._overlayPanel, true);
			this.fader.GetComponent<UISlicedSprite>().color = new Color(1f, 1f, 1f, 0f);
			TweenColor.Begin(this.fader, Tuning.Instance.CameraLerpSpeed * 0.5f, new Color(1f, 1f, 1f, 0.882352948f));
			base.StartCoroutine(this.TransitionAlpha(0f, 1f, Tuning.Instance.CameraLerpSpeed, Tuning.Instance.CameraLerpSpeed * 0.75f));
			this._emitter.Play(this._zoomOut);
		}
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x000813A0 File Offset: 0x0007F5A0
	private void ZoomIn(MapManager.Class Class)
	{
		if (!this._transitioning)
		{
			this._transitioning = true;
			base.StartCoroutine(this.DoZoomIn(Class));
			this._emitter.Play(this._zoomOut);
		}
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x000813E0 File Offset: 0x0007F5E0
	private IEnumerator DoZoomIn(MapManager.Class _class)
	{
		this.Show(Tuning.Instance.CameraLerpSpeed * 0.75f);
		UICameraController.Instance.ZoomIn(_class);
		TweenColor.Begin(this.fader, Tuning.Instance.CameraLerpSpeed * 0.5f, new Color(1f, 1f, 1f, 0f));
		yield return base.StartCoroutine(this.TransitionAlpha(1f, 0f, Tuning.Instance.CameraLerpSpeed * 0.5f, 0f));
		this._zoomedOut = false;
		NGUITools.SetActive(this._overlayPanel, false);
		base.StartCoroutine(this.DisplayMapElements(true));
		this._transitioning = false;
		yield break;
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x0008140C File Offset: 0x0007F60C
	private IEnumerator TransitionAlpha(float begin, float end, float duration, float delay)
	{
		UIPanel panel = this._contentPanel.GetComponent<UIPanel>();
		if (panel != null)
		{
			panel.alpha = begin;
		}
		yield return new WaitForSeconds(delay);
		if (this._overlayPanel != null && panel != null)
		{
			float timer = 0f;
			while (timer < duration)
			{
				panel.alpha = Mathf.Lerp(begin, end, timer / duration);
				timer += global::UnityEngine.Time.deltaTime;
				yield return new WaitForFixedUpdate();
			}
			panel.alpha = end;
		}
		this._transitioning = false;
		yield break;
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x00081464 File Offset: 0x0007F664
	public void SetClass(MapManager.Class currentClass)
	{
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x00081468 File Offset: 0x0007F668
	private void SetInitialColor()
	{
		MapManager.Class @class = MapManager.GetClass(Profile.Instance.CurrentMapId);
		this.SetClass(@class);
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x0008148C File Offset: 0x0007F68C
	private void OnRaceWarsChallengeClosed()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsChallengePopupMinimized", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x000814A8 File Offset: 0x0007F6A8
	private CarClass.CAR_CLASS GetCarClassFromMapClass(MapManager.Class mapClass)
	{
		switch (mapClass)
		{
		case MapManager.Class.ONE:
			return CarClass.CAR_CLASS.ONE;
		case MapManager.Class.TWO:
			return CarClass.CAR_CLASS.TWO;
		case MapManager.Class.THREE:
			return CarClass.CAR_CLASS.THREE;
		case MapManager.Class.FOUR:
			return CarClass.CAR_CLASS.FOUR;
		case MapManager.Class.FIVE:
			return CarClass.CAR_CLASS.FIVE;
		case MapManager.Class.SIX:
			return CarClass.CAR_CLASS.SIX;
		default:
			global::EB.Debug.LogError("Map Class '{0}' has no Car Class equivalent!", new object[] { mapClass.ToString() });
			return CarClass.CAR_CLASS.ONE;
		}
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x00081508 File Offset: 0x0007F708
	public void OnPinkSlipChallengeCancelled()
	{
		this.Show(0f);
		base.StartCoroutine(this.DisplayMapElements(true));
		this.IgnoreInput = false;
		if (this._pinkSlipRaceClicked)
		{
			this._pinkSlipRaceClicked = false;
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x0600145A RID: 5210 RVA: 0x00081548 File Offset: 0x0007F748
	public MapDBObject.MapInfo CurrentMapInfo
	{
		get
		{
			return this._currentMapInfo;
		}
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x00081550 File Offset: 0x0007F750
	private void OnDestroy()
	{
		foreach (string text in this._usedRaceThumbnails)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
		if (Hub.Instance != null)
		{
			Profile.Instance.Save();
		}
	}

	// Token: 0x04001459 RID: 5209
	private const float animationTime = 0.5f;

	// Token: 0x0400145A RID: 5210
	public GameObject _loadingScreenUI;

	// Token: 0x0400145B RID: 5211
	private static MapUI _instance;

	// Token: 0x0400145C RID: 5212
	public GameObject _infoPanel;

	// Token: 0x0400145D RID: 5213
	public GameObject _zoomButton;

	// Token: 0x0400145E RID: 5214
	public UISprite _zoomIcon;

	// Token: 0x0400145F RID: 5215
	public GameObject _overlayPanel;

	// Token: 0x04001460 RID: 5216
	public GameObject fader;

	// Token: 0x04001461 RID: 5217
	public GameObject _contentPanel;

	// Token: 0x04001462 RID: 5218
	public GameObject _stripe;

	// Token: 0x04001463 RID: 5219
	public UILabel _description;

	// Token: 0x04001464 RID: 5220
	public UILabel _detailedDescription;

	// Token: 0x04001465 RID: 5221
	public GameObject _raceSequence;

	// Token: 0x04001466 RID: 5222
	public UILabel _softReward;

	// Token: 0x04001467 RID: 5223
	public UILabel _hardReward;

	// Token: 0x04001468 RID: 5224
	public UISprite[] _difficulty;

	// Token: 0x04001469 RID: 5225
	public UISprite _classFlag;

	// Token: 0x0400146A RID: 5226
	public UILabel _classTitle;

	// Token: 0x0400146B RID: 5227
	public UITexture _raceThumbnail;

	// Token: 0x0400146C RID: 5228
	private Vector3 _infoPanelStartPosition;

	// Token: 0x0400146D RID: 5229
	private RaceDB.RaceData _currentRace;

	// Token: 0x0400146E RID: 5230
	private MapDBObject.MapInfo _currentMapInfo;

	// Token: 0x0400146F RID: 5231
	public MapTopBarUI _mapTopUI;

	// Token: 0x04001470 RID: 5232
	private bool _showRaceSelector;

	// Token: 0x04001471 RID: 5233
	private bool _showRaceSelectorArrows;

	// Token: 0x04001472 RID: 5234
	private Vector3 _infoPanelOrigLoc;

	// Token: 0x04001473 RID: 5235
	private Vector3 _zoomButtonOrigLoc;

	// Token: 0x04001474 RID: 5236
	private int _currentRaceIndex;

	// Token: 0x04001475 RID: 5237
	private float _playerQuartermileTime = 13f;

	// Token: 0x04001476 RID: 5238
	public Vector3 ZoomOutFocusTarget = new Vector3(150f, 106f, 190f);

	// Token: 0x04001477 RID: 5239
	private bool _transitioning;

	// Token: 0x04001478 RID: 5240
	private bool _zoomedOut;

	// Token: 0x04001479 RID: 5241
	public List<GameObject> _raceSelectorContainers = new List<GameObject>();

	// Token: 0x0400147A RID: 5242
	public GameObject _raceSelector;

	// Token: 0x0400147B RID: 5243
	private GameObject _BGSelected;

	// Token: 0x0400147C RID: 5244
	public UIButton _selectorBack_btn;

	// Token: 0x0400147D RID: 5245
	public UIButton _selectorNext_btn;

	// Token: 0x0400147E RID: 5246
	private Color OrigLabelColor;

	// Token: 0x0400147F RID: 5247
	private EZAnimation _BGSelectedAnim;

	// Token: 0x04001480 RID: 5248
	private int newestRaceIndex;

	// Token: 0x04001481 RID: 5249
	private int _LastIndex;

	// Token: 0x04001482 RID: 5250
	private List<string> _usedRaceThumbnails = new List<string>();

	// Token: 0x04001483 RID: 5251
	private Color _nextRaceBtnColor;

	// Token: 0x04001484 RID: 5252
	private Color _prevRaceBtnColor;

	// Token: 0x04001485 RID: 5253
	private GameObject _raceCompletedFlagGameObj;

	// Token: 0x04001486 RID: 5254
	private GameObject _heistHardRewardGameObj;

	// Token: 0x04001487 RID: 5255
	private GameObject _raceWarsInfoTab;

	// Token: 0x04001488 RID: 5256
	private RaceWarsManager.ChallengeInfo _rwChallengeInfo;

	// Token: 0x04001489 RID: 5257
	private GameObject _tournamentInfoTab;

	// Token: 0x0400148A RID: 5258
	public AudioEvent _zoomOut;

	// Token: 0x0400148B RID: 5259
	public AudioEvent _zoomIn;

	// Token: 0x0400148C RID: 5260
	private AudioEmitter _emitter;

	// Token: 0x0400148D RID: 5261
	private bool _ignoreInput;

	// Token: 0x0400148E RID: 5262
	private bool _pinkSlipRaceClicked;

	// Token: 0x0400148F RID: 5263
	public bool _raceWarsChallengeRedirect;
}
