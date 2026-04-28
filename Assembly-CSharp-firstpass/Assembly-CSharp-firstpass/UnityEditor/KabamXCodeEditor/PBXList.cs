using System;
using System.Collections;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000201 RID: 513
	public class PBXList : ArrayList
	{
		// Token: 0x06000FF3 RID: 4083 RVA: 0x00041FB0 File Offset: 0x000401B0
		public PBXList()
		{
			this.internalNewlines = true;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00041FC0 File Offset: 0x000401C0
		public PBXList(object firstValue)
		{
			this.Add(firstValue);
			this.internalNewlines = true;
		}

		// Token: 0x0400087A RID: 2170
		public bool internalNewlines;
	}
}
