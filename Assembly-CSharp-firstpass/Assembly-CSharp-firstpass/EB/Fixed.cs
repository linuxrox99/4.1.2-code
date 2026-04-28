using System;

namespace EB
{
	// Token: 0x0200006B RID: 107
	public static class Fixed
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x000128E0 File Offset: 0x00010AE0
		public static short ToFixed16(float value, int bits)
		{
			int num = 1 << bits;
			return (short)(value * (float)num);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000128FC File Offset: 0x00010AFC
		public static float FromFixed16(short value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00012918 File Offset: 0x00010B18
		public static byte ToFixed8(float value, int bits)
		{
			int num = 1 << bits;
			return (byte)(value * (float)num);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00012934 File Offset: 0x00010B34
		public static float FromFixed8(byte value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}
	}
}
