using System;

namespace tar_cs
{
	// Token: 0x02000308 RID: 776
	public interface IArchiveDataWriter
	{
		// Token: 0x06001661 RID: 5729
		int Write(byte[] buffer, int count);

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001662 RID: 5730
		bool CanWrite { get; }
	}
}
