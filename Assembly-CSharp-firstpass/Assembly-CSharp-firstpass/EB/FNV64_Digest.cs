using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200005A RID: 90
	public class FNV64_Digest : IDigest
	{
		// Token: 0x06000366 RID: 870 RVA: 0x00010FB0 File Offset: 0x0000F1B0
		public int GetDigestSize()
		{
			return 8;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00010FB4 File Offset: 0x0000F1B4
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00010FB8 File Offset: 0x0000F1B8
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_64;
			this._hash ^= (ulong)b;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00010FDC File Offset: 0x0000F1DC
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_64;
				this._hash ^= (ulong)input[i + inOff];
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00011020 File Offset: 0x0000F220
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0001104C File Offset: 0x0000F24C
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_64;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0001105C File Offset: 0x0000F25C
		public string AlgorithmName
		{
			get
			{
				return "FVN64";
			}
		}

		// Token: 0x040001EA RID: 490
		private ulong _hash = Hash.HASH_INIT_64;
	}
}
