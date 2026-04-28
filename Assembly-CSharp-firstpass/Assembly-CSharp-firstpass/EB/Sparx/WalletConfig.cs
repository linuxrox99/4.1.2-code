using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200019E RID: 414
	public class WalletConfig
	{
		// Token: 0x0400070A RID: 1802
		public WalletConfig.ReceiptPersistanceInterface ReceiptPersistance;

		// Token: 0x0400070B RID: 1803
		public WalletListener Listener = new DefaultWalletListener();

		// Token: 0x0400070C RID: 1804
		public string IAPPublicKey = string.Empty;

		// Token: 0x0200019F RID: 415
		public interface ReceiptPersistanceInterface
		{
			// Token: 0x06000C71 RID: 3185
			void AddPendingPurchaseReceipt(string receipt, string api);

			// Token: 0x06000C72 RID: 3186
			bool RemovePendingPurchaseReceipt(string receipt);

			// Token: 0x06000C73 RID: 3187
			Hashtable GetPendingPurchaseReceipts();
		}
	}
}
