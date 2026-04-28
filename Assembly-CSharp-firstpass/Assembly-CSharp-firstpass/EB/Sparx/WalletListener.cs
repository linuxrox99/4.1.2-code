using System;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000151 RID: 337
	public interface WalletListener
	{
		// Token: 0x060009C8 RID: 2504
		void OnBalanceUpdated(int balance);

		// Token: 0x060009C9 RID: 2505
		void OnCreditSuceeded(int id);

		// Token: 0x060009CA RID: 2506
		void OnDebitFailed(int id);

		// Token: 0x060009CB RID: 2507
		void OnDebitSuceeded(int id);

		// Token: 0x060009CC RID: 2508
		void OnOffersFetched();

		// Token: 0x060009CD RID: 2509
		void OnOfferPurchaseFailed(string error);

		// Token: 0x060009CE RID: 2510
		void OnOfferPurchaseSuceeded(Item item);

		// Token: 0x060009CF RID: 2511
		void OnOfferPurchaseCanceled();
	}
}
