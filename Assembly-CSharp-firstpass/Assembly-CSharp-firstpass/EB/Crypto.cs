using System;

namespace EB
{
	// Token: 0x0200005E RID: 94
	public static class Crypto
	{
		// Token: 0x0600038B RID: 907 RVA: 0x000112F4 File Offset: 0x0000F4F4
		public static byte[] CreateKey(string str)
		{
			return Encoding.GetBytes(str);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000112FC File Offset: 0x0000F4FC
		public static byte[] RandomBytes(int length)
		{
			Random random = new Random(Time.Now);
			byte[] array = new byte[length];
			random.NextBytes(array);
			return array;
		}
	}
}
