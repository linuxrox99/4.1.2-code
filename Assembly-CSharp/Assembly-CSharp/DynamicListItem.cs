using System;
using UnityEngine;

// Token: 0x02000330 RID: 816
public class DynamicListItem : MonoBehaviour
{
	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06001956 RID: 6486 RVA: 0x000AF050 File Offset: 0x000AD250
	protected DynamicList ContainerList
	{
		get
		{
			if (this._list == null)
			{
				this._list = base.gameObject.transform.parent.gameObject.transform.parent.GetComponent<DynamicList>();
			}
			return this._list;
		}
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x000AF0A0 File Offset: 0x000AD2A0
	public void SetDraggablePanel(UIDraggablePanel panel)
	{
		UIDragPanelContents component = base.gameObject.GetComponent<UIDragPanelContents>();
		if (component != null)
		{
			component.draggablePanel = panel;
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x000AF0CC File Offset: 0x000AD2CC
	public void PutInList(DynamicListItem top, DynamicListItem bottom, int index)
	{
		this.Index = index;
		this.Prev = top;
		this.Next = bottom;
		if (this.Prev != null)
		{
			this.Prev.Next = this;
		}
		if (this.Next != null)
		{
			this.Next.Prev = this;
		}
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x000AF128 File Offset: 0x000AD328
	public void RemoveFromList()
	{
		if (this.Prev != null)
		{
			this.Prev.Next = this.Next;
		}
		if (this.Next != null)
		{
			this.Next.Prev = this.Prev;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x000AF184 File Offset: 0x000AD384
	public void PushUp()
	{
		if (this.Prev == null)
		{
			return;
		}
		Vector3 vector = new Vector3(this.Prev.gameObject.transform.localPosition.x, this.Prev.gameObject.transform.localPosition.y, this.Prev.gameObject.transform.localPosition.z);
		Vector3 vector2 = new Vector3(base.gameObject.transform.localPosition.x, base.gameObject.transform.localPosition.y, base.gameObject.transform.localPosition.z);
		this.Prev.gameObject.transform.localPosition = vector2;
		base.gameObject.transform.localPosition = vector;
		this.Index--;
		this.Prev.Index++;
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x000AF29C File Offset: 0x000AD49C
	public void PushDown()
	{
		if (this.Next == null)
		{
			return;
		}
		Vector3 vector = new Vector3(this.Next.gameObject.transform.localPosition.x, this.Next.gameObject.transform.localPosition.y, this.Next.gameObject.transform.localPosition.z);
		Vector3 vector2 = new Vector3(base.gameObject.transform.localPosition.x, base.gameObject.transform.localPosition.y, base.gameObject.transform.localPosition.z);
		this.Next.gameObject.transform.localPosition = vector2;
		base.gameObject.transform.localPosition = vector;
		this.Index++;
		this.Next.Index--;
	}

	// Token: 0x04001A00 RID: 6656
	[HideInInspector]
	public string ItemName;

	// Token: 0x04001A01 RID: 6657
	[HideInInspector]
	public DynamicListItem Prev;

	// Token: 0x04001A02 RID: 6658
	[HideInInspector]
	public DynamicListItem Next;

	// Token: 0x04001A03 RID: 6659
	[HideInInspector]
	public int Index;

	// Token: 0x04001A04 RID: 6660
	private DynamicList _list;
}
