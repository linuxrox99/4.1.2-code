using System;
using EB;
using UnityEngine;

// Token: 0x02000223 RID: 547
[AddComponentMenu("NGUI/Examples/Equipment")]
public class InvEquipment : MonoBehaviour
{
	// Token: 0x170002CE RID: 718
	// (get) Token: 0x060010E3 RID: 4323 RVA: 0x00046964 File Offset: 0x00044B64
	public InvGameItem[] equippedItems
	{
		get
		{
			return this.mItems;
		}
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0004696C File Offset: 0x00044B6C
	public InvGameItem Replace(InvBaseItem.Slot slot, InvGameItem item)
	{
		InvBaseItem invBaseItem = ((item == null) ? null : item.baseItem);
		if (slot == InvBaseItem.Slot.None)
		{
			if (item != null)
			{
				global::EB.Debug.LogWarning("Can't equip \"" + item.name + "\" because it doesn't specify an item slot", new object[0]);
			}
			return item;
		}
		if (invBaseItem != null && invBaseItem.slot != slot)
		{
			return item;
		}
		if (this.mItems == null)
		{
			int num = 8;
			this.mItems = new InvGameItem[num];
		}
		InvGameItem invGameItem = this.mItems[slot - InvBaseItem.Slot.Weapon];
		this.mItems[slot - InvBaseItem.Slot.Weapon] = item;
		if (this.mAttachments == null)
		{
			this.mAttachments = base.GetComponentsInChildren<InvAttachmentPoint>();
		}
		int i = 0;
		int num2 = this.mAttachments.Length;
		while (i < num2)
		{
			InvAttachmentPoint invAttachmentPoint = this.mAttachments[i];
			if (invAttachmentPoint.slot == slot)
			{
				GameObject gameObject = invAttachmentPoint.Attach((invBaseItem == null) ? null : invBaseItem.attachment);
				if (invBaseItem != null && gameObject != null)
				{
					Renderer renderer = gameObject.renderer;
					if (renderer != null)
					{
						renderer.material.color = invBaseItem.color;
					}
				}
			}
			i++;
		}
		return invGameItem;
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00046AA0 File Offset: 0x00044CA0
	public InvGameItem Equip(InvGameItem item)
	{
		if (item != null)
		{
			InvBaseItem baseItem = item.baseItem;
			if (baseItem != null)
			{
				return this.Replace(baseItem.slot, item);
			}
			global::EB.Debug.LogWarning("Can't resolve the item ID of " + item.baseItemID, new object[0]);
		}
		return item;
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x00046AF0 File Offset: 0x00044CF0
	public InvGameItem Unequip(InvGameItem item)
	{
		if (item != null)
		{
			InvBaseItem baseItem = item.baseItem;
			if (baseItem != null)
			{
				return this.Replace(baseItem.slot, null);
			}
		}
		return item;
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x00046B20 File Offset: 0x00044D20
	public InvGameItem Unequip(InvBaseItem.Slot slot)
	{
		return this.Replace(slot, null);
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x00046B2C File Offset: 0x00044D2C
	public bool HasEquipped(InvGameItem item)
	{
		if (this.mItems != null)
		{
			int i = 0;
			int num = this.mItems.Length;
			while (i < num)
			{
				if (this.mItems[i] == item)
				{
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x00046B70 File Offset: 0x00044D70
	public bool HasEquipped(InvBaseItem.Slot slot)
	{
		if (this.mItems != null)
		{
			int i = 0;
			int num = this.mItems.Length;
			while (i < num)
			{
				InvBaseItem baseItem = this.mItems[i].baseItem;
				if (baseItem != null && baseItem.slot == slot)
				{
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x00046BC8 File Offset: 0x00044DC8
	public InvGameItem GetItem(InvBaseItem.Slot slot)
	{
		if (slot != InvBaseItem.Slot.None)
		{
			int num = slot - InvBaseItem.Slot.Weapon;
			if (this.mItems != null && num < this.mItems.Length)
			{
				return this.mItems[num];
			}
		}
		return null;
	}

	// Token: 0x0400090E RID: 2318
	private InvGameItem[] mItems;

	// Token: 0x0400090F RID: 2319
	private InvAttachmentPoint[] mAttachments;
}
