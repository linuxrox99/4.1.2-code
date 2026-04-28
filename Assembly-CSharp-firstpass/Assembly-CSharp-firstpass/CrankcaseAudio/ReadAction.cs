using System;

namespace CrankcaseAudio
{
	// Token: 0x020002FA RID: 762
	public struct ReadAction
	{
		// Token: 0x04000EA9 RID: 3753
		public float StartSample;

		// Token: 0x04000EAA RID: 3754
		public float EndSample;

		// Token: 0x04000EAB RID: 3755
		public float StartVolume;

		// Token: 0x04000EAC RID: 3756
		public float EndVolume;

		// Token: 0x04000EAD RID: 3757
		public int NumberToRead;

		// Token: 0x04000EAE RID: 3758
		public int BufferWriteIndex;

		// Token: 0x04000EAF RID: 3759
		public SamplePlayer pSamplePlayer;
	}
}
