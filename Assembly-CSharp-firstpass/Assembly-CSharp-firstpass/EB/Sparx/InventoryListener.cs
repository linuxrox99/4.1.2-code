using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200014E RID: 334
	public interface InventoryListener
	{
		// Token: 0x060009BD RID: 2493
		void OnInventorySynced(int requestId);

		// Token: 0x060009BE RID: 2494
		void OnInventoryItemsAdded(int requestId, Hashtable items);

		// Token: 0x060009BF RID: 2495
		void OnInventoryPurchaseFailed(int requestId);
	}
}
