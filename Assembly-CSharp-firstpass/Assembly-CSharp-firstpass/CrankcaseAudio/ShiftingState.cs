using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E9 RID: 745
	public class ShiftingState : IState
	{
		// Token: 0x06001606 RID: 5638 RVA: 0x00067D04 File Offset: 0x00065F04
		public ShiftingState(EngineSimulator sim)
		{
			this.mpSim = sim;
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x00067D60 File Offset: 0x00065F60
		public void Init(bool upShift)
		{
			if (upShift)
			{
				this.meShiftingState = ShiftingState.eShiftingState.eUpShiftingFall;
				float rpm = this.mpSim.mUpdateParams.Rpm;
				this.mShiftingRPM.Init(this.mpSim.mSimulationOutputData.Rpm, rpm, this.mpSim.mEngineSimulationControlData.UpShiftDuration, Curve.eCurveType.CURVE_TYPE_LINEAR);
				this.mShiftingLoad.Init(this.mpSim.mSimulationOutputData.Load, 0f, 0.1f, Curve.eCurveType.CURVE_TYPE_LINEAR);
				this.mShiftingVolume.Init(this.mpSim.mSimulationOutputData.VolumeScale, 1f, 0.1f, Curve.eCurveType.CURVE_TYPE_LINEAR);
				this.mShiftingVisualRPM.Init(this.mpSim.mSimulationOutputData.Rpm, rpm, this.mpSim.mEngineSimulationControlData.UpShiftDuration + this.mpSim.mEngineSimulationControlData.UpShiftAttackDuration, Curve.eCurveType.CURVE_TYPE_LINEAR);
				this.mpSim.mSimulationOutputData.DisableSmoothness = true;
			}
			else
			{
				this.meShiftingState = ShiftingState.eShiftingState.eDownShiftRiseRev;
				this.mShiftingRPM.Init(this.mpSim.mSimulationOutputData.Rpm, 1f, this.mpSim.mEngineSimulationControlData.DownShiftDuration / 2f, Curve.eCurveType.CURVE_TYPE_LINEAR);
				this.mShiftingLoad.Init(this.mpSim.mSimulationOutputData.Load, 1f, this.mpSim.mEngineSimulationControlData.DownShiftDuration / 2f, Curve.eCurveType.CURVE_TYPE_LINEAR);
				this.mShiftingVolume.Init(this.mpSim.mSimulationOutputData.VolumeScale, 1f, 0.1f, Curve.eCurveType.CURVE_TYPE_LINEAR);
			}
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x00067EF4 File Offset: 0x000660F4
		public void Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			switch (this.meShiftingState)
			{
			default:
				throw new Exception("Invalid State");
			case ShiftingState.eShiftingState.eUpShiftingFall:
				this.mpSim.mSimulationOutputData.Rpm = this.mShiftingRPM.Update(deltaTime);
				this.mpSim.mSimulationOutputData.Load = this.mShiftingLoad.Update(deltaTime);
				this.mpSim.mSimulationOutputData.VolumeScale = this.mShiftingVolume.Update(deltaTime);
				this.mpSim.mSimulationOutputData.VisualRPM = this.mShiftingVisualRPM.Update(deltaTime, updateParams.Rpm);
				if (this.mShiftingRPM.IsFinished())
				{
					this.meShiftingState = ShiftingState.eShiftingState.eUpShiftingAttack;
					float rpm = updateParams.Rpm;
					if (updateParams.Throttle <= 0.3f)
					{
						this.meShiftingState = ShiftingState.eShiftingState.eShiftingStateNone;
						this.mpSim.ChangeState(this.mpSim.mStates.mDrivingState);
						return;
					}
					float num = (1f - rpm) * this.mpSim.mEngineSimulationControlData.UpShiftAttackRPM + rpm;
					float upShiftAttackDuration = this.mpSim.mEngineSimulationControlData.UpShiftAttackDuration;
					this.mShiftingRPM.Init(num, rpm, upShiftAttackDuration, Curve.eCurveType.CURVE_TYPE_LINEAR);
					this.mShiftingLoad.Init(0f, this.mpSim.mSimulationOutputData.Load, this.mpSim.mEngineSimulationControlData.UpShiftAttackThrottleTime, Curve.eCurveType.CURVE_TYPE_LINEAR);
					this.mShiftingVolume.Init(this.mpSim.mEngineSimulationControlData.UpShiftAttackVolumeSpike, 1f, upShiftAttackDuration, Curve.eCurveType.CURVE_TYPE_LINEAR);
					this.mWobbleVol.Init(this.mpSim.mEngineSimulationControlData.UpShiftWobbleVolAmp, this.mpSim.mEngineSimulationControlData.UpShiftWobbleVolFreq, this.mpSim.mEngineSimulationControlData.UpShiftWobbleDuration, 0.8f, 1f);
					this.mWobblePitch.Init(this.mpSim.mEngineSimulationControlData.UpShiftWobblePitchAmp, this.mpSim.mEngineSimulationControlData.UpShiftWobblePitchFreq, this.mpSim.mEngineSimulationControlData.UpShiftWobbleDuration, 0f, 1f);
				}
				break;
			case ShiftingState.eShiftingState.eUpShiftingAttack:
				this.mpSim.mSimulationOutputData.Rpm = this.mShiftingRPM.Update(deltaTime, updateParams.Rpm);
				this.mpSim.mSimulationOutputData.Load = this.mShiftingLoad.Update(deltaTime, updateParams.Throttle);
				this.mpSim.mSimulationOutputData.VolumeScale = this.mShiftingVolume.Update(deltaTime);
				this.mpSim.mSimulationOutputData.VisualRPM = this.mShiftingVisualRPM.Update(deltaTime, updateParams.Rpm);
				if (this.mpSim.mEngineSimulationControlData.UpShiftWobbleEnabled)
				{
					EngineSimulator engineSimulator = this.mpSim;
					engineSimulator.mSimulationOutputData.Rpm = engineSimulator.mSimulationOutputData.Rpm * this.mWobblePitch.Update(deltaTime);
					EngineSimulator engineSimulator2 = this.mpSim;
					engineSimulator2.mSimulationOutputData.VolumeScale = engineSimulator2.mSimulationOutputData.VolumeScale * this.mWobbleVol.Update(deltaTime);
				}
				if (this.mShiftingRPM.IsFinished() && (!this.mpSim.mEngineSimulationControlData.UpShiftWobbleEnabled || this.mWobblePitch.IsFinished()))
				{
					this.mpSim.mSimulationOutputData.DisableSmoothness = false;
					this.meShiftingState = ShiftingState.eShiftingState.eShiftingStateNone;
					this.mpSim.ChangeState(this.mpSim.mStates.mDrivingState);
					return;
				}
				break;
			case ShiftingState.eShiftingState.eDownShiftRiseRev:
				this.mpSim.mSimulationOutputData.Rpm = this.mShiftingRPM.Update(deltaTime);
				this.mpSim.mSimulationOutputData.Load = this.mShiftingLoad.Update(deltaTime);
				this.mpSim.mSimulationOutputData.VolumeScale = this.mShiftingVolume.Update(deltaTime);
				if (this.mShiftingRPM.IsFinished())
				{
					this.meShiftingState = ShiftingState.eShiftingState.eDownShiftRiseRelease;
					float rpm2 = updateParams.Rpm;
					this.mShiftingRPM.Init(this.mpSim.mSimulationOutputData.Rpm, rpm2, this.mpSim.mEngineSimulationControlData.DownShiftDuration / 2f, Curve.eCurveType.CURVE_TYPE_LINEAR);
					this.mShiftingLoad.Init(this.mpSim.mSimulationOutputData.Load, updateParams.Throttle, this.mpSim.mEngineSimulationControlData.DownShiftDuration / 2f, Curve.eCurveType.CURVE_TYPE_LINEAR);
				}
				break;
			case ShiftingState.eShiftingState.eDownShiftRiseRelease:
				this.mpSim.mSimulationOutputData.Rpm = this.mShiftingRPM.Update(deltaTime);
				this.mpSim.mSimulationOutputData.Load = this.mShiftingLoad.Update(deltaTime);
				this.mpSim.mSimulationOutputData.VolumeScale = this.mShiftingVolume.Update(deltaTime);
				if (this.mShiftingRPM.IsFinished())
				{
					this.meShiftingState = ShiftingState.eShiftingState.eShiftingStateNone;
					this.mpSim.ChangeState(this.mpSim.mStates.mDrivingState);
					return;
				}
				break;
			}
		}

		// Token: 0x04000E4A RID: 3658
		private EngineSimulator mpSim;

		// Token: 0x04000E4B RID: 3659
		private ShiftingState.eShiftingState meShiftingState;

		// Token: 0x04000E4C RID: 3660
		private Interpolation mShiftingRPM = new Interpolation();

		// Token: 0x04000E4D RID: 3661
		private Interpolation mShiftingLoad = new Interpolation();

		// Token: 0x04000E4E RID: 3662
		private Interpolation mShiftingVolume = new Interpolation();

		// Token: 0x04000E4F RID: 3663
		private Interpolation mShiftingVisualRPM = new Interpolation();

		// Token: 0x04000E50 RID: 3664
		private Oscillation mWobbleVol = new Oscillation();

		// Token: 0x04000E51 RID: 3665
		private Oscillation mWobblePitch = new Oscillation();

		// Token: 0x020002EA RID: 746
		private enum eShiftingState
		{
			// Token: 0x04000E53 RID: 3667
			eShiftingStateNone,
			// Token: 0x04000E54 RID: 3668
			eUpShiftingFall,
			// Token: 0x04000E55 RID: 3669
			eUpShiftingAttack,
			// Token: 0x04000E56 RID: 3670
			eDownShiftRiseRev,
			// Token: 0x04000E57 RID: 3671
			eDownShiftRiseRelease,
			// Token: 0x04000E58 RID: 3672
			eShiftingState_Max
		}
	}
}
