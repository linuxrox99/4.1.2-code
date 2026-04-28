using System;
using System.Collections.Generic;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x020001FC RID: 508
	public class PBXDictionary : Dictionary<string, object>
	{
		// Token: 0x06000FDC RID: 4060 RVA: 0x0004165C File Offset: 0x0003F85C
		public PBXDictionary()
		{
			this.internalNewlines = true;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0004166C File Offset: 0x0003F86C
		public void Append(PBXDictionary dictionary)
		{
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				this.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000416DC File Offset: 0x0003F8DC
		public void Append<T>(PBXDictionary<T> dictionary) where T : PBXObject
		{
			foreach (KeyValuePair<string, T> keyValuePair in dictionary)
			{
				this.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x04000864 RID: 2148
		public bool internalNewlines;
	}
}
