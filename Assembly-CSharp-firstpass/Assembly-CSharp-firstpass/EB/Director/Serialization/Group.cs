using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class Group
	{
		// Token: 0x04000367 RID: 871
		public int id = -1;

		// Token: 0x04000368 RID: 872
		public string name = string.Empty;

		// Token: 0x04000369 RID: 873
		public string targetName = string.Empty;

		// Token: 0x0400036A RID: 874
		public GroupType type;

		// Token: 0x0400036B RID: 875
		public List<Track> tracks = new List<Track>();
	}
}
