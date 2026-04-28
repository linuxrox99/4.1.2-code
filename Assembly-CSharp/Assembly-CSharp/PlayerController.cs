using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001A3 RID: 419
public class PlayerController : MonoBehaviour
{
	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060008FD RID: 2301 RVA: 0x000360A8 File Offset: 0x000342A8
	// (set) Token: 0x060008FE RID: 2302 RVA: 0x000360B0 File Offset: 0x000342B0
	public PlayerController.START_QUALITY StartQuality
	{
		get
		{
			return this._startQuality;
		}
		set
		{
			this._startQuality = value;
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060008FF RID: 2303 RVA: 0x000360BC File Offset: 0x000342BC
	// (set) Token: 0x06000900 RID: 2304 RVA: 0x000360C4 File Offset: 0x000342C4
	public PlayerController.GAME_MODE CurrentGameMode
	{
		get
		{
			return this._curGameMode;
		}
		set
		{
			this._curGameMode = value;
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000901 RID: 2305 RVA: 0x000360D0 File Offset: 0x000342D0
	// (set) Token: 0x06000902 RID: 2306 RVA: 0x000360D8 File Offset: 0x000342D8
	public bool OnLastCorner
	{
		get
		{
			return this._onLastCorner;
		}
		set
		{
			this._onLastCorner = value;
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000903 RID: 2307 RVA: 0x000360E4 File Offset: 0x000342E4
	public float HalfCarLength
	{
		get
		{
			BoxCollider boxCollider = Util.GetObjectExactMatch(base.gameObject, "Collider").collider as BoxCollider;
			return boxCollider.size.z * boxCollider.transform.localScale.z * 0.5f;
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000904 RID: 2308 RVA: 0x00036134 File Offset: 0x00034334
	// (set) Token: 0x06000905 RID: 2309 RVA: 0x0003613C File Offset: 0x0003433C
	public bool StartedDriftMode
	{
		get
		{
			return this._startedDriftMode;
		}
		set
		{
			this._startedDriftMode = value;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000906 RID: 2310 RVA: 0x00036148 File Offset: 0x00034348
	// (set) Token: 0x06000907 RID: 2311 RVA: 0x00036150 File Offset: 0x00034350
	public int CurrentLap
	{
		get
		{
			return this._currentLap;
		}
		set
		{
			this._currentLap = value;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000908 RID: 2312 RVA: 0x0003615C File Offset: 0x0003435C
	// (set) Token: 0x06000909 RID: 2313 RVA: 0x00036164 File Offset: 0x00034364
	public float CurrentDriftEntryPercent
	{
		get
		{
			return this._currentDriftEntryPercent;
		}
		set
		{
			this._currentDriftEntryPercent = value;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x0600090A RID: 2314 RVA: 0x00036170 File Offset: 0x00034370
	// (set) Token: 0x0600090B RID: 2315 RVA: 0x00036178 File Offset: 0x00034378
	public GameObject DriftStartTrigger
	{
		get
		{
			return this._driftStartTrigger;
		}
		set
		{
			this._driftStartTrigger = value;
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x0600090C RID: 2316 RVA: 0x00036184 File Offset: 0x00034384
	// (set) Token: 0x0600090D RID: 2317 RVA: 0x0003618C File Offset: 0x0003438C
	public float DriftStartDistance
	{
		get
		{
			return this._driftStartDistance;
		}
		set
		{
			this._driftStartDistance = value;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x0600090E RID: 2318 RVA: 0x00036198 File Offset: 0x00034398
	// (set) Token: 0x0600090F RID: 2319 RVA: 0x000361A0 File Offset: 0x000343A0
	public bool CompletedRaceSuccessfully
	{
		get
		{
			return this._completedRaceSuccessfully;
		}
		set
		{
			this._completedRaceSuccessfully = value;
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000910 RID: 2320 RVA: 0x000361AC File Offset: 0x000343AC
	// (set) Token: 0x06000911 RID: 2321 RVA: 0x000361B4 File Offset: 0x000343B4
	public float DriftQuality
	{
		get
		{
			return this._driftQuality;
		}
		set
		{
			this._driftQuality = value;
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06000912 RID: 2322 RVA: 0x000361C0 File Offset: 0x000343C0
	// (set) Token: 0x06000913 RID: 2323 RVA: 0x000361C8 File Offset: 0x000343C8
	public float DriftTimeSinceCompletion
	{
		get
		{
			return this._driftTimeSinceCompletion;
		}
		set
		{
			this._driftTimeSinceCompletion = value;
		}
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000914 RID: 2324 RVA: 0x000361D4 File Offset: 0x000343D4
	// (set) Token: 0x06000915 RID: 2325 RVA: 0x000361DC File Offset: 0x000343DC
	public float PreviousDriftTimeSinceCompletion
	{
		get
		{
			return this._previousDriftTimeSinceCompletion;
		}
		set
		{
			this._previousDriftTimeSinceCompletion = value;
		}
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06000916 RID: 2326 RVA: 0x000361E8 File Offset: 0x000343E8
	// (set) Token: 0x06000917 RID: 2327 RVA: 0x000361F0 File Offset: 0x000343F0
	public float DriftValue
	{
		get
		{
			return this._driftValue;
		}
		set
		{
			this._driftValue = value;
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000918 RID: 2328 RVA: 0x000361FC File Offset: 0x000343FC
	// (set) Token: 0x06000919 RID: 2329 RVA: 0x00036204 File Offset: 0x00034404
	public AnimationCurve DriftYawCurve
	{
		get
		{
			return this._driftYawCurve;
		}
		set
		{
			this._driftYawCurve = value;
		}
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x0600091A RID: 2330 RVA: 0x00036210 File Offset: 0x00034410
	// (set) Token: 0x0600091B RID: 2331 RVA: 0x00036218 File Offset: 0x00034418
	public AnimationCurve DriftWheelCurve
	{
		get
		{
			return this._driftWheelCurve;
		}
		set
		{
			this._driftWheelCurve = value;
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x0600091C RID: 2332 RVA: 0x00036224 File Offset: 0x00034424
	// (set) Token: 0x0600091D RID: 2333 RVA: 0x0003622C File Offset: 0x0003442C
	public PlayerController.START_SHIFT_QUALITY StartShiftQuality
	{
		get
		{
			return this._startShiftQuality;
		}
		set
		{
			this._startShiftQuality = value;
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x0600091E RID: 2334 RVA: 0x00036238 File Offset: 0x00034438
	public bool IsAI
	{
		get
		{
			return this._isAI;
		}
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x00036240 File Offset: 0x00034440
	public float AvgCornerSpeed()
	{
		float num = 0f;
		foreach (object obj in this.AverageDriftSpeeds)
		{
			float num2 = (float)obj;
			num += num2;
		}
		if (num <= 0f)
		{
			return 0f;
		}
		if (Options.UseImperial)
		{
			return num / (float)this.AverageDriftSpeeds.Count * 2.23694f;
		}
		return num / (float)this.AverageDriftSpeeds.Count * 3.6f;
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000920 RID: 2336 RVA: 0x000362F8 File Offset: 0x000344F8
	// (set) Token: 0x06000921 RID: 2337 RVA: 0x00036300 File Offset: 0x00034500
	public ArrayList AverageDriftSpeeds
	{
		get
		{
			return this._averageDriftSpeeds;
		}
		set
		{
			this._averageDriftSpeeds = value;
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000922 RID: 2338 RVA: 0x0003630C File Offset: 0x0003450C
	// (set) Token: 0x06000923 RID: 2339 RVA: 0x00036314 File Offset: 0x00034514
	public TaxiCarController.COLLISION_TYPE CollisionType
	{
		get
		{
			return this._collisionType;
		}
		set
		{
			this._collisionType = value;
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000924 RID: 2340 RVA: 0x00036320 File Offset: 0x00034520
	// (set) Token: 0x06000925 RID: 2341 RVA: 0x00036328 File Offset: 0x00034528
	public bool DriftThrottleInGreenZone
	{
		get
		{
			return this._driftThrottleInGreenZone;
		}
		set
		{
			this._driftThrottleInGreenZone = value;
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000926 RID: 2342 RVA: 0x00036334 File Offset: 0x00034534
	public List<float> HeistGateTimes
	{
		get
		{
			return this._playerHeistGateTimeList;
		}
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000927 RID: 2343 RVA: 0x0003633C File Offset: 0x0003453C
	// (set) Token: 0x06000928 RID: 2344 RVA: 0x00036344 File Offset: 0x00034544
	public int NumShiftPerfect
	{
		get
		{
			return this._numShiftPerfect;
		}
		set
		{
			this._numShiftPerfect = value;
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x00036350 File Offset: 0x00034550
	// (set) Token: 0x0600092A RID: 2346 RVA: 0x00036358 File Offset: 0x00034558
	public int NumShiftGreat
	{
		get
		{
			return this._numShiftGreat;
		}
		set
		{
			this._numShiftGreat = value;
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x00036364 File Offset: 0x00034564
	// (set) Token: 0x0600092C RID: 2348 RVA: 0x0003636C File Offset: 0x0003456C
	public int NumDriftPerfect
	{
		get
		{
			return this._numDriftPerfect;
		}
		set
		{
			this._numDriftPerfect = value;
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x0600092D RID: 2349 RVA: 0x00036378 File Offset: 0x00034578
	// (set) Token: 0x0600092E RID: 2350 RVA: 0x00036380 File Offset: 0x00034580
	public int NumDriftGreat
	{
		get
		{
			return this._numDriftGreat;
		}
		set
		{
			this._numDriftGreat = value;
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x0600092F RID: 2351 RVA: 0x0003638C File Offset: 0x0003458C
	// (set) Token: 0x06000930 RID: 2352 RVA: 0x00036394 File Offset: 0x00034594
	public int NumShiftLate
	{
		get
		{
			return this._numShiftLate;
		}
		set
		{
			this._numShiftLate = value;
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06000931 RID: 2353 RVA: 0x000363A0 File Offset: 0x000345A0
	// (set) Token: 0x06000932 RID: 2354 RVA: 0x000363A8 File Offset: 0x000345A8
	public int NumShiftGood
	{
		get
		{
			return this._numShiftGood;
		}
		set
		{
			this._numShiftGood = value;
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000933 RID: 2355 RVA: 0x000363B4 File Offset: 0x000345B4
	// (set) Token: 0x06000934 RID: 2356 RVA: 0x000363BC File Offset: 0x000345BC
	public int NumShiftEarly
	{
		get
		{
			return this._numShiftEarly;
		}
		set
		{
			this._numShiftEarly = value;
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06000935 RID: 2357 RVA: 0x000363C8 File Offset: 0x000345C8
	// (set) Token: 0x06000936 RID: 2358 RVA: 0x000363D0 File Offset: 0x000345D0
	public int NumDriftMissed
	{
		get
		{
			return this._numDriftMissed;
		}
		set
		{
			this._numDriftMissed = value;
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000937 RID: 2359 RVA: 0x000363DC File Offset: 0x000345DC
	// (set) Token: 0x06000938 RID: 2360 RVA: 0x000363E4 File Offset: 0x000345E4
	public int NumDriftGood
	{
		get
		{
			return this._numDriftGood;
		}
		set
		{
			this._numDriftGood = value;
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06000939 RID: 2361 RVA: 0x000363F0 File Offset: 0x000345F0
	// (set) Token: 0x0600093A RID: 2362 RVA: 0x000363F8 File Offset: 0x000345F8
	public int NumDriftEarly
	{
		get
		{
			return this._numDriftEarly;
		}
		set
		{
			this._numDriftEarly = value;
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x0600093B RID: 2363 RVA: 0x00036404 File Offset: 0x00034604
	// (set) Token: 0x0600093C RID: 2364 RVA: 0x0003640C File Offset: 0x0003460C
	public int NumDriftBoost
	{
		get
		{
			return this._numDriftBoost;
		}
		set
		{
			this._numDriftBoost = value;
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x0600093D RID: 2365 RVA: 0x00036418 File Offset: 0x00034618
	// (set) Token: 0x0600093E RID: 2366 RVA: 0x00036420 File Offset: 0x00034620
	public int NosGear
	{
		get
		{
			return this._nosGear;
		}
		set
		{
			this._nosGear = value;
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x0600093F RID: 2367 RVA: 0x0003642C File Offset: 0x0003462C
	// (set) Token: 0x06000940 RID: 2368 RVA: 0x00036434 File Offset: 0x00034634
	public int DoubleNosGear
	{
		get
		{
			return this._doubleNosGear;
		}
		set
		{
			this._doubleNosGear = value;
		}
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x00036440 File Offset: 0x00034640
	private void Start()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._carController = base.gameObject.GetComponent<CarController>();
		if (base.gameObject.transform.parent.gameObject.tag == "AI")
		{
			this._isAI = true;
		}
		this.TimeAtDistance = new Dictionary<float, float>();
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x000364AC File Offset: 0x000346AC
	private void Update()
	{
		if (!this._carEngine.EngineOn)
		{
			return;
		}
		if (this._raceState == PlayerController.RACE_STATE.STARTED && this._carEngine.EngineOn)
		{
			this._totalRaceTime += global::UnityEngine.Time.deltaTime;
		}
		if (this._driftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			this.AverageDriftSpeeds.Add(this._carEngine.Speed);
		}
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.UpdateTimeAtDistance();
		}
		this.SetInitialYawAmountIfNeeded();
		this.CheckSixtyTime();
		this.CheckOneHundredTime();
		this.CheckTopSpeed();
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x00036554 File Offset: 0x00034754
	private void UpdateTimeAtDistance()
	{
		if (this.TimeAtDistance.Count > 0)
		{
			if (this.IsAI)
			{
				if (this._carController.DistanceTravelled / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI > this.LastDistanceMeasured + 0.02f)
				{
					this.LastDistanceMeasured += 0.02f;
					this.TimeAtDistance.Add(this.LastDistanceMeasured, this.TotalRaceTime);
				}
			}
			else if (this._carController.DistanceTravelled / RaceManager.Instance.RaceTrackInfo._totalTrackLength > this.LastDistanceMeasured + 0.02f)
			{
				this.LastDistanceMeasured += 0.02f;
				this.TimeAtDistance.Add(this.LastDistanceMeasured, this.TotalRaceTime);
			}
		}
		else
		{
			this.LastDistanceMeasured = 0f;
			this.TimeAtDistance.Add(this.LastDistanceMeasured, 0f);
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06000944 RID: 2372 RVA: 0x00036654 File Offset: 0x00034854
	// (set) Token: 0x06000945 RID: 2373 RVA: 0x0003665C File Offset: 0x0003485C
	public ArrayList DriftBonuses
	{
		get
		{
			return this._driftBonuses;
		}
		set
		{
			this._driftBonuses = value;
		}
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00036668 File Offset: 0x00034868
	private void SetInitialYawAmountIfNeeded()
	{
		if (this._driftState == PlayerController.DRIFT_STATE.ENTERING_DRIFT_ZONE)
		{
			this._initialYawAmount = this._carEngine.YawExaggerationAmount;
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06000947 RID: 2375 RVA: 0x00036688 File Offset: 0x00034888
	// (set) Token: 0x06000948 RID: 2376 RVA: 0x00036690 File Offset: 0x00034890
	public float ZeroToSixtyTimeMPH
	{
		get
		{
			return this._zeroToSixtyTimeMPH;
		}
		set
		{
			this._zeroToSixtyTimeMPH = value;
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000949 RID: 2377 RVA: 0x0003669C File Offset: 0x0003489C
	// (set) Token: 0x0600094A RID: 2378 RVA: 0x000366A4 File Offset: 0x000348A4
	public float ZeroToOneHundredTimeKMH
	{
		get
		{
			return this._zeroToOneHundredTimeKMH;
		}
		set
		{
			this._zeroToOneHundredTimeKMH = value;
		}
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x000366B0 File Offset: 0x000348B0
	public void CheckSixtyTime()
	{
		if (this.ZeroToSixtyTimeMPH == 0f && this._carEngine.Speed > 26.8223572f)
		{
			this.ZeroToSixtyTimeMPH = this._totalRaceTime;
		}
		if (this.ZeroToOneHundredTimeKMH == 0f && this._carEngine.Speed > 27.7777786f)
		{
			this.ZeroToOneHundredTimeKMH = this._totalRaceTime;
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x0600094C RID: 2380 RVA: 0x00036720 File Offset: 0x00034920
	// (set) Token: 0x0600094D RID: 2381 RVA: 0x00036728 File Offset: 0x00034928
	public float ZeroToOneHundredTimeMPH
	{
		get
		{
			return this._zeroToOneHundredTimeMPH;
		}
		set
		{
			this._zeroToOneHundredTimeMPH = value;
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x0600094E RID: 2382 RVA: 0x00036734 File Offset: 0x00034934
	// (set) Token: 0x0600094F RID: 2383 RVA: 0x0003673C File Offset: 0x0003493C
	public float ZeroToOneSixtyTimeKMH
	{
		get
		{
			return this._zeroToOneSixtyTimeKMH;
		}
		set
		{
			this._zeroToOneSixtyTimeKMH = value;
		}
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x00036748 File Offset: 0x00034948
	public void CheckOneHundredTime()
	{
		if (this.ZeroToOneHundredTimeMPH == 0f && this._carEngine.Speed > 44.7039261f)
		{
			this.ZeroToOneHundredTimeMPH = this._totalRaceTime;
		}
		if (this.ZeroToOneSixtyTimeKMH == 0f && this._carEngine.Speed > 44.4444466f)
		{
			this.ZeroToOneSixtyTimeKMH = this._totalRaceTime;
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000951 RID: 2385 RVA: 0x000367B8 File Offset: 0x000349B8
	// (set) Token: 0x06000952 RID: 2386 RVA: 0x000367C0 File Offset: 0x000349C0
	public float FinishTime
	{
		get
		{
			return this._finishTime;
		}
		set
		{
			this._finishTime = value;
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06000953 RID: 2387 RVA: 0x000367CC File Offset: 0x000349CC
	public float NosTime
	{
		get
		{
			return this._nosTime;
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06000954 RID: 2388 RVA: 0x000367D4 File Offset: 0x000349D4
	public float DoubleNosTime
	{
		get
		{
			return this._doubleNosTime;
		}
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06000955 RID: 2389 RVA: 0x000367DC File Offset: 0x000349DC
	public float NosDuration
	{
		get
		{
			return this._nosDuration;
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000956 RID: 2390 RVA: 0x000367E4 File Offset: 0x000349E4
	public float Speed
	{
		get
		{
			return (!Options.UseImperial) ? (this._carEngine.Speed * 3.6f) : (this._carEngine.Speed * 2.23694f);
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06000957 RID: 2391 RVA: 0x00036824 File Offset: 0x00034A24
	public float CurrentSpeedInMilesPerHour
	{
		get
		{
			return this._carEngine.Speed * 2.23694f;
		}
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06000958 RID: 2392 RVA: 0x00036838 File Offset: 0x00034A38
	public float CurrentSpeedInKilometersPerHour
	{
		get
		{
			return this._carEngine.Speed * 3.6f;
		}
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x0003684C File Offset: 0x00034A4C
	public void CheckTopSpeed()
	{
		if (this._carEngine.Speed > this._topSpeed)
		{
			this._topSpeed = this._carEngine.Speed;
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x0600095A RID: 2394 RVA: 0x00036878 File Offset: 0x00034A78
	// (set) Token: 0x0600095B RID: 2395 RVA: 0x00036880 File Offset: 0x00034A80
	public float[] LapTimes
	{
		get
		{
			return this._lapTimes;
		}
		set
		{
			this._lapTimes = value;
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x0600095C RID: 2396 RVA: 0x0003688C File Offset: 0x00034A8C
	public float TopSpeedInMetersPerSecond
	{
		get
		{
			return this._topSpeed;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x0600095D RID: 2397 RVA: 0x00036894 File Offset: 0x00034A94
	public float TopSpeedInMilesPerHour
	{
		get
		{
			return this._topSpeed * 2.23694f;
		}
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x0600095E RID: 2398 RVA: 0x000368A4 File Offset: 0x00034AA4
	public float TopSpeedInUserSettingScale
	{
		get
		{
			return (!Options.UseImperial) ? (this._topSpeed * 3.6f) : (this._topSpeed * 2.23694f);
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06000960 RID: 2400 RVA: 0x000368DC File Offset: 0x00034ADC
	// (set) Token: 0x0600095F RID: 2399 RVA: 0x000368D0 File Offset: 0x00034AD0
	public PlayerController.RACE_STATE RaceState
	{
		get
		{
			return this._raceState;
		}
		set
		{
			this._raceState = value;
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06000962 RID: 2402 RVA: 0x000368F0 File Offset: 0x00034AF0
	// (set) Token: 0x06000961 RID: 2401 RVA: 0x000368E4 File Offset: 0x00034AE4
	public float CurHeistGateTotalTime
	{
		get
		{
			return this._curHeistGateTotalTime;
		}
		set
		{
			this._curHeistGateTotalTime = value;
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06000963 RID: 2403 RVA: 0x000368F8 File Offset: 0x00034AF8
	public float CurPlayerHeistGateTime
	{
		get
		{
			if (this._totalHeistGatesPassed == 0)
			{
				return this.TotalRaceTime;
			}
			return this.TotalRaceTime - this._playerHeistGateTimeList[this._totalHeistGatesPassed - 1];
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06000965 RID: 2405 RVA: 0x00036940 File Offset: 0x00034B40
	// (set) Token: 0x06000964 RID: 2404 RVA: 0x00036934 File Offset: 0x00034B34
	public bool DriftBtnPressed
	{
		get
		{
			return this._driftBtnPressed;
		}
		set
		{
			this._driftBtnPressed = value;
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000967 RID: 2407 RVA: 0x00036968 File Offset: 0x00034B68
	// (set) Token: 0x06000966 RID: 2406 RVA: 0x00036948 File Offset: 0x00034B48
	public PlayerController.DRIFT_STATE DriftState
	{
		get
		{
			return this._driftState;
		}
		set
		{
			this._driftState = value;
			this._carEngine.AllowRevLimiter(this._driftState != PlayerController.DRIFT_STATE.DRIFTING);
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000969 RID: 2409 RVA: 0x0003697C File Offset: 0x00034B7C
	// (set) Token: 0x06000968 RID: 2408 RVA: 0x00036970 File Offset: 0x00034B70
	public PlayerController.SWERVE_TYPE CurrentSwerveType
	{
		get
		{
			return this._curSwerveType;
		}
		set
		{
			this._curSwerveType = value;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x00036984 File Offset: 0x00034B84
	public int TotalHeistGatesPassed
	{
		get
		{
			return this._totalHeistGatesPassed;
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x0600096C RID: 2412 RVA: 0x00036998 File Offset: 0x00034B98
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x0003698C File Offset: 0x00034B8C
	public PlayerController.DRIFT_TYPE PressedDriftType
	{
		get
		{
			return this._pressedDriftType;
		}
		set
		{
			this._pressedDriftType = value;
		}
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x0600096E RID: 2414 RVA: 0x000369AC File Offset: 0x00034BAC
	// (set) Token: 0x0600096D RID: 2413 RVA: 0x000369A0 File Offset: 0x00034BA0
	public PlayerController.TURN_TYPE TurnType
	{
		get
		{
			return this._curTurnType;
		}
		set
		{
			this._curTurnType = value;
		}
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x0600096F RID: 2415 RVA: 0x000369B4 File Offset: 0x00034BB4
	public float PressedDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(this.PressedDriftType);
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06000970 RID: 2416 RVA: 0x000369C4 File Offset: 0x00034BC4
	public float PerfectDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(PlayerController.DRIFT_TYPE.PERFECT);
		}
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000971 RID: 2417 RVA: 0x000369D0 File Offset: 0x00034BD0
	public float NoBtnPressedDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS);
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000973 RID: 2419 RVA: 0x000369E8 File Offset: 0x00034BE8
	// (set) Token: 0x06000972 RID: 2418 RVA: 0x000369DC File Offset: 0x00034BDC
	public float TotalRaceTime
	{
		get
		{
			return this._totalRaceTime;
		}
		set
		{
			this._totalRaceTime = value;
		}
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000975 RID: 2421 RVA: 0x00036A18 File Offset: 0x00034C18
	// (set) Token: 0x06000974 RID: 2420 RVA: 0x000369F0 File Offset: 0x00034BF0
	public bool NosUsed
	{
		get
		{
			return this._nosUsed;
		}
		set
		{
			if (this._carEngine.CarNOS.CanUseSuperNOS())
			{
				this._superNOSUsed = value;
			}
			this._nosUsed = value;
		}
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000977 RID: 2423 RVA: 0x00036A2C File Offset: 0x00034C2C
	// (set) Token: 0x06000976 RID: 2422 RVA: 0x00036A20 File Offset: 0x00034C20
	public bool DoubleNosUsed
	{
		get
		{
			return this._nosUsed;
		}
		set
		{
			this._doubleNosUsed = value;
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000978 RID: 2424 RVA: 0x00036A34 File Offset: 0x00034C34
	public bool SuperNosUsed
	{
		get
		{
			return this._superNOSUsed;
		}
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x00036A3C File Offset: 0x00034C3C
	public void SetFinishTime()
	{
		this._finishTime = this._totalRaceTime;
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT)
		{
			this._completedRaceSuccessfully = true;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST)
		{
			if (this._finishTime < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[RaceManager.Instance.RaceTrackInfo._heistGateTimeList.Count - 1])
			{
				this._completedRaceSuccessfully = true;
			}
		}
		else if (raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			if (this._finishTime < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[RaceManager.Instance.RaceTrackInfo._heistGateTimeList.Count - 1])
			{
				this._completedRaceSuccessfully = true;
			}
		}
		else if (raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._completedRaceSuccessfully = true;
		}
		else if (raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._completedRaceSuccessfully = true;
		}
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x00036B34 File Offset: 0x00034D34
	public void SetNosTime()
	{
		this._nosTime = this._totalRaceTime;
		this._nosDuration = this._carEngine.CarNOS.GetTotalDuration();
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x00036B64 File Offset: 0x00034D64
	public void SetDoubleNosTime()
	{
		this._doubleNosTime = this._totalRaceTime;
		this._nosDuration = this._carEngine.CarNOS.GetTotalDuration();
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00036B94 File Offset: 0x00034D94
	public void Turn()
	{
		if (this._driftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			switch (this._curTurnType)
			{
			case PlayerController.TURN_TYPE.R90:
				this._carEngine.TurnRight(CarEngine.TURN_ANGLE.TURN_90);
				this.DriftBtnPressed = false;
				break;
			case PlayerController.TURN_TYPE.L90:
				this._carEngine.TurnLeft(CarEngine.TURN_ANGLE.TURN_90);
				this.DriftBtnPressed = false;
				break;
			case PlayerController.TURN_TYPE.R180:
				this._carEngine.TurnRight(CarEngine.TURN_ANGLE.TURN_180);
				this.DriftBtnPressed = false;
				break;
			}
			if (!this._isAI)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftStart", typeof(SequenceEvent_GameEvent));
			}
			this.SetDriftStart(this._curTurnType);
		}
		else if (!this._isAI)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "DriftExit", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00036C74 File Offset: 0x00034E74
	private void SetDriftStart(PlayerController.TURN_TYPE theTurn)
	{
		this._driftStartTime = global::UnityEngine.Time.time;
		this._lastTurnType = theTurn;
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x0600097F RID: 2431 RVA: 0x00036CC4 File Offset: 0x00034EC4
	// (set) Token: 0x0600097E RID: 2430 RVA: 0x00036C88 File Offset: 0x00034E88
	public int TotalHeistGates
	{
		get
		{
			return this._playerHeistGateTimeList.Count;
		}
		set
		{
			this._playerHeistGateTimeList = new List<float>();
			for (int i = 0; i < value; i++)
			{
				this._playerHeistGateTimeList.Add(0f);
			}
		}
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x00036CD4 File Offset: 0x00034ED4
	public void IncrementTotalHeistGatesPassed()
	{
		this._playerHeistGateTimeList[this._totalHeistGatesPassed] = this._totalRaceTime;
		this._totalHeistGatesPassed++;
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000981 RID: 2433 RVA: 0x00036CFC File Offset: 0x00034EFC
	public bool BrakeVisible
	{
		get
		{
			return this._driftState != PlayerController.DRIFT_STATE.NONE;
		}
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000982 RID: 2434 RVA: 0x00036D10 File Offset: 0x00034F10
	public bool GasPedalForDriftVisible
	{
		get
		{
			return this._driftState != PlayerController.DRIFT_STATE.NONE;
		}
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x00036D24 File Offset: 0x00034F24
	public float GetDriftMissCornerPercentToBrake()
	{
		if (this.TurnType == PlayerController.TURN_TYPE.R180)
		{
			return Tuning.Instance.DriftMissCornerPercentToBrake180;
		}
		return Tuning.Instance.DriftMissCornerPercentToBrake;
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x00036D48 File Offset: 0x00034F48
	public float GetDriftMultiplier(PlayerController.DRIFT_TYPE driftType)
	{
		if (this.TurnType == PlayerController.TURN_TYPE.R180)
		{
			return Tuning.Instance.DRIFT_180_MULTIPLIER[(int)driftType];
		}
		return Tuning.Instance.DRIFT_90_MULTIPLIER[(int)driftType];
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x00036D70 File Offset: 0x00034F70
	public static float GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY startShiftQuality)
	{
		return Tuning.Instance.START_SHIFT_TIME_CONSTANTS[(int)startShiftQuality];
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x00036D80 File Offset: 0x00034F80
	public static float GetTotalSkiddingTime(PlayerController.START_SHIFT_QUALITY startShiftQuality)
	{
		return Tuning.Instance.TOTAL_SKIDDING_TIME[(int)startShiftQuality];
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000987 RID: 2439 RVA: 0x00036D90 File Offset: 0x00034F90
	public float DriftTotalTurnProgress
	{
		get
		{
			if (this._carEngine == null)
			{
				return 0f;
			}
			if (this._carEngine.AngleToReach == this._carEngine.StartingTurnAngle)
			{
				return 0f;
			}
			return 100f * (this._carEngine.CarAngle - this._carEngine.StartingTurnAngle) / (this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle);
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000988 RID: 2440 RVA: 0x00036E0C File Offset: 0x0003500C
	public float DriftDeltaTurnProgress
	{
		get
		{
			if (this._carEngine.AngleToReach == this._carEngine.StartingTurnAngle)
			{
				return 0f;
			}
			return Mathf.Abs(100f * (this._carEngine.CarAngle - this._carEngine.PrevCarAngle) / (this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle));
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06000989 RID: 2441 RVA: 0x00036E78 File Offset: 0x00035078
	public float DriftDeltaTimeSinceCompletion
	{
		get
		{
			return this._driftTimeSinceCompletion - this._previousDriftTimeSinceCompletion;
		}
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x00036E94 File Offset: 0x00035094
	public void ResetDriftValues()
	{
		this._driftQuality = 0f;
		this._driftTimeSinceCompletion = 0f;
		this._previousDriftTimeSinceCompletion = 0f;
	}

	// Token: 0x04000885 RID: 2181
	private const float METER_PER_SEC_TO_MPH = 2.23694f;

	// Token: 0x04000886 RID: 2182
	private const float METER_PER_SEC_TO_KMH = 3.6f;

	// Token: 0x04000887 RID: 2183
	public int _driftLight;

	// Token: 0x04000888 RID: 2184
	public bool _updateDriftLights = true;

	// Token: 0x04000889 RID: 2185
	public float _timeSinceDriftCorrectionCompletion;

	// Token: 0x0400088A RID: 2186
	[NonSerialized]
	public float SpeedTrapTopSpeed;

	// Token: 0x0400088B RID: 2187
	[NonSerialized]
	public float SpeedTrapTopSpeedMph;

	// Token: 0x0400088C RID: 2188
	[NonSerialized]
	public float SpeedTrapTopSpeedKph;

	// Token: 0x0400088D RID: 2189
	public Dictionary<float, float> TimeAtDistance;

	// Token: 0x0400088E RID: 2190
	public float LastDistanceMeasured;

	// Token: 0x0400088F RID: 2191
	private PlayerController.DRIFT_STATE _driftState;

	// Token: 0x04000890 RID: 2192
	private PlayerController.DRIFT_TYPE _pressedDriftType;

	// Token: 0x04000891 RID: 2193
	private PlayerController.RACE_STATE _raceState;

	// Token: 0x04000892 RID: 2194
	private CarEngine _carEngine;

	// Token: 0x04000893 RID: 2195
	private CarController _carController;

	// Token: 0x04000894 RID: 2196
	private PlayerController.TURN_TYPE _curTurnType;

	// Token: 0x04000895 RID: 2197
	private PlayerController.SWERVE_TYPE _curSwerveType;

	// Token: 0x04000896 RID: 2198
	private PlayerController.GAME_MODE _curGameMode;

	// Token: 0x04000897 RID: 2199
	private bool _completedRaceSuccessfully;

	// Token: 0x04000898 RID: 2200
	private bool _onLastCorner;

	// Token: 0x04000899 RID: 2201
	private float _initialYawAmount;

	// Token: 0x0400089A RID: 2202
	private PlayerController.START_QUALITY _startQuality;

	// Token: 0x0400089B RID: 2203
	private float _driftStartTime;

	// Token: 0x0400089C RID: 2204
	private float _driftEndTime;

	// Token: 0x0400089D RID: 2205
	private PlayerController.TURN_TYPE _lastTurnType;

	// Token: 0x0400089E RID: 2206
	private int _numShiftPerfect;

	// Token: 0x0400089F RID: 2207
	private int _numShiftGreat;

	// Token: 0x040008A0 RID: 2208
	private int _numDriftPerfect;

	// Token: 0x040008A1 RID: 2209
	private int _numDriftGreat;

	// Token: 0x040008A2 RID: 2210
	private int _numShiftLate;

	// Token: 0x040008A3 RID: 2211
	private int _numShiftGood;

	// Token: 0x040008A4 RID: 2212
	private int _numShiftEarly;

	// Token: 0x040008A5 RID: 2213
	private int _numDriftMissed;

	// Token: 0x040008A6 RID: 2214
	private int _numDriftGood;

	// Token: 0x040008A7 RID: 2215
	private int _numDriftEarly;

	// Token: 0x040008A8 RID: 2216
	private int _numDriftBoost;

	// Token: 0x040008A9 RID: 2217
	private int _nosGear = -1;

	// Token: 0x040008AA RID: 2218
	private int _doubleNosGear = -1;

	// Token: 0x040008AB RID: 2219
	private float _nosTime = -1f;

	// Token: 0x040008AC RID: 2220
	private float _doubleNosTime = -1f;

	// Token: 0x040008AD RID: 2221
	private float _nosDuration;

	// Token: 0x040008AE RID: 2222
	private float _zeroToSixtyTimeMPH;

	// Token: 0x040008AF RID: 2223
	private float _zeroToOneHundredTimeMPH;

	// Token: 0x040008B0 RID: 2224
	private float _zeroToOneHundredTimeKMH;

	// Token: 0x040008B1 RID: 2225
	private float _zeroToOneSixtyTimeKMH;

	// Token: 0x040008B2 RID: 2226
	private float _finishTime;

	// Token: 0x040008B3 RID: 2227
	private float _topSpeed;

	// Token: 0x040008B4 RID: 2228
	private float[] _lapTimes;

	// Token: 0x040008B5 RID: 2229
	private ArrayList _driftBonuses = new ArrayList();

	// Token: 0x040008B6 RID: 2230
	private ArrayList _averageDriftSpeeds = new ArrayList();

	// Token: 0x040008B7 RID: 2231
	private TaxiCarController.COLLISION_TYPE _collisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;

	// Token: 0x040008B8 RID: 2232
	private int _totalHeistGatesPassed;

	// Token: 0x040008B9 RID: 2233
	private float _curHeistGateTotalTime;

	// Token: 0x040008BA RID: 2234
	private List<float> _playerHeistGateTimeList = new List<float>();

	// Token: 0x040008BB RID: 2235
	private float _totalRaceTime;

	// Token: 0x040008BC RID: 2236
	private bool _driftBtnPressed;

	// Token: 0x040008BD RID: 2237
	private bool _driftThrottleInGreenZone;

	// Token: 0x040008BE RID: 2238
	private float _currentDriftEntryPercent;

	// Token: 0x040008BF RID: 2239
	private GameObject _driftStartTrigger;

	// Token: 0x040008C0 RID: 2240
	private float _driftStartDistance;

	// Token: 0x040008C1 RID: 2241
	private AnimationCurve _driftYawCurve;

	// Token: 0x040008C2 RID: 2242
	private AnimationCurve _driftWheelCurve;

	// Token: 0x040008C3 RID: 2243
	private float _driftValue;

	// Token: 0x040008C4 RID: 2244
	private float _driftQuality;

	// Token: 0x040008C5 RID: 2245
	private float _driftTimeSinceCompletion;

	// Token: 0x040008C6 RID: 2246
	private float _previousDriftTimeSinceCompletion;

	// Token: 0x040008C7 RID: 2247
	private bool _startedDriftMode;

	// Token: 0x040008C8 RID: 2248
	private int _currentLap;

	// Token: 0x040008C9 RID: 2249
	private bool _nosUsed;

	// Token: 0x040008CA RID: 2250
	private bool _doubleNosUsed;

	// Token: 0x040008CB RID: 2251
	private bool _superNOSUsed;

	// Token: 0x040008CC RID: 2252
	private bool _isAI;

	// Token: 0x040008CD RID: 2253
	private PlayerController.START_SHIFT_QUALITY _startShiftQuality = PlayerController.START_SHIFT_QUALITY.LATE;

	// Token: 0x020001A4 RID: 420
	public enum RACE_STATE
	{
		// Token: 0x040008CF RID: 2255
		NOT_STARTED,
		// Token: 0x040008D0 RID: 2256
		STARTED,
		// Token: 0x040008D1 RID: 2257
		FINISHED
	}

	// Token: 0x020001A5 RID: 421
	public enum GAME_MODE
	{
		// Token: 0x040008D3 RID: 2259
		SHIFTING,
		// Token: 0x040008D4 RID: 2260
		DRIFTING
	}

	// Token: 0x020001A6 RID: 422
	public enum DRIFT_STATE
	{
		// Token: 0x040008D6 RID: 2262
		NONE,
		// Token: 0x040008D7 RID: 2263
		ENTERING_DRIFT_ZONE,
		// Token: 0x040008D8 RID: 2264
		ENTERING_HIGHLIGHTED_ZONE,
		// Token: 0x040008D9 RID: 2265
		EXITING_HIGHLIGHTED_ZONE,
		// Token: 0x040008DA RID: 2266
		DRIFTING
	}

	// Token: 0x020001A7 RID: 423
	public enum DRIFT_TYPE
	{
		// Token: 0x040008DC RID: 2268
		POOR,
		// Token: 0x040008DD RID: 2269
		GOOD,
		// Token: 0x040008DE RID: 2270
		GREAT,
		// Token: 0x040008DF RID: 2271
		PERFECT,
		// Token: 0x040008E0 RID: 2272
		MISS,
		// Token: 0x040008E1 RID: 2273
		NO_BUTTON_PRESS,
		// Token: 0x040008E2 RID: 2274
		NONE
	}

	// Token: 0x020001A8 RID: 424
	public enum TURN_TYPE
	{
		// Token: 0x040008E4 RID: 2276
		R90,
		// Token: 0x040008E5 RID: 2277
		L90,
		// Token: 0x040008E6 RID: 2278
		R180
	}

	// Token: 0x020001A9 RID: 425
	public enum SWERVE_TYPE
	{
		// Token: 0x040008E8 RID: 2280
		NONE,
		// Token: 0x040008E9 RID: 2281
		LEFT,
		// Token: 0x040008EA RID: 2282
		RIGHT
	}

	// Token: 0x020001AA RID: 426
	public enum START_SHIFT_QUALITY
	{
		// Token: 0x040008EC RID: 2284
		EARLY,
		// Token: 0x040008ED RID: 2285
		GOOD,
		// Token: 0x040008EE RID: 2286
		GREAT,
		// Token: 0x040008EF RID: 2287
		PERFECT,
		// Token: 0x040008F0 RID: 2288
		LATE
	}

	// Token: 0x020001AB RID: 427
	public enum START_QUALITY
	{
		// Token: 0x040008F2 RID: 2290
		POOR,
		// Token: 0x040008F3 RID: 2291
		GREAT,
		// Token: 0x040008F4 RID: 2292
		PERFECT
	}
}
