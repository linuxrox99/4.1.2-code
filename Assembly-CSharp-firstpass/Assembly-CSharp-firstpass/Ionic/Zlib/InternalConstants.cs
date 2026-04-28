using System;

namespace Ionic.Zlib
{
	// Token: 0x02000326 RID: 806
	internal static class InternalConstants
	{
		// Token: 0x04000FF1 RID: 4081
		internal static readonly int MAX_BITS = 15;

		// Token: 0x04000FF2 RID: 4082
		internal static readonly int BL_CODES = 19;

		// Token: 0x04000FF3 RID: 4083
		internal static readonly int D_CODES = 30;

		// Token: 0x04000FF4 RID: 4084
		internal static readonly int LITERALS = 256;

		// Token: 0x04000FF5 RID: 4085
		internal static readonly int LENGTH_CODES = 29;

		// Token: 0x04000FF6 RID: 4086
		internal static readonly int L_CODES = InternalConstants.LITERALS + 1 + InternalConstants.LENGTH_CODES;

		// Token: 0x04000FF7 RID: 4087
		internal static readonly int MAX_BL_BITS = 7;

		// Token: 0x04000FF8 RID: 4088
		internal static readonly int REP_3_6 = 16;

		// Token: 0x04000FF9 RID: 4089
		internal static readonly int REPZ_3_10 = 17;

		// Token: 0x04000FFA RID: 4090
		internal static readonly int REPZ_11_138 = 18;
	}
}
