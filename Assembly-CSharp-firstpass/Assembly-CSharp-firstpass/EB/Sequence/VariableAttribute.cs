using System;

namespace EB.Sequence
{
	// Token: 0x02000117 RID: 279
	public class VariableAttribute : Attribute
	{
		// Token: 0x040004FA RID: 1274
		public Type ExpectedType;

		// Token: 0x040004FB RID: 1275
		public Direction Direction;

		// Token: 0x040004FC RID: 1276
		public bool Show = true;
	}
}
