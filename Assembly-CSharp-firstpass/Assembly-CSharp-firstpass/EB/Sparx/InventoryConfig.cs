using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200016B RID: 363
	public class InventoryConfig
	{
		// Token: 0x0400064A RID: 1610
		public InventoryListener Listener = new DefaultInventoryListener();

		// Token: 0x0400064B RID: 1611
		public bool Enabled = true;

		// Token: 0x0400064C RID: 1612
		public Hashtable StartingInventory = new Hashtable();
	}
}
