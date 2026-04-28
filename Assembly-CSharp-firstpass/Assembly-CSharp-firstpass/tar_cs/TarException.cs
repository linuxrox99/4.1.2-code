using System;

namespace tar_cs
{
	// Token: 0x0200030B RID: 779
	public class TarException : Exception
	{
		// Token: 0x06001680 RID: 5760 RVA: 0x0006A258 File Offset: 0x00068458
		public TarException(string message)
			: base(message)
		{
		}
	}
}
