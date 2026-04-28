using System;
using System.IO;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002CB RID: 715
	public class BinaryReader : BinaryReader
	{
		// Token: 0x0600158A RID: 5514 RVA: 0x00064C68 File Offset: 0x00062E68
		public BinaryReader(Stream input)
			: base(input)
		{
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00064C74 File Offset: 0x00062E74
		public bool ReadBoolean(int skip = 3)
		{
			bool flag = base.ReadBoolean();
			if (skip > 0)
			{
				base.ReadBytes(skip);
			}
			return flag;
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x00064C98 File Offset: 0x00062E98
		public override bool ReadBoolean()
		{
			return this.ReadBoolean(3);
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00064CA4 File Offset: 0x00062EA4
		public ushort ReadUInt16(int skip = 2)
		{
			ushort num = base.ReadUInt16();
			if (skip > 0)
			{
				base.ReadBytes(skip);
			}
			return num;
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00064CC8 File Offset: 0x00062EC8
		public override ushort ReadUInt16()
		{
			return this.ReadUInt16(2);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00064CD4 File Offset: 0x00062ED4
		public char[] ReadID(int skip = 3)
		{
			char[] array = new char[5];
			array = base.ReadChars(5);
			if (skip > 0)
			{
				base.ReadBytes(skip);
			}
			return array;
		}

		// Token: 0x04000D72 RID: 3442
		public const int ID_DATA_SIZE = 5;
	}
}
