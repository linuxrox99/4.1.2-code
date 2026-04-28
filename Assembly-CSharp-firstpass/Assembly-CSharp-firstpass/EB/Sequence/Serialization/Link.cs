using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class Link
	{
		// Token: 0x040004CB RID: 1227
		public int outId;

		// Token: 0x040004CC RID: 1228
		public string outName = string.Empty;

		// Token: 0x040004CD RID: 1229
		public int inId;

		// Token: 0x040004CE RID: 1230
		public string inName = string.Empty;
	}
}
