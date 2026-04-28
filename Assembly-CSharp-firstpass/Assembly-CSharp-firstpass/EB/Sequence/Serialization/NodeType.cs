using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000112 RID: 274
	[Serializable]
	public enum NodeType
	{
		// Token: 0x040004E3 RID: 1251
		None,
		// Token: 0x040004E4 RID: 1252
		Event,
		// Token: 0x040004E5 RID: 1253
		Action,
		// Token: 0x040004E6 RID: 1254
		Condition,
		// Token: 0x040004E7 RID: 1255
		Variable
	}
}
