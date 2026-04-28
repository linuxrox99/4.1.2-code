using System;
using System.Collections;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x0200007A RID: 122
	public class LocFile
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x00015004 File Offset: 0x00013204
		public LocFile()
		{
			this._strings = new Dictionary<string, string>();
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00015024 File Offset: 0x00013224
		public LocFile(Dictionary<string, string> values)
		{
			this._strings = values;
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00015040 File Offset: 0x00013240
		public LocFile(Dictionary<string, string> values, Dictionary<string, LocStatus> status)
		{
			this._strings = values;
			this._status = status;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00015058 File Offset: 0x00013258
		public string NextId(string prefix)
		{
			int num = 1;
			string text;
			for (;;)
			{
				text = string.Format("ID_{0}_{1}", prefix, num).ToUpper();
				if (!this._strings.ContainsKey(text))
				{
					break;
				}
				num++;
			}
			return text;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001509C File Offset: 0x0001329C
		public void Add(string id, string value)
		{
			this._strings[id] = value;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x000150AC File Offset: 0x000132AC
		public LocStatus GetStatus(string id)
		{
			LocStatus locStatus;
			if (this._status.TryGetValue(id, out locStatus))
			{
				return locStatus;
			}
			return LocStatus.Missing;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000150D0 File Offset: 0x000132D0
		public bool Get(string id, out string result)
		{
			if (!this._strings.TryGetValue(id, out result))
			{
				result = string.Empty;
				return false;
			}
			return true;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000150F0 File Offset: 0x000132F0
		public Hashtable Read(string data)
		{
			Hashtable hashtable = new Hashtable();
			data = data.Replace("\r\n", "\n");
			string[] array = data.Split(new char[] { '\n' });
			foreach (string text in array)
			{
				if (text.Length <= 0 || text[0] != '#')
				{
					int num = text.IndexOf(',');
					if (num > 0)
					{
						string text2 = text.Substring(0, num);
						string text3 = text.Substring(num + 1);
						if (text2.StartsWith("ID_"))
						{
							string[] array3 = text2.Split(new char[] { '|' });
							text2 = array3[0];
							if (array3.Length > 1)
							{
								this._status[text2] = (LocStatus)((int)Enum.Parse(typeof(LocStatus), array3[1], true));
							}
							else
							{
								this._status[text2] = LocStatus.Source;
							}
							text3 = text3.Replace("\\n", "\n").Replace("\\t", "\t");
							this.Add(text2, text3);
							hashtable[text2] = text3;
						}
					}
				}
			}
			return hashtable;
		}

		// Token: 0x0400027E RID: 638
		private Dictionary<string, string> _strings;

		// Token: 0x0400027F RID: 639
		private Dictionary<string, LocStatus> _status;
	}
}
