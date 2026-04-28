using System;

namespace CrankcaseAudio
{
	// Token: 0x02000305 RID: 773
	public class SlopeData
	{
		// Token: 0x06001654 RID: 5716 RVA: 0x00069BB8 File Offset: 0x00067DB8
		public SlopeData(float MinX, float MinY, float MaxX, float MaxY)
		{
			this.Min[0] = MinX;
			this.Min[1] = MinY;
			this.Max[0] = MaxX;
			this.Max[1] = MaxY;
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00069C08 File Offset: 0x00067E08
		public SlopeData()
		{
			this.Min[0] = 0f;
			this.Min[1] = 0f;
			this.Max[0] = 0f;
			this.Max[1] = 0f;
		}

		// Token: 0x04000ECC RID: 3788
		public float[] Min = new float[2];

		// Token: 0x04000ECD RID: 3789
		public float[] Max = new float[2];
	}
}
