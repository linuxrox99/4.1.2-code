using System;

namespace EB
{
	// Token: 0x0200006D RID: 109
	public static class Hash
	{
		// Token: 0x060003E0 RID: 992 RVA: 0x00012A8C File Offset: 0x00010C8C
		public static long FNV64(byte[] data, long init)
		{
			ulong num = (ulong)init;
			foreach (byte b in data)
			{
				num *= Hash.HASH_PRIME_64;
				num ^= (ulong)b;
			}
			return (long)num;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00012AC4 File Offset: 0x00010CC4
		public static int StringHash(string data)
		{
			return Hash.FNV32(data);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00012ACC File Offset: 0x00010CCC
		public static int FNV32(string data)
		{
			return Hash.FNV32(data, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00012ADC File Offset: 0x00010CDC
		public static int FNV32(string data, int init)
		{
			return Hash.FNV32(Encoding.GetBytes(data), init);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00012AEC File Offset: 0x00010CEC
		public static int FNV32(byte[] data, int init)
		{
			return Hash.FNV32(data, 0, data.Length, init);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012AFC File Offset: 0x00010CFC
		public static int FNV32(byte[] data, int offset, int count, int init)
		{
			uint num = (uint)init;
			for (int i = 0; i < count; i++)
			{
				num *= Hash.HASH_PRIME_32;
				num ^= (uint)data[i + offset];
			}
			return (int)num;
		}

		// Token: 0x04000205 RID: 517
		public static ulong HASH_PRIME_64 = 1099511628211UL;

		// Token: 0x04000206 RID: 518
		public static ulong HASH_INIT_64 = 14695981039346656037UL;

		// Token: 0x04000207 RID: 519
		public static uint HASH_PRIME_32 = 16777619U;

		// Token: 0x04000208 RID: 520
		public static uint HASH_INIT_32 = 2166136261U;
	}
}
