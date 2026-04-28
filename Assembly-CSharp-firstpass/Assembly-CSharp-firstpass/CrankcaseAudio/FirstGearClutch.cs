using System;

namespace CrankcaseAudio
{
	// Token: 0x020002EB RID: 747
	public class FirstGearClutch : IState
	{
		// Token: 0x06001609 RID: 5641 RVA: 0x000683E0 File Offset: 0x000665E0
		public FirstGearClutch(EngineSimulator sim)
		{
			this.mpSim = sim;
			this.meClutchState = FirstGearClutch.ClutchState.Rev;
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x00068418 File Offset: 0x00066618
		public void Init()
		{
			this.mClutchRPM.Init(this.mpSim.mSimulationOutputData.Rpm, this.mpSim.mEngineSimulationControlData.ClutchRPMSpike, this.mpSim.mEngineSimulationControlData.ClutchRPMSpikeDuration, Curve.eCurveType.CURVE_TYPE_S_CURVE);
			this.mClutchLoad.Init(this.mpSim.mSimulationOutputData.Load, 1f, this.mpSim.mEngineSimulationControlData.ClutchRPMSpikeDuration, Curve.eCurveType.CURVE_TYPE_LINEAR);
			this.meClutchState = FirstGearClutch.ClutchState.Rev;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x0006849C File Offset: 0x0006669C
		public void Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			FirstGearClutch.ClutchState clutchState = this.meClutchState;
			if (clutchState != FirstGearClutch.ClutchState.Rev)
			{
				if (clutchState == FirstGearClutch.ClutchState.Merge)
				{
					this.mpSim.mSimulationOutputData.Load = updateParams.Throttle;
					this.mpSim.mSimulationOutputData.Rpm = this.mClutchRPM.Update(deltaTime, updateParams.Rpm);
					if (this.mClutchRPM.IsFinished())
					{
						this.mpSim.ChangeState(this.mpSim.mStates.mDrivingState);
					}
				}
			}
			else
			{
				this.mpSim.mSimulationOutputData.Rpm = this.mClutchRPM.Update(deltaTime);
				this.mpSim.mSimulationOutputData.Load = this.mClutchLoad.Update(deltaTime);
				if (updateParams.Throttle < 0.2f)
				{
					this.meClutchState = FirstGearClutch.ClutchState.Merge;
					float num = (this.mpSim.mEngineSimulationControlData.ClutchRPMSpike - updateParams.Rpm) / this.mpSim.mEngineSimulationControlData.ClutchRPMSpike;
					float num2 = Utils.Lerp(0f, this.mpSim.mEngineSimulationControlData.ClutchRPMSpikeDuration, num);
					this.mClutchRPM.Init(this.mpSim.mSimulationOutputData.Rpm, updateParams.Rpm, num2, Curve.eCurveType.CURVE_TYPE_S_CURVE);
				}
				else if (this.mClutchRPM.IsFinished())
				{
					this.meClutchState = FirstGearClutch.ClutchState.Merge;
					this.mClutchRPM.Init(this.mpSim.mSimulationOutputData.Rpm, updateParams.Rpm, this.mpSim.mEngineSimulationControlData.ClutchRPMMergeTime, Curve.eCurveType.CURVE_TYPE_S_CURVE);
				}
			}
		}

		// Token: 0x04000E59 RID: 3673
		private EngineSimulator mpSim;

		// Token: 0x04000E5A RID: 3674
		private FirstGearClutch.ClutchState meClutchState;

		// Token: 0x04000E5B RID: 3675
		private Interpolation mClutchRPM = new Interpolation();

		// Token: 0x04000E5C RID: 3676
		private Interpolation mClutchLoad = new Interpolation();

		// Token: 0x020002EC RID: 748
		private enum ClutchState
		{
			// Token: 0x04000E5E RID: 3678
			Rev,
			// Token: 0x04000E5F RID: 3679
			Merge
		}
	}
}
