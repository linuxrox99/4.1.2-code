using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021D RID: 541
[AddComponentMenu("NGUI/Examples/UI Item Storage")]
public class UIItemStorage : MonoBehaviour
{
	// Token: 0x170002CB RID: 715
	// (get) Token: 0x060010CE RID: 4302 RVA: 0x000463EC File Offset: 0x000445EC
	public List<InvGameItem> items
	{
		get
		{
			while (this.mItems.Count < this.maxItemCount)
			{
				this.mItems.Add(null);
			}
			return this.mItems;
		}
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x0004641C File Offset: 0x0004461C
	public InvGameItem GetItem(int slot)
	{
		return (slot >= this.items.Count) ? null : this.mItems[slot];
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00046444 File Offset: 0x00044644
	public InvGameItem Replace(int slot, InvGameItem item)
	{
		if (slot < this.maxItemCount)
		{
			InvGameItem invGameItem = this.items[slot];
			this.mItems[slot] = item;
			return invGameItem;
		}
		return item;
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x0004647C File Offset: 0x0004467C
	private void Start()
	{
		if (this.template != null)
		{
			int num = 0;
			Bounds bounds = default(Bounds);
			for (int i = 0; i < this.maxRows; i++)
			{
				for (int j = 0; j < this.maxColumns; j++)
				{
					GameObject gameObject = NGUITools.AddChild(base.gameObject, this.template);
					Transform transform = gameObject.transform;
					transform.localPosition = new Vector3((float)this.padding + ((float)j + 0.5f) * (float)this.spacing, (float)(-(float)this.padding) - ((float)i + 0.5f) * (float)this.spacing, 0f);
					UIStorageSlot component = gameObject.GetComponent<UIStorageSlot>();
					if (component != null)
					{
						component.storage = this;
						component.slot = num;
					}
					bounds.Encapsulate(new Vector3((float)this.padding * 2f + (float)((j + 1) * this.spacing), (float)(-(float)this.padding) * 2f - (float)((i + 1) * this.spacing), 0f));
					if (++num >= this.maxItemCount)
					{
						if (this.background != null)
						{
							this.background.transform.localScale = bounds.size;
						}
						return;
					}
				}
			}
			if (this.background != null)
			{
				this.background.transform.localScale = bounds.size;
			}
		}
	}

	// Token: 0x040008E7 RID: 2279
	public int maxItemCount = 8;

	// Token: 0x040008E8 RID: 2280
	public int maxRows = 4;

	// Token: 0x040008E9 RID: 2281
	public int maxColumns = 4;

	// Token: 0x040008EA RID: 2282
	public GameObject template;

	// Token: 0x040008EB RID: 2283
	public UIWidget background;

	// Token: 0x040008EC RID: 2284
	public int spacing = 128;

	// Token: 0x040008ED RID: 2285
	public int padding = 10;

	// Token: 0x040008EE RID: 2286
	private List<InvGameItem> mItems = new List<InvGameItem>();
}
