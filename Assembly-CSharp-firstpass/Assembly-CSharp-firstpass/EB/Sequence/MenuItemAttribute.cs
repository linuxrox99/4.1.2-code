using System;

namespace EB.Sequence
{
	// Token: 0x0200011A RID: 282
	public class MenuItemAttribute : Attribute
	{
		// Token: 0x040004FF RID: 1279
		public string Path = string.Empty;

		// Token: 0x04000500 RID: 1280
		public Type VariableType;
	}
}
