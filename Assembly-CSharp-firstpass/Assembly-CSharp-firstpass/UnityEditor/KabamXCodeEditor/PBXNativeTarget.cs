using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000203 RID: 515
	public class PBXNativeTarget : PBXObject
	{
		// Token: 0x06001000 RID: 4096 RVA: 0x000421B8 File Offset: 0x000403B8
		public PBXNativeTarget()
		{
			this.internalNewlines = true;
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x000421C8 File Offset: 0x000403C8
		public PBXNativeTarget(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
			this.internalNewlines = true;
		}
	}
}
