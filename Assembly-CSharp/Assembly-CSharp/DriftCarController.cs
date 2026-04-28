using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000198 RID: 408
public class DriftCarController : MonoBehaviour
{
	// Token: 0x060008B2 RID: 2226 RVA: 0x000349D0 File Offset: 0x00032BD0
	public void Start()
	{
		this.playerController = base.transform.root.GetComponentInChildren<PlayerController>();
		this.carEngine = base.transform.root.GetComponentInChildren<CarEngine>();
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x00034A0C File Offset: 0x00032C0C
	public void Update()
	{
		this.UpdateCarOrientation(this.playerController.DriftTotalTurnProgress, this.playerController.DriftYawCurve, this.playerController.DriftWheelCurve, ref this.playerController._timeSinceDriftCorrectionCompletion);
		if (this.playerController.DriftState == PlayerController.DRIFT_STATE.EXITING_HIGHLIGHTED_ZONE && this.playerController.IsAI)
		{
			this.UpdateDriftApproach();
		}
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x00034A74 File Offset: 0x00032C74
	public void UpdateDriftApproach()
	{
		if (this.playerController.DriftState == PlayerController.DRIFT_STATE.DRIFTING || this.playerController.FinishTime != 0f || !this.carEngine.EngineOn)
		{
			return;
		}
		float num = this.playerController.DriftValue;
		float num2 = 1f;
		if (this.playerController.TurnType == PlayerController.TURN_TYPE.L90)
		{
			num2 = -1f;
		}
		num = 1f;
		this.carEngine.YawExaggerationAmount = num2 * 20f * num;
		this.carEngine.RollExaggerationAmount = this.carEngine.YawExaggerationAmount / 20f * 2f + 0.5f;
		this.carEngine.FrontWheelExaggerationAmount = Mathf.Lerp(this.carEngine.FrontWheelExaggerationAmount, -this.carEngine.YawExaggerationAmount, global::UnityEngine.Time.deltaTime * 5f);
		if (this.playerController.DriftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			this.ApplyEBrake();
		}
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x00034B6C File Offset: 0x00032D6C
	private void ApplyYawExaggeration(float maxTurnAmount, float wheelTurnAmount)
	{
		if (!this.carEngine.EngineOn)
		{
			return;
		}
		this.playerController.DriftValue = 1f;
		float num = 0.2f * maxTurnAmount + maxTurnAmount * 0.8f * this.playerController.DriftValue;
		if (this.playerController.TurnType != PlayerController.TURN_TYPE.L90)
		{
			wheelTurnAmount *= -1f;
		}
		else
		{
			num *= -1f;
		}
		if (this.playerController.CurrentDriftEntryPercent == 0f && !this.playerController.IsAI)
		{
			num = 0f;
			wheelTurnAmount = 0f;
		}
		this.carEngine.YawExaggerationAmount = num;
		this.carEngine.RollExaggerationAmount = this.carEngine.YawExaggerationAmount / 20f * 2f + 0.5f;
		this.carEngine.FrontWheelExaggerationAmount = Mathf.Lerp(this.carEngine.FrontWheelExaggerationAmount, wheelTurnAmount, global::UnityEngine.Time.deltaTime * 10f);
		this.ApplyEBrake();
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x00034C70 File Offset: 0x00032E70
	private void UpdateCarOrientation(float driftTotalTurnProgress, AnimationCurve driftYawCurve, AnimationCurve driftWheelCurve, ref float timeSinceDriftCorrectionCompletion)
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("carEngine is null!", new object[0]);
			return;
		}
		if (this.playerController == null)
		{
			global::EB.Debug.LogError("playerController is null!", new object[0]);
			return;
		}
		if (!this.carEngine.EngineOn)
		{
			return;
		}
		if (this.playerController.DriftState == PlayerController.DRIFT_STATE.DRIFTING && this.playerController.FinishTime == 0f)
		{
			if (driftTotalTurnProgress < 100f)
			{
				this.ApplyYawExaggeration(driftYawCurve.Evaluate(driftTotalTurnProgress), driftWheelCurve.Evaluate(driftTotalTurnProgress));
				this.playerController.DriftTimeSinceCompletion = 100f;
			}
			else
			{
				this.playerController.DriftTimeSinceCompletion += global::UnityEngine.Time.deltaTime * 15f;
				this.carEngine.SetupCatchupTranslationMultiplier(1f);
			}
			if (driftTotalTurnProgress >= 100f && this.playerController.DriftTimeSinceCompletion < Tuning.Instance.DriftTimeSinceCompletionStage1)
			{
				this.ApplyYawExaggeration(driftYawCurve.Evaluate(this.playerController.DriftTimeSinceCompletion), driftWheelCurve.Evaluate(this.playerController.DriftTimeSinceCompletion));
			}
			else if (driftTotalTurnProgress >= 100f && this.playerController.DriftTimeSinceCompletion > Tuning.Instance.DriftTimeSinceCompletionStage2)
			{
				if (!this.playerController.IsAI)
				{
					global::EB.Sequence.Component.Activate(this.carEngine.gameObject, "OnDriftExit", typeof(SequenceEvent_GameEvent));
				}
				this.playerController.DriftTimeSinceCompletion = 0f;
				this.carEngine.ResetStartingTurnAngle();
				this.carEngine.IsDrifting = false;
				this.playerController.DriftState = PlayerController.DRIFT_STATE.NONE;
				this.carEngine.gameObject.GetComponent<CarController>().ForceSmokeOn = false;
				this.carEngine.gameObject.GetComponent<CarController>().ForceTireSkidOn = false;
				this.carEngine.FrontWheelExaggerationAmount = 0f;
				this.carEngine.ApplyEBrake(false, 1f);
				this.carEngine.ForceToggleNeutral(false);
			}
		}
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x00034E8C File Offset: 0x0003308C
	private void ApplyEBrake()
	{
		if (!this.carEngine.EngineOn)
		{
			return;
		}
		if (this.playerController.FinishTime != 0f)
		{
			return;
		}
		if (this.carEngine.Speed < Tuning.Instance.DriftRequiredMinSpeed || this.playerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			this.carEngine.ApplyEBrake(false, 1f);
			return;
		}
		if (this.playerController.DriftTotalTurnProgress < this.playerController.GetDriftMissCornerPercentToBrake())
		{
			float num = Mathf.Clamp(this.carEngine.Speed - Tuning.Instance.DriftRequiredMinSpeed, 1E-05f, 200f) * Tuning.Instance.DriftEBrakeMultiplierSpeedFactor;
			float num2;
			if (this.playerController.CurrentDriftEntryPercent > 87.5f)
			{
				num2 = num * this.playerController.GetDriftMultiplier(PlayerController.DRIFT_TYPE.PERFECT);
			}
			else
			{
				num2 = num * this.playerController.GetDriftMultiplier(PlayerController.DRIFT_TYPE.GOOD);
			}
			this.carEngine.ApplyEBrake(true, num2 - num2 * this.carEngine.CarBrake.DriftEBrakeDecPercentage);
			this.carEngine.AutoShift = true;
			return;
		}
		if (this.carEngine.AutoShift && this.playerController.CurrentDriftEntryPercent == 0f)
		{
			if (!this.playerController.IsAI)
			{
				global::EB.Sequence.Component.Activate(null, "OnDriftCameraExit", typeof(SequenceEvent_GameEvent));
				if (this.playerController.TurnType == PlayerController.TURN_TYPE.R180 || this.playerController.TurnType == PlayerController.TURN_TYPE.R90)
				{
					global::EB.Sequence.Component.Activate(null, "OnDriftRightExit", typeof(SequenceEvent_GameEvent));
				}
				else if (this.playerController.TurnType == PlayerController.TURN_TYPE.L90)
				{
					global::EB.Sequence.Component.Activate(null, "OnDriftLeftExit", typeof(SequenceEvent_GameEvent));
				}
			}
			this.ResetDriftState();
			return;
		}
		this.carEngine.ApplyEBrake(false, 1f);
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x00035078 File Offset: 0x00033278
	public void ResetDriftState()
	{
		this.carEngine.ForceToggleNeutral(false);
		this.carEngine.gameObject.GetComponent<CarController>().ForceSmokeOn = false;
		this.carEngine.gameObject.GetComponent<CarController>().ForceTireSkidOn = false;
		this.carEngine.FrontWheelExaggerationAmount = 0f;
		this.carEngine.ApplyEBrake(false, 1f);
		this.playerController.DriftState = PlayerController.DRIFT_STATE.NONE;
	}

	// Token: 0x04000865 RID: 2149
	public const float MIN_DRIFT_ANGLE = 0f;

	// Token: 0x04000866 RID: 2150
	public const float MAX_DRIFT_ANGLE = 20f;

	// Token: 0x04000867 RID: 2151
	public const float MIN_DRIFT_CURVE_PERCENT = 0.2f;

	// Token: 0x04000868 RID: 2152
	public const float MIN_ROLL_RATIO = 0f;

	// Token: 0x04000869 RID: 2153
	public const float MAX_ROLL_RATIO = 2f;

	// Token: 0x0400086A RID: 2154
	public const float DRIFT_DAMPING_PERCENTAGE = 0.1f;

	// Token: 0x0400086B RID: 2155
	private const float _totalDriftAngle = 20f;

	// Token: 0x0400086C RID: 2156
	private const float _totalRollRatio = 2f;

	// Token: 0x0400086D RID: 2157
	private PlayerController playerController;

	// Token: 0x0400086E RID: 2158
	private CarEngine carEngine;
}
