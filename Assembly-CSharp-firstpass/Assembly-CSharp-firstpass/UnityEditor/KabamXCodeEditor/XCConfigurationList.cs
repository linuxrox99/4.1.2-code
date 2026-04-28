using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x0200020A RID: 522
	public class XCConfigurationList : PBXObject
	{
		// Token: 0x0600102B RID: 4139 RVA: 0x0004317C File Offset: 0x0004137C
		public XCConfigurationList(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
			this.internalNewlines = true;
		}
	}
}
