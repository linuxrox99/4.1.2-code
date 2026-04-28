using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CD RID: 205
[MenuItem(Path = "Actions/Hud Manager")]
public class SequenceAction_HudManager : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000599 RID: 1433 RVA: 0x00023078 File Offset: 0x00021278
	[Entry]
	public void ShowHud()
	{
		this._gameHud = GameObject.Find("HudUI").GetComponent<GameHud>();
		this._gameHud.CallbackHudManager = this;
		GameObject gameObject = this._AiCar.Value as GameObject;
		if (gameObject != null)
		{
			this._aiCar = gameObject.GetComponent<CarEngine>();
			this._aiCarController = gameObject.GetComponent<CarController>();
			this._aiPlayerController = gameObject.GetComponent<PlayerController>();
			this._aiPlayerLaunchController = gameObject.GetComponent<LaunchController>();
			this._aiPlayerLaunchController.CountdownStarted = false;
		}
		GameObject gameObject2 = this._PlayerCar.Value as GameObject;
		this._localPlayerCar = gameObject2.GetComponent<CarEngine>();
		this._localCarController = gameObject2.GetComponent<CarController>();
		this._localPlayerController = gameObject2.GetComponent<PlayerController>();
		this._localPlayerLaunchController = gameObject2.GetComponent<LaunchController>();
		this._localPlayerLaunchController.CountdownStarted = false;
		this._localPlayerDriftCarController = gameObject2.GetComponent<DriftCarController>();
		this._isHeist = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.HEIST;
		RaceManager.Instance.HUDManager = this;
		this.ResetHud();
		this.Activate();
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x00023190 File Offset: 0x00021390
	[Entry]
	public void AnimateIn()
	{
		this._gameHud.AnimateIn();
		this._HudAnimatedIn.Invoke();
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x000231A8 File Offset: 0x000213A8
	[Entry]
	public void ShowTrafficArrows()
	{
		this._gameHud.ShowTrafficArrows();
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x000231B8 File Offset: 0x000213B8
	[Entry]
	public void EnableSwipeInput()
	{
		this._gameHud.ShowOnComingTrafficTransition();
		this._gameHud.EnableSwipeInput();
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x000231D0 File Offset: 0x000213D0
	[Entry]
	public void CheckForSwipeInput()
	{
		this._gameHud.CheckForSwipeInput();
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x000231E0 File Offset: 0x000213E0
	public override bool Update()
	{
		if (this._localPlayerCar == null)
		{
			return true;
		}
		if (!this._raceStarted)
		{
			if (!this._countdownStarted && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || FastGamepad.ActivateButtonPressed()) && TutorialManager.Instance.IsTutorialCompleted() && !this._openingSkipped && this._gameHud._raceType != RaceDB.RACE_TYPE.HEIST && this._gameHud._canSkipIntro && (this._gameHud.InfoPanelsOpened || this._gameHud._raceType == RaceDB.RACE_TYPE.LAP || this._gameHud._raceType == RaceDB.RACE_TYPE.SPEED_TRAP))
			{
				this._openingSkipped = true;
				global::EB.Sequence.Component.Activate(null, "OnOpeningCinematicSkipped", typeof(SequenceEvent_GameEvent));
				this._gameHud.OnInfoPanelsClear();
				this.AnimateIn();
			}
			this.UpdateCountDown();
		}
		else if (this._localPlayerCar.Gear == 0)
		{
			this._autoLaunchTimer += global::UnityEngine.Time.deltaTime;
			if (this._autoLaunchTimer > Tuning.Instance.AutoLaunchTime)
			{
				this._gameHud.OnLaunchButtonPressed();
			}
		}
		this._gameHud.RPM = Mathf.Clamp(this._localPlayerCar.RPM, 0f, this._localPlayerCar.CarTorque.MaxRPM);
		this._gameHud.Speed = this._localPlayerController.Speed;
		this._gameHud.Torque = this._localPlayerCar.Torque;
		this._gameHud.Gear = this._localPlayerCar.Gear;
		this._gameHud.Acceleration = this._localPlayerCar.Acceleration;
		this._gameHud.TotalTime = this._localPlayerController.TotalRaceTime;
		this._gameHud.TiresSkidding = this._localPlayerCar.TiresSkidding;
		this._gameHud.PlayerDistance = this._localCarController.DistanceTravelled;
		this._gameHud.SetNOSMask(this._localPlayerCar.CarNOS.NosPercentageUsed);
		this._gameHud.SetDoubleNOSMask(this._localPlayerCar.CarNOS.DoubleNosPercentageUsed);
		if (this._aiCarController != null)
		{
			this._gameHud.OpponentDistance = this._aiCarController.DistanceTravelled;
			if (this._gameHud._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				this.UpdateLapInfo();
			}
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.HEIST && this._raceStarted)
		{
			this.UpdateHeistTimer();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this.UpdateHeistTimer();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.UpdateLapInfo();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this.UpdateSpeedTrapInfo();
		}
		return true;
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x000234D8 File Offset: 0x000216D8
	[Entry]
	public void EndRace()
	{
		this._gameHud.EndRace();
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x000234E8 File Offset: 0x000216E8
	[Entry]
	public void StartRace()
	{
		this._raceStarted = true;
		this._gameHud.ToggleEnableNOS(true);
		this._gameHud.ToggleEnableDoubleNOS(true);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0002350C File Offset: 0x0002170C
	[Entry]
	public void OnEnableGear()
	{
		this._gameHud.ToggleEnableGear(true);
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x0002351C File Offset: 0x0002171C
	[Entry]
	public void OnDisableGear()
	{
		this._gameHud.ToggleEnableGear(false);
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x0002352C File Offset: 0x0002172C
	[Entry]
	public void OnDisableLaunchBtn()
	{
		this._gameHud.ToggleEnableLaunchBtn(false);
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x0002353C File Offset: 0x0002173C
	[Entry]
	public void OnEnableLaunchBtn()
	{
		this._gameHud.ToggleEnableLaunchBtn(true);
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0002354C File Offset: 0x0002174C
	[Entry]
	public void OnEnableNOS()
	{
		this._gameHud.ToggleEnableNOS(true);
		this._gameHud.ToggleEnableDoubleNOS(true);
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00023568 File Offset: 0x00021768
	[Entry]
	public void OnDisableNOS()
	{
		this._gameHud.ToggleEnableNOS(false);
		this._gameHud.ToggleEnableDoubleNOS(false);
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x00023584 File Offset: 0x00021784
	[Entry]
	public void OnEnableBrake()
	{
		this._gameHud.ToggleEnableBrake(true);
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00023594 File Offset: 0x00021794
	[Entry]
	public void OnDisableBrake()
	{
		this._gameHud.ToggleEnableBrake(false);
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x000235A4 File Offset: 0x000217A4
	[Entry]
	public void OnGateFailed()
	{
		this._gameHud.CurrentGateCleared(false);
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x000235B4 File Offset: 0x000217B4
	[Entry]
	public void OnGateCleared()
	{
		this._gameHud.CurrentGateCleared(true);
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x000235C4 File Offset: 0x000217C4
	[Entry]
	public void OnDriftLeadUp()
	{
		this._gameHud.OnDriftLeadUp();
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x000235D4 File Offset: 0x000217D4
	[Entry]
	public void OnDrifting()
	{
		this._gameHud.OnDrifting();
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x000235E4 File Offset: 0x000217E4
	[Entry]
	public void OnDriftExitPerfectStart()
	{
		this._gameHud.OnDriftExitPerfectStart();
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x000235F4 File Offset: 0x000217F4
	[Entry]
	public void OnDriftExitPerfectEnd()
	{
		this._gameHud.OnDriftExitPerfectEnd();
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x00023604 File Offset: 0x00021804
	[Entry]
	public void OnDriftExit()
	{
		this._gameHud.EndDrift();
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x00023614 File Offset: 0x00021814
	[Entry]
	public void StartRevving()
	{
		this._localPlayerCar.ToggleEngineOn(true);
	}

	// Token: 0x060005B1 RID: 1457 RVA: 0x00023624 File Offset: 0x00021824
	[Entry]
	public void EnableDriftTutorial()
	{
		this._gameHud.ToggleDriftTutorial(true);
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x00023634 File Offset: 0x00021834
	[Entry]
	public void DisableDriftTutorial()
	{
		this._gameHud.ToggleDriftTutorial(false);
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x00023644 File Offset: 0x00021844
	[Entry]
	public void ShowGateClearedFeedback()
	{
		this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GATE_CLEARED", this._gameHud._perfect, 1f, 0, false, null);
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x0002366C File Offset: 0x0002186C
	[Entry]
	public void ShowBlownManifold()
	{
		this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_BLOWN_MANIFOLD", this._gameHud._miss, 5f, 0, false, null);
		this._gameHud._feedbackColorBar_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
		this._gameHud._feedbackGreyBar_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
		this._gameHud._feedbackText_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x00023718 File Offset: 0x00021918
	[Entry]
	public void OnDriftModeEnter()
	{
		this._gameHud.OnDriftModeEnter();
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x00023728 File Offset: 0x00021928
	[Entry]
	public void OnInfoPanelsOpen()
	{
		this._gameHud.OnInfoPanelsOpen();
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x00023738 File Offset: 0x00021938
	[Entry]
	public void OnInfoPanelsClear()
	{
		this._gameHud.OnInfoPanelsClear();
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x00023748 File Offset: 0x00021948
	[Entry]
	public void OnGameplayResume()
	{
		this._gameHud.OnGameplayResume();
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00023758 File Offset: 0x00021958
	[Entry]
	public void OnTutorialPause()
	{
		this._gameHud.OnTutorialPause();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00023768 File Offset: 0x00021968
	[Entry]
	public void OnTutorialResume()
	{
		this._gameHud.OnTutorialResume();
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x00023778 File Offset: 0x00021978
	[Entry]
	public void LapComplete()
	{
		this._gameHud.LapComplete();
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x00023788 File Offset: 0x00021988
	public void OnGasPedalPressed(bool pressed)
	{
		if (this._raceStarted && this._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			return;
		}
		if (this._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			if (!this._countdownStarted && pressed)
			{
				this._OnStartCountdown.Invoke();
			}
			if (pressed)
			{
				this._localPlayerCar.RevEngine(this._localPlayerCar.CarTorque._revRPMIncAmount, this._localPlayerCar.CarTorque._minRPM, this._localPlayerCar.CarTorque._maxRPM);
				this._revvingEngine = true;
			}
			else
			{
				this._revvingEngine = false;
			}
		}
		else if (pressed)
		{
			this._revvingEngine = true;
		}
		else
		{
			this._revvingEngine = false;
		}
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00023850 File Offset: 0x00021A50
	public void OnBrakeTouched()
	{
		if (this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			this._localPlayerCar.Brake(false);
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x060005BE RID: 1470 RVA: 0x00023870 File Offset: 0x00021A70
	public bool Skidding
	{
		get
		{
			return this._localPlayerLaunchController.Skidding;
		}
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00023880 File Offset: 0x00021A80
	public void EBrakeAndStop()
	{
		this._localPlayerCar.ApplyEBrake(true, 15f);
		this._localPlayerCar.Brake(false);
		this.TurnLeft();
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x000238A8 File Offset: 0x00021AA8
	public void EBrake(float eBrakeMultiplier)
	{
		if (eBrakeMultiplier > 0f)
		{
			this._localPlayerCar.ApplyEBrake(true, eBrakeMultiplier);
		}
		else
		{
			this._localPlayerCar.ApplyEBrake(false, 0f);
		}
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x000238E4 File Offset: 0x00021AE4
	public void ResetCarPosition()
	{
		this._localCarController.DistanceTravelled = 0f;
		this._localPlayerController.DriftState = PlayerController.DRIFT_STATE.NONE;
		this._localPlayerCar.DebugRelocateCar(Vector3.zero);
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x00023920 File Offset: 0x00021B20
	public void OnShiftUpTouched()
	{
		if (!this._raceStarted)
		{
			return;
		}
		bool flag = true;
		if (this._localPlayerCar.Gear < 10 && this._shiftChecks[this._localPlayerCar.Gear] > 0)
		{
			flag = false;
		}
		this._shiftChecks[this._localPlayerCar.Gear]++;
		if (this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED && !this._localPlayerCar.AutoShift)
		{
			if (this._localPlayerCar.Gear == 1)
			{
				if (this._localPlayerCar.RPM > 1f * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_SHIFT", this._gameHud._miss, 1f, 0, false, this._gameHud._badShift);
					if (flag)
					{
						this._localPlayerController.NumShiftLate++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_SHIFT", this._gameHud._perfect, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, this._gameHud._perfectShift);
					if (flag)
					{
						this._localPlayerController.NumShiftPerfect++;
					}
					ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT, true, null);
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 2f) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_SHIFT", this._gameHud._great, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, null);
					if (flag)
					{
						this._localPlayerController.NumShiftGreat++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 3f) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_SHIFT", this._gameHud._good, 1f, 0, false, null);
					if (flag)
					{
						this._localPlayerController.NumShiftGood++;
					}
				}
				else
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_SHIFT", this._gameHud._early, 1f, 0, false, this._gameHud._badShift);
					if (flag)
					{
						this._localPlayerController.NumShiftEarly++;
					}
				}
			}
			else if (this._localPlayerCar.RPM > 1f * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_SHIFT", this._gameHud._miss, 1f, 0, false, this._gameHud._badShift);
				if (flag)
				{
					this._localPlayerController.NumShiftLate++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 1f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_SHIFT", this._gameHud._perfect, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, this._gameHud._perfectShift);
				if (flag)
				{
					this._localPlayerController.NumShiftPerfect++;
				}
				ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT, true, null);
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 2f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_SHIFT", this._gameHud._great, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, null);
				if (flag)
				{
					this._localPlayerController.NumShiftGreat++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 3f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_SHIFT", this._gameHud._good, 1f, 0, false, null);
				if (flag)
				{
					this._localPlayerController.NumShiftGood++;
				}
			}
			else
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_SHIFT", this._gameHud._early, 1f, 0, false, this._gameHud._badShift);
				if (flag)
				{
					this._localPlayerController.NumShiftEarly++;
				}
			}
			this._localPlayerCar.ShiftUp();
		}
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00023EF0 File Offset: 0x000220F0
	public void ClearShiftChecks()
	{
		this._shiftChecks = new int[9];
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00023F00 File Offset: 0x00022100
	public void OnShiftDownTouched()
	{
		if (this._localPlayerController.RaceState == PlayerController.RACE_STATE.FINISHED)
		{
			return;
		}
		int num = this._localPlayerCar.ShiftDown();
		if (!this._raceStarted && num == 0)
		{
			this._localPlayerCar.ForceToggleSkidding(false);
			this._localPlayerCar.ToggleAdditionalBrakingForce(true);
			this._localPlayerCar.AdditionalBrakingForceMultiplier = 900f;
		}
		this._localPlayerCar.CancelNOS();
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00023F70 File Offset: 0x00022170
	public void OnNOSButtonPressed()
	{
		if (this._localPlayerCar.CarNOS.NosPercentageUsed == 0f && this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			global::EB.Sequence.Component.Activate(null, "OnNOSUsed", typeof(SequenceEvent_GameEvent));
			this._localPlayerController.NosUsed = true;
			this._localPlayerCar.ApplyNOS();
			this._localPlayerController.NosGear = this._localPlayerCar.Gear;
			this._localPlayerController.SetNosTime();
		}
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00023FF8 File Offset: 0x000221F8
	public void OnDoubleNOSButtonPressed()
	{
		if (this._localPlayerCar.CarNOS.DoubleNosPercentageUsed == 0f && this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			global::EB.Sequence.Component.Activate(null, "OnNOSUsed", typeof(SequenceEvent_GameEvent));
			this._localPlayerCar.ApplyDoubleNOS();
			this._localPlayerController.DoubleNosUsed = true;
			this._localPlayerController.DoubleNosGear = this._localPlayerCar.Gear;
			this._localPlayerController.SetDoubleNosTime();
		}
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00024080 File Offset: 0x00022280
	public bool OnLaunchButtonPressed()
	{
		if (this._localPlayerLaunchController.Launch(this._RaceCountDown.GetValue<float>()))
		{
			switch (this._localPlayerController.StartShiftQuality)
			{
			case PlayerController.START_SHIFT_QUALITY.EARLY:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_LAUNCH", this._gameHud._early, 1f, 0, false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.GOOD:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_LAUNCH", this._gameHud._good, 1f, 0, false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.GREAT:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_LAUNCH", this._gameHud._great, 1f, (int)((float)Tuning.Instance.StartBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.PERFECT:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_LAUNCH", this._gameHud._perfect, 1f, (int)((float)Tuning.Instance.StartBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), false, null);
				ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH, true, null);
				if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRAG)
				{
					char[] array = new char[] { '&' };
					string[] array2 = Tuning.Instance.CarsThatWheelie.Split(array, StringSplitOptions.RemoveEmptyEntries);
					global::EB.Debug.LogWarning("Searching for car name in wheelie list: " + this._localPlayerCar.GetComponent<CarData>().FriendlyName, new object[0]);
					foreach (string text in array2)
					{
						global::EB.Debug.LogWarning("Checking against name: " + text, new object[0]);
						if (this._localPlayerCar.GetComponent<CarData>().FriendlyName.Equals(text) && RaceManager.Instance.PlayerCarRecipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE) >= 4)
						{
							global::EB.Debug.Log("Found name! PLAYING WHEELIE ANIMATION!", new object[0]);
							global::EB.Sequence.Component.Activate(this._localPlayerCar.gameObject, "PlayWheelieAnimation", typeof(SequenceEvent_GameEvent));
						}
					}
				}
				break;
			case PlayerController.START_SHIFT_QUALITY.LATE:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_POOR_LAUNCH", this._gameHud._miss, 1f, 0, false, null);
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x000242E8 File Offset: 0x000224E8
	public void OnApplyPitchForceClicked()
	{
		this._localPlayerCar.ApplyPitchForceClicked();
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x000242F8 File Offset: 0x000224F8
	public void OnApplyRollForceClicked()
	{
		this._localPlayerCar.ApplyRollForceClicked();
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00024308 File Offset: 0x00022508
	public void TurnRight()
	{
		this._localPlayerCar.WheelTurnAngle = 10f;
		this._localPlayerCar.TurnRight(CarEngine.TURN_ANGLE.TURN_90);
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x00024328 File Offset: 0x00022528
	public void TurnLeft()
	{
		this._localPlayerCar.WheelTurnAngle = 10f;
		this._localPlayerCar.TurnLeft(CarEngine.TURN_ANGLE.TURN_180);
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x060005CC RID: 1484 RVA: 0x00024358 File Offset: 0x00022558
	public bool RaceStarted
	{
		get
		{
			return this._raceStarted;
		}
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x00024360 File Offset: 0x00022560
	public void UpdateLapInfo()
	{
		this._gameHud.SetLapInfo();
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x00024370 File Offset: 0x00022570
	public void UpdateSpeedTrapInfo()
	{
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x00024374 File Offset: 0x00022574
	public void UpdateHeistTimer()
	{
		this._gameHud.SetHeistTimer(1f - this._localPlayerController.CurPlayerHeistGateTime / this._localPlayerController.CurHeistGateTotalTime, this._localPlayerController.CurHeistGateTotalTime - this._localPlayerController.CurPlayerHeistGateTime, false);
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x000243C4 File Offset: 0x000225C4
	public void CheckTargetTime()
	{
		if (this._localPlayerController.TotalRaceTime > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0])
		{
			this._gameHud._targetTimeLbl.color = Color.red;
		}
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x0002440C File Offset: 0x0002260C
	public bool CanUseSuperNOS()
	{
		return this._localPlayerCar.CarNOS.CanUseSuperNOS();
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x00024420 File Offset: 0x00022620
	public bool CountdownStarted()
	{
		return this._countdownStarted;
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x00024428 File Offset: 0x00022628
	private void UpdateCountDown()
	{
		float num = this._RaceCountDown.GetValue<float>();
		if (this._aiPlayerLaunchController != null)
		{
			this._aiPlayerLaunchController.UpdateCountdown(num);
		}
		this._localPlayerLaunchController.UpdateCountdown(num);
		if (num <= 0f && !this._countdownStarted)
		{
			return;
		}
		if (!this._countdownStarted)
		{
			this._countdownStarted = true;
			this._localPlayerLaunchController.CountdownStarted = true;
			if (this._aiPlayerLaunchController != null)
			{
				this._aiPlayerLaunchController.CountdownStarted = true;
			}
		}
		if (this._isHeist)
		{
			this._gameHud.SetHeistTimer(num / this._TotalTime.GetValue<float>(), num, true);
			num -= global::UnityEngine.Time.deltaTime;
		}
		int num2 = Mathf.CeilToInt(num - 0.4f);
		if (num2 == this._countdownCurTime)
		{
			return;
		}
		float num3 = 0f;
		this._countdownCurTime = num2;
		if (num2 == 0)
		{
			this._gameHud.SetStartFeedbackGO(num3);
		}
		else if (num2 == 3)
		{
			num3 = 3f - (num - 0.4f);
			this._gameHud.SetStartFeedback3(num3);
		}
		else if (num2 == 2)
		{
			num3 = 2f - (num - 0.4f);
			this._gameHud.SetStartFeedback2(num3);
		}
		else if (num2 == 1)
		{
			num3 = 1f - (num - 0.4f);
			this._gameHud.SetStartFeedback1(num3);
		}
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x00024594 File Offset: 0x00022794
	private void ResetHud()
	{
		this._gameHud.ToggleTimer(true);
		this._countdownStarted = false;
		this._revvingEngine = false;
		this._raceStarted = false;
		this._autoLaunchTimer = 0f;
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x000245D0 File Offset: 0x000227D0
	public void UnloadHud()
	{
		this._gameHud = null;
	}

	// Token: 0x04000536 RID: 1334
	private const int MAX_NUMBER_OF_GEARS = 10;

	// Token: 0x04000537 RID: 1335
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x04000538 RID: 1336
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;

	// Token: 0x04000539 RID: 1337
	[Variable(ExpectedType = typeof(float))]
	public Variable _RaceCountDown = Variable.Null;

	// Token: 0x0400053A RID: 1338
	[Variable(ExpectedType = typeof(float))]
	public Variable _TotalTime = Variable.Null;

	// Token: 0x0400053B RID: 1339
	[Variable(ExpectedType = typeof(SequenceEvent_HudMessage.HudMessageSETarget))]
	public Variable _HudMessage = Variable.Null;

	// Token: 0x0400053C RID: 1340
	[Variable(ExpectedType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget))]
	public Variable _DriftQualityMessage = Variable.Null;

	// Token: 0x0400053D RID: 1341
	[Trigger]
	public Trigger _OnStartCountdown = new Trigger();

	// Token: 0x0400053E RID: 1342
	[Trigger]
	public Trigger _HudAnimatedIn = new Trigger();

	// Token: 0x0400053F RID: 1343
	public GameHud _gameHud;

	// Token: 0x04000540 RID: 1344
	public CarEngine _aiCar;

	// Token: 0x04000541 RID: 1345
	public CarEngine _localPlayerCar;

	// Token: 0x04000542 RID: 1346
	public CarController _aiCarController;

	// Token: 0x04000543 RID: 1347
	public CarController _localCarController;

	// Token: 0x04000544 RID: 1348
	public PlayerController _aiPlayerController;

	// Token: 0x04000545 RID: 1349
	public PlayerController _localPlayerController;

	// Token: 0x04000546 RID: 1350
	private LaunchController _localPlayerLaunchController;

	// Token: 0x04000547 RID: 1351
	private LaunchController _aiPlayerLaunchController;

	// Token: 0x04000548 RID: 1352
	public DriftCarController _localPlayerDriftCarController;

	// Token: 0x04000549 RID: 1353
	public DriftCarController _aiPlayerDriftCarControllerr;

	// Token: 0x0400054A RID: 1354
	private bool _raceStarted;

	// Token: 0x0400054B RID: 1355
	private bool _countdownStarted;

	// Token: 0x0400054C RID: 1356
	private bool _revvingEngine;

	// Token: 0x0400054D RID: 1357
	private bool _isHeist;

	// Token: 0x0400054E RID: 1358
	private bool _openingSkipped;

	// Token: 0x0400054F RID: 1359
	private int _countdownCurTime;

	// Token: 0x04000550 RID: 1360
	private float _timeToStopSkidding;

	// Token: 0x04000551 RID: 1361
	private float _autoLaunchTimer;

	// Token: 0x04000552 RID: 1362
	private int[] _shiftChecks = new int[10];
}
