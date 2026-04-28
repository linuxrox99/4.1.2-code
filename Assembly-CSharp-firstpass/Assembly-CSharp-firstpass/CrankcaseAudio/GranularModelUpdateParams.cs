using System;

namespace CrankcaseAudio
{
	// Token: 0x020002EF RID: 751
	public struct GranularModelUpdateParams
	{
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x0006881C File Offset: 0x00066A1C
		public static GranularModelUpdateParams Default
		{
			get
			{
				return new GranularModelUpdateParams
				{
					Load = 1f,
					Volume = 1f
				};
			}
		}

		// Token: 0x04000E6D RID: 3693
		public float Frequency;

		// Token: 0x04000E6E RID: 3694
		public float Time;

		// Token: 0x04000E6F RID: 3695
		public float Load;

		// Token: 0x04000E70 RID: 3696
		public float Volume;

		// Token: 0x04000E71 RID: 3697
		public bool DisableSmoothness;
	}
}
