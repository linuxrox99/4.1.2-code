using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E2 RID: 738
	public struct MixRatios
	{
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x00066374 File Offset: 0x00064574
		public static MixRatios Default
		{
			get
			{
				return new MixRatios
				{
					IdlePitch = 1f
				};
			}
		}

		// Token: 0x04000E0F RID: 3599
		public float AccelRatio;

		// Token: 0x04000E10 RID: 3600
		public float FilteredAccelRatio;

		// Token: 0x04000E11 RID: 3601
		public float DecelRampRatio;

		// Token: 0x04000E12 RID: 3602
		public float IdleRatio;

		// Token: 0x04000E13 RID: 3603
		public float IdlePitch;
	}
}
