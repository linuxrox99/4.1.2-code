using System;

namespace EB.Net
{
	// Token: 0x020000CB RID: 203
	public enum NetworkFailure
	{
		// Token: 0x040003A8 RID: 936
		None,
		// Token: 0x040003A9 RID: 937
		Unknown = -1,
		// Token: 0x040003AA RID: 938
		BadUrl = -1000,
		// Token: 0x040003AB RID: 939
		TimedOut = -1001,
		// Token: 0x040003AC RID: 940
		CannotConnectToHost = -1004,
		// Token: 0x040003AD RID: 941
		DNSLookupFailed = -1006,
		// Token: 0x040003AE RID: 942
		BadServerResponse = -1011,
		// Token: 0x040003AF RID: 943
		SecureConnectionFailed = -1200
	}
}
