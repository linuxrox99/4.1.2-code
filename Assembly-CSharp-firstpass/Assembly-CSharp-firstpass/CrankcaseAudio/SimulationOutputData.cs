using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E5 RID: 741
	public struct SimulationOutputData
	{
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x00067A88 File Offset: 0x00065C88
		public static SimulationOutputData Default
		{
			get
			{
				return new SimulationOutputData
				{
					VolumeScale = 1f
				};
			}
		}

		// Token: 0x04000E3B RID: 3643
		public float Rpm;

		// Token: 0x04000E3C RID: 3644
		public float Load;

		// Token: 0x04000E3D RID: 3645
		public float VolumeScale;

		// Token: 0x04000E3E RID: 3646
		public bool DisableSmoothness;

		// Token: 0x04000E3F RID: 3647
		public float VisualRPM;
	}
}
