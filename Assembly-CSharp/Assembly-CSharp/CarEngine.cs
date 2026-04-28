using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000088 RID: 136
public class CarEngine : MonoBehaviour
{
	// Token: 0x060003D0 RID: 976 RVA: 0x00016334 File Offset: 0x00014534
	private void Awake()
	{
		this.GeneralModulateEngineVolume = 1f;
		this.DistanceModulateEngineVolume = 1f;
		this.Initialize();
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00016354 File Offset: 0x00014554
	private void Start()
	{
		this._soundEngine.ToggleMute(!this._engineON);
		this._initialForwardDirection = base.transform.forward;
		this._normalizedInitialForwardDirection = this._initialForwardDirection.normalized;
		this._currentForwardDirection = base.transform.forward;
		if (base.transform.parent != null)
		{
			this._isAI = base.transform.parent.tag == "AI";
		}
		if (!this._isAI || !RenderQualitySettings.IsSlowDevice())
		{
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/cars/VehicleEngine/CarAudio"));
			gameObject.transform.parent = base.transform;
			this._carAudio = gameObject.GetComponent<CarAudio>();
		}
		if (this._carAudio != null)
		{
			this._carAudio.AI = this._isAI;
		}
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00016448 File Offset: 0x00014648
	public void Initialize()
	{
		this._carDifferential = Util.GetObject(base.gameObject, "CarDifferential", true).GetComponent<CarDifferential>();
		this._carGear = Util.GetObject(base.gameObject, "CarGear", true).GetComponent<CarGear>();
		this._carTorque = Util.GetObject(base.gameObject, "CarTorque", true).GetComponent<CarTorque>();
		this._carWeight = Util.GetObject(base.gameObject, "CarWeight", true).GetComponent<CarWeight>();
		this._carWheels = Util.GetObject(base.gameObject, "CarWheels", true).GetComponent<CarWheels>();
		this._carBrake = Util.GetObject(base.gameObject, "CarBrake", true).GetComponent<CarBrake>();
		this._carSuspension = Util.GetObject(base.gameObject, "CarSuspension", true).GetComponent<CarSuspension>();
		this._carNOS = Util.GetObject(base.gameObject, "CarNOS", true).GetComponent<CarNOS>();
		this._carBody = Util.GetObject(base.gameObject, "Body", true);
		this._wheels[CarEngine.PART_SPOT.FRONT_LEFT] = Util.GetObject(base.gameObject, "Wheel_FL", true);
		this._wheels[CarEngine.PART_SPOT.FRONT_RIGHT] = Util.GetObject(base.gameObject, "Wheel_FR", true);
		this._wheels[CarEngine.PART_SPOT.REAR_LEFT] = Util.GetObject(base.gameObject, "Wheel_RL", true);
		this._wheels[CarEngine.PART_SPOT.REAR_RIGHT] = Util.GetObject(base.gameObject, "Wheel_RR", true);
		this._wheels_a[CarEngine.PART_SPOT.FRONT_LEFT] = Util.GetObject(base.gameObject, "Wheel_FL_a", true);
		this._wheels_a[CarEngine.PART_SPOT.FRONT_RIGHT] = Util.GetObject(base.gameObject, "Wheel_FR_a", true);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_LEFT] = Util.GetObject(base.gameObject, "Brake_FL", true);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_RIGHT] = Util.GetObject(base.gameObject, "Brake_FR", true);
		this._modelObject = Util.GetObjectExactMatch(base.gameObject, "Model");
		this.DRAG_CONSTANT = 0.425700039f;
		this.ROLLING_RESISTANCE_CONSTANT = 30f * this.DRAG_CONSTANT;
		this._carSuspension.Initialize();
		this._carGear.PutInNeutral();
		this._turnCircleCenter = base.gameObject.transform.localPosition;
		this._soundEngine = base.GetComponent<RevEngineModel>();
		this.ToggleEngineOn(false);
		this._colObj = Util.GetObjectExactMatch(base.gameObject, "Collider");
		this._raycastTargets = new List<Collider>();
		if (RaceManager.Instance != null)
		{
			TrackGenerator trackGenerator = RaceManager.Instance.TrackGenerator;
			if (trackGenerator != null)
			{
				List<TrackPieceData> trackPieces = trackGenerator._trackPieces;
				foreach (TrackPieceData trackPieceData in trackPieces)
				{
					GameObject objectExactMatch = Util.GetObjectExactMatch(trackPieceData.gameObject, "OnDriftEnter");
					if (objectExactMatch != null && objectExactMatch.collider != null)
					{
						this._raycastTargets.Add(objectExactMatch.collider);
					}
					else if (this._isAI)
					{
						GameObject objectExactMatch2 = Util.GetObjectExactMatch(trackPieceData.gameObject, "AICollider");
						if (objectExactMatch2 != null)
						{
							this._raycastTargets.Add(objectExactMatch2.collider);
						}
					}
					else
					{
						GameObject objectExactMatch3 = Util.GetObjectExactMatch(trackPieceData.gameObject, "PlayerCollider");
						if (objectExactMatch3 != null)
						{
							this._raycastTargets.Add(objectExactMatch3.collider);
						}
					}
				}
			}
		}
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x000167FC File Offset: 0x000149FC
	public void SetupEngineUpgrades(CarDB.Recipe recipe, bool ignoreAudio)
	{
		CarEngineUpgrade component = base.gameObject.GetComponent<CarEngineUpgrade>();
		if (component == null)
		{
			return;
		}
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			component.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, recipe.GetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i), this, (!ignoreAudio) ? this._soundEngine : null);
		}
		if (!ignoreAudio)
		{
			if (recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE) == -1)
			{
				this._soundEngine.Initialize(this._soundEngine._defaultEngineSoundModFileName, this._soundEngine._defaultMaxVolume);
			}
			this._soundEngine.ToggleMute(true);
		}
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x000168AC File Offset: 0x00014AAC
	public void SetEliteModifiers(CarDB.Recipe recipe)
	{
		if (recipe.IsCurrentlyElite())
		{
			float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)recipe.CarClass];
			this._carGear.UpgradeTransmissionEfficiency(num);
		}
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x000168E4 File Offset: 0x00014AE4
	private void Update()
	{
		if (this._engineON && global::UnityEngine.Time.deltaTime != 0f)
		{
			this.UpdateEngine(global::UnityEngine.Time.deltaTime);
			this._soundEngine.Volume = this._soundEngine.MaxVolume * this.GeneralModulateEngineVolume * this.DistanceModulateEngineVolume;
		}
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0001693C File Offset: 0x00014B3C
	public void UpdateEngine(float deltaTime)
	{
		this.UpdateDragForce();
		this.UpdateRollingResistance();
		this.UpdateTractionForce();
		this.UpdateBrakingForce();
		this.UpdateAcceleration();
		this.UpdateGear();
		this.UpdateFlywheel(deltaTime);
		this.UpdateDrift(deltaTime);
		this._velocity += deltaTime * this._acceleration;
		if (this.GetForwardMagnitude(this._velocity) < 0f)
		{
			this._braking = false;
			this._superBraking = false;
			this._eBraking = false;
			this._velocity = Vector3.zero;
			if (this._revving)
			{
				this.ToggleAdditionalBrakingForce(false);
				this._skidding = false;
			}
		}
		this.UpdateWheels(deltaTime);
		this.UpdateCarPosition(deltaTime);
		this.UpdateCarOrientation();
		this.UpdateSuspension(deltaTime);
		this.UpdateCorneringForces(deltaTime);
		this.UpdateRPM();
		float num = (this._rpm - this._carTorque.MinRPM) / (this._carTorque.MaxRPM - this._carTorque.MinRPM);
		if (this._soundEngine)
		{
			this._soundEngine.RPM = num;
			this._soundEngine.Gear = this._carGear.Gear;
			this._soundEngine.Velocity = this.GetForwardMagnitude(this._velocity);
			this._soundEngine.Throttle = (float)((!this._braking) ? 1 : 0);
		}
		if (!this._isAI && this._carAudio != null)
		{
			this._carAudio.RPM = num;
			this._carAudio.LoopingAudio(CarAudio.LoopingAudioType.kRevLimiter, this.RPM > this.RPMRedZone);
		}
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00016AE4 File Offset: 0x00014CE4
	public void SetDriftPivot()
	{
		this._modelObject = Util.GetObjectExactMatch(base.gameObject, "DriftPivot");
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060003D9 RID: 985 RVA: 0x00016B08 File Offset: 0x00014D08
	// (set) Token: 0x060003D8 RID: 984 RVA: 0x00016AFC File Offset: 0x00014CFC
	public bool AutoShift
	{
		get
		{
			return this._autoShift;
		}
		set
		{
			this._autoShift = value;
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060003DB RID: 987 RVA: 0x00016B1C File Offset: 0x00014D1C
	// (set) Token: 0x060003DA RID: 986 RVA: 0x00016B10 File Offset: 0x00014D10
	public Vector3 TurnExitPosition
	{
		get
		{
			return this._turnExitPosition;
		}
		set
		{
			this._turnExitPosition = value;
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060003DD RID: 989 RVA: 0x00016B30 File Offset: 0x00014D30
	// (set) Token: 0x060003DC RID: 988 RVA: 0x00016B24 File Offset: 0x00014D24
	public float WheelTurnAngle
	{
		get
		{
			return this._wheelTurnAngle;
		}
		set
		{
			this._wheelTurnAngle = value;
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060003DF RID: 991 RVA: 0x00016B44 File Offset: 0x00014D44
	// (set) Token: 0x060003DE RID: 990 RVA: 0x00016B38 File Offset: 0x00014D38
	public Vector3 StartingDriftPosition
	{
		get
		{
			return this._startingDriftPosition;
		}
		set
		{
			this._startingDriftPosition = value;
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x060003E1 RID: 993 RVA: 0x00016B58 File Offset: 0x00014D58
	// (set) Token: 0x060003E0 RID: 992 RVA: 0x00016B4C File Offset: 0x00014D4C
	public float TurnRadius
	{
		get
		{
			return this._turnRadius;
		}
		set
		{
			this._turnRadius = value;
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x060003E3 RID: 995 RVA: 0x00016B6C File Offset: 0x00014D6C
	// (set) Token: 0x060003E2 RID: 994 RVA: 0x00016B60 File Offset: 0x00014D60
	public float YawExaggerationAmount
	{
		get
		{
			return this._yawExaggerationAmount;
		}
		set
		{
			this._yawExaggerationAmount = value;
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x060003E5 RID: 997 RVA: 0x00016B80 File Offset: 0x00014D80
	// (set) Token: 0x060003E4 RID: 996 RVA: 0x00016B74 File Offset: 0x00014D74
	public float RollExaggerationAmount
	{
		get
		{
			return this._rollExaggerationAmount;
		}
		set
		{
			this._rollExaggerationAmount = value;
		}
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x060003E7 RID: 999 RVA: 0x00016B94 File Offset: 0x00014D94
	// (set) Token: 0x060003E6 RID: 998 RVA: 0x00016B88 File Offset: 0x00014D88
	public float FrontWheelExaggerationAmount
	{
		get
		{
			return this._frontWheelExaggerationAmount;
		}
		set
		{
			this._frontWheelExaggerationAmount = value;
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00016B9C File Offset: 0x00014D9C
	public float DefaultYawExaggerationAmount
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00016BA4 File Offset: 0x00014DA4
	public float Acceleration
	{
		get
		{
			return this.GetForwardMagnitude(this._acceleration);
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x060003EA RID: 1002 RVA: 0x00016BB4 File Offset: 0x00014DB4
	public float Speed
	{
		get
		{
			return (!this._revving) ? this.GetForwardMagnitude(this._velocity) : 0f;
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x060003EB RID: 1003 RVA: 0x00016BD8 File Offset: 0x00014DD8
	public float RPM
	{
		get
		{
			return this._rpm;
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x060003EC RID: 1004 RVA: 0x00016BE0 File Offset: 0x00014DE0
	public float RPMRedZone
	{
		get
		{
			return this._carTorque.RedZone;
		}
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x060003ED RID: 1005 RVA: 0x00016BF0 File Offset: 0x00014DF0
	public float Torque
	{
		get
		{
			return this._carTorque.GetTorqueInNm(this._rpm);
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x060003EE RID: 1006 RVA: 0x00016C04 File Offset: 0x00014E04
	public CarTorque CarTorque
	{
		get
		{
			return this._carTorque;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x060003EF RID: 1007 RVA: 0x00016C0C File Offset: 0x00014E0C
	public CarGear CarGear
	{
		get
		{
			return this._carGear;
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00016C14 File Offset: 0x00014E14
	public CarWeight CarWeight
	{
		get
		{
			return this._carWeight;
		}
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00016C1C File Offset: 0x00014E1C
	public CarBrake CarBrake
	{
		get
		{
			return this._carBrake;
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00016C24 File Offset: 0x00014E24
	public CarWheels CarWheels
	{
		get
		{
			return this._carWheels;
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00016C2C File Offset: 0x00014E2C
	public CarSuspension CarSuspension
	{
		get
		{
			return this._carSuspension;
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00016C34 File Offset: 0x00014E34
	public CarDifferential CarDifferential
	{
		get
		{
			return this._carDifferential;
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00016C3C File Offset: 0x00014E3C
	public int Gear
	{
		get
		{
			return this._carGear.Gear;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00016C4C File Offset: 0x00014E4C
	public CarNOS CarNOS
	{
		get
		{
			return this._carNOS;
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00016C54 File Offset: 0x00014E54
	public bool EngineOn
	{
		get
		{
			return this._engineON;
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00016C5C File Offset: 0x00014E5C
	public float CarAngle
	{
		get
		{
			return this._curCarAngle;
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00016C64 File Offset: 0x00014E64
	public float PrevCarAngle
	{
		get
		{
			return this._prevCarAngle;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060003FA RID: 1018 RVA: 0x00016C6C File Offset: 0x00014E6C
	public float StartingTurnAngle
	{
		get
		{
			return this._startingTurnAngle;
		}
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00016C74 File Offset: 0x00014E74
	public void ResetStartingTurnAngle()
	{
		this._startingTurnAngle = this._angleToReach;
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060003FC RID: 1020 RVA: 0x00016C84 File Offset: 0x00014E84
	public float AngleToReach
	{
		get
		{
			return this._angleToReach;
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060003FD RID: 1021 RVA: 0x00016C8C File Offset: 0x00014E8C
	// (set) Token: 0x060003FE RID: 1022 RVA: 0x00016C94 File Offset: 0x00014E94
	public bool IsDrifting { get; set; }

	// Token: 0x060003FF RID: 1023 RVA: 0x00016CA0 File Offset: 0x00014EA0
	public void EnableCarSounds(bool enable)
	{
		this._soundEngine.ToggleMute(!enable || DebugSettings.NoEngines);
		if (this._carAudio != null)
		{
			this._carAudio.EnableSounds(enable, this._carTorque.Aspiration);
		}
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x00016CF0 File Offset: 0x00014EF0
	public void ToggleEngineOn(bool engineOn)
	{
		if (this._isAI && RenderQualitySettings.IsSlowDevice())
		{
			this._engineON = engineOn;
			this.EnableCarSounds(false);
		}
		else
		{
			this._engineON = engineOn;
			this.EnableCarSounds(engineOn);
		}
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00016D34 File Offset: 0x00014F34
	public void ToggleEngineSoundOn(bool engineSoundOn)
	{
		if (this._isAI && RenderQualitySettings.IsSlowDevice())
		{
			this._soundEngine.ToggleMute(true);
		}
		else
		{
			this._soundEngine.ToggleMute(!engineSoundOn);
		}
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x00016D6C File Offset: 0x00014F6C
	public void ResetYawExaggeration()
	{
		this.YawExaggerationAmount = 0f;
	}

	// Token: 0x170000B1 RID: 177
	// (set) Token: 0x06000403 RID: 1027 RVA: 0x00016D7C File Offset: 0x00014F7C
	public bool RotateWheels
	{
		set
		{
			this._rotateWheels = value;
		}
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x00016D88 File Offset: 0x00014F88
	public void ToggleFrontWheelRotation(bool enable)
	{
		this._rotateFrontWheels = enable;
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x00016D94 File Offset: 0x00014F94
	public void RevEngine(float rpmValueToAdd, float minRpm, float maxRpm)
	{
		if (!this._revving && !this._skidding)
		{
			return;
		}
		if (this._rpm > maxRpm)
		{
			this._rpm = minRpm;
		}
		else
		{
			this._rpm += rpmValueToAdd;
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000406 RID: 1030 RVA: 0x00016DD4 File Offset: 0x00014FD4
	public float EngineVolume
	{
		get
		{
			return this._soundEngine.Volume;
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000407 RID: 1031 RVA: 0x00016DE4 File Offset: 0x00014FE4
	// (set) Token: 0x06000408 RID: 1032 RVA: 0x00016DEC File Offset: 0x00014FEC
	public float DistanceModulateEngineVolume { get; set; }

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000409 RID: 1033 RVA: 0x00016DF8 File Offset: 0x00014FF8
	// (set) Token: 0x0600040A RID: 1034 RVA: 0x00016E00 File Offset: 0x00015000
	public float DistanceModulateSFXVolume { get; set; }

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x0600040B RID: 1035 RVA: 0x00016E0C File Offset: 0x0001500C
	// (set) Token: 0x0600040C RID: 1036 RVA: 0x00016E14 File Offset: 0x00015014
	public float GeneralModulateEngineVolume { get; set; }

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x0600040D RID: 1037 RVA: 0x00016E20 File Offset: 0x00015020
	public bool Braking
	{
		get
		{
			return this._braking;
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x0600040E RID: 1038 RVA: 0x00016E28 File Offset: 0x00015028
	public bool EBraking
	{
		get
		{
			return this._eBraking;
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x0600040F RID: 1039 RVA: 0x00016E30 File Offset: 0x00015030
	public bool TiresSkidding
	{
		get
		{
			if (this._revving)
			{
				return this.GetForwardMagnitude(this._velocity) > 1f && this._skidding;
			}
			return this._backWheelSlipRatio > 6f || this._frontWheelSlipRatio > 6f;
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x06000410 RID: 1040 RVA: 0x00016E94 File Offset: 0x00015094
	public float PerfectShiftRPM
	{
		get
		{
			return this._carTorque.PerfectShiftRPM(this._carGear.Gear);
		}
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00016EAC File Offset: 0x000150AC
	public void StartRace(float startSpeed, float startRpm)
	{
		this._revving = false;
		this._rotateWheels = true;
		this._velocity = this.MultiplyVectors(new Vector3(startSpeed, startSpeed, startSpeed), this._initialForwardDirection);
		this._rpm = startRpm;
		this._carGear.PutInNeutral();
		this._carGear.ShiftUp();
		if (this._carAudio)
		{
			this._carAudio.StartRace();
		}
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00016F1C File Offset: 0x0001511C
	public void StartRace(float startSpeed)
	{
		this._revving = false;
		this._rotateWheels = true;
		if (this.Gear > 0)
		{
			this._velocity = this.MultiplyVectors(new Vector3(startSpeed, startSpeed, startSpeed), this._initialForwardDirection);
			if (this._carAudio)
			{
				this._carAudio.StartRace();
			}
		}
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00016F78 File Offset: 0x00015178
	public void Brake(bool applySuperBrake)
	{
		this._braking = true;
		this._superBraking = applySuperBrake;
		this._carGear.PutInNeutral();
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x00016F94 File Offset: 0x00015194
	public void ApplyEBrake(bool applyEBrake, float brakeMultiplier = 1f)
	{
		if (applyEBrake && this._eBraking)
		{
			return;
		}
		if (!applyEBrake && !this._eBraking)
		{
			return;
		}
		this._eBrakeMultiplier = brakeMultiplier - this._carBrake.EBrakeMultiplierPercentageDecrease * brakeMultiplier;
		this._eBraking = applyEBrake;
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00016FE4 File Offset: 0x000151E4
	public void ToggleEBrake(float brakeMultiplier = 1f)
	{
		this._eBrakeMultiplier = brakeMultiplier - this._carBrake.EBrakeMultiplierPercentageDecrease * brakeMultiplier;
		this._eBraking = !this._eBraking;
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00017018 File Offset: 0x00015218
	public void ToggleAdditionalBrakingForce(bool enable)
	{
		this._useAdditionalBrakingForce = enable;
		this.AdditionalBrakingForceMultiplier = 1f;
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x0001702C File Offset: 0x0001522C
	public void SetupCatchupTranslationMultiplier(float catchupTranslationMultiplier)
	{
		if (catchupTranslationMultiplier == 0f)
		{
			global::EB.Debug.LogError("catchupTranslationMultiplier cannot be 0. The value might not be set for the current TJunction block", new object[0]);
		}
		this._catchupTranslationMultiplier = catchupTranslationMultiplier;
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x0001705C File Offset: 0x0001525C
	public void ApplyNOS()
	{
		if (this._carAudio != null)
		{
			this._carAudio.Nitrous(0, this.DistanceModulateSFXVolume);
		}
		this._carNOS.ApplyNOS();
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00017098 File Offset: 0x00015298
	public void ApplyDoubleNOS()
	{
		if (this._carAudio != null)
		{
			this._carAudio.Nitrous(0, this.DistanceModulateSFXVolume);
		}
		this._carNOS.ApplyDoubleNOS();
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x000170D4 File Offset: 0x000152D4
	public void CancelNOS()
	{
		this._carNOS.CancelNOS();
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x000170E4 File Offset: 0x000152E4
	public void ShiftUp()
	{
		int gear = this._carGear.Gear;
		if (gear == this._carGear.ShiftUp())
		{
			return;
		}
		if (this._carTorque.IsPerfectShift(this.RPM, this.Gear))
		{
		}
		this._inNeutral = true;
		this._timeSinceShiftUp = 0f;
		if (this._carAudio != null)
		{
			this._carAudio.Shift();
		}
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x0001715C File Offset: 0x0001535C
	public void ForceToggleNeutral(bool inNeutral)
	{
		this._inNeutral = inNeutral;
		this._forceNeutral = inNeutral;
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x0001716C File Offset: 0x0001536C
	public void ForceToggleSkidding(bool skidding)
	{
		this._skidding = skidding;
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00017178 File Offset: 0x00015378
	public int ShiftDown()
	{
		return this._carGear.ShiftDown(1);
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00017188 File Offset: 0x00015388
	public void ApplyPitchForceClicked()
	{
		this._carSuspension.ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE.PITCH, 10.5f);
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x0001719C File Offset: 0x0001539C
	public void ApplyRollForceClicked()
	{
		this._carSuspension.ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE.ROLL, 5.5f);
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x000171B0 File Offset: 0x000153B0
	private void UpdateTractionForce()
	{
		if (this._inNeutral)
		{
			this._tractionForce = Vector3.zero;
			return;
		}
		this._tractionForce = this._initialForwardDirection * this.EngineForce;
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x000171EC File Offset: 0x000153EC
	private void UpdateDragForce()
	{
		float forwardMagnitude = this.GetForwardMagnitude(this._velocity);
		this._dragForce = -this.DRAG_CONSTANT * forwardMagnitude * this._velocity;
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x00017220 File Offset: 0x00015420
	private void UpdateRollingResistance()
	{
		this._rollingResistance = -this.ROLLING_RESISTANCE_CONSTANT * this._velocity;
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000424 RID: 1060 RVA: 0x0001723C File Offset: 0x0001543C
	public float LongtitudinalForce
	{
		get
		{
			return this.GetForwardMagnitude(this.GetLongtitudinalForce());
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001724C File Offset: 0x0001544C
	// (set) Token: 0x06000426 RID: 1062 RVA: 0x00017254 File Offset: 0x00015454
	public float AdditionalBrakingForceMultiplier
	{
		get
		{
			return this._additionalBrakingForceMultiplier;
		}
		set
		{
			this._additionalBrakingForceMultiplier = value;
		}
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00017260 File Offset: 0x00015460
	private Vector3 GetLongtitudinalForce()
	{
		if (this._braking)
		{
			return this._brakingForce + this._additionalBrakingForce + this._dragForce + this._rollingResistance;
		}
		if (this._eBraking)
		{
			return this._eBrakingForce + this._additionalBrakingForce + this._dragForce + this._rollingResistance;
		}
		return this._tractionForce + this._additionalBrakingForce + this._dragForce + this._rollingResistance;
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x000172FC File Offset: 0x000154FC
	private void UpdateAcceleration()
	{
		this._prevAcceleration = this._acceleration;
		this._acceleration = this.GetLongtitudinalForce() / this._carWeight.TotalWeightInKg;
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00017334 File Offset: 0x00015534
	private void UpdateGear()
	{
		if (!this._autoShift)
		{
			return;
		}
		this._carGear.UpdateGearAutoShift(this._rpm, this.PerfectShiftRPM, this.Acceleration, this._eBraking);
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00017370 File Offset: 0x00015570
	private void UpdateFlywheel(float deltaTime)
	{
		if (!this._inNeutral)
		{
			return;
		}
		if (this._forceNeutral)
		{
			return;
		}
		this._timeSinceShiftUp += deltaTime;
		if (this._timeSinceShiftUp > this._carGear.FlywheelShiftDelay)
		{
			this._inNeutral = false;
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x000173C0 File Offset: 0x000155C0
	private float DriveTorque
	{
		get
		{
			float num = this._carTorque.GetEngineBrakingInNm(this._rpm);
			if (this._eBraking)
			{
				num = 0f;
			}
			return (this._carTorque.GetTorqueInNm(this._rpm) - num) * this._carGear.GetGearRatio() * this._carDifferential.DifferentialRatio * this._carGear.TransmissionEfficiency;
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x0600042C RID: 1068 RVA: 0x00017428 File Offset: 0x00015628
	private float MaxTraction
	{
		get
		{
			return (this._carTorque.GetTorqueInNm(this._rpm) - this._carTorque.GetEngineBrakingInNm(this._rpm)) * this._carGear.GetGearRatio() * this._carDifferential.DifferentialRatio * this._carGear.TransmissionEfficiency;
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600042D RID: 1069 RVA: 0x0001747C File Offset: 0x0001567C
	private float EngineForce
	{
		get
		{
			float num = this.DriveTorque / this._carWheels.DifferentialWheelRadius;
			float differentialMaxTraction = this.DifferentialMaxTraction;
			return (num <= differentialMaxTraction || this._braking || differentialMaxTraction == 0f) ? num : differentialMaxTraction;
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x0600042E RID: 1070 RVA: 0x000174C8 File Offset: 0x000156C8
	private float DifferentialMaxTraction
	{
		get
		{
			return this._carWheels.FrictionCoefficient * this.DifferentialWheelWeight * 9.80665f;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x0600042F RID: 1071 RVA: 0x000174E4 File Offset: 0x000156E4
	public float DifferentialWheelWeight
	{
		get
		{
			float num = 0f;
			float num2 = 0f;
			this._carWeight.GetPitchWeightInKg(this.Acceleration, ref num2, ref num, true);
			return (this._carWheels.Differential != CarWheels.CAR_DIFFERENTIAL.BWD) ? num2 : num;
		}
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x0001752C File Offset: 0x0001572C
	private void UpdateBrakingForce()
	{
		if (this._braking)
		{
			this._brakingForce = -this._carBrake.BrakeTorqueInNm * this._initialForwardDirection;
		}
		else
		{
			this._brakingForce = Vector3.zero;
		}
		if (this._eBraking)
		{
			this._eBrakingForce = -this._carBrake.EBrakeTorqueInNm * this._eBrakeMultiplier * this._initialForwardDirection;
		}
		else
		{
			this._eBrakingForce = Vector3.zero;
		}
		if (this._useAdditionalBrakingForce && this.GetForwardMagnitude(this._velocity) > 0f)
		{
			if (this._skidding || this._revving)
			{
				this._additionalBrakingForce = -this._tractionForce - this.SKIDDING_BRAKING_FORCE_IN_NM;
			}
			this._additionalBrakingForce *= this.AdditionalBrakingForceMultiplier;
		}
		else if (this._superBraking)
		{
			this._additionalBrakingForce = this._brakingForce * this._additionalBrakingForceMultiplier;
		}
		else
		{
			this._additionalBrakingForce = Vector3.zero;
		}
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00017654 File Offset: 0x00015854
	private void UpdateRPM()
	{
		if (this.Speed <= 0f)
		{
			return;
		}
		if (this._revving || this._skidding)
		{
			return;
		}
		float num = this.GetForwardMagnitude(this._velocity) / this._carWheels.BackWheelRadius;
		this._rpm = num * this._carGear.GetGearRatio() * this._carDifferential.DifferentialRatio * 60f / 6.28318548f;
		if (this._rpm < 0f)
		{
			this._rpm = 0f;
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x000176E8 File Offset: 0x000158E8
	private void UpdateWheels(float deltaTime)
	{
		float num = this.EngineForce * this._carWheels.DifferentialWheelRadius;
		this._bwVelInfo.AngAcceleration = num / this._carWheels.DifferentialWheelInertia;
		this._bwVelInfo.AngVelocity = this._bwVelInfo.AngVelocity + deltaTime * this._bwVelInfo.AngAcceleration;
		this._backWheelSlipRatio = 1f;
		this._frontWheelSlipRatio = 1f;
		if (this._carWheels.Differential == CarWheels.CAR_DIFFERENTIAL.BWD)
		{
			this._backWheelSlipRatio = this._carWheels.GetSlipRatio(this.LongtitudinalForce);
		}
		else
		{
			this._frontWheelSlipRatio = this._carWheels.GetSlipRatio(this.LongtitudinalForce);
		}
		float num2 = 0f;
		float num3 = 0f;
		if (this._rotateWheels)
		{
			num2 = deltaTime * 57.29578f * this.GetForwardMagnitude(this._velocity) / this._carWheels._backWheelRadius;
			num3 = deltaTime * 57.29578f * this.GetForwardMagnitude(this._velocity) / this._carWheels._frontWheelRadius;
		}
		if (!this._revving || this.CarWheels.Differential == CarWheels.CAR_DIFFERENTIAL.BWD)
		{
			if (this._revving || this._skidding)
			{
				num2 *= 3f;
			}
			this._wheels[CarEngine.PART_SPOT.REAR_LEFT].transform.Rotate(new Vector3(-num2, 0f, 0f));
			this._wheels[CarEngine.PART_SPOT.REAR_RIGHT].transform.Rotate(new Vector3(num2, 0f, 0f));
		}
		if (this._rotateFrontWheels)
		{
			this.TurnFrontWheels(this._frontWheelAngle + this._frontWheelExaggerationAmount);
		}
		if (!this._revving || this.CarWheels.Differential == CarWheels.CAR_DIFFERENTIAL.FWD)
		{
			if (this._revving || this._skidding)
			{
				num3 *= 3f;
			}
			this._wheels_a[CarEngine.PART_SPOT.FRONT_LEFT].transform.Rotate(new Vector3(-num3, 0f, 0f));
			this._wheels_a[CarEngine.PART_SPOT.FRONT_RIGHT].transform.Rotate(new Vector3(num3, 0f, 0f));
		}
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x00017920 File Offset: 0x00015B20
	public void TurnFrontWheels(float angle)
	{
		this._wheels[CarEngine.PART_SPOT.FRONT_LEFT].transform.localEulerAngles = new Vector3(0f, 180f + angle, 0f);
		this._wheels[CarEngine.PART_SPOT.FRONT_RIGHT].transform.localEulerAngles = new Vector3(0f, angle, 0f);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_LEFT].transform.localEulerAngles = new Vector3(0f, 180f + angle, 0f);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_RIGHT].transform.localEulerAngles = new Vector3(0f, angle, 0f);
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x000179D4 File Offset: 0x00015BD4
	private void UpdateSuspension(float deltaTime)
	{
		if (this._carBody == null)
		{
			return;
		}
		if (deltaTime == 0f)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (this.Acceleration != 0f && (!this._revving || this.TiresSkidding))
		{
			float carPitchAngle = this._carWeight.GetCarPitchAngle(this.Acceleration);
			this._pitchForceApplied = false;
			float num = this.SmoothApproach(this._oldPitchFollowerAngle, this._oldPitchTargetAngle, carPitchAngle, 1f, deltaTime);
			this._oldPitchFollowerAngle = num;
			this._oldPitchTargetAngle = carPitchAngle;
			this._carBody.transform.localEulerAngles = new Vector3(num, 0f, this._carBody.transform.localEulerAngles.z);
		}
		else if (!this._braking)
		{
			flag = true;
			if (!this._pitchForceApplied)
			{
				float num2 = 0f;
				float num3 = 0f;
				if (this._revving)
				{
					this._carWeight.GetPitchWeightRatio(0f, ref num2, ref num3);
				}
				else
				{
					this._carWeight.GetPitchWeightRatio(this.GetForwardMagnitude(this._prevAcceleration), ref num2, ref num3);
				}
				this._carSuspension.ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE.PITCH, num3);
				this._pitchForceApplied = true;
			}
		}
		float num4 = Mathf.Lerp(this.clampAngleBtwn0And180(this._carBody.transform.localEulerAngles.z), this._carWeight.GetCarRollAngleFromWeightRatio(this._rollExaggerationAmount), global::UnityEngine.Time.deltaTime * 2f);
		this._carBody.transform.localEulerAngles = new Vector3(this.clampAngleBtwn0And180(this._carBody.transform.localEulerAngles.x), 0f, num4);
		if (flag || flag2)
		{
			this._carSuspension.UpdateSuspension();
			if (flag)
			{
				this._oldPitchFollowerAngle = this._carWeight.GetCarPitchAngleFromWeightRatio(this._carSuspension.CurrentPitchValue);
				this._carBody.transform.localEulerAngles = new Vector3(this._oldPitchFollowerAngle, 0f, this._carBody.transform.localEulerAngles.z);
				this._oldPitchTargetAngle = this._oldPitchFollowerAngle;
			}
		}
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00017C18 File Offset: 0x00015E18
	private float SmoothApproach(float pastPosition, float pastTargetPosition, float targetPosition, float speed, float deltaTime)
	{
		float num = deltaTime * speed;
		float num2 = (targetPosition - pastTargetPosition) / num;
		float num3 = pastPosition - pastTargetPosition + num2;
		return targetPosition - num2 + num3 * Mathf.Exp(-num);
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00017C44 File Offset: 0x00015E44
	private float clampAngleBtwn0And180(float angle)
	{
		angle %= 360f;
		if (angle > 180f)
		{
			return angle - 360f;
		}
		if (angle < -180f)
		{
			return angle + 360f;
		}
		return angle;
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x00017C84 File Offset: 0x00015E84
	private void UpdateCarPosition(float deltaTime)
	{
		if (this._turning)
		{
			return;
		}
		if (this._revving)
		{
			return;
		}
		Vector3 vector = deltaTime * this.GetForwardMagnitude(this._velocity) * base.transform.forward * this.SIMULATION_SPEED_FACTOR;
		base.gameObject.transform.Translate(vector, Space.World);
		this._turnCircleCenter = base.gameObject.transform.localPosition;
		if (this._adjustPosition)
		{
			float x = base.transform.InverseTransformPoint(this._turnExitPosition).x;
			if (Mathf.Abs(x) < 15f)
			{
				if (x > -0.1f && x < 0.1f)
				{
					base.gameObject.transform.localEulerAngles = new Vector3(0f, this._angleToReach, 0f);
					this._adjustPosition = false;
				}
				base.transform.Translate(new Vector3(x * deltaTime * 3f, 0f, 0f), Space.Self);
			}
			else
			{
				this._adjustPosition = false;
			}
		}
		if (this._velocity != Vector3.zero && this._raycastTargets.Count > 0)
		{
			Ray ray = new Ray(base.transform.position + Vector3.up, base.transform.forward * -1f);
			RaceDB.RACE_TYPE raceType = RaceManager.Instance.RaceData.RaceType;
			bool flag = raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.DRIFT_LAP;
			if (this._rayCastIndex >= this._raycastTargets.Count && flag)
			{
				this._rayCastIndex = 0;
			}
			Collider collider = null;
			if (this._rayCastIndex < this._raycastTargets.Count)
			{
				collider = this._raycastTargets[this._rayCastIndex];
			}
			RaycastHit raycastHit;
			if (collider != null && collider.Raycast(ray, out raycastHit, Mathf.Abs(this.GetForwardMagnitude(vector))) && this._colObj != null && this._colObj.collider != null)
			{
				this._rayCastIndex++;
				if (!this.IsDrifting)
				{
					Vector3 vector2 = raycastHit.point - Vector3.up;
					global::EB.Debug.LogWarning(string.Concat(new object[]
					{
						"We aren't drifting yet! Current position is ",
						base.transform.position,
						", Setting the car's transform back to: ",
						vector2
					}), new object[0]);
					base.transform.position = vector2;
				}
				collider.gameObject.SendMessage("OnTriggerEnter", this._colObj.collider, SendMessageOptions.DontRequireReceiver);
				collider.gameObject.SendMessageUpwards("OnDriftEnter", this._colObj, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x00017F70 File Offset: 0x00016170
	private void UpdateCarOrientation()
	{
		base.gameObject.transform.localEulerAngles = new Vector3(0f, this._curCarAngle, 0f);
		this._modelObject.transform.localRotation = Quaternion.Lerp(this._modelObject.transform.localRotation, Quaternion.Euler(new Vector3(0f, this._yawExaggerationAmount, 0f)), global::UnityEngine.Time.deltaTime * 1.5f);
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00017FEC File Offset: 0x000161EC
	public void InitializeAngles()
	{
		this._curCarAngle = base.transform.localEulerAngles.y;
		this._startingTurnAngle = this._curCarAngle;
		this._angleToReach = this._startingTurnAngle;
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x0001802C File Offset: 0x0001622C
	public void TurnRight(CarEngine.TURN_ANGLE angleToTurn)
	{
		if (this._turning)
		{
			return;
		}
		this._turning = true;
		this._adjustPosition = false;
		this._angleToTurn = (float)angleToTurn;
		this._startingTurnAngle = this._curCarAngle;
		this._angleToReach = this._curCarAngle + this._angleToTurn;
		this._directionMultiplier = 1f;
		this.UpdateDirection(this._angleToTurn);
		this._frontWheelAngle = this._wheelTurnAngle * this._directionMultiplier;
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x000180A4 File Offset: 0x000162A4
	public void TurnLeft(CarEngine.TURN_ANGLE angleToTurn)
	{
		if (this._turning)
		{
			return;
		}
		this._turning = true;
		this._adjustPosition = false;
		this._angleToTurn = (float)angleToTurn;
		this._startingTurnAngle = this._curCarAngle;
		this._angleToReach = this._curCarAngle - this._angleToTurn;
		this._directionMultiplier = -1f;
		this.UpdateDirection(-this._angleToTurn);
		this._frontWheelAngle = this._wheelTurnAngle * this._directionMultiplier;
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x0600043C RID: 1084 RVA: 0x00018120 File Offset: 0x00016320
	// (set) Token: 0x0600043D RID: 1085 RVA: 0x00018128 File Offset: 0x00016328
	public CarEngine.TRAVEL_DIRECTION PreviousDirection
	{
		get
		{
			return this._previousDirection;
		}
		set
		{
			this._previousDirection = value;
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x0600043E RID: 1086 RVA: 0x00018134 File Offset: 0x00016334
	// (set) Token: 0x0600043F RID: 1087 RVA: 0x0001813C File Offset: 0x0001633C
	public CarEngine.TRAVEL_DIRECTION CurrentDirection
	{
		get
		{
			return this._currentDirection;
		}
		set
		{
			this._currentDirection = value;
		}
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x00018148 File Offset: 0x00016348
	private void UpdateDirection(float angleToTurn)
	{
		this._previousDirection = this._currentDirection;
		this._currentAngle += angleToTurn;
		this._currentAngle = this.clampAngleBtwn0And180(this._currentAngle);
		if (this._currentAngle == 90f)
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.RIGHT;
		}
		else if (this._currentAngle == -90f)
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.LEFT;
		}
		else if (Mathf.Abs(this._currentAngle) == 180f)
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.BACKWARD;
		}
		else
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.FORWARD;
		}
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x000181E4 File Offset: 0x000163E4
	private void UpdateSteering(float deltaTime)
	{
		if (deltaTime == 0f)
		{
			return;
		}
		if (this.GetForwardMagnitude(this._velocity) <= 0f)
		{
			return;
		}
		if ((this._directionMultiplier > 0f && this._angleToReach - this._curCarAngle <= 0f) || (this._directionMultiplier < 0f && this._angleToReach - this._curCarAngle >= 0f))
		{
			if (this._turning)
			{
				this._adjustPosition = true;
			}
			this._curCarAngle = this._angleToReach;
			this._frontWheelAngle = this.SmoothApproach(this._frontWheelAngle, 0f, this._frontWheelAngle, 20f, deltaTime * 8f);
			this._turning = false;
			return;
		}
		if (this._frontWheelAngle == 0f)
		{
			return;
		}
		float num = 2.647188f / Mathf.Sin(0.0174532924f * this._frontWheelAngle);
		this._newCarAngularVelocity = this._velocity * this._catchupTranslationMultiplier * this.SIMULATION_SPEED_FACTOR / num;
		this._carAngularVelocity = this.GetForwardMagnitude(this._velocity) * this._catchupTranslationMultiplier * this.SIMULATION_SPEED_FACTOR / num;
		float num2 = 57.29578f * this._carAngularVelocity;
		Vector3 vector = new Vector3(num, 0f, 0f);
		Quaternion quaternion = Quaternion.AngleAxis(this._angleToReach - this._angleToTurn * this._directionMultiplier, new Vector3(0f, 1f, 0f));
		vector = quaternion * vector;
		this._prevCarAngle = this._curCarAngle;
		this._curCarAngle += deltaTime * num2;
		if (this._startingTurnAngle > this._angleToReach)
		{
			if (this._curCarAngle < this._angleToReach)
			{
				this._curCarAngle = this._angleToReach;
				base.gameObject.transform.localEulerAngles = new Vector3(0f, this._curCarAngle, 0f);
			}
		}
		else if (this._startingTurnAngle < this._angleToReach && this._curCarAngle > this._angleToReach)
		{
			this._curCarAngle = this._angleToReach;
			base.gameObject.transform.localEulerAngles = new Vector3(0f, this._curCarAngle, 0f);
		}
		float num3 = -90f;
		Vector3 vector2 = new Vector3(this._turnCircleCenter.x + vector.x + num * Mathf.Sin(0.0174532924f * (this._curCarAngle + num3)), base.gameObject.transform.localPosition.y, this._turnCircleCenter.z + vector.z + num * Mathf.Cos(0.0174532924f * (this._curCarAngle + num3)));
		this._turnVelocity = (vector2 - base.gameObject.transform.localPosition) / deltaTime;
		base.gameObject.transform.localPosition = vector2;
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x000184F0 File Offset: 0x000166F0
	private void UpdateDrift(float deltaTime)
	{
		if (deltaTime == 0f)
		{
			return;
		}
		if (this.GetForwardMagnitude(this._velocity) <= 0f)
		{
			return;
		}
		if ((this._directionMultiplier > 0f && this._angleToReach - this._curCarAngle <= 0f) || (this._directionMultiplier < 0f && this._angleToReach - this._curCarAngle >= 0f))
		{
			if (this._turning)
			{
				this._adjustPosition = true;
			}
			this._curCarAngle = this._angleToReach;
			this._frontWheelAngle = this.SmoothApproach(this._frontWheelAngle, 0f, this._frontWheelAngle, 20f, deltaTime);
			this._turning = false;
			return;
		}
		float num;
		if (Mathf.Abs(this._startingTurnAngle - this._angleToReach) > 92f)
		{
			num = this.Speed * deltaTime / (3.14159274f * this._turnRadius);
		}
		else
		{
			num = this.Speed * deltaTime / (1.57079637f * this._turnRadius);
		}
		this._prevCarAngle = this._curCarAngle;
		this._curCarAngle += num * (this._angleToReach - this._startingTurnAngle);
		float num2 = (this._curCarAngle - this._startingTurnAngle) / (this._angleToReach - this._startingTurnAngle);
		Vector3 vector = this._startingDriftPosition + this.GetTurnPosition(num2);
		Vector3 vector2 = this._startingDriftPosition + this.GetTurnPosition(1f);
		Vector3 vector3 = new Vector3(base.transform.InverseTransformPoint(this._turnExitPosition).x - base.transform.InverseTransformPoint(vector2).x, 0f, 0f);
		base.transform.localPosition = vector + Vector3.Lerp(Vector3.zero, vector3, num2 * 0.3f);
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x000186E0 File Offset: 0x000168E0
	private Vector3 GetTurnPosition(float percentComplete)
	{
		float num = 0f;
		float num2 = 0f;
		switch (this._previousDirection)
		{
		case CarEngine.TRAVEL_DIRECTION.FORWARD:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.BACKWARD:
				num = this._turnRadius * Mathf.Cos(3.14159274f - 3.14159274f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(3.14159274f - 3.14159274f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.LEFT:
				num = this._turnRadius * Mathf.Cos(0f + 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(0f + 1.57079637f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.RIGHT:
				num = this._turnRadius * Mathf.Cos(3.14159274f - 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(3.14159274f - 1.57079637f * percentComplete);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.BACKWARD:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.FORWARD:
				num = this._turnRadius * Mathf.Cos(3.14159274f + 3.14159274f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(3.14159274f + 3.14159274f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.LEFT:
				num = this._turnRadius * Mathf.Cos(0f - 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(0f - 1.57079637f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.RIGHT:
				num = this._turnRadius * Mathf.Cos(3.14159274f + 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(3.14159274f + 1.57079637f * percentComplete);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.LEFT:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.FORWARD:
				num = this._turnRadius * Mathf.Cos(4.712389f - 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(4.712389f - 1.57079637f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.BACKWARD:
				num = this._turnRadius * Mathf.Cos(1.57079637f + 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(1.57079637f + 1.57079637f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.RIGHT:
				num = this._turnRadius * Mathf.Cos(4.712389f - 3.14159274f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(4.712389f - 3.14159274f * percentComplete);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.RIGHT:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.FORWARD:
				num = this._turnRadius * Mathf.Cos(4.712389f + 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(4.712389f + 1.57079637f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.BACKWARD:
				num = this._turnRadius * Mathf.Cos(1.57079637f - 1.57079637f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(1.57079637f - 1.57079637f * percentComplete);
				break;
			case CarEngine.TRAVEL_DIRECTION.LEFT:
				num = this._turnRadius * Mathf.Cos(1.57079637f - 3.14159274f * percentComplete);
				num2 = this._turnRadius * Mathf.Sin(1.57079637f - 3.14159274f * percentComplete);
				break;
			}
			break;
		}
		return new Vector3(num, 0f, num2);
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x00018A6C File Offset: 0x00016C6C
	private void UpdateCorneringForces(float deltaTime)
	{
		if (this.Speed <= 0f)
		{
			return;
		}
		if (this._angleToTurn == 180f)
		{
			float num = Math.Abs(this.clampAngleBtwn0And180(this._angleToReach));
			if (num == 0f || num == 180f)
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.z);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.x);
			}
			else
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.x);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.z);
			}
		}
		else
		{
			float num2 = this.clampAngleBtwn0And180(this._curCarAngle);
			if ((num2 >= 45f && num2 <= 135f) || (num2 >= -135f && num2 <= -45f))
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.x);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.z);
			}
			else
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.z);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.x);
			}
		}
		this._sideSlipAngle = 57.29578f * Mathf.Atan(this._lateralVelocity / this._longtitudinalVelocity);
		this._steeringAngle = this.clampAngleBtwn0And180(this._wheels[CarEngine.PART_SPOT.FRONT_LEFT].transform.eulerAngles.y - base.gameObject.transform.eulerAngles.y);
		float num3 = this._lateralVelocity - this._longtitudinalVelocity * this._tanSlipAngle;
		this._tanSlipAngle += num3 * deltaTime;
		float num4 = 57.29578f * Mathf.Atan(this._tanSlipAngle);
		if (num4 < 2f)
		{
			this._slipAngle = this.SmoothApproach(this._slipAngle, 0f, 0f, 1f, deltaTime * 3f);
		}
		else
		{
			this._slipAngle = num4;
		}
		float num5 = 0f;
		float num6 = 0f;
		this._carWeight.GetPitchWeightInKg(this.Acceleration, ref num6, ref num5, true);
		float num7 = this._slipAngle / this._carWeight.TotalWeightInKg * num5;
		float num8 = this._slipAngle / this._carWeight.TotalWeightInKg * num6;
		float num9 = num7 * this._carWeight._cgToRearAxleDistance;
		float num10 = Mathf.Cos(0.0174532924f * this._steeringAngle) * num8 * this._carWeight.CGToFrontWheelDistance;
		this._carLateralTorque = num9 + num10;
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00018D24 File Offset: 0x00016F24
	public float GetForwardMagnitude(Vector3 vector)
	{
		if (Vector3.Dot(vector.normalized, this._normalizedInitialForwardDirection) < -0.9f)
		{
			return -vector.magnitude;
		}
		return vector.magnitude;
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x00018D60 File Offset: 0x00016F60
	private Vector3 MultiplyVectors(Vector3 vec1, Vector3 vec2)
	{
		return new Vector3(vec1.x * vec2.x, vec1.y * vec2.y, vec1.z * vec2.z);
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x00018DA0 File Offset: 0x00016FA0
	private void InitializeDebugGraph(bool showTwoGraph = false)
	{
		if (this._graphA == null)
		{
			this._graphA = (global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Debug/DebugGraph")) as GameObject).GetComponent<DebugGraph>();
		}
		this._graphA._location = new Vector2(50f, 150f);
		this._graphA._widthScale = 1;
		if (!showTwoGraph)
		{
			return;
		}
		if (this._graphB == null)
		{
			this._graphB = (global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Debug/DebugGraph")) as GameObject).GetComponent<DebugGraph>();
		}
		this._graphB._location = new Vector2(this._graphA._bgSize.x + 100f, 150f);
		this._graphB._graphColor = Color.green;
		this._graphB._widthScale = 1;
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00018E84 File Offset: 0x00017084
	private void UpdateDebugGraph(string label_A, int min_A, int max_A, float point_A, string label_B = null, int min_B = 0, int max_B = 0, float point_B = 0f)
	{
		if (this._graphA != null && this._graphA != null)
		{
			this._graphA._label = label_A;
			this._graphA._min = min_A;
			this._graphA._max = max_A;
			this.AddPlayerDebugGraphPoint(ref this._graphA, point_A);
		}
		if (label_B != null && this._graphB != null)
		{
			this._graphB._label = label_B;
			this._graphB._min = min_B;
			this._graphB._max = max_B;
			this.AddPlayerDebugGraphPoint(ref this._graphB, point_B);
		}
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x00018F34 File Offset: 0x00017134
	private void AddPlayerDebugGraphPoint(ref DebugGraph debugGraph, float point)
	{
		if (debugGraph == null)
		{
			return;
		}
		debugGraph.AddPoint(point);
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00018F4C File Offset: 0x0001714C
	public void DebugRelocateCar(Vector3 localPosition)
	{
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00018F50 File Offset: 0x00017150
	private void OnDestroy()
	{
		if (this._graphA != null)
		{
			global::UnityEngine.Object.Destroy(this._graphA.gameObject);
		}
		if (this._graphB != null)
		{
			global::UnityEngine.Object.Destroy(this._graphB.gameObject);
		}
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x00018FA0 File Offset: 0x000171A0
	public void DebugResetCarPosition()
	{
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x0600044D RID: 1101 RVA: 0x00018FA4 File Offset: 0x000171A4
	public CarAudio CarAudio
	{
		get
		{
			return this._carAudio;
		}
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x00018FAC File Offset: 0x000171AC
	public void AllowRevLimiter(bool allow)
	{
		if (this._carAudio != null)
		{
			this._carAudio.AllowRevLimiter = allow;
		}
	}

	// Token: 0x04000348 RID: 840
	private const float SUSPENSION_ENABLE_SPEED_THRESHOLD = 10f;

	// Token: 0x04000349 RID: 841
	private const float MAXIMUM_LATERAL_TORQUE = 30f;

	// Token: 0x0400034A RID: 842
	private const float SKID_THRESHOLD = 6f;

	// Token: 0x0400034B RID: 843
	private const float WHEEL_TURN_SPEED = 20f;

	// Token: 0x0400034C RID: 844
	private const float COMMON_WHEEL_BASE = 2.647188f;

	// Token: 0x0400034D RID: 845
	private const float QUARTER_MILE_IN_METERS = 402.336f;

	// Token: 0x0400034E RID: 846
	private const float DEFAULT_YAW_EXAGGERATION_AMOUNT = 0f;

	// Token: 0x0400034F RID: 847
	private float SIMULATION_SPEED_FACTOR = 1f;

	// Token: 0x04000350 RID: 848
	private readonly Vector3 SKIDDING_BRAKING_FORCE_IN_NM = new Vector3(0f, 0f, 30f);

	// Token: 0x04000351 RID: 849
	private CarDifferential _carDifferential;

	// Token: 0x04000352 RID: 850
	private CarGear _carGear;

	// Token: 0x04000353 RID: 851
	private CarTorque _carTorque;

	// Token: 0x04000354 RID: 852
	private CarWeight _carWeight;

	// Token: 0x04000355 RID: 853
	private CarWheels _carWheels;

	// Token: 0x04000356 RID: 854
	private CarBrake _carBrake;

	// Token: 0x04000357 RID: 855
	private CarSuspension _carSuspension;

	// Token: 0x04000358 RID: 856
	private CarNOS _carNOS;

	// Token: 0x04000359 RID: 857
	private GameObject _carBody;

	// Token: 0x0400035A RID: 858
	private GameObject _modelObject;

	// Token: 0x0400035B RID: 859
	private Dictionary<CarEngine.PART_SPOT, GameObject> _wheels = new Dictionary<CarEngine.PART_SPOT, GameObject>();

	// Token: 0x0400035C RID: 860
	private Dictionary<CarEngine.PART_SPOT, GameObject> _wheels_a = new Dictionary<CarEngine.PART_SPOT, GameObject>();

	// Token: 0x0400035D RID: 861
	private Dictionary<CarEngine.PART_SPOT, GameObject> _brakeDisks = new Dictionary<CarEngine.PART_SPOT, GameObject>();

	// Token: 0x0400035E RID: 862
	private RevEngineModel _soundEngine;

	// Token: 0x0400035F RID: 863
	private float DRAG_CONSTANT;

	// Token: 0x04000360 RID: 864
	private float ROLLING_RESISTANCE_CONSTANT;

	// Token: 0x04000361 RID: 865
	private Vector3 _tractionForce = new Vector3(0f, 0f, 0f);

	// Token: 0x04000362 RID: 866
	private Vector3 _dragForce = new Vector3(0f, 0f, 0f);

	// Token: 0x04000363 RID: 867
	private Vector3 _rollingResistance = new Vector3(0f, 0f, 0f);

	// Token: 0x04000364 RID: 868
	private Vector3 _brakingForce = new Vector3(0f, 0f, 0f);

	// Token: 0x04000365 RID: 869
	private Vector3 _additionalBrakingForce = new Vector3(0f, 0f, 0f);

	// Token: 0x04000366 RID: 870
	private Vector3 _eBrakingForce = new Vector3(0f, 0f, 0f);

	// Token: 0x04000367 RID: 871
	private CarEngine.VELOCITY_INFO _bwVelInfo;

	// Token: 0x04000368 RID: 872
	private CarEngine.VELOCITY_INFO _fwVelInfo;

	// Token: 0x04000369 RID: 873
	private Vector3 _velocity = new Vector3(0f, 0f, 0f);

	// Token: 0x0400036A RID: 874
	private Vector3 _acceleration = new Vector3(0f, 0f, 0f);

	// Token: 0x0400036B RID: 875
	private Vector3 _prevAcceleration = new Vector3(0f, 0f, 0f);

	// Token: 0x0400036C RID: 876
	private float _backWheelSlipRatio = 1f;

	// Token: 0x0400036D RID: 877
	private float _frontWheelSlipRatio = 1f;

	// Token: 0x0400036E RID: 878
	private bool _braking;

	// Token: 0x0400036F RID: 879
	private bool _superBraking;

	// Token: 0x04000370 RID: 880
	private bool _eBraking;

	// Token: 0x04000371 RID: 881
	private float _eBrakeMultiplier = 1f;

	// Token: 0x04000372 RID: 882
	private bool _useAdditionalBrakingForce;

	// Token: 0x04000373 RID: 883
	private float _additionalBrakingForceMultiplier = 1f;

	// Token: 0x04000374 RID: 884
	private float _catchupTranslationMultiplier = 1f;

	// Token: 0x04000375 RID: 885
	private bool _rotateFrontWheels = true;

	// Token: 0x04000376 RID: 886
	private bool _revving = true;

	// Token: 0x04000377 RID: 887
	private bool _skidding;

	// Token: 0x04000378 RID: 888
	private float _rpm;

	// Token: 0x04000379 RID: 889
	private Vector3 _initialForwardDirection = new Vector3(0f, 0f, 1f);

	// Token: 0x0400037A RID: 890
	private Vector3 _normalizedInitialForwardDirection = new Vector3(0f, 0f, 1f);

	// Token: 0x0400037B RID: 891
	private Vector3 _currentForwardDirection = new Vector3(0f, 0f, 1f);

	// Token: 0x0400037C RID: 892
	private CarEngine.TRAVEL_DIRECTION _currentDirection;

	// Token: 0x0400037D RID: 893
	private CarEngine.TRAVEL_DIRECTION _previousDirection;

	// Token: 0x0400037E RID: 894
	private float _currentAngle;

	// Token: 0x0400037F RID: 895
	private bool _pitchForceApplied;

	// Token: 0x04000380 RID: 896
	private bool _rollForceApplied;

	// Token: 0x04000381 RID: 897
	private float _oldPitchFollowerAngle;

	// Token: 0x04000382 RID: 898
	private float _oldPitchTargetAngle;

	// Token: 0x04000383 RID: 899
	private float _oldRollFollowerAngle;

	// Token: 0x04000384 RID: 900
	private float _oldRollTargetAngle;

	// Token: 0x04000385 RID: 901
	private Vector3 _turnExitPosition = Vector3.zero;

	// Token: 0x04000386 RID: 902
	private bool _adjustPosition;

	// Token: 0x04000387 RID: 903
	private bool _rotateWheels = true;

	// Token: 0x04000388 RID: 904
	private float _wheelTurnAngle;

	// Token: 0x04000389 RID: 905
	private float _turnRadius;

	// Token: 0x0400038A RID: 906
	private Vector3 _startingDriftPosition = Vector3.zero;

	// Token: 0x0400038B RID: 907
	private float _curCarAngle;

	// Token: 0x0400038C RID: 908
	private float _prevCarAngle;

	// Token: 0x0400038D RID: 909
	private float _startingTurnAngle;

	// Token: 0x0400038E RID: 910
	private Vector3 _turnCircleCenter = Vector3.zero;

	// Token: 0x0400038F RID: 911
	private float _angleToTurn;

	// Token: 0x04000390 RID: 912
	private float _angleToReach;

	// Token: 0x04000391 RID: 913
	private float _directionMultiplier = 1f;

	// Token: 0x04000392 RID: 914
	private bool _turning;

	// Token: 0x04000393 RID: 915
	private Vector3 _newCarAngularVelocity = Vector3.zero;

	// Token: 0x04000394 RID: 916
	private float _carAngularVelocity;

	// Token: 0x04000395 RID: 917
	private float _frontWheelAngle;

	// Token: 0x04000396 RID: 918
	private Vector3 _turnVelocity = Vector3.zero;

	// Token: 0x04000397 RID: 919
	private bool _inNeutral;

	// Token: 0x04000398 RID: 920
	private bool _forceNeutral;

	// Token: 0x04000399 RID: 921
	private float _timeSinceShiftUp;

	// Token: 0x0400039A RID: 922
	private bool _engineON;

	// Token: 0x0400039B RID: 923
	private float _carLateralTorque;

	// Token: 0x0400039C RID: 924
	private float _slipAngle;

	// Token: 0x0400039D RID: 925
	private float _tanSlipAngle;

	// Token: 0x0400039E RID: 926
	private float _steeringAngle;

	// Token: 0x0400039F RID: 927
	private float _sideSlipAngle;

	// Token: 0x040003A0 RID: 928
	private float _longtitudinalVelocity;

	// Token: 0x040003A1 RID: 929
	private float _lateralVelocity;

	// Token: 0x040003A2 RID: 930
	private bool _maxRPMRevving;

	// Token: 0x040003A3 RID: 931
	private float _yawExaggerationAmount;

	// Token: 0x040003A4 RID: 932
	private float _rollExaggerationAmount = 0.5f;

	// Token: 0x040003A5 RID: 933
	private float _frontWheelExaggerationAmount;

	// Token: 0x040003A6 RID: 934
	private bool _autoShift;

	// Token: 0x040003A7 RID: 935
	private bool _isAI;

	// Token: 0x040003A8 RID: 936
	private CarAudio _carAudio;

	// Token: 0x040003A9 RID: 937
	private List<Collider> _raycastTargets;

	// Token: 0x040003AA RID: 938
	private int _rayCastIndex;

	// Token: 0x040003AB RID: 939
	private GameObject _colObj;

	// Token: 0x040003AC RID: 940
	private DebugGraph _graphA;

	// Token: 0x040003AD RID: 941
	private DebugGraph _graphB;

	// Token: 0x02000089 RID: 137
	public enum TURN_ANGLE
	{
		// Token: 0x040003B3 RID: 947
		TURN_90 = 90,
		// Token: 0x040003B4 RID: 948
		TURN_180 = 180
	}

	// Token: 0x0200008A RID: 138
	private struct VELOCITY_INFO
	{
		// Token: 0x040003B5 RID: 949
		public float AngVelocity;

		// Token: 0x040003B6 RID: 950
		public float AngAcceleration;
	}

	// Token: 0x0200008B RID: 139
	public enum TRAVEL_DIRECTION
	{
		// Token: 0x040003B8 RID: 952
		FORWARD,
		// Token: 0x040003B9 RID: 953
		BACKWARD,
		// Token: 0x040003BA RID: 954
		LEFT,
		// Token: 0x040003BB RID: 955
		RIGHT
	}

	// Token: 0x0200008C RID: 140
	private enum PART_SPOT
	{
		// Token: 0x040003BD RID: 957
		FRONT_LEFT,
		// Token: 0x040003BE RID: 958
		FRONT_RIGHT,
		// Token: 0x040003BF RID: 959
		REAR_LEFT,
		// Token: 0x040003C0 RID: 960
		REAR_RIGHT
	}
}
