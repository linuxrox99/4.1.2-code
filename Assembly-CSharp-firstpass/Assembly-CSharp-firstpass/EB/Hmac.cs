using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;

namespace EB
{
	// Token: 0x0200005D RID: 93
	public class Hmac
	{
		// Token: 0x06000381 RID: 897 RVA: 0x000111FC File Offset: 0x0000F3FC
		public Hmac(Digest digest, byte[] key)
		{
			this._digest = digest;
			this._key = new KeyParameter(key);
			this._mac = new HMac(this._digest.Implementation);
			this._mac.Init(this._key);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0001124C File Offset: 0x0000F44C
		public int DigestSize
		{
			get
			{
				return this._digest.DigestSize;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0001125C File Offset: 0x0000F45C
		public byte[] Key
		{
			get
			{
				return this._key.GetKey();
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0001126C File Offset: 0x0000F46C
		public void Reset()
		{
			this._mac.Reset();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001127C File Offset: 0x0000F47C
		public void Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0001128C File Offset: 0x0000F48C
		public void Update(byte[] data, int offset, int length)
		{
			this._mac.BlockUpdate(data, offset, length);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001129C File Offset: 0x0000F49C
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._mac.DoFinal(array, 0);
			return array;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000112C4 File Offset: 0x0000F4C4
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000112D4 File Offset: 0x0000F4D4
		public static Hmac Sha1(byte[] key)
		{
			return new Hmac(Digest.Sha1(), key);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000112E4 File Offset: 0x0000F4E4
		public static Hmac MD5(byte[] key)
		{
			return new Hmac(Digest.MD5(), key);
		}

		// Token: 0x040001ED RID: 493
		private KeyParameter _key;

		// Token: 0x040001EE RID: 494
		private Digest _digest;

		// Token: 0x040001EF RID: 495
		private IMac _mac;
	}
}
