using System;

namespace EB
{
	// Token: 0x02000090 RID: 144
	public static class StringUtil
	{
		// Token: 0x060004BA RID: 1210 RVA: 0x0001800C File Offset: 0x0001620C
		public static string Possesive(string value)
		{
			if (value.EndsWith("s") || value.EndsWith("S"))
			{
				return value + "'";
			}
			return value + "'s";
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00018050 File Offset: 0x00016250
		public static string SafeKey(string src)
		{
			src = src.ToLower();
			int i = 0;
			while (i < src.Length)
			{
				if (Array.IndexOf<char>(StringUtil.valid, src[i]) < 0)
				{
					src = src.Remove(i, 1);
				}
				else
				{
					i++;
				}
			}
			return src;
		}

		// Token: 0x040002AB RID: 683
		private static char[] valid = "abcdefghijklmnopqrstuvwxyz0123456789/_".ToCharArray();
	}
}
