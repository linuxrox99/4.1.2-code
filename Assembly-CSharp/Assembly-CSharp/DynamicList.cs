using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200032E RID: 814
public class DynamicList : MonoBehaviour
{
	// Token: 0x17000302 RID: 770
	// (get) Token: 0x0600194B RID: 6475 RVA: 0x000AEC3C File Offset: 0x000ACE3C
	public int ListSize
	{
		get
		{
			return this._items.Count;
		}
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x000AEC4C File Offset: 0x000ACE4C
	public void ClearList()
	{
		for (int i = this._items.Count - 1; i >= 0; i--)
		{
			this.RemoveElement(i);
		}
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x000AEC80 File Offset: 0x000ACE80
	public DynamicListItem GetElementAt(int index)
	{
		if (index < 0 || index >= this._items.Count)
		{
			global::EB.Debug.LogError("Invalid dynamic list index {0}", new object[] { index });
			return null;
		}
		return this._items[index];
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x000AECCC File Offset: 0x000ACECC
	public void MoveElement(int index, DynamicList.ElementMoveDirection direction)
	{
		if (index < 0 || index >= this._items.Count)
		{
			global::EB.Debug.LogError("Invalid list index {0}", new object[] { index });
			return;
		}
		if (direction == DynamicList.ElementMoveDirection.FORWARD)
		{
			this._items[index].PushUp();
			this.MoveUp(this._items[index]);
			if (index > 0)
			{
				DynamicListItem dynamicListItem = this._items[index];
				this._items[index] = this._items[index - 1];
				this._items[index - 1] = dynamicListItem;
			}
		}
		else
		{
			this._items[index].PushDown();
			this.MoveDown(this._items[index]);
			if (index < this._items.Count - 1)
			{
				DynamicListItem dynamicListItem2 = this._items[index];
				this._items[index] = this._items[index + 1];
				this._items[index + 1] = dynamicListItem2;
			}
		}
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000AEDE4 File Offset: 0x000ACFE4
	public void AddElement(DynamicListItem item)
	{
		this.Insert(item);
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x000AEDF0 File Offset: 0x000ACFF0
	public void RemoveElement(int index)
	{
		if (index < 0 || index >= this._items.Count)
		{
			global::EB.Debug.LogError("Cannot remove item at index {0}", new object[] { index });
			return;
		}
		for (int i = index; i < this._items.Count; i++)
		{
			this.MoveElement(i, DynamicList.ElementMoveDirection.BACKWARD);
		}
		DynamicListItem dynamicListItem = this._items[this._items.Count - 1];
		dynamicListItem.RemoveFromList();
		this._items.Remove(dynamicListItem);
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x000AEE80 File Offset: 0x000AD080
	private void Insert(DynamicListItem item)
	{
		if (this._items == null)
		{
			this._items = new List<DynamicListItem>();
		}
		this._items.Add(item);
		DynamicListItem dynamicListItem = null;
		if (this._items.Count > 1)
		{
			dynamicListItem = this._items[this._items.Count - 2];
		}
		item.PutInList(dynamicListItem, null, this._items.Count - 1);
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x000AEEF0 File Offset: 0x000AD0F0
	private void MoveUp(DynamicListItem item)
	{
		if (item.Prev == null)
		{
			return;
		}
		DynamicListItem prev = item.Prev;
		DynamicListItem dynamicListItem = new DynamicListItem();
		dynamicListItem.Next = item.Next;
		dynamicListItem.Prev = item.Prev;
		item.Prev = prev.Prev;
		item.Next = prev;
		prev.Prev = item;
		prev.Next = dynamicListItem.Next;
		if (prev.Next != null)
		{
			prev.Next.Prev = prev;
		}
		if (item.Prev != null)
		{
			item.Prev.Next = item;
		}
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x000AEF94 File Offset: 0x000AD194
	private void MoveDown(DynamicListItem item)
	{
		if (item.Next == null)
		{
			return;
		}
		DynamicListItem next = item.Next;
		DynamicListItem dynamicListItem = new DynamicListItem();
		dynamicListItem.Next = item.Next;
		dynamicListItem.Prev = item.Prev;
		item.Next = next.Next;
		item.Prev = next;
		next.Next = item;
		next.Prev = dynamicListItem.Prev;
		if (next.Prev != null)
		{
			next.Prev.Next = next;
		}
		if (item.Next != null)
		{
			item.Next.Prev = item;
		}
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x000AF038 File Offset: 0x000AD238
	public virtual void Awake()
	{
		this._items = new List<DynamicListItem>();
	}

	// Token: 0x040019FC RID: 6652
	protected List<DynamicListItem> _items;

	// Token: 0x0200032F RID: 815
	public enum ElementMoveDirection
	{
		// Token: 0x040019FE RID: 6654
		FORWARD,
		// Token: 0x040019FF RID: 6655
		BACKWARD
	}
}
