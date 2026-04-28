using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200005B RID: 91
	public class FNV32_Digest : IDigest
	{
		// Token: 0x0600036E RID: 878 RVA: 0x00011078 File Offset: 0x0000F278
		public int GetDigestSize()
		{
			return 4;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0001107C File Offset: 0x0000F27C
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00011080 File Offset: 0x0000F280
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_32;
			this._hash ^= (uint)b;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x000110B0 File Offset: 0x0000F2B0
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_32;
				this._hash ^= (uint)input[i + inOff];
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000110F4 File Offset: 0x0000F2F4
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00011120 File Offset: 0x0000F320
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_32;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00011130 File Offset: 0x0000F330
		public string AlgorithmName
		{
			get
			{
				return "FVN32";
			}
		}

		// Token: 0x040001EB RID: 491
		private uint _hash = Hash.HASH_INIT_32;
	}
}
