using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001BD RID: 445
	public static class Nonce
	{
		// Token: 0x06000DDC RID: 3548 RVA: 0x0003A264 File Offset: 0x00038464
		public static string Generate()
		{
			Buffer buffer = new Buffer(12);
			buffer.WriteInt32BE(Time.Now);
			if (Nonce.device == 0)
			{
				Nonce.device = Hash.FNV32(Device.UniqueIdentifier);
			}
			buffer.WriteInt32BE(Nonce.device);
			if (Nonce.pid == 0)
			{
				Nonce.pid = (short)global::UnityEngine.Random.Range(1, 32767);
			}
			buffer.WriteInt16BE(Nonce.pid);
			Buffer buffer2 = buffer;
			short num = Nonce.inc;
			Nonce.inc = num + 1;
			buffer2.WriteInt16BE(num);
			return buffer.ToHexString().ToLower();
		}

		// Token: 0x040007B4 RID: 1972
		private static short inc;

		// Token: 0x040007B5 RID: 1973
		private static short pid;

		// Token: 0x040007B6 RID: 1974
		private static int device;
	}
}
