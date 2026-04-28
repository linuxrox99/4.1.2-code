using System;
using UnityEngine;

// Token: 0x0200021B RID: 539
[AddComponentMenu("NGUI/Examples/UI Equipment Slot")]
public class UIEquipmentSlot : UIItemSlot
{
	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x060010C2 RID: 4290 RVA: 0x00045EFC File Offset: 0x000440FC
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.equipment != null)) ? null : this.equipment.GetItem(this.slot);
		}
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x00045F34 File Offset: 0x00044134
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.equipment != null)) ? item : this.equipment.Replace(this.slot, item);
	}

	// Token: 0x040008DC RID: 2268
	public InvEquipment equipment;

	// Token: 0x040008DD RID: 2269
	public InvBaseItem.Slot slot;
}
