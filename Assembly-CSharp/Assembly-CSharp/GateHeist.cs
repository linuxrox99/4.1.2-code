using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000248 RID: 584
public class GateHeist : MonoBehaviour
{
	// Token: 0x06000FA9 RID: 4009 RVA: 0x0005B81C File Offset: 0x00059A1C
	private void Start()
	{
		this.SetupLocalPlayer();
		if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR)
		{
			this._distanceBetweenFlipCarAndTrigger = Mathf.Abs(this._flipCar.transform.localPosition.z - Util.GetObjectExactMatch(base.gameObject, "OnFlipCarFail").transform.localPosition.z);
			this._timeToStartDriving = this._distanceBetweenFlipCarAndTrigger / this._speed;
			global::EB.Sequence.Component.Activate(null, "OnFlipCarSequenceStart", typeof(SequenceEvent_GameEvent));
		}
		this._checkPoint = Util.GetObjectExactMatch(base.gameObject, "Checkpoint");
		this._checkPointText = Util.GetObjectExactMatch(this._checkPoint, "seconds_lbl").GetComponent<UILabel>();
		foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				this._originalColors.Add(renderer.gameObject, renderer.material.GetColor("_TintColor"));
			}
		}
		foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
		{
			this._originalColors.Add(uilabel.gameObject, uilabel.color);
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06000FAA RID: 4010 RVA: 0x0005B990 File Offset: 0x00059B90
	public float GateDistance
	{
		get
		{
			return this._gateDistance;
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0005B9A4 File Offset: 0x00059BA4
	// (set) Token: 0x06000FAB RID: 4011 RVA: 0x0005B998 File Offset: 0x00059B98
	public float TimeToBeat
	{
		get
		{
			return this._timeToBeat;
		}
		set
		{
			this._timeToBeat = value;
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06000FAE RID: 4014 RVA: 0x0005B9B8 File Offset: 0x00059BB8
	// (set) Token: 0x06000FAD RID: 4013 RVA: 0x0005B9AC File Offset: 0x00059BAC
	public float DistanceFromStartLine
	{
		get
		{
			return this._distanceFromStartLine;
		}
		set
		{
			this._distanceFromStartLine = value;
		}
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x0005B9C0 File Offset: 0x00059BC0
	public void ActivateSecurity()
	{
		if (!this._carHasReachedOnGateStartTrigger)
		{
			this.PlayGateAnimation();
		}
		if (this._currentState == GateHeist.GateState.WAITING)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x0005B9E8 File Offset: 0x00059BE8
	public void OnStraightaway()
	{
		this._onStraightaway = true;
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x0005B9F4 File Offset: 0x00059BF4
	public void OnGateOver(GameObject gameObject)
	{
		if (gameObject.transform.root.tag != "Player" || this._localPlayerController == null)
		{
			return;
		}
		if (!this._localPlayerController.GetComponent<CarEngine>().EngineOn)
		{
			return;
		}
		if (this.failClose)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
		else if (this.failSuccessClose)
		{
			this._timeDifference = 0.5f;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGateOver", typeof(SequenceEvent_GameEvent));
		if (DebugSettings.InSimulation)
		{
			DebugSettings.GateTimeString += string.Format("{0:0.00}, ", gameObject.transform.parent.GetComponent<PlayerController>().TotalRaceTime);
		}
		if (this._currentState == GateHeist.GateState.WAITING || this._currentState == GateHeist.GateState.SUCCESS)
		{
			if (this._timeDifference > 0f)
			{
				this._timeDifference = -0.001f;
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.SUCCESS;
			this.SendHudMessage(this._timeDifference.ToString("0.000") + "s EARLY!", Color.green, 2f);
			if (this._timeDifference < -1f)
			{
				this.EverythingGreen();
				global::EB.Sequence.Component.Activate(base.gameObject, "OnGateSuccess", typeof(SequenceEvent_GameEvent));
				this._currentState = GateHeist.GateState.OVER;
			}
			else if (this._timeDifference < 0f)
			{
				this.EverythingGreen();
				global::EB.Sequence.Component.Activate(base.gameObject, "OnGateSuccessClose", typeof(SequenceEvent_GameEvent));
				this._currentState = GateHeist.GateState.OVER;
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateCleared", typeof(SequenceEvent_GameEvent));
		}
		else if (this._currentState == GateHeist.GateState.FAIL)
		{
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailClose", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.OVER;
			AchievementManager.AddHeistLost(this._gateType);
		}
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0005BC40 File Offset: 0x00059E40
	public void OnCheckWin(GameObject collisionObject)
	{
		if (collisionObject.transform.root.tag == "Player" && this._currentState != GateHeist.GateState.OVER)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "OnGateOver");
			float halfCarLength = collisionObject.transform.root.GetComponentInChildren<PlayerController>().HalfCarLength;
			float num = objectExactMatch.transform.InverseTransformPoint(collisionObject.transform.position).z + halfCarLength + objectExactMatch.GetComponent<BoxCollider>().size.z * 0.5f;
			float num2 = num / collisionObject.transform.root.gameObject.GetComponentInChildren<CarEngine>().Speed;
			if (num2 > this._timeDifference)
			{
				this._currentState = GateHeist.GateState.SUCCESS;
				return;
			}
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Actual time: ",
				this._localPlayerController.TotalRaceTime,
				" --- Adding: ",
				num2
			}), new object[0]);
			this._localPlayerController.TotalRaceTime += Mathf.Abs(num2);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailClose", typeof(SequenceEvent_GameEvent));
			AchievementManager.AddHeistLost(this._gateType);
			this._currentState = GateHeist.GateState.OVER;
			this.EverythingRed();
			this._checkPointText.text = "0.000";
			global::EB.Sequence.Component.Activate(base.gameObject, "OnCheckWin", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x0005BDF0 File Offset: 0x00059FF0
	public void OnGateCleared(GameObject gameObject)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGateCleared", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x0005BE0C File Offset: 0x0005A00C
	public void OnGateStart(GameObject collisionObject)
	{
		if (collisionObject.transform.root.tag != "Player")
		{
			return;
		}
		this._carHasReachedOnGateStartTrigger = true;
		if (this.failEarly)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
		if (this._currentState == GateHeist.GateState.FAIL)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "OnGateOver");
			float halfCarLength = collisionObject.transform.root.GetComponentInChildren<PlayerController>().HalfCarLength;
			float num = objectExactMatch.transform.InverseTransformPoint(collisionObject.transform.position).z + halfCarLength + objectExactMatch.GetComponent<BoxCollider>().size.z * 0.5f;
			float num2 = num / collisionObject.transform.root.gameObject.GetComponentInChildren<CarEngine>().Speed;
			this._localPlayerController.TotalRaceTime += Mathf.Abs(num2);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailEarly", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.OVER;
			RaceManager.Instance.AllowPause = false;
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateStart", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x0005BF6C File Offset: 0x0005A16C
	private void SetupLocalPlayer()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._localPlayerController = gameObject.GetComponentInChildren<PlayerController>();
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x0005BF90 File Offset: 0x0005A190
	private void PlayGateAnimation()
	{
		if (!this._animsPlayed && this._gateType != GateHeist.HEIST_GATE_TYPE.FLIP_CAR)
		{
			foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
			{
				if (animation.gameObject.name == "bollards_anim")
				{
					if (animation["bollards_activate_01"] != null)
					{
						animation["bollards_activate_01"].speed = 1f;
					}
					else
					{
						global::EB.Debug.LogError("BOLLARDS NO LONGER CONTAIN ANIMATION: bollards_activate_01", new object[0]);
					}
				}
				animation.Play();
			}
			this._animsPlayed = true;
		}
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x0005C040 File Offset: 0x0005A240
	private IEnumerator DisplayText(string text, Color color)
	{
		this._displayingText = true;
		this.SendHudMessage(text, color, 1f);
		yield return new WaitForSeconds(1f);
		this._displayingText = false;
		yield break;
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x0005C078 File Offset: 0x0005A278
	private void SendHudMessage(string message, Color color, float duration)
	{
		SequenceEvent_HudMessage.HudMessageSETarget hudMessageSETarget = new SequenceEvent_HudMessage.HudMessageSETarget(message, color, duration);
		global::EB.Sequence.Component.Activate(base.gameObject, hudMessageSETarget, typeof(SequenceEvent_HudMessage));
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x0005C0A4 File Offset: 0x0005A2A4
	private void FlipCarStart()
	{
		this._flipCarDriveInStartTime = global::UnityEngine.Time.time;
		this._flipCarDriveInEndTime = global::UnityEngine.Time.time + 2f;
		this._flipCarDriveInAnimStarted = true;
		Util.GetObjectExactMatch(this._flipCar, "Model").animation["flipcar_driving_in"].speed = 1f;
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0005C100 File Offset: 0x0005A300
	private void OnFlipCarEnter(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarEnter", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x0005C13C File Offset: 0x0005A33C
	private void OnFlipCarSuccess(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			RaceManager.Instance.AllowPause = false;
			if (!this._failedFlipCar && !this._flipCarSuccess)
			{
				if (this._timeDifference >= 0f)
				{
					this._failedFlipCar = true;
					global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
					global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarFail", typeof(SequenceEvent_GameEvent));
				}
				else
				{
					this._flipCarSuccess = true;
					global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarSuccess", typeof(SequenceEvent_GameEvent));
					global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
				}
			}
		}
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x0005C20C File Offset: 0x0005A40C
	public void OnFlipCarFail(GameObject collisionObject)
	{
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x0005C210 File Offset: 0x0005A410
	public void OnFlipCarCollision(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			RaceManager.Instance.AllowPause = false;
			RaceManager.Instance.FlipCarFail = true;
			this._failedFlipCar = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarFail", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarCollision", typeof(SequenceEvent_GameEvent));
			AchievementManager.AddHeistLost(GateHeist.HEIST_GATE_TYPE.FLIP_CAR);
		}
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x0005C28C File Offset: 0x0005A48C
	public void OnFlipCarPlaySound(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player" && this._failedFlipCar)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarPlaySound", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x0005C2D4 File Offset: 0x0005A4D4
	public void Update()
	{
		if (this._localPlayerController == null)
		{
			this.SetupLocalPlayer();
			return;
		}
		if (this._overrideCheckpointTime)
		{
			return;
		}
		if (!this._everythingRed && !this._everythingGreen && this._currentState != GateHeist.GateState.SUCCESS && this._currentState != GateHeist.GateState.OVER)
		{
			this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
			this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
		}
		if (-this._timeDifference <= 0f)
		{
			if (!this._everythingRed && !this._everythingGreen)
			{
				this.EverythingRed();
				this.ActivateSecurity();
			}
		}
		else if (-this._timeDifference < 3f && !this._blink)
		{
			base.StartCoroutine("Blink");
		}
		if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR && this._timeDifference > -this._timeToStartDriving - 2f && this._onStraightaway && !this._flipCarDriveInAnimStarted && !this._driving)
		{
			this.FlipCarStart();
		}
		else if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR && this._flipCarDriveInAnimStarted && global::UnityEngine.Time.time > this._flipCarDriveInEndTime)
		{
			this._driving = true;
		}
		if (this._driving)
		{
			if (this._flipCarSuccess)
			{
				this._flipCar.transform.Translate(new Vector3(0f, 0f, global::UnityEngine.Time.deltaTime * this._speed * Tuning.Instance.FlipCarSuccessSpeedMultiplier));
			}
			else
			{
				this._flipCar.transform.Translate(new Vector3(0f, 0f, global::UnityEngine.Time.deltaTime * this._speed));
			}
		}
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x0005C4D4 File Offset: 0x0005A6D4
	private IEnumerator Blink()
	{
		this._blink = true;
		Color originalColorLine = new Color(1f, 0.274509817f, 0f, 0.274509817f);
		Color originalColorGlow = new Color(1f, 0.4f, 0f, 0.274509817f);
		while (this._blink)
		{
			foreach (MeshRenderer r in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r != null)
				{
					if (r.name == "street_glow")
					{
						r.material.SetColor("_TintColor", Color.yellow);
					}
					else if (r.name == "gate_line")
					{
						r.material.SetColor("_TintColor", Color.yellow);
					}
				}
			}
			yield return new WaitForSeconds(0.3f);
			foreach (MeshRenderer r2 in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r2 != null)
				{
					if (r2.name == "street_glow")
					{
						r2.material.SetColor("_TintColor", originalColorGlow);
					}
					else if (r2.name == "gate_line")
					{
						r2.material.SetColor("_TintColor", originalColorGlow);
					}
				}
			}
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x0005C4F0 File Offset: 0x0005A6F0
	private void EverythingReset()
	{
		this._everythingRed = false;
		this._everythingGreen = false;
		foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				renderer.material.SetColor("_TintColor", (Color)this._originalColors[renderer.gameObject]);
			}
		}
		foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
		{
			uilabel.color = (Color)this._originalColors[uilabel.gameObject];
		}
		this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
		this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x0005C608 File Offset: 0x0005A808
	private void EverythingRed()
	{
		if (!this._everythingRed)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(1f, 0f, 0f, 0.274509817f);
			this._everythingRed = true;
			foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null && renderer.name != "gate_bg")
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.red;
			}
		}
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x0005C6DC File Offset: 0x0005A8DC
	private void EverythingGreen()
	{
		if (!this._everythingGreen)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(0f, 1f, 0f, 0.274509817f);
			this._everythingGreen = true;
			foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null && renderer.name != "gate_bg")
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.green;
			}
		}
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0005C7B0 File Offset: 0x0005A9B0
	private void ForceCheckpointTime(float time)
	{
		base.StopCoroutine("OverrideCheckpointTime");
		base.StartCoroutine(this.OverrideCheckpointTime(time, false));
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x0005C7CC File Offset: 0x0005A9CC
	private void ForcePauseCheckpointTime(float time)
	{
		base.StopCoroutine("OverrideCheckpointTime");
		base.StartCoroutine(this.OverrideCheckpointTime(time, true));
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x0005C7E8 File Offset: 0x0005A9E8
	private IEnumerator OverrideCheckpointTime(float setTime, bool paused)
	{
		this._overrideCheckpointTime = true;
		float startTime = global::UnityEngine.Time.time;
		float displayedTime = setTime;
		while (this._overrideCheckpointTime)
		{
			if (!paused)
			{
				displayedTime = setTime - (global::UnityEngine.Time.time - startTime);
				displayedTime = Mathf.Clamp(displayedTime, 0f, 100f);
			}
			this._checkPointText.text = displayedTime.ToString("0.000");
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x0005C820 File Offset: 0x0005AA20
	private void ForcePlayAnimation()
	{
		foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
		{
			animation.Play();
		}
		this.EverythingRed();
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0005C860 File Offset: 0x0005AA60
	private void ForceReset()
	{
		foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
		{
			animation.Stop();
		}
		base.StopCoroutine("OverrideCheckpointTime");
		this._overrideCheckpointTime = false;
		this.EverythingReset();
	}

	// Token: 0x04000E42 RID: 3650
	public bool failEarly;

	// Token: 0x04000E43 RID: 3651
	public bool failClose;

	// Token: 0x04000E44 RID: 3652
	public bool failSuccessClose;

	// Token: 0x04000E45 RID: 3653
	public GateHeist.HEIST_GATE_TYPE _gateType;

	// Token: 0x04000E46 RID: 3654
	public GameObject _gateObject;

	// Token: 0x04000E47 RID: 3655
	public GameObject _flipCar;

	// Token: 0x04000E48 RID: 3656
	public float _gateDistance;

	// Token: 0x04000E49 RID: 3657
	private float _distanceFromStartLine;

	// Token: 0x04000E4A RID: 3658
	public float _timeToBeat;

	// Token: 0x04000E4B RID: 3659
	private float _timeDifference;

	// Token: 0x04000E4C RID: 3660
	private GateHeist.GateState _currentState;

	// Token: 0x04000E4D RID: 3661
	private bool _animsPlayed;

	// Token: 0x04000E4E RID: 3662
	private bool _displayingText;

	// Token: 0x04000E4F RID: 3663
	private bool _driving;

	// Token: 0x04000E50 RID: 3664
	private bool _flipCarDriveInAnimStarted;

	// Token: 0x04000E51 RID: 3665
	private float _flipCarDriveInStartTime;

	// Token: 0x04000E52 RID: 3666
	private float _flipCarDriveInEndTime = 999f;

	// Token: 0x04000E53 RID: 3667
	private float _speed = 44.44f;

	// Token: 0x04000E54 RID: 3668
	private float _distanceBetweenFlipCarAndTrigger;

	// Token: 0x04000E55 RID: 3669
	private float _timeToStartDriving;

	// Token: 0x04000E56 RID: 3670
	private bool _failedFlipCar;

	// Token: 0x04000E57 RID: 3671
	private bool _flipCarSuccess;

	// Token: 0x04000E58 RID: 3672
	private bool _carHasReachedOnGateStartTrigger;

	// Token: 0x04000E59 RID: 3673
	private PlayerController _localPlayerController;

	// Token: 0x04000E5A RID: 3674
	private GameObject _checkPoint;

	// Token: 0x04000E5B RID: 3675
	private UILabel _checkPointText;

	// Token: 0x04000E5C RID: 3676
	private bool _blink;

	// Token: 0x04000E5D RID: 3677
	private bool _everythingRed;

	// Token: 0x04000E5E RID: 3678
	private bool _everythingGreen;

	// Token: 0x04000E5F RID: 3679
	private bool _overrideCheckpointTime;

	// Token: 0x04000E60 RID: 3680
	private bool _onStraightaway;

	// Token: 0x04000E61 RID: 3681
	private Hashtable _originalColors = new Hashtable();

	// Token: 0x02000249 RID: 585
	public enum HEIST_GATE_TYPE
	{
		// Token: 0x04000E63 RID: 3683
		TIRE_SPIKE,
		// Token: 0x04000E64 RID: 3684
		BOLLARD,
		// Token: 0x04000E65 RID: 3685
		FLIP_CAR
	}

	// Token: 0x0200024A RID: 586
	public enum GateState
	{
		// Token: 0x04000E67 RID: 3687
		WAITING,
		// Token: 0x04000E68 RID: 3688
		FAIL,
		// Token: 0x04000E69 RID: 3689
		SUCCESS,
		// Token: 0x04000E6A RID: 3690
		OVER
	}
}
