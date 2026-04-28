using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E8 RID: 744
	public class DrivingState : IState
	{
		// Token: 0x06001603 RID: 5635 RVA: 0x00067AD8 File Offset: 0x00065CD8
		public DrivingState(EngineSimulator sim)
		{
			this.mpSim = sim;
			this.mbIdling = true;
			this.mThrottleOffElapsed = 1f;
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00067AFC File Offset: 0x00065CFC
		public void Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			bool flag = false;
			if (!this.GetShiftState(ref flag))
			{
				Clamp.Restrict(ref this.mpSim.mSimulationOutputData.Load, updateParams.Throttle, 0.25f, -0.25f);
				this.mpSim.mSimulationOutputData.VolumeScale = 1f;
				this.mpSim.mSimulationOutputData.Rpm = updateParams.Rpm;
				this.mpSim.PopShouldBePlaying = false;
				if (updateParams.Throttle < 0.3f)
				{
					this.mThrottleOffElapsed += deltaTime;
					if (this.mThrottleOffElapsed < this.mpSim.mEngineSimulationControlData.PopDuration)
					{
						this.mpSim.PopShouldBePlaying = true;
					}
				}
				else
				{
					this.mThrottleOffElapsed = 0f;
				}
				if (this.mpSim.mUpdateParams.Rpm < 0.05f && this.mThrottleOffElapsed >= 1f)
				{
					this.mIdleElapsed += deltaTime;
					this.mbIdling = true;
				}
				else
				{
					if (this.mbIdling && updateParams.Throttle > 0.3f)
					{
						this.mpSim.mStates.mGearClutchState.Init();
						this.mpSim.ChangeState(this.mpSim.mStates.mGearClutchState);
					}
					this.mbIdling = false;
					this.mIdleElapsed = 0f;
				}
				return;
			}
			this.mpSim.mStates.mShiftingState.Init(flag);
			this.mpSim.ChangeState(this.mpSim.mStates.mShiftingState);
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x00067CA0 File Offset: 0x00065EA0
		private bool GetShiftState(ref bool upShift)
		{
			if (this.mpSim.mUpdateParams.Gear > this.mpSim.mPreviousUpdateParams.Gear)
			{
				upShift = true;
				return true;
			}
			if (this.mpSim.mUpdateParams.Gear < this.mpSim.mPreviousUpdateParams.Gear)
			{
				upShift = false;
				return true;
			}
			return false;
		}

		// Token: 0x04000E45 RID: 3653
		private const float MAX_THROTTLE_PER_FRAME = 0.25f;

		// Token: 0x04000E46 RID: 3654
		private EngineSimulator mpSim;

		// Token: 0x04000E47 RID: 3655
		private float mThrottleOffElapsed;

		// Token: 0x04000E48 RID: 3656
		private float mIdleElapsed;

		// Token: 0x04000E49 RID: 3657
		private bool mbIdling;
	}
}
