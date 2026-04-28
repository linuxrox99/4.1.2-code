using System;

namespace EB.Sequence
{
	// Token: 0x02000115 RID: 277
	public class PropertyAttribute : Attribute
	{
		// Token: 0x040004F2 RID: 1266
		public string Description = string.Empty;

		// Token: 0x040004F3 RID: 1267
		public Type MapTo;

		// Token: 0x040004F4 RID: 1268
		public string Hint = string.Empty;

		// Token: 0x040004F5 RID: 1269
		public bool NonEditable;
	}
}
