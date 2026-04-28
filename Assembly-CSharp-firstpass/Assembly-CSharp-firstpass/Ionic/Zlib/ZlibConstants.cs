using System;

namespace Ionic.Zlib
{
	// Token: 0x0200032D RID: 813
	public static class ZlibConstants
	{
		// Token: 0x04001030 RID: 4144
		public const int WindowBitsMax = 15;

		// Token: 0x04001031 RID: 4145
		public const int WindowBitsDefault = 15;

		// Token: 0x04001032 RID: 4146
		public const int Z_OK = 0;

		// Token: 0x04001033 RID: 4147
		public const int Z_STREAM_END = 1;

		// Token: 0x04001034 RID: 4148
		public const int Z_NEED_DICT = 2;

		// Token: 0x04001035 RID: 4149
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04001036 RID: 4150
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04001037 RID: 4151
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04001038 RID: 4152
		public const int WorkingBufferSizeDefault = 16384;

		// Token: 0x04001039 RID: 4153
		public const int WorkingBufferSizeMin = 1024;
	}
}
