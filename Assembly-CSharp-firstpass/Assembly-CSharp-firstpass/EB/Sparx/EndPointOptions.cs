using System;

namespace EB.Sparx
{
	// Token: 0x020001B3 RID: 435
	public struct EndPointOptions
	{
		// Token: 0x0400077C RID: 1916
		public byte[] Key;

		// Token: 0x0400077D RID: 1917
		public string Protocol;

		// Token: 0x0400077E RID: 1918
		public bool KeepAlive;

		// Token: 0x0400077F RID: 1919
		public string KeepAliveUrl;

		// Token: 0x04000780 RID: 1920
		public int KeepAliveInterval;

		// Token: 0x04000781 RID: 1921
		public int ActivityTimeout;
	}
}
