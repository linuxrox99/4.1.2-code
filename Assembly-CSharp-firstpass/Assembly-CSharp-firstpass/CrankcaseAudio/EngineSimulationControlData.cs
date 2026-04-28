using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E4 RID: 740
	public class EngineSimulationControlData
	{
		// Token: 0x04000E2B RID: 3627
		public float UpShiftDuration = 0.2f;

		// Token: 0x04000E2C RID: 3628
		public float UpShiftAttackDuration = 0.05f;

		// Token: 0x04000E2D RID: 3629
		public float UpShiftAttackVolumeSpike = 1.5f;

		// Token: 0x04000E2E RID: 3630
		public float UpShiftAttackRPM = 0.25f;

		// Token: 0x04000E2F RID: 3631
		public float UpShiftAttackThrottleTime = 0.02f;

		// Token: 0x04000E30 RID: 3632
		public bool UpShiftWobbleEnabled = true;

		// Token: 0x04000E31 RID: 3633
		public float UpShiftWobblePitchFreq = 8f;

		// Token: 0x04000E32 RID: 3634
		public float UpShiftWobblePitchAmp;

		// Token: 0x04000E33 RID: 3635
		public float UpShiftWobbleVolFreq = 12f;

		// Token: 0x04000E34 RID: 3636
		public float UpShiftWobbleVolAmp;

		// Token: 0x04000E35 RID: 3637
		public float UpShiftWobbleDuration = 0.3f;

		// Token: 0x04000E36 RID: 3638
		public float DownShiftDuration = 0.3f;

		// Token: 0x04000E37 RID: 3639
		public float PopDuration = 0.7f;

		// Token: 0x04000E38 RID: 3640
		public float ClutchRPMSpike = 0.6f;

		// Token: 0x04000E39 RID: 3641
		public float ClutchRPMSpikeDuration = 0.5f;

		// Token: 0x04000E3A RID: 3642
		public float ClutchRPMMergeTime = 0.6f;
	}
}
