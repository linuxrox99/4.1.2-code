using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000C2 RID: 194
	public class Transaction
	{
		// Token: 0x04000396 RID: 918
		public string transactionId = string.Empty;

		// Token: 0x04000397 RID: 919
		public string productId = string.Empty;

		// Token: 0x04000398 RID: 920
		public string payload = string.Empty;

		// Token: 0x04000399 RID: 921
		public string signature = string.Empty;

		// Token: 0x0400039A RID: 922
		public string platform = Device.MobilePlatform;
	}
}
