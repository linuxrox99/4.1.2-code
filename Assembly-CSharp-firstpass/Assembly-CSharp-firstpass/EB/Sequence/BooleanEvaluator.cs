using System;
using System.Collections.Generic;

namespace EB.Sequence
{
	// Token: 0x0200011B RID: 283
	public class BooleanEvaluator
	{
		// Token: 0x060007B7 RID: 1975 RVA: 0x00026954 File Offset: 0x00024B54
		public static bool Evaluate(string expression)
		{
			string text = expression.ToUpper().Replace("FALSE", "0").Replace("TRUE", "1");
			text = text.Replace("AND", "&&").Replace("OR", "||").Replace(" ", string.Empty);
			text = text.Replace("!0", "1");
			text = text.Replace("!1", "0");
			Dictionary<string, string> rules = BooleanEvaluator.GetRules();
			while (text.Length > 1)
			{
				bool flag = false;
				foreach (KeyValuePair<string, string> keyValuePair in rules)
				{
					if (text.Contains(keyValuePair.Key))
					{
						text = text.Replace(keyValuePair.Key, keyValuePair.Value);
						flag = true;
					}
					if (flag)
					{
						text = text.Replace("!(0)", "(1)");
						text = text.Replace("!(1)", "(0)");
					}
				}
				if (!flag)
				{
					break;
				}
			}
			if (text == "0")
			{
				return false;
			}
			if (text == "1")
			{
				return true;
			}
			throw new Exception("Couldn't evaluate expression: " + expression);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00026AD0 File Offset: 0x00024CD0
		private static Dictionary<string, string> GetRules()
		{
			return new Dictionary<string, string>
			{
				{ "(0)", "0" },
				{ "(1)", "1" },
				{ "0&&0", "0" },
				{ "0&&1", "0" },
				{ "1&&0", "0" },
				{ "1&&1", "1" },
				{ "0||0", "0" },
				{ "0||1", "1" },
				{ "1||0", "1" },
				{ "1||1", "1" }
			};
		}
	}
}
