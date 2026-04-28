using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace EB
{
	// Token: 0x0200005C RID: 92
	public class Digest
	{
		// Token: 0x06000375 RID: 885 RVA: 0x00011138 File Offset: 0x0000F338
		public Digest(IDigest digest)
		{
			this._digest = digest;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00011148 File Offset: 0x0000F348
		public IDigest Implementation
		{
			get
			{
				return this._digest;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00011150 File Offset: 0x0000F350
		public int DigestSize
		{
			get
			{
				return this._digest.GetDigestSize();
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00011160 File Offset: 0x0000F360
		public Digest Reset()
		{
			this._digest.Reset();
			return this;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00011170 File Offset: 0x0000F370
		public Digest Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
			return this;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00011180 File Offset: 0x0000F380
		public Digest Update(byte[] data, int offset, int length)
		{
			this._digest.BlockUpdate(data, offset, length);
			return this;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00011194 File Offset: 0x0000F394
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000111BC File Offset: 0x0000F3BC
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000111CC File Offset: 0x0000F3CC
		public static Digest Sha1()
		{
			return new Digest(new Sha1Digest());
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000111D8 File Offset: 0x0000F3D8
		public static Digest MD5()
		{
			return new Digest(new MD5Digest());
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000111E4 File Offset: 0x0000F3E4
		public static Digest FNV32()
		{
			return new Digest(new FNV32_Digest());
		}

		// Token: 0x06000380 RID: 896 RVA: 0x000111F0 File Offset: 0x0000F3F0
		public static Digest FNV64()
		{
			return new Digest(new FNV64_Digest());
		}

		// Token: 0x040001EC RID: 492
		private IDigest _digest;
	}
}
