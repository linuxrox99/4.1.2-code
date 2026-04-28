using System;

namespace CrankcaseAudio
{
	// Token: 0x020002F9 RID: 761
	public struct SamplePlayerUpdateParameters
	{
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000694D0 File Offset: 0x000676D0
		public static SamplePlayerUpdateParameters Default
		{
			get
			{
				return new SamplePlayerUpdateParameters
				{
					Volume = 1f,
					DuckScale = 1f,
					Pitch = 1f
				};
			}
		}

		// Token: 0x04000EA6 RID: 3750
		public float Volume;

		// Token: 0x04000EA7 RID: 3751
		public float DuckScale;

		// Token: 0x04000EA8 RID: 3752
		public float Pitch;
	}
}
