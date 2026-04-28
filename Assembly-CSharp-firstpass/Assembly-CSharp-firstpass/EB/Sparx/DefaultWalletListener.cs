using System;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x0200014A RID: 330
	public class DefaultWalletListener : WalletListener
	{
		// Token: 0x060009A5 RID: 2469 RVA: 0x0002DA4C File Offset: 0x0002BC4C
		public void OnBalanceUpdated(int balance)
		{
			Util.BroadcastMessage("OnBalanceUpdated", balance);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0002DA60 File Offset: 0x0002BC60
		public void OnCreditSuceeded(int id)
		{
			Util.BroadcastMessage("OnCreditSuceeded", id);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002DA74 File Offset: 0x0002BC74
		public void OnDebitFailed(int id)
		{
			Util.BroadcastMessage("OnDebitFailed", id);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002DA88 File Offset: 0x0002BC88
		public void OnDebitSuceeded(int id)
		{
			Util.BroadcastMessage("OnDebitSuceeded", id);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0002DA9C File Offset: 0x0002BC9C
		public void OnOffersFetched()
		{
			Util.BroadcastMessage("OnOffersFetched");
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0002DAA8 File Offset: 0x0002BCA8
		public void OnOfferPurchaseFailed(string error)
		{
			Util.BroadcastMessage("OnOfferPurchaseFailed", error);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0002DAB8 File Offset: 0x0002BCB8
		public void OnOfferPurchaseSuceeded(Item item)
		{
			Util.BroadcastMessage("OnOfferPurchaseSuceeded", item);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0002DAC8 File Offset: 0x0002BCC8
		public void OnOfferPurchaseCanceled()
		{
			Util.BroadcastMessage("OnOfferPurchaseCanceled");
		}
	}
}
