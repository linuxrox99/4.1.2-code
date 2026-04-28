using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E1 RID: 737
	public struct AccelDecelModelUpdateParams
	{
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x00066344 File Offset: 0x00064544
		public static AccelDecelModelUpdateParams Default
		{
			get
			{
				return new AccelDecelModelUpdateParams
				{
					Load = 1f,
					Volume = 1f
				};
			}
		}

		// Token: 0x04000E09 RID: 3593
		public float Frequency;

		// Token: 0x04000E0A RID: 3594
		public float Time;

		// Token: 0x04000E0B RID: 3595
		public float Load;

		// Token: 0x04000E0C RID: 3596
		public float Volume;

		// Token: 0x04000E0D RID: 3597
		public bool DisableSmoothness;

		// Token: 0x04000E0E RID: 3598
		public bool PopsShouldPlay;
	}
}
