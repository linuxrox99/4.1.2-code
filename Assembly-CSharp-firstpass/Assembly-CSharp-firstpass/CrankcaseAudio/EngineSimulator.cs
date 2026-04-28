using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002EE RID: 750
	public class EngineSimulator
	{
		// Token: 0x0600160D RID: 5645 RVA: 0x00068674 File Offset: 0x00066874
		public EngineSimulator(AccelDecelModelFileHeader file)
		{
			this.File = file;
			this.mEngineSimulationControlData = file.mEngineSimulationControlData;
			this.mNextUpdateParams = default(EngineSimulationUpdateParams);
			this.mUpdateParams = default(EngineSimulationUpdateParams);
			this.mPreviousUpdateParams = default(EngineSimulationUpdateParams);
			this.Reset();
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x000686D8 File Offset: 0x000668D8
		public void ChangeState(IState state)
		{
			this.pCurrentState = state;
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x000686E4 File Offset: 0x000668E4
		private void Reset()
		{
			this.mStates = new States(this);
			this.PopShouldBePlaying = false;
			this.mElapsedTime = 0f;
			this.ChangeState(this.mStates.mDrivingState);
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x00068718 File Offset: 0x00066918
		public AccelDecelModelUpdateParams Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			this.mNextUpdateParams = updateParams;
			this.mElapsedTime += deltaTime;
			this.mPreviousUpdateParams = this.mUpdateParams;
			this.mUpdateParams = this.mNextUpdateParams;
			this.mSimulationOutputData.VisualRPM = this.mSimulationOutputData.Rpm;
			if (this.pCurrentState != null)
			{
				this.pCurrentState.Update(this.mUpdateParams, deltaTime);
			}
			AccelDecelModelUpdateParams @default = AccelDecelModelUpdateParams.Default;
			@default.Volume *= this.mSimulationOutputData.VolumeScale;
			@default.Volume *= this.mUpdateParams.Volume;
			@default.Load = this.mSimulationOutputData.Load;
			@default.DisableSmoothness = this.mSimulationOutputData.DisableSmoothness;
			float minFrequency = this.File.AccelRamp.MinFrequency;
			float maxFrequency = this.File.AccelRamp.MaxFrequency;
			@default.Frequency = (maxFrequency - minFrequency) * this.mSimulationOutputData.Rpm + minFrequency;
			return @default;
		}

		// Token: 0x04000E63 RID: 3683
		public EngineSimulationUpdateParams mNextUpdateParams;

		// Token: 0x04000E64 RID: 3684
		public EngineSimulationUpdateParams mUpdateParams;

		// Token: 0x04000E65 RID: 3685
		public EngineSimulationUpdateParams mPreviousUpdateParams;

		// Token: 0x04000E66 RID: 3686
		public SimulationOutputData mSimulationOutputData = SimulationOutputData.Default;

		// Token: 0x04000E67 RID: 3687
		public States mStates;

		// Token: 0x04000E68 RID: 3688
		public bool PopShouldBePlaying;

		// Token: 0x04000E69 RID: 3689
		public readonly EngineSimulationControlData mEngineSimulationControlData;

		// Token: 0x04000E6A RID: 3690
		public readonly AccelDecelModelFileHeader File;

		// Token: 0x04000E6B RID: 3691
		private float mElapsedTime;

		// Token: 0x04000E6C RID: 3692
		private IState pCurrentState;
	}
}
