using System;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020000C6 RID: 198
	internal class DefaultProvider : Provider
	{
		// Token: 0x060005FD RID: 1533 RVA: 0x0001EDE8 File Offset: 0x0001CFE8
		private DefaultProvider(Config config)
		{
			this._config = config;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001EDF8 File Offset: 0x0001CFF8
		public static DefaultProvider Create(Config config)
		{
			return new DefaultProvider(config);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001EE00 File Offset: 0x0001D000
		public void PurchaseItem(Item item)
		{
			if (this._config.OnPurchaseFailed != null)
			{
				this._config.OnPurchaseFailed("Not supported");
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001EE28 File Offset: 0x0001D028
		public void Enumerate(List<Item> items)
		{
			foreach (Item item in items)
			{
				item.valid = true;
			}
			if (this._config.OnEnumerate != null)
			{
				this._config.OnEnumerate();
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001EEAC File Offset: 0x0001D0AC
		public void Complete(Transaction transaction)
		{
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		public string Name
		{
			get
			{
				return "googleapp";
			}
		}

		// Token: 0x040003A2 RID: 930
		private Config _config;
	}
}
