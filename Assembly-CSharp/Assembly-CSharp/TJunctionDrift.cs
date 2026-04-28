using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200024C RID: 588
public class TJunctionDrift : MonoBehaviour
{
	// Token: 0x06000FCC RID: 4044 RVA: 0x0005C940 File Offset: 0x0005AB40
	private void Awake()
	{
		this._trackPieceData = base.gameObject.GetComponent<TrackPieceData>();
		this._driftCurve = Util.GetObjectExactMatch(base.gameObject, "Drift_Curve");
		this._driftCurve.renderer.material.SetColor("_TintColor", this.off);
		if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			this._driftCurve2 = Util.GetObjectExactMatch(base.gameObject, "Drift_Curve_2");
			this._driftCurve2.renderer.material.SetColor("_TintColor", this.off);
		}
		LoopingScaleAnimation loopingScaleAnimation = Util.GetObjectExactMatch(base.gameObject, "gate_bg").AddComponent<LoopingScaleAnimation>();
		loopingScaleAnimation._duration = 0.15f;
		loopingScaleAnimation._delay = 0f;
		loopingScaleAnimation._smallScale = new Vector3(1.5f, 1.5f, 1.5f);
		loopingScaleAnimation._largeScale = new Vector3(1.6f, 1.6f, 1.6f);
		this._driftEntrance = Util.GetObjectExactMatch(base.gameObject, "DriftEntrance");
		this._gate_line = Util.GetObjectExactMatch(this._driftEntrance, "gate_line");
		this._drift_entrance_area = Util.GetObjectExactMatch(this._driftEntrance, "drift_entrance_area");
		this._drift_entrance_area_off = Util.GetObjectExactMatch(this._driftEntrance, "drift_entrance_area_off");
		this._drift_entrance_area_off.renderer.material.SetColor("_TintColor", new Color(1f, 1f, 1f, 0.113725491f));
		this._driftExit = Util.GetObjectExactMatch(base.gameObject, "DriftExit");
		this._drift_exit_area = Util.GetObjectExactMatch(this._driftExit, "drift_entrance_area");
		this._drift_exit_area_off = Util.GetObjectExactMatch(this._driftExit, "drift_entrance_area_off");
		this._drift_exit_area_off.renderer.material.SetColor("_TintColor", new Color(1f, 1f, 1f, 0.113725491f));
		this._gate_bg = Util.GetObjectExactMatch(base.gameObject, "gate_bg");
		this._gate_sign = Util.GetObjectExactMatch(base.gameObject, "gate_sign");
		if (this._turnType == PlayerController.TURN_TYPE.R180 || this._turnType == PlayerController.TURN_TYPE.R90)
		{
			Util.GetObjectExactMatch(base.gameObject, "turn_arrow_glow_right").renderer.material.SetColor("_TintColor", Color.white);
		}
		else
		{
			Util.GetObjectExactMatch(base.gameObject, "turn_arrow_glow_left").renderer.material.SetColor("_TintColor", Color.white);
		}
		this._onDrifting = Util.GetObjectExactMatch(base.gameObject, "OnDrifting");
		this._onDriftingAI = (GameObject)global::UnityEngine.Object.Instantiate(this._onDrifting, this._onDrifting.transform.position, this._onDrifting.transform.rotation);
		this._onDriftingAI.transform.parent = this._onDrifting.transform.parent;
		this._onDriftingAI.name = "OnDriftingAI";
		this._onDriftingAI.GetComponent<SendOnCollisionMessage>()._methodName = "OnDriftingAI";
		this._onDriftingOrigLoc = this._onDrifting.transform.position;
		this._onDriftingAIOrigLoc = this._onDriftingAI.transform.position;
		foreach (MeshRenderer renderer in base.gameObject.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null)
			{
				if (renderer.material.HasProperty("_TintColor"))
				{
					this._originalColors.Add(renderer.gameObject, renderer.material.GetColor("_TintColor"));
				}
				else if (renderer.material.HasProperty("Main Color"))
				{
					this._originalColors.Add(renderer.gameObject, renderer.material.GetColor("Main Color"));
				}
			}
		}
		this._frameCountOfLastContactPlayer = 0;
		this._frameCountOfLastContactAI = 0;
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0005CD48 File Offset: 0x0005AF48
	// (set) Token: 0x06000FCE RID: 4046 RVA: 0x0005CD50 File Offset: 0x0005AF50
	public CornerAnimationCurves CornerCurves
	{
		get
		{
			return this._cornerCurves;
		}
		set
		{
			this._cornerCurves = value;
		}
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x0005CD5C File Offset: 0x0005AF5C
	private void OnDriftModeStart(GameObject carObj)
	{
		if (carObj.transform.root.tag.Equals("Player"))
		{
			PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
			if (componentInChildren.StartedDriftMode)
			{
				return;
			}
			global::EB.Debug.Log("TJunctionDrift - ON DRIFT MODE START: " + carObj.transform.root.tag, new object[0]);
			base.StartCoroutine("Blink");
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftModeStart", typeof(SequenceEvent_GameEvent));
			if (this._turnType == PlayerController.TURN_TYPE.R180 || this._turnType == PlayerController.TURN_TYPE.R90)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftApproachRight", typeof(SequenceEvent_GameEvent));
			}
			else if (this._turnType == PlayerController.TURN_TYPE.L90)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftApproachLeft", typeof(SequenceEvent_GameEvent));
			}
			this.playerCar = carObj;
			componentInChildren.StartedDriftMode = true;
		}
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x0005CE5C File Offset: 0x0005B05C
	private void OnDriftWarning(GameObject carObj)
	{
		global::EB.Debug.Log("TJunctionDrift - ON DRIFT WARNING: " + carObj.transform.root.tag, new object[0]);
		if (!carObj.transform.root.tag.Equals("AI") && !carObj.transform.root.tag.Equals("Player"))
		{
			return;
		}
		PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
		CarEngine componentInChildren2 = carObj.transform.root.GetComponentInChildren<CarEngine>();
		componentInChildren.TurnType = this._turnType;
		if (this._turnType == PlayerController.TURN_TYPE.L90 || this._turnType == PlayerController.TURN_TYPE.R90)
		{
			componentInChildren.DriftYawCurve = this._cornerCurves._ninetyDegreeTurn;
			componentInChildren.DriftWheelCurve = this._cornerCurves._ninetyDegreeWheelTurn;
		}
		else if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			componentInChildren.DriftYawCurve = this._cornerCurves._hundredEightDegreeTurn;
			componentInChildren.DriftWheelCurve = this._cornerCurves._hundredEightDegreeWheelTurn;
		}
		bool flag = componentInChildren.gameObject.transform.parent.gameObject.tag == "AI";
		componentInChildren2.WheelTurnAngle = ((!flag) ? this._playerWheelTurnAngle : this._aiWheelTurnAngle);
		componentInChildren2.TurnExitPosition = ((!flag) ? this._playerCarExitLocator.transform.position : this._aiCarExitLocator.transform.position);
		componentInChildren.DriftState = PlayerController.DRIFT_STATE.ENTERING_DRIFT_ZONE;
		componentInChildren.DriftStartTrigger = this._driftStartTrigger;
		componentInChildren.DriftStartDistance = componentInChildren.transform.InverseTransformPoint(componentInChildren.DriftStartTrigger.transform.position).z - componentInChildren.HalfCarLength;
		if (!flag)
		{
			global::EB.Debug.Log("TJunctionDrift - ON DRIFT WARNING - FIRING SEQUENCE EVENTS: Player", new object[0]);
			this._onDrifting.transform.position = this._onDriftingOrigLoc;
			this._onDrifting.transform.localPosition += new Vector3(0f, 0f, Util.GetObjectExactMatch(carObj.transform.root.gameObject, "Collider").transform.localScale.z * 0.5f + 0.5f);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftEnter", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftWarning", typeof(SequenceEvent_GameEvent));
			componentInChildren.DriftBtnPressed = false;
			if (this._isLastCorner)
			{
				componentInChildren.OnLastCorner = true;
			}
		}
		else
		{
			this._onDriftingAI.transform.position = this._onDriftingAIOrigLoc;
			this._onDriftingAI.transform.localPosition += new Vector3(0f, 0f, Util.GetObjectExactMatch(carObj.transform.root.gameObject, "Collider").transform.localScale.z * 0.5f + 0.5f);
		}
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x0005D178 File Offset: 0x0005B378
	private void OnDriftEnter(GameObject carObj)
	{
		if (!carObj.transform.root.tag.Equals("AI") && !carObj.transform.root.tag.Equals("Player"))
		{
			return;
		}
		PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
		if (componentInChildren != null)
		{
			componentInChildren.TurnType = this._turnType;
		}
		if (carObj.collider.tag == "Player")
		{
			if (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactPlayer > 100)
			{
				this._frameCountOfLastContactPlayer = global::UnityEngine.Time.frameCount;
				this.DoDriftEnter(carObj);
			}
		}
		else if (carObj.collider.tag == "AI" && global::UnityEngine.Time.frameCount - this._frameCountOfLastContactAI > 100)
		{
			this._frameCountOfLastContactAI = global::UnityEngine.Time.frameCount;
			this.DoDriftEnter(carObj);
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x0005D270 File Offset: 0x0005B470
	private void DoDriftEnter(GameObject carObj)
	{
		global::EB.Debug.Log("TJunctionDrift - ON DRIFT ENTER: " + carObj.transform.root.tag, new object[0]);
		CarEngine componentInChildren = carObj.transform.root.GetComponentInChildren<CarEngine>();
		componentInChildren.IsDrifting = true;
		PlayerController componentInChildren2 = carObj.transform.root.GetComponentInChildren<PlayerController>();
		componentInChildren2.DriftState = PlayerController.DRIFT_STATE.EXITING_HIGHLIGHTED_ZONE;
		componentInChildren.TurnExitPosition = ((!carObj.transform.root.tag.Equals("AI")) ? this._playerCarExitLocator.transform.position : this._aiCarExitLocator.transform.position);
		if (componentInChildren2.DriftStartTrigger == null)
		{
			this.OnDriftWarning(carObj);
		}
		if (carObj.transform.root.tag.Equals("Player"))
		{
			global::EB.Debug.Log("TJunctionDrift - ON DRIFT ENTER - FIRING SEQUENCE EVENTS: Player", new object[0]);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftEnterCheck", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x0005D380 File Offset: 0x0005B580
	private void OnDrifting(GameObject carObj)
	{
		if (carObj.transform.root.tag == "AI")
		{
			return;
		}
		if (!(carObj.transform.root.tag == "AI") && !(carObj.transform.root.tag == "Player"))
		{
			return;
		}
		global::EB.Debug.Log("TJunctionDrift - ON DRIFTING: " + carObj.transform.root.tag, new object[0]);
		PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
		CarEngine componentInChildren2 = carObj.transform.root.GetComponentInChildren<CarEngine>();
		if (componentInChildren == null || componentInChildren2 == null)
		{
			global::EB.Debug.LogError("PLayer controller or car engine is null!", new object[0]);
			return;
		}
		componentInChildren.DriftState = PlayerController.DRIFT_STATE.DRIFTING;
		CarController component = componentInChildren2.gameObject.GetComponent<CarController>();
		if (component != null)
		{
			component.ForceSmokeOn = true;
			component.ForceTireSkidOn = true;
		}
		bool flag = componentInChildren.gameObject.transform.parent.gameObject.tag == "AI";
		float num = componentInChildren2.transform.InverseTransformPoint(this._onDrifting.transform.position).z - Util.GetObjectExactMatch(carObj.transform.root.gameObject, "Collider").transform.localScale.z * 0.5f;
		if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			componentInChildren2.TurnRadius = this.GetTurnRadius(flag);
		}
		else
		{
			componentInChildren2.TurnRadius = this.GetTurnRadius(flag);
		}
		this.SetStartingDriftPosition(componentInChildren, componentInChildren2, componentInChildren2.TurnRadius);
		if (carObj.transform.root.tag == "AI")
		{
			if (this._turnType == PlayerController.TURN_TYPE.L90)
			{
				componentInChildren2.SetupCatchupTranslationMultiplier(this._trackPieceData._catchupTranslationMultiplier);
			}
		}
		else
		{
			global::EB.Debug.Log("DISTANCE TO TRIGGER: " + num, new object[0]);
			global::EB.Debug.Log("Starting drift position: " + componentInChildren2.StartingDriftPosition, new object[0]);
			global::EB.Debug.Log("TURN RADIUS: " + componentInChildren2.TurnRadius, new object[0]);
			base.StopCoroutine("Blink");
			if (this._turnType == PlayerController.TURN_TYPE.R90 || this._turnType == PlayerController.TURN_TYPE.R180)
			{
				componentInChildren2.SetupCatchupTranslationMultiplier(this._trackPieceData._catchupTranslationMultiplier);
			}
		}
		componentInChildren.Turn();
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x0005D618 File Offset: 0x0005B818
	private void OnDriftingAI(GameObject carObj)
	{
		if (carObj.transform.root.tag == "Player")
		{
			return;
		}
		if (!(carObj.transform.root.tag == "AI") && !(carObj.transform.root.tag == "Player"))
		{
			return;
		}
		PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
		CarEngine componentInChildren2 = carObj.transform.root.GetComponentInChildren<CarEngine>();
		if (componentInChildren == null || componentInChildren2 == null)
		{
			global::EB.Debug.LogError("PLayer controller or car engine is null!", new object[0]);
			return;
		}
		componentInChildren.DriftState = PlayerController.DRIFT_STATE.DRIFTING;
		CarController component = componentInChildren2.gameObject.GetComponent<CarController>();
		if (component != null)
		{
			component.ForceSmokeOn = true;
			component.ForceTireSkidOn = true;
		}
		bool flag = componentInChildren.gameObject.transform.parent.gameObject.tag == "AI";
		float num = componentInChildren2.transform.InverseTransformPoint(this._onDriftingAI.transform.position).z - Util.GetObjectExactMatch(carObj.transform.root.gameObject, "Collider").transform.localScale.z * 0.5f;
		if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			componentInChildren2.TurnRadius = this.GetTurnRadius(flag);
		}
		else
		{
			componentInChildren2.TurnRadius = this.GetTurnRadius(flag);
		}
		this.SetStartingDriftPosition(componentInChildren, componentInChildren2, componentInChildren2.TurnRadius);
		if (carObj.transform.root.tag == "AI")
		{
			if (this._turnType == PlayerController.TURN_TYPE.L90)
			{
				componentInChildren2.SetupCatchupTranslationMultiplier(this._trackPieceData._catchupTranslationMultiplier);
			}
		}
		else
		{
			global::EB.Debug.Log("DISTANCE TO TRIGGER: " + num, new object[0]);
			global::EB.Debug.Log("Starting drift position: " + componentInChildren2.StartingDriftPosition, new object[0]);
			global::EB.Debug.Log("TURN RADIUS: " + componentInChildren2.TurnRadius, new object[0]);
			base.StopCoroutine("Blink");
			if (this._turnType == PlayerController.TURN_TYPE.R90 || this._turnType == PlayerController.TURN_TYPE.R180)
			{
				componentInChildren2.SetupCatchupTranslationMultiplier(this._trackPieceData._catchupTranslationMultiplier);
			}
		}
		componentInChildren.Turn();
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x0005D88C File Offset: 0x0005BA8C
	private void SetStartingDriftPosition(PlayerController playerController, CarEngine carEngine, float turnRadius)
	{
		switch (carEngine.CurrentDirection)
		{
		case CarEngine.TRAVEL_DIRECTION.FORWARD:
			switch (this._turnType)
			{
			case PlayerController.TURN_TYPE.R90:
			case PlayerController.TURN_TYPE.R180:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition + new Vector3(turnRadius, 0f, 0f);
				break;
			case PlayerController.TURN_TYPE.L90:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition - new Vector3(turnRadius, 0f, 0f);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.BACKWARD:
			switch (this._turnType)
			{
			case PlayerController.TURN_TYPE.R90:
			case PlayerController.TURN_TYPE.R180:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition - new Vector3(turnRadius, 0f, 0f);
				break;
			case PlayerController.TURN_TYPE.L90:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition + new Vector3(turnRadius, 0f, 0f);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.LEFT:
			switch (this._turnType)
			{
			case PlayerController.TURN_TYPE.R90:
			case PlayerController.TURN_TYPE.R180:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition + new Vector3(0f, 0f, turnRadius);
				break;
			case PlayerController.TURN_TYPE.L90:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition - new Vector3(0f, 0f, turnRadius);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.RIGHT:
			switch (this._turnType)
			{
			case PlayerController.TURN_TYPE.R90:
			case PlayerController.TURN_TYPE.R180:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition - new Vector3(0f, 0f, turnRadius);
				break;
			case PlayerController.TURN_TYPE.L90:
				carEngine.StartingDriftPosition = carEngine.transform.localPosition + new Vector3(0f, 0f, turnRadius);
				break;
			}
			break;
		}
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x0005DAA0 File Offset: 0x0005BCA0
	private void OnDriftExitPerfectStart(GameObject carObj)
	{
		if (carObj.transform.root.tag.Equals("Player"))
		{
			this.OnCornerExit();
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftExitPerfectStart", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x0005DAEC File Offset: 0x0005BCEC
	private void OnDriftExitPerfectEnd(GameObject carObj)
	{
		if (carObj.transform.root.tag.Equals("Player"))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftExitPerfectEnd", typeof(SequenceEvent_GameEvent));
			PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
			if (componentInChildren.TurnType == PlayerController.TURN_TYPE.R180 || componentInChildren.TurnType == PlayerController.TURN_TYPE.R90)
			{
				global::EB.Sequence.Component.Activate(null, "OnDriftRightExit", typeof(SequenceEvent_GameEvent));
			}
			else if (componentInChildren.TurnType == PlayerController.TURN_TYPE.L90)
			{
				global::EB.Sequence.Component.Activate(null, "OnDriftLeftExit", typeof(SequenceEvent_GameEvent));
			}
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0005DB98 File Offset: 0x0005BD98
	// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x0005DBA0 File Offset: 0x0005BDA0
	public bool IsLastCorner
	{
		get
		{
			return this._isLastCorner;
		}
		set
		{
			this._isLastCorner = value;
		}
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x0005DBAC File Offset: 0x0005BDAC
	public void OnCornerEnter(GameObject carObj)
	{
		if (carObj.transform.root.tag.Equals("Player") || carObj.transform.root.tag.Equals("AI"))
		{
			PlayerController componentInChildren = carObj.transform.root.GetComponentInChildren<PlayerController>();
			componentInChildren.DriftState = PlayerController.DRIFT_STATE.ENTERING_HIGHLIGHTED_ZONE;
		}
		if (carObj.transform.root.tag.Equals("Player"))
		{
			this._gate_line.renderer.material.SetColor("_TintColor", new Color(this._gate_line.renderer.material.GetColor("_TintColor").r, this._gate_line.renderer.material.GetColor("_TintColor").g, this._gate_line.renderer.material.GetColor("_TintColor").b, this._gate_line.renderer.material.GetColor("_TintColor").a * 2f));
			this._drift_entrance_area.renderer.material.SetColor("_TintColor", new Color(this._drift_entrance_area.renderer.material.GetColor("_TintColor").r, this._drift_entrance_area.renderer.material.GetColor("_TintColor").g, this._drift_entrance_area.renderer.material.GetColor("_TintColor").b, this._drift_entrance_area.renderer.material.GetColor("_TintColor").a * 2f));
			this._drift_entrance_area_off.renderer.material.SetColor("_TintColor", new Color(this._drift_entrance_area_off.renderer.material.GetColor("_TintColor").r, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor").g, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor").b, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor").a * 2f));
		}
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x0005DE40 File Offset: 0x0005C040
	public void OnCornerExit()
	{
		this._drift_exit_area.renderer.material.SetColor("_TintColor", new Color(this._drift_exit_area.renderer.material.GetColor("_TintColor").r, this._drift_exit_area.renderer.material.GetColor("_TintColor").g, this._drift_exit_area.renderer.material.GetColor("_TintColor").b, this._drift_exit_area.renderer.material.GetColor("_TintColor").a * 2f));
		this._drift_exit_area_off.renderer.material.SetColor("_TintColor", new Color(this._drift_exit_area_off.renderer.material.GetColor("_TintColor").r, this._drift_exit_area_off.renderer.material.GetColor("_TintColor").g, this._drift_exit_area_off.renderer.material.GetColor("_TintColor").b, this._drift_exit_area_off.renderer.material.GetColor("_TintColor").a * 2f));
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x0005DFAC File Offset: 0x0005C1AC
	public void EnterCornerPerfect()
	{
		this.EnterCornerFeedback(PlayerController.START_SHIFT_QUALITY.PERFECT);
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x0005DFB8 File Offset: 0x0005C1B8
	public void EnterCornerGreat()
	{
		this.EnterCornerFeedback(PlayerController.START_SHIFT_QUALITY.GREAT);
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x0005DFC4 File Offset: 0x0005C1C4
	public void EnterCornerGood()
	{
		this.EnterCornerFeedback(PlayerController.START_SHIFT_QUALITY.GOOD);
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x0005DFD0 File Offset: 0x0005C1D0
	public void EnterCornerPoor()
	{
		this.EnterCornerFeedback(PlayerController.START_SHIFT_QUALITY.LATE);
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x0005DFDC File Offset: 0x0005C1DC
	public void EnterCornerEarly()
	{
		this.EnterCornerFeedback(PlayerController.START_SHIFT_QUALITY.EARLY);
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x0005DFE8 File Offset: 0x0005C1E8
	public void EnterCornerFeedback(PlayerController.START_SHIFT_QUALITY quality)
	{
		Color color = Color.white;
		Color color2 = Color.white;
		switch (quality)
		{
		case PlayerController.START_SHIFT_QUALITY.EARLY:
		case PlayerController.START_SHIFT_QUALITY.GOOD:
			color = Tuning.Instance.DriftGoodColor;
			color2 = Tuning.Instance.DriftGoodGateColor;
			break;
		case PlayerController.START_SHIFT_QUALITY.GREAT:
			color = Tuning.Instance.DriftGreatColor;
			color2 = Tuning.Instance.DriftGreatGateColor;
			break;
		case PlayerController.START_SHIFT_QUALITY.PERFECT:
			color = Tuning.Instance.DriftPerfectColor;
			color2 = Tuning.Instance.DriftPerfectGateColor;
			break;
		case PlayerController.START_SHIFT_QUALITY.LATE:
			color = Tuning.Instance.DriftMissColor;
			color2 = Tuning.Instance.DriftMissGateColor;
			break;
		}
		this.FireParticles(quality);
		this._gate_line.renderer.material.SetColor("_TintColor", color2);
		this._drift_entrance_area.renderer.material.SetColor("_TintColor", color2);
		this._drift_entrance_area_off.renderer.material.SetColor("_TintColor", color2);
		this._gate_bg.renderer.material.color = new Color(color.r, color.g, color.b, 0.5f);
		if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			FadeRenderer.Do(this._driftCurve, this._driftCurve.renderer.material.GetColor("_TintColor"), color, 0.5f, 0f);
			FadeRenderer.Do(this._driftCurve2, this._driftCurve2.renderer.material.GetColor("_TintColor"), color, 0.5f, 0f);
		}
		else
		{
			FadeRenderer.Do(this._driftCurve, this._driftCurve.renderer.material.GetColor("_TintColor"), color, 0.5f, 0f);
		}
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x0005E1C0 File Offset: 0x0005C3C0
	public void FireParticles(PlayerController.START_SHIFT_QUALITY quality)
	{
		if (!this._particlesFired)
		{
			this._particlesFired = true;
			ParticleSystem component = Util.GetObjectExactMatch(base.gameObject, "Particles").GetComponent<ParticleSystem>();
			switch (quality)
			{
			case PlayerController.START_SHIFT_QUALITY.EARLY:
				component.startColor = Tuning.Instance.DriftGoodGateColor;
				break;
			case PlayerController.START_SHIFT_QUALITY.GOOD:
				component.startColor = Tuning.Instance.DriftGoodGateColor;
				break;
			case PlayerController.START_SHIFT_QUALITY.GREAT:
				component.startColor = Tuning.Instance.DriftGreatColor;
				break;
			case PlayerController.START_SHIFT_QUALITY.PERFECT:
				component.startColor = Tuning.Instance.DriftPerfectColor;
				break;
			case PlayerController.START_SHIFT_QUALITY.LATE:
				component.startColor = Tuning.Instance.DriftMissGateColor;
				break;
			}
			component.Play();
			NGUITools.SetActive(this._gate_sign, false);
		}
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x0005E294 File Offset: 0x0005C494
	public void ExitCornerSuccessfully()
	{
		this._drift_exit_area.renderer.material.SetColor("_TintColor", new Color(0f, 1f, 0f, 0.3529412f));
		this._drift_exit_area_off.renderer.material.SetColor("_TintColor", new Color(0f, 1f, 0f, 0.3529412f));
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x0005E308 File Offset: 0x0005C508
	public void FailCorner()
	{
		if (!this._failedCorner)
		{
			this._failedCorner = true;
			base.StartCoroutine("FailCornerCoroutine");
		}
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x0005E328 File Offset: 0x0005C528
	public void FailCornerEnd()
	{
		if (!this._failedCorner)
		{
			this._failedCorner = true;
			base.StartCoroutine("FailCornerEndCoroutine");
		}
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x0005E348 File Offset: 0x0005C548
	private IEnumerator FailCornerEndCoroutine()
	{
		if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			yield return new WaitForSeconds(1f);
			if (this._driftCurve != null && this._driftCurve2 != null)
			{
				FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
			}
		}
		else
		{
			FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			yield return new WaitForSeconds(0.5f);
			if (this._driftCurve != null)
			{
				FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
			}
		}
		yield break;
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x0005E364 File Offset: 0x0005C564
	private IEnumerator FailCornerCoroutine()
	{
		if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			FadeRenderer.Do(this._driftCurve, this._driftCurve.renderer.material.GetColor("_TintColor"), Color.red, 0.25f, 0f);
			FadeRenderer.Do(this._driftCurve2, this._driftCurve2.renderer.material.GetColor("_TintColor"), Color.red, 0.25f, 0f);
			FadeRenderer.Do(this._gate_line, this._gate_line.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_entrance_area, this._drift_entrance_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_entrance_area_off, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			yield return new WaitForSeconds(1f);
			if (this._driftCurve != null && this._driftCurve2 != null)
			{
				FadeRenderer.Do(this._driftCurve, this._driftCurve.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._driftCurve2, this._driftCurve2.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._gate_line, this._gate_line.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_entrance_area, this._drift_entrance_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_entrance_area_off, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
			}
		}
		else
		{
			FadeRenderer.Do(this._driftCurve, this._driftCurve.renderer.material.GetColor("_TintColor"), Color.red, 0.25f, 0f);
			FadeRenderer.Do(this._gate_line, this._gate_line.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_entrance_area, this._drift_entrance_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_entrance_area_off, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0.235294119f), 0.25f, 0f);
			yield return new WaitForSeconds(0.5f);
			if (this._driftCurve != null)
			{
				FadeRenderer.Do(this._driftCurve, this._driftCurve.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._gate_line, this._gate_line.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_entrance_area, this._drift_entrance_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_entrance_area_off, this._drift_entrance_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_exit_area, this._drift_exit_area.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
				FadeRenderer.Do(this._drift_exit_area_off, this._drift_exit_area_off.renderer.material.GetColor("_TintColor"), new Color(1f, 0f, 0f, 0f), 0.5f, 0f);
			}
		}
		yield break;
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x0005E380 File Offset: 0x0005C580
	public void Reset()
	{
		base.StopCoroutine("Blink");
		NGUITools.SetActive(this._gate_sign, true);
		foreach (MeshRenderer renderer in base.gameObject.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null)
			{
				if (renderer.material.HasProperty("_TintColor"))
				{
					renderer.material.SetColor("_TintColor", (Color)this._originalColors[renderer.gameObject]);
				}
				else if (renderer.material.HasProperty("Main Color"))
				{
					renderer.material.SetColor("Main Color", (Color)this._originalColors[renderer.gameObject]);
				}
			}
			if (renderer.name == "gate_bg")
			{
				renderer.material.color = new Color(0f, 0.23137255f, 0.274509817f, 0.7607843f);
			}
		}
		this._particlesFired = false;
		this._blink = false;
		this._failedCorner = false;
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x0005E4A0 File Offset: 0x0005C6A0
	private IEnumerator Blink()
	{
		this._blink = true;
		Color originalColorLine = new Color(0.435294122f, 0.494117647f, 0.494117647f, 0.8392157f);
		Color originalColorGlow = new Color(0.254901975f, 0.8745098f, 1f, 0.2f);
		Color fullColor = new Color(0.09803922f, 0.768627465f, 0.768627465f, 0.8392157f);
		while (this._blink)
		{
			foreach (MeshRenderer r in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r != null && r.name == "gate_line")
				{
					r.material.SetColor("_TintColor", fullColor);
				}
			}
			yield return new WaitForSeconds(0.15f);
			foreach (MeshRenderer r2 in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r2 != null && r2.name == "gate_line")
				{
					r2.material.SetColor("_TintColor", originalColorGlow);
				}
			}
			yield return new WaitForSeconds(0.15f);
		}
		yield break;
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x0005E4BC File Offset: 0x0005C6BC
	private float GetTurnRadius(bool isAI)
	{
		if (this._turnType == PlayerController.TURN_TYPE.L90)
		{
			if (this._trackPieceData.Radius == 45f)
			{
				if (isAI)
				{
					return Tuning.Instance.Left_45_AI_Radius;
				}
				return Tuning.Instance.Left_45_Player_Radius;
			}
			else if (this._trackPieceData.Radius == 66f)
			{
				if (isAI)
				{
					return Tuning.Instance.Left_66_AI_Radius;
				}
				return Tuning.Instance.Left_66_Player_Radius;
			}
		}
		else if (this._turnType == PlayerController.TURN_TYPE.R90)
		{
			if (this._trackPieceData.Radius == 45f)
			{
				if (isAI)
				{
					return Tuning.Instance.Right_45_AI_Radius;
				}
				return Tuning.Instance.Right_45_Player_Radius;
			}
			else if (this._trackPieceData.Radius == 66f)
			{
				if (isAI)
				{
					return Tuning.Instance.Right_66_AI_Radius;
				}
				return Tuning.Instance.Right_66_Player_Radius;
			}
		}
		else if (this._turnType == PlayerController.TURN_TYPE.R180)
		{
			if (isAI)
			{
				return Tuning.Instance.Right_180_AI_Radius;
			}
			return Tuning.Instance.Right_180_Player_Radius;
		}
		global::EB.Debug.LogError("Turn type is not valid for " + base.gameObject.name, new object[0]);
		return 0f;
	}

	// Token: 0x04000E6B RID: 3691
	public Transform _exitLocator;

	// Token: 0x04000E6C RID: 3692
	public PlayerController.TURN_TYPE _turnType;

	// Token: 0x04000E6D RID: 3693
	public float _playerWheelTurnAngle;

	// Token: 0x04000E6E RID: 3694
	public float _aiWheelTurnAngle;

	// Token: 0x04000E6F RID: 3695
	public GameObject _playerCarExitLocator;

	// Token: 0x04000E70 RID: 3696
	public GameObject _aiCarExitLocator;

	// Token: 0x04000E71 RID: 3697
	public GameObject _driftStartTrigger;

	// Token: 0x04000E72 RID: 3698
	private bool _isLastCorner;

	// Token: 0x04000E73 RID: 3699
	private TrackPieceData _trackPieceData;

	// Token: 0x04000E74 RID: 3700
	private CornerAnimationCurves _cornerCurves;

	// Token: 0x04000E75 RID: 3701
	private bool _blink;

	// Token: 0x04000E76 RID: 3702
	private bool _failedCorner;

	// Token: 0x04000E77 RID: 3703
	private GameObject _driftCurve;

	// Token: 0x04000E78 RID: 3704
	private GameObject _driftCurve2;

	// Token: 0x04000E79 RID: 3705
	private GameObject _driftEntrance;

	// Token: 0x04000E7A RID: 3706
	private GameObject _gate_line;

	// Token: 0x04000E7B RID: 3707
	private GameObject _drift_entrance_area;

	// Token: 0x04000E7C RID: 3708
	private GameObject _drift_entrance_area_off;

	// Token: 0x04000E7D RID: 3709
	private GameObject _driftExit;

	// Token: 0x04000E7E RID: 3710
	private GameObject _drift_exit_area;

	// Token: 0x04000E7F RID: 3711
	private GameObject _drift_exit_area_off;

	// Token: 0x04000E80 RID: 3712
	private GameObject _gate_sign;

	// Token: 0x04000E81 RID: 3713
	private GameObject _gate_bg;

	// Token: 0x04000E82 RID: 3714
	private GameObject _onDrifting;

	// Token: 0x04000E83 RID: 3715
	private GameObject _onDriftingAI;

	// Token: 0x04000E84 RID: 3716
	private Color off = new Color(0f, 0.7411765f, 1f, 0.2509804f);

	// Token: 0x04000E85 RID: 3717
	private bool _particlesFired;

	// Token: 0x04000E86 RID: 3718
	private Vector3 _onDriftingOrigLoc;

	// Token: 0x04000E87 RID: 3719
	private Vector3 _onDriftingAIOrigLoc;

	// Token: 0x04000E88 RID: 3720
	private GameObject playerCar;

	// Token: 0x04000E89 RID: 3721
	private Hashtable _originalColors = new Hashtable();

	// Token: 0x04000E8A RID: 3722
	private int _frameCountOfLastContactPlayer;

	// Token: 0x04000E8B RID: 3723
	private int _frameCountOfLastContactAI;
}
