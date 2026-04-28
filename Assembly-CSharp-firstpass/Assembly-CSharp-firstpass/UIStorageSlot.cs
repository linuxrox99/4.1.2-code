using System;
using UnityEngine;

// Token: 0x0200021E RID: 542
[AddComponentMenu("NGUI/Examples/UI Storage Slot")]
public class UIStorageSlot : UIItemSlot
{
	// Token: 0x170002CC RID: 716
	// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00046604 File Offset: 0x00044804
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.storage != null)) ? null : this.storage.GetItem(this.slot);
		}
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x0004663C File Offset: 0x0004483C
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.storage != null)) ? item : this.storage.Replace(this.slot, item);
	}

	// Token: 0x040008EF RID: 2287
	public UIItemStorage storage;

	// Token: 0x040008F0 RID: 2288
	public int slot;
}
