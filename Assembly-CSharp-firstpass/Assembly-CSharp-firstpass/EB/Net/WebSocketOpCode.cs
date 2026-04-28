using System;

namespace EB.Net
{
	// Token: 0x020000D8 RID: 216
	public enum WebSocketOpCode
	{
		// Token: 0x04000404 RID: 1028
		Continuation,
		// Token: 0x04000405 RID: 1029
		Text,
		// Token: 0x04000406 RID: 1030
		Binary,
		// Token: 0x04000407 RID: 1031
		Close = 8,
		// Token: 0x04000408 RID: 1032
		Ping,
		// Token: 0x04000409 RID: 1033
		Pong,
		// Token: 0x0400040A RID: 1034
		Control = 8
	}
}
