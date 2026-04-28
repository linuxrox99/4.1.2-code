using System;
using System.Collections.Generic;
using EB.IAP.Internal;

namespace EB.IAP
{
	// Token: 0x020000C3 RID: 195
	public class Manager
	{
		// Token: 0x060005E3 RID: 1507 RVA: 0x0001E4AC File Offset: 0x0001C6AC
		public Manager(Config config)
		{
			this._provider = ProviderFactory.Create(config);
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001E4C0 File Offset: 0x0001C6C0
		public string ProviderName
		{
			get
			{
				return this._provider.Name;
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001E4D0 File Offset: 0x0001C6D0
		public void PurchaseItem(Item item)
		{
			this._provider.PurchaseItem(item);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001E4E0 File Offset: 0x0001C6E0
		public void Enumerate(List<Item> items)
		{
			this._provider.Enumerate(items);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001E4F0 File Offset: 0x0001C6F0
		public void Complete(Transaction t)
		{
			this._provider.Complete(t);
		}

		// Token: 0x0400039B RID: 923
		private Provider _provider;
	}
}
