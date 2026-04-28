using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000BF RID: 191
	public class Config
	{
		// Token: 0x04000379 RID: 889
		public string PublicKey = string.Empty;

		// Token: 0x0400037A RID: 890
		public Action<Transaction> Verify;

		// Token: 0x0400037B RID: 891
		public Action OnEnumerate;

		// Token: 0x0400037C RID: 892
		public Action<string> OnPurchaseFailed;

		// Token: 0x0400037D RID: 893
		public Action OnPurchaseCanceled;

		// Token: 0x0400037E RID: 894
		public WalletConfig.ReceiptPersistanceInterface ReceiptPersistance;

		// Token: 0x0400037F RID: 895
		public Action<Transaction> OnCompleted;
	}
}
