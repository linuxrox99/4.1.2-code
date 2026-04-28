using System;
using EB.IAP;

// Token: 0x02000245 RID: 581
public interface FastWalletListener
{
	// Token: 0x06000F91 RID: 3985
	void OnOffersFetched();

	// Token: 0x06000F92 RID: 3986
	void OnOfferPurchaseFailed(string error);

	// Token: 0x06000F93 RID: 3987
	void OnOfferPurchaseSucceeded(Item item);

	// Token: 0x06000F94 RID: 3988
	void OnOfferPurchaseCanceled();
}
