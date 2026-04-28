using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000148 RID: 328
	public class DefaultInventoryListener : InventoryListener
	{
		// Token: 0x06000997 RID: 2455 RVA: 0x0002D950 File Offset: 0x0002BB50
		public void OnInventorySynced(int requestId)
		{
			Util.BroadcastMessage("OnInventorySynced");
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0002D95C File Offset: 0x0002BB5C
		public void OnInventoryItemsAdded(int requestId, Hashtable items)
		{
			Util.BroadcastMessage("OnInventoryItemsAdded", items);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0002D96C File Offset: 0x0002BB6C
		public void OnInventoryPurchaseFailed(int requestId)
		{
			Util.BroadcastMessage("OnInventoryPurchaseFailed");
		}
	}
}
