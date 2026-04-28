using System;
using System.Collections;

namespace EB
{
	// Token: 0x0200006E RID: 110
	internal class ByteArray
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x00012B30 File Offset: 0x00010D30
		public ByteArray()
		{
			this._bytes = new ArrayList(40960);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00012B48 File Offset: 0x00010D48
		public void writeByte(byte value)
		{
			this._bytes.Add(value);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012B5C File Offset: 0x00010D5C
		public byte[] GetAllBytes()
		{
			byte[] array = new byte[this._bytes.Count];
			for (int i = 0; i < this._bytes.Count; i++)
			{
				array[i] = (byte)this._bytes[i];
			}
			return array;
		}

		// Token: 0x04000209 RID: 521
		private ArrayList _bytes;
	}
}
