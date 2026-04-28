using System;

namespace CrankcaseAudio
{
	// Token: 0x02000304 RID: 772
	public struct MinMax
	{
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001653 RID: 5715 RVA: 0x00069B94 File Offset: 0x00067D94
		public static MinMax Default
		{
			get
			{
				return new MinMax
				{
					Max = 1f
				};
			}
		}

		// Token: 0x04000ECA RID: 3786
		public float Max;

		// Token: 0x04000ECB RID: 3787
		public float Min;
	}
}
