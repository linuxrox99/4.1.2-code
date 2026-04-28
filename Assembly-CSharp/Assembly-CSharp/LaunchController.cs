using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200019A RID: 410
public class LaunchController : MonoBehaviour
{
	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060008BE RID: 2238 RVA: 0x000353AC File Offset: 0x000335AC
	// (set) Token: 0x060008BF RID: 2239 RVA: 0x000353B4 File Offset: 0x000335B4
	public UserSettings.DIFFICULTY Difficulty { get; set; }

	// Token: 0x060008C0 RID: 2240 RVA: 0x000353C0 File Offset: 0x000335C0
	private void Start()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._carController = base.gameObject.GetComponent<CarController>();
		this._playerController = base.gameObject.GetComponent<PlayerController>();
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00035400 File Offset: 0x00033600
	public bool Skidding
	{
		get
		{
			return this._skidding;
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00035408 File Offset: 0x00033608
	// (set) Token: 0x060008C3 RID: 2243 RVA: 0x00035410 File Offset: 0x00033610
	public bool CountdownStarted
	{
		get
		{
			return this._countdownStarted;
		}
		set
		{
			this._countdownStarted = value;
		}
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0003541C File Offset: 0x0003361C
	public bool Launch(float countDownTime)
	{
		if (this._launched)
		{
			return false;
		}
		if (this._carEngine.Gear != 0)
		{
			return false;
		}
		if (!this._countdownStarted)
		{
			return false;
		}
		this._carEngine.ShiftUp();
		this._carEngine.ForceToggleSkidding(true);
		this._carEngine.ToggleAdditionalBrakingForce(false);
		if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.EARLY;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GOOD))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.GOOD;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GREAT))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.GREAT;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.PERFECT))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.PERFECT;
			this._carEngine.ForceToggleSkidding(false);
			if (this._playerController.IsAI && (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRAG || RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP))
			{
				global::EB.Debug.Log("CHECKING IF I'M IN THE LIST", new object[0]);
				char[] array = new char[] { '&' };
				string[] array2 = Tuning.Instance.CarsThatWheelie.Split(array, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array2)
				{
					global::EB.Debug.Log("Checking Name: " + text, new object[0]);
					if (this._playerController.GetComponent<CarData>().FriendlyName.Equals(text) && (this._playerController.name.ToLower().Contains("ff6") || this._playerController.name.ToLower().Contains("ff4")))
					{
						global::EB.Debug.Log("Found name: " + text, new object[0]);
						AiDragDriver component = this._playerController.GetComponent<AiDragDriver>();
						if (component.Difficulty == UserSettings.DIFFICULTY.EXPERT)
						{
							global::EB.Sequence.Component.Activate(null, "PlayWheelieAnimationAI", typeof(SequenceEvent_GameEvent));
						}
					}
				}
			}
		}
		else
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.LATE;
			this._carEngine.ForceToggleSkidding(false);
			this._carEngine.StartRace(2f, this._carEngine.PerfectShiftRPM);
		}
		global::EB.Sequence.Component.Activate(null, "OnPlayerCarLaunched", typeof(SequenceEvent_GameEvent));
		this._launched = true;
		if (!this._playerController.IsAI && this._raceStarted)
		{
			global::EB.Sequence.Component.Activate(null, "PlayerCarStartedMoving", typeof(SequenceEvent_GameEvent));
		}
		return true;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x000356B4 File Offset: 0x000338B4
	public void StartRace()
	{
		this._raceStarted = true;
		switch (this._playerController.StartShiftQuality)
		{
		case PlayerController.START_SHIFT_QUALITY.EARLY:
		case PlayerController.START_SHIFT_QUALITY.GOOD:
		case PlayerController.START_SHIFT_QUALITY.GREAT:
			this._timeToStopSkidding = PlayerController.GetTotalSkiddingTime(this._playerController.StartShiftQuality);
			this._skidding = true;
			this._carEngine.ForceToggleSkidding(true);
			this._carEngine.ToggleAdditionalBrakingForce(true);
			break;
		case PlayerController.START_SHIFT_QUALITY.PERFECT:
			this._carEngine.ForceToggleSkidding(false);
			if (this.Difficulty == UserSettings.DIFFICULTY.EXPERT || !this._playerController.IsAI)
			{
				int carClass = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
				this._carEngine.CarNOS.ApplyBoost(Tuning.Instance.PerfectLaunchBoostDuration, Tuning.Instance.PerfectLaunchBoostTorque[carClass] + Tuning.Instance.PerfectLaunchBoostTorque[carClass] * this._carEngine.CarNOS.PerfectLaunchBoostIncPercentage);
			}
			break;
		case PlayerController.START_SHIFT_QUALITY.LATE:
			this._carEngine.ForceToggleSkidding(false);
			break;
		}
		if (!this._playerController.IsAI && this._carEngine.Gear > 0)
		{
			global::EB.Sequence.Component.Activate(null, "PlayerCarStartedMoving", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x000357F8 File Offset: 0x000339F8
	public void UpdateCountdown(float remainingTime)
	{
		if (!this._playerController.IsAI)
		{
			return;
		}
		switch (this.Difficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.EASY:
			if (remainingTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
			{
				this.Launch(remainingTime);
			}
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			if (remainingTime >= PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GOOD) && remainingTime < PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
			{
				this.Launch(remainingTime);
			}
			break;
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			if (remainingTime >= PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.PERFECT) && remainingTime < PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GREAT))
			{
				this.Launch(remainingTime);
			}
			break;
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x000358A0 File Offset: 0x00033AA0
	private void Update()
	{
		if (!this._carEngine.EngineOn)
		{
			return;
		}
		if (!this._raceStarted && this._countdownStarted)
		{
			if ((float)this._carEngine.Gear > 0f)
			{
				this._carEngine.RevEngine(this._carEngine.CarTorque._revRPMIncAmount, this._carEngine.CarTorque._minRevRPM, this._carEngine.CarTorque._maxRevRPM);
			}
			else
			{
				if (this._carEngine.RPM > this._carEngine.CarTorque.PerfectShiftRPM(0))
				{
					this._rpmOscillating = true;
				}
				if (this._rpmOscillating)
				{
					this._carEngine.RevEngine(20f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
				}
				else
				{
					this._carEngine.RevEngine(200f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
				}
			}
		}
		if (this._raceStarted && this.Skidding)
		{
			this._carEngine.RevEngine(this._carEngine.CarTorque._revRPMIncAmount, this._carEngine.CarTorque._minRevRPM, this._carEngine.CarTorque._maxRevRPM);
			if (this._playerController.TotalRaceTime >= this._timeToStopSkidding)
			{
				this._skidding = false;
				this._carEngine.ForceToggleSkidding(false);
			}
			else
			{
				float num = 1f - this._playerController.TotalRaceTime / this._timeToStopSkidding;
				this._carEngine.AdditionalBrakingForceMultiplier = num - num * this._carEngine.CarBrake.LaunchBrakingForceDecPercentage;
			}
		}
		if (this._raceStarted && this._carEngine.Gear == 0)
		{
			this._carEngine.RevEngine(20f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
		}
	}

	// Token: 0x04000873 RID: 2163
	private CarEngine _carEngine;

	// Token: 0x04000874 RID: 2164
	private CarController _carController;

	// Token: 0x04000875 RID: 2165
	private PlayerController _playerController;

	// Token: 0x04000876 RID: 2166
	private float _timeToStopSkidding;

	// Token: 0x04000877 RID: 2167
	private bool _skidding;

	// Token: 0x04000878 RID: 2168
	private bool _countdownStarted;

	// Token: 0x04000879 RID: 2169
	private bool _raceStarted;

	// Token: 0x0400087A RID: 2170
	private bool _rpmOscillating;

	// Token: 0x0400087B RID: 2171
	private bool _launched;
}
