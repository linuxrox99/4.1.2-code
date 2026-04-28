using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001AC RID: 428
public class RaceManager : MonoBehaviour
{
	// Token: 0x17000187 RID: 391
	// (get) Token: 0x0600098C RID: 2444 RVA: 0x00036EF8 File Offset: 0x000350F8
	// (set) Token: 0x0600098D RID: 2445 RVA: 0x00036F00 File Offset: 0x00035100
	public static RaceManager Instance { get; set; }

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x0600098E RID: 2446 RVA: 0x00036F08 File Offset: 0x00035108
	// (set) Token: 0x0600098F RID: 2447 RVA: 0x00036F10 File Offset: 0x00035110
	public bool IsOnlineOpponent { get; set; }

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000990 RID: 2448 RVA: 0x00036F1C File Offset: 0x0003511C
	// (set) Token: 0x06000991 RID: 2449 RVA: 0x00036F24 File Offset: 0x00035124
	public bool AllowPause
	{
		get
		{
			return this._allowPause;
		}
		set
		{
			this._allowPause = value;
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000992 RID: 2450 RVA: 0x00036F30 File Offset: 0x00035130
	// (set) Token: 0x06000993 RID: 2451 RVA: 0x00036F38 File Offset: 0x00035138
	public SequenceAction_HudManager HUDManager
	{
		get
		{
			return this._hudManager;
		}
		set
		{
			this._hudManager = value;
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000994 RID: 2452 RVA: 0x00036F44 File Offset: 0x00035144
	// (set) Token: 0x06000995 RID: 2453 RVA: 0x00036F4C File Offset: 0x0003514C
	public TrackGenerator TrackGenerator
	{
		get
		{
			return this._trackGenerator;
		}
		set
		{
			this._trackGenerator = value;
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000996 RID: 2454 RVA: 0x00036F58 File Offset: 0x00035158
	// (set) Token: 0x06000997 RID: 2455 RVA: 0x00036F60 File Offset: 0x00035160
	public CarDB.Recipe PlayerCarRecipe
	{
		get
		{
			return this._playerCarRecipe;
		}
		set
		{
			this._playerCarRecipe = value;
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06000998 RID: 2456 RVA: 0x00036F6C File Offset: 0x0003516C
	// (set) Token: 0x06000999 RID: 2457 RVA: 0x00036F74 File Offset: 0x00035174
	public CarDB.Recipe AiCarRecipe
	{
		get
		{
			return this._aiCarRecipe;
		}
		set
		{
			this._aiCarRecipe = value;
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x0600099A RID: 2458 RVA: 0x00036F80 File Offset: 0x00035180
	// (set) Token: 0x0600099B RID: 2459 RVA: 0x00036F88 File Offset: 0x00035188
	public string AiName
	{
		get
		{
			return this._aiName;
		}
		set
		{
			this._aiName = value;
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x0600099C RID: 2460 RVA: 0x00036F94 File Offset: 0x00035194
	// (set) Token: 0x0600099D RID: 2461 RVA: 0x00036F9C File Offset: 0x0003519C
	public GameObject AiCarGameObject
	{
		get
		{
			return this._aiCarGameObj;
		}
		set
		{
			this._aiCarGameObj = value;
			if (this._aiCarGameObj != null)
			{
				this._aiCarEngine = this._aiCarGameObj.GetComponent<CarEngine>();
				this._aiCarController = this._aiCarGameObj.GetComponent<CarController>();
				this._aiPlayerController = this._aiCarGameObj.GetComponent<PlayerController>();
				AiDragDriver aiDragDriver = this._aiCarGameObj.AddComponent(typeof(AiDragDriver)) as AiDragDriver;
				AiDriftDriver aiDriftDriver = this._aiCarGameObj.AddComponent(typeof(AiDriftDriver)) as AiDriftDriver;
				this._aiLaunchController = this._aiCarGameObj.AddComponent<LaunchController>();
				if (this._raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
				{
					UserSettings.DIFFICULTY curOnlineRaceAiDifficulty = OnlineRaceManager.Instance.GetCurOnlineRaceAiDifficulty(this._raceData.raceClass);
					aiDragDriver.Difficulty = curOnlineRaceAiDifficulty;
					aiDriftDriver.Difficulty = curOnlineRaceAiDifficulty;
					this._aiLaunchController.Difficulty = curOnlineRaceAiDifficulty;
				}
				else if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					UserSettings.DIFFICULTY opponentDiff = RaceWarsManager.Instance.CurrentOpponent.opponentDiff;
					aiDragDriver.Difficulty = opponentDiff;
					aiDriftDriver.Difficulty = opponentDiff;
					this._aiLaunchController.Difficulty = opponentDiff;
				}
				else if (this._raceData.raceMode == RaceDB.RACE_MODE.UNDERGROUND)
				{
					aiDragDriver.Difficulty = UndergroundSeriesManager.Instance.DragDifficulty;
					aiDriftDriver.Difficulty = UndergroundSeriesManager.Instance.DriftDifficulty;
					this._aiLaunchController.Difficulty = UndergroundSeriesManager.Instance.LaunchDifficulty;
				}
				else
				{
					aiDragDriver.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).ShiftDifficulty;
					aiDriftDriver.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).DriftDifficulty;
					this._aiLaunchController.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).LaunchDifficulty;
				}
				this._aiDriftCarController = this._aiCarGameObj.AddComponent<DriftCarController>();
			}
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x0600099E RID: 2462 RVA: 0x00037174 File Offset: 0x00035374
	public CarController AiCarController
	{
		get
		{
			return this._aiCarController;
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x0600099F RID: 2463 RVA: 0x0003717C File Offset: 0x0003537C
	public PlayerController AiPlayerController
	{
		get
		{
			return this._aiPlayerController;
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00037184 File Offset: 0x00035384
	// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0003718C File Offset: 0x0003538C
	public GameObject PlayerCarGameObject
	{
		get
		{
			return this._playerCarGameObj;
		}
		set
		{
			this._playerCarGameObj = value;
			this._localPlayerCarEngine = this._playerCarGameObj.GetComponent<CarEngine>();
			this._localCarController = this._playerCarGameObj.GetComponent<CarController>();
			this._localPlayerController = this._playerCarGameObj.GetComponent<PlayerController>();
			this._localPlayerLaunchController = this._playerCarGameObj.AddComponent<LaunchController>();
			this._localPlayerDriftCarController = this._playerCarGameObj.AddComponent<DriftCarController>();
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x060009A2 RID: 2466 RVA: 0x000371F8 File Offset: 0x000353F8
	public CarEngine LocalPlayerCarEngine
	{
		get
		{
			return this._localPlayerCarEngine;
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00037200 File Offset: 0x00035400
	public CarController LocalCarController
	{
		get
		{
			return this._localCarController;
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00037208 File Offset: 0x00035408
	public PlayerController LocalPlayerController
	{
		get
		{
			return this._localPlayerController;
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00037210 File Offset: 0x00035410
	// (set) Token: 0x060009A6 RID: 2470 RVA: 0x00037218 File Offset: 0x00035418
	public SequenceVariable_RaceTrack.RaceTrackInfo RaceTrackInfo
	{
		get
		{
			return this._raceTrackInfo;
		}
		set
		{
			this._raceTrackInfo = value;
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00037224 File Offset: 0x00035424
	// (set) Token: 0x060009A8 RID: 2472 RVA: 0x0003722C File Offset: 0x0003542C
	public RaceDB.RaceData RaceData
	{
		get
		{
			return this._raceData;
		}
		set
		{
			this._raceData = value;
		}
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00037238 File Offset: 0x00035438
	// (set) Token: 0x060009AA RID: 2474 RVA: 0x00037248 File Offset: 0x00035448
	public bool EnableDoubleNOS
	{
		get
		{
			return this._enableDoubleNos;
		}
		set
		{
			this._enableDoubleNos = value;
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x060009AB RID: 2475 RVA: 0x00037258 File Offset: 0x00035458
	// (set) Token: 0x060009AC RID: 2476 RVA: 0x00037268 File Offset: 0x00035468
	public bool EnableAiDoubleNOS
	{
		get
		{
			return this._enableAiDoubleNos;
		}
		set
		{
			this._enableAiDoubleNos = value;
		}
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x060009AD RID: 2477 RVA: 0x00037278 File Offset: 0x00035478
	// (set) Token: 0x060009AE RID: 2478 RVA: 0x00037288 File Offset: 0x00035488
	public bool UsedDoubleNOS
	{
		get
		{
			return this._usedDoubleNOS;
		}
		set
		{
			this._usedDoubleNOS = value;
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x060009AF RID: 2479 RVA: 0x00037298 File Offset: 0x00035498
	// (set) Token: 0x060009B0 RID: 2480 RVA: 0x000372A8 File Offset: 0x000354A8
	public bool EnableSuperNOS
	{
		get
		{
			return this._enableSuperNos;
		}
		set
		{
			this._enableSuperNos = value;
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x060009B1 RID: 2481 RVA: 0x000372B8 File Offset: 0x000354B8
	// (set) Token: 0x060009B2 RID: 2482 RVA: 0x000372C8 File Offset: 0x000354C8
	public bool UsedSuperNOS
	{
		get
		{
			return this._usedSuperNOS;
		}
		set
		{
			this._usedSuperNOS = value;
		}
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x000372D8 File Offset: 0x000354D8
	private void Awake()
	{
		RaceManager.Instance = this;
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x000372E0 File Offset: 0x000354E0
	private IEnumerator Start()
	{
		if (Setup.Instance == null)
		{
			yield return 1;
		}
		while (!Setup.Instance._isReady)
		{
			yield return 1;
		}
		yield break;
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x000372F4 File Offset: 0x000354F4
	public void StartRace()
	{
		global::EB.Debug.Log("START RACE CALLED FROM RACEMANAGER", new object[0]);
		UserGuideManager.Instance.CanDisplay = true;
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType != RaceDB.RACE_TYPE.DRAG)
		{
			int num = 1 << LayerMask.NameToLayer("blur");
			GameObject.Find("DC").camera.cullingMask &= ~num;
		}
		base.StartCoroutine("PreloadScreen");
		this._raceStarted = true;
		this._allowPause = true;
		this._playerWon = false;
		PlayerController.START_SHIFT_QUALITY start_SHIFT_QUALITY;
		if (this._aiPlayerController != null)
		{
			this._aiPlayerController.RaceState = PlayerController.RACE_STATE.STARTED;
			this._aiLaunchController.StartRace();
			start_SHIFT_QUALITY = this._aiPlayerController.StartShiftQuality;
			if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.PERFECT)
			{
				if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.LATE)
				{
					this._aiCarEngine.StartRace(2f);
				}
			}
			else
			{
				this._aiCarEngine.StartRace(2f, this._aiCarEngine.PerfectShiftRPM);
			}
		}
		this._localPlayerController.RaceState = PlayerController.RACE_STATE.STARTED;
		this._localPlayerLaunchController.StartRace();
		start_SHIFT_QUALITY = this._localPlayerController.StartShiftQuality;
		if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.PERFECT)
		{
			if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.LATE)
			{
				this._localPlayerCarEngine.StartRace(2f);
			}
		}
		else
		{
			this._localPlayerCarEngine.StartRace(2f, this._localPlayerCarEngine.PerfectShiftRPM);
		}
		if (this._raceTrackInfo != null)
		{
			this._localPlayerController.CurHeistGateTotalTime = this._raceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed];
			this._localPlayerController.TotalHeistGates = this._raceTrackInfo._heistGateTimeList.Count;
		}
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x000374CC File Offset: 0x000356CC
	private IEnumerator PreloadScreen()
	{
		GameObject screen = null;
		global::EB.Debug.Log("LOADING PRERESULTSUI ASYNC", new object[0]);
		yield return Assets.LoadAsync("UI/PreResultsUI", typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			screen = (GameObject)asset;
		});
		if (screen == null)
		{
			global::EB.Debug.Log("PRERESULTSUI DID NOT PRELOAD PROPERLY", new object[0]);
		}
		else
		{
			global::EB.Debug.Log("PRERESULTSUI PRELOADED SUCCESSFULLY", new object[0]);
		}
		yield break;
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x060009B7 RID: 2487 RVA: 0x000374E0 File Offset: 0x000356E0
	public bool RaceStarted
	{
		get
		{
			return this._raceStarted;
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x060009B8 RID: 2488 RVA: 0x000374E8 File Offset: 0x000356E8
	public bool RaceEnded
	{
		get
		{
			return this._raceEnded;
		}
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x000374F0 File Offset: 0x000356F0
	public void ForceEndRace()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER").GetComponentInChildren<CarEngine>().gameObject;
		gameObject.GetComponent<PlayerController>().RaceState = PlayerController.RACE_STATE.FINISHED;
		gameObject.GetComponent<CarEngine>().Brake(false);
		this.EndRace(gameObject);
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x00037534 File Offset: 0x00035734
	public void EndRace(GameObject carFinishingRace)
	{
		bool flag = carFinishingRace.transform.root.tag == "AI";
		this._raceEnded = true;
		DebugSettings.DemoRaceType = DebugSettings.DEBUG_SETTING_NONE;
		global::EB.Debug.Log(carFinishingRace.transform.root.name, new object[0]);
		global::EB.Debug.Log(carFinishingRace.name, new object[0]);
		if (DebugSettings.InSimulation)
		{
			global::EB.Debug.Log("Gate Times: " + DebugSettings.GateTimeString, new object[0]);
			DebugSettings.GateTimeString = string.Empty;
			DebugSettings.InSimulation = false;
		}
		this.EnableDoubleNOS = false;
		this.EnableAiDoubleNOS = false;
		this.EnableSuperNOS = false;
		if (!flag)
		{
			FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
			this._localPlayerDriftCarController.ResetDriftState();
			this._localPlayerController.RaceState = PlayerController.RACE_STATE.FINISHED;
			if (this._raceData.RaceType != RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				bool flag2 = this._raceData.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP && this._localPlayerController.SuperNosUsed;
				this._localPlayerCarEngine.Brake(flag2);
			}
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED);
			StatManager.Instance.IncrementStatByValue(StatManager.STAT_TYPE.TOTAL_DISTANCE_DRIVEN, this.LocalCarController.DistanceTravelled);
			switch (this._raceData.raceClass)
			{
			case MapManager.Class.ONE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE);
				if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE_RW);
				}
				break;
			case MapManager.Class.TWO:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO);
				if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO_RW);
				}
				break;
			case MapManager.Class.THREE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE);
				if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE_RW);
				}
				break;
			case MapManager.Class.FOUR:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR);
				if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR_RW);
				}
				break;
			case MapManager.Class.FIVE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE);
				if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE_RW);
				}
				break;
			case MapManager.Class.SIX:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX);
				if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX_RW);
				}
				break;
			}
			if (this._raceData.RaceType == RaceDB.RACE_TYPE.DRAG || this._raceData.RaceType == RaceDB.RACE_TYPE.DRIFT || this._raceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				global::EB.Debug.Log("Player Finish Time: " + this._localPlayerController.FinishTime, new object[0]);
				global::EB.Debug.Log("AI Finish Time: " + this._aiPlayerController.FinishTime, new object[0]);
				float finishTime = this._localPlayerController.FinishTime;
				float finishTime2 = this._aiPlayerController.FinishTime;
				if (finishTime > finishTime2 && !Mathf.Approximately(this._aiPlayerController.FinishTime, 0f))
				{
					global::EB.Debug.Log("PLAYER LOST!", new object[0]);
					if (float.Parse(this._localPlayerController.FinishTime.ToString("0.000")).Equals(float.Parse(this._aiPlayerController.FinishTime.ToString("0.000"))))
					{
						this._localPlayerController.FinishTime = this._aiPlayerController.FinishTime + 0.001f;
					}
				}
				else if (finishTime < finishTime2 || Mathf.Approximately(this._aiPlayerController.FinishTime, 0f))
				{
					this._playerWon = true;
					global::EB.Debug.Log("PLAYER WON!", new object[0]);
					if (float.Parse(this._localPlayerController.FinishTime.ToString("0.000")).Equals(float.Parse(this._aiPlayerController.FinishTime.ToString("0.000"))))
					{
						this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
					}
				}
				else if (finishTime == finishTime2)
				{
					global::EB.Debug.Log("FINISHED AT SAME TIME! CHECKING BASED ON DISTANCE!", new object[0]);
					GameObject objectExactMatch = Util.GetObjectExactMatch(this._localCarController.transform.root.gameObject, "Collider");
					if (this._aiPlayerController != null)
					{
						GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._aiCarController.transform.root.gameObject, "Collider");
						if (objectExactMatch != null && objectExactMatch2 != null)
						{
							global::EB.Debug.Log("AI COLLIDER POSITION RELATIVE TO PLAYER: " + objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z, new object[0]);
							global::EB.Debug.Log("AI COLLIDER LENGTH (/2): " + objectExactMatch2.transform.localScale.z * 0.5f, new object[0]);
							global::EB.Debug.Log("AI POSITION TOTAL: " + (objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z + objectExactMatch2.transform.localScale.z * 0.5f), new object[0]);
							global::EB.Debug.Log("PLAYER COLLIDER LENGTH (/2): " + objectExactMatch.transform.localScale.z * 0.5f, new object[0]);
							float num = objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z + (objectExactMatch2.transform.localScale.z * 0.5f - objectExactMatch.transform.localScale.z * 0.5f);
							global::EB.Debug.Log("AI POSITION RELATIVE TO PLAYER: " + num, new object[0]);
							if (num < 0f)
							{
								global::EB.Debug.Log("PLAYER LOST!", new object[0]);
								this._localPlayerController.FinishTime = this._aiPlayerController.FinishTime + 0.001f;
							}
							else if (num > 0f)
							{
								this._playerWon = true;
								global::EB.Debug.Log("PLAYER WON!", new object[0]);
								this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
							}
							else
							{
								this._playerWon = true;
								global::EB.Debug.Log("PLAYER WON!", new object[0]);
								this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
							}
						}
					}
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				global::EB.Debug.Log("_localPlayerController.FinishTime: " + this._localPlayerController.FinishTime, new object[0]);
				global::EB.Debug.Log("RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0]: " + RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0], new object[0]);
				if (this._localPlayerController.FinishTime <= RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0])
				{
					this._playerWon = true;
					global::EB.Debug.Log("TARGET TIME BEAT!", new object[0]);
				}
				else
				{
					global::EB.Debug.Log("TARGET TIME MISSED!", new object[0]);
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.HEIST)
			{
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"GATE WITH TIME: ",
					RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1],
					" --- PASSED AT TIME: ",
					this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1]
				}), new object[0]);
				if (this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1] < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1] && this._localPlayerController.TotalHeistGates == this._localPlayerController.TotalHeistGatesPassed)
				{
					global::EB.Debug.Log("JOB SUCCESSFUL!", new object[0]);
					this._playerWon = true;
					for (int i = 0; i < this._localPlayerController.HeistGateTimes.Count; i++)
					{
						if (this._localPlayerController.HeistGateTimes[i] > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i])
						{
							float num2 = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i] - global::UnityEngine.Random.Range(0f, 0.01f);
							global::EB.Debug.Log(string.Concat(new object[]
							{
								"FIXING GATE TIME - Target Time: ",
								RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i],
								" - Player Time: ",
								this._localPlayerController.HeistGateTimes[i],
								" - SETTING NEW GATE TIME: ",
								num2
							}), new object[0]);
							this._localPlayerController.HeistGateTimes[i] = num2;
						}
					}
				}
				else
				{
					global::EB.Debug.Log("JOB FAILED!", new object[0]);
					for (int j = 0; j < this._localPlayerController.HeistGateTimes.Count - 1; j++)
					{
						if (this._localPlayerController.HeistGateTimes[j + 1] == 0f)
						{
							break;
						}
						if (this._localPlayerController.HeistGateTimes[j] > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j])
						{
							float num3 = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j] - global::UnityEngine.Random.Range(0f, 0.01f);
							global::EB.Debug.Log(string.Concat(new object[]
							{
								"FIXING GATE TIME - Target Time: ",
								RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j],
								" - Player Time: ",
								this._localPlayerController.HeistGateTimes[j],
								" - SETTING NEW GATE TIME: ",
								num3
							}), new object[0]);
							this._localPlayerController.HeistGateTimes[j] = num3;
						}
					}
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.LAP)
			{
				if (this._localPlayerController.CurrentLap == RaceManager.Instance._raceData.heistGateTimes.Length && this._localPlayerController.TotalRaceTime <= RaceManager.Instance._raceData.heistGateTimes[RaceManager.Instance._raceData.heistGateTimes.Length - 1])
				{
					global::EB.Debug.Log("Player wins!", new object[0]);
					this._playerWon = true;
				}
				else
				{
					global::EB.Debug.Log("Player loses", new object[0]);
					this._playerWon = false;
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				float num4 = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeed);
				float num5 = (float)GameHud.GetTargetSpeedInPreferredUnits();
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Player finished race with speed: ",
					num4,
					(!Options.UseImperial) ? " KMH" : " MPH",
					" vs Target speed: ",
					num5,
					(!Options.UseImperial) ? " KMH" : " MPH"
				}), new object[0]);
				if (num4 >= num5)
				{
					global::EB.Debug.Log("Player wins!", new object[0]);
					this._playerWon = true;
				}
				else
				{
					global::EB.Debug.Log("Player loses", new object[0]);
					this._playerWon = false;
				}
			}
			if (this._raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
			{
				if (this._playerWon)
				{
					OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.WON;
					OnlineRaceManager.Instance.AddOnlineRaceStreak(RaceDB.GetClass(this._raceData.raceID));
				}
				else
				{
					OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
				}
			}
			if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
			{
				if (this._playerWon)
				{
					RaceWarsManager.Instance.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
				}
				else
				{
					RaceWarsManager.Instance.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.LOST;
				}
			}
			if (this.RaceData.raceID != "tutorial_02")
			{
				ScreenManager.Instance.OpenScreen("PreResultsUI", false);
			}
		}
		else
		{
			this._aiDriftCarController.ResetDriftState();
			this._aiPlayerController.RaceState = PlayerController.RACE_STATE.FINISHED;
			this._aiCarEngine.Brake(false);
			this._aiPlayerController.SetFinishTime();
		}
		if (this._playerWon && !flag)
		{
			ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.RACE_WON, true, this._playerCarRecipe);
		}
		ObjectivesManager.Instance.Report();
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x060009BB RID: 2491 RVA: 0x000382C8 File Offset: 0x000364C8
	// (set) Token: 0x060009BC RID: 2492 RVA: 0x000382D0 File Offset: 0x000364D0
	public bool FlipCarFail
	{
		get
		{
			return this._flipCarFail;
		}
		set
		{
			this._flipCarFail = value;
		}
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x000382DC File Offset: 0x000364DC
	public bool HasPlayerWon()
	{
		return this._playerWon;
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x000382E4 File Offset: 0x000364E4
	public void ResetRace()
	{
		this._allowPause = true;
		this._raceStarted = false;
		this._raceEnded = false;
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x000382FC File Offset: 0x000364FC
	public void IncrementTotalGatesPassed()
	{
		if (this._raceTrackInfo == null || this._localPlayerController == null)
		{
			return;
		}
		this._localPlayerController.IncrementTotalHeistGatesPassed();
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"GATE WITH TIME: ",
			RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1],
			" --- PASSED AT TIME: ",
			this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1]
		}), new object[0]);
		if (this._localPlayerController.TotalHeistGatesPassed > this._raceTrackInfo._heistGateTimeList.Count - 1)
		{
			global::EB.Debug.Log("RACE ENDED", new object[0]);
			if (this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1] < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1])
			{
				this._playerWon = true;
			}
			else
			{
				this._playerWon = false;
			}
			return;
		}
		this._localPlayerController.CurHeistGateTotalTime = this._raceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed] - this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1];
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00038480 File Offset: 0x00036680
	// (set) Token: 0x060009C0 RID: 2496 RVA: 0x00038474 File Offset: 0x00036674
	public List<GateHeist> GateHeistList
	{
		get
		{
			return this._gateHeistList;
		}
		set
		{
			this._gateHeistList = value;
		}
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x00038488 File Offset: 0x00036688
	public static void EnablePlayerEngine(bool enable)
	{
		GameObject playerCarGameObject = RaceManager.Instance.PlayerCarGameObject;
		RaceManager.EnableEngine(playerCarGameObject, enable);
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x000384A8 File Offset: 0x000366A8
	public static void EnableAIEngine(bool enable)
	{
		GameObject aiCarGameObject = RaceManager.Instance.AiCarGameObject;
		RaceManager.EnableEngine(aiCarGameObject, enable);
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x000384C8 File Offset: 0x000366C8
	private static void EnableEngine(GameObject engineObject, bool enable)
	{
		if (engineObject != null)
		{
			CarEngine component = engineObject.GetComponent<CarEngine>();
			if (component != null)
			{
				component.ToggleEngineOn(enable);
			}
		}
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x000384FC File Offset: 0x000366FC
	public string GetRaceManagerDebugString()
	{
		AiDragDriver component = this._aiCarGameObj.GetComponent<AiDragDriver>();
		AiDriftDriver component2 = this._aiCarGameObj.GetComponent<AiDriftDriver>();
		return string.Concat(new object[]
		{
			" \n AI DoubleNos Enabled:\t\t\t",
			this.EnableAiDoubleNOS,
			" \n DoubleNos Enabled:\t\t",
			this.EnableDoubleNOS,
			" \n SuperNos Enabled:\t\t",
			this.EnableSuperNOS,
			" \n Used DoubleNos: \t\t",
			this.UsedDoubleNOS,
			" \n Used SuperNos: \t\t",
			this.UsedSuperNOS,
			" \n Launch Difficulty:\t\t\t\t",
			this._aiLaunchController.Difficulty,
			" \n Shift Difficulty:\t\t\t\t",
			component.Difficulty,
			" \n Drift Difficulty:\t\t\t\t",
			component2.Difficulty
		});
	}

	// Token: 0x040008F5 RID: 2293
	private bool _playerWon;

	// Token: 0x040008F6 RID: 2294
	private PlayerController _aiPlayerController;

	// Token: 0x040008F7 RID: 2295
	private PlayerController _localPlayerController;

	// Token: 0x040008F8 RID: 2296
	private GameObject _aiCarGameObj;

	// Token: 0x040008F9 RID: 2297
	private GameObject _playerCarGameObj;

	// Token: 0x040008FA RID: 2298
	private CarEngine _aiCarEngine;

	// Token: 0x040008FB RID: 2299
	private CarEngine _localPlayerCarEngine;

	// Token: 0x040008FC RID: 2300
	private CarController _aiCarController;

	// Token: 0x040008FD RID: 2301
	private CarController _localCarController;

	// Token: 0x040008FE RID: 2302
	private SequenceAction_HudManager _hudManager;

	// Token: 0x040008FF RID: 2303
	private TrackGenerator _trackGenerator;

	// Token: 0x04000900 RID: 2304
	private CarDB.Recipe _aiCarRecipe;

	// Token: 0x04000901 RID: 2305
	private CarDB.Recipe _playerCarRecipe;

	// Token: 0x04000902 RID: 2306
	private bool _raceStarted;

	// Token: 0x04000903 RID: 2307
	private bool _raceEnded;

	// Token: 0x04000904 RID: 2308
	private bool _flipCarFail;

	// Token: 0x04000905 RID: 2309
	private RaceDB.RaceData _raceData;

	// Token: 0x04000906 RID: 2310
	private SequenceVariable_RaceTrack.RaceTrackInfo _raceTrackInfo;

	// Token: 0x04000907 RID: 2311
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x04000908 RID: 2312
	private LaunchController _localPlayerLaunchController;

	// Token: 0x04000909 RID: 2313
	private LaunchController _aiLaunchController;

	// Token: 0x0400090A RID: 2314
	private DriftCarController _localPlayerDriftCarController;

	// Token: 0x0400090B RID: 2315
	private DriftCarController _aiDriftCarController;

	// Token: 0x0400090C RID: 2316
	private string _aiName;

	// Token: 0x0400090D RID: 2317
	private SafeBool _enableDoubleNos;

	// Token: 0x0400090E RID: 2318
	private SafeBool _enableAiDoubleNos;

	// Token: 0x0400090F RID: 2319
	private SafeBool _enableSuperNos;

	// Token: 0x04000910 RID: 2320
	private SafeBool _usedDoubleNOS = false;

	// Token: 0x04000911 RID: 2321
	private SafeBool _usedSuperNOS = false;

	// Token: 0x04000912 RID: 2322
	private bool _isOnlineOpponent;

	// Token: 0x04000913 RID: 2323
	public bool _allowPause = true;
}
