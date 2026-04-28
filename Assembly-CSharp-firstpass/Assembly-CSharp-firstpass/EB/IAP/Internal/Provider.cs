using System;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020000C9 RID: 201
	public interface Provider
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000613 RID: 1555
		string Name { get; }

		// Token: 0x06000614 RID: 1556
		void PurchaseItem(Item item);

		// Token: 0x06000615 RID: 1557
		void Enumerate(List<Item> items);

		// Token: 0x06000616 RID: 1558
		void Complete(Transaction transaction);
	}
}
