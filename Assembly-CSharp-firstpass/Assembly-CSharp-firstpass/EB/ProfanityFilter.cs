using System;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x02000082 RID: 130
	public static class ProfanityFilter
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x000165FC File Offset: 0x000147FC
		public static void Init(string words)
		{
			foreach (string text in words.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
			{
				ProfanityFilter._naughtyList.Add(text);
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00016644 File Offset: 0x00014844
		public static bool IsOk(string text)
		{
			foreach (string text2 in ProfanityFilter._naughtyList)
			{
				string text3 = text2.Replace(" ", string.Empty);
				if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000166DC File Offset: 0x000148DC
		public static string Filter(string text)
		{
			string text2 = text;
			foreach (string text3 in ProfanityFilter._naughtyList)
			{
				string text4 = new string('*', text3.Length);
				int num;
				while ((num = text2.IndexOf(text3, StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					text2 = text2.Substring(0, num) + text4 + text2.Substring(num + text4.Length);
				}
			}
			return text2;
		}

		// Token: 0x04000297 RID: 663
		private static List<string> _naughtyList = new List<string>();
	}
}
