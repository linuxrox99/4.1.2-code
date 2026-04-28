using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x02000325 RID: 805
	internal class SharedUtils
	{
		// Token: 0x06001775 RID: 6005 RVA: 0x00072C6C File Offset: 0x00070E6C
		public static int URShift(int number, int bits)
		{
			return (int)((uint)number >> bits);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x00072C74 File Offset: 0x00070E74
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x00072CC4 File Offset: 0x00070EC4
		internal static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x00072CD4 File Offset: 0x00070ED4
		internal static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
