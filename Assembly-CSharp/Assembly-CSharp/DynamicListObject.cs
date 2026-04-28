using System;
using EB;
using UnityEngine;

// Token: 0x02000331 RID: 817
public class DynamicListObject : DynamicList
{
	// Token: 0x17000304 RID: 772
	// (get) Token: 0x0600195D RID: 6493 RVA: 0x000AF3BC File Offset: 0x000AD5BC
	public float ListHeight
	{
		get
		{
			return this._grid.cellHeight * (float)this._items.Count;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x0600195E RID: 6494 RVA: 0x000AF3D8 File Offset: 0x000AD5D8
	// (set) Token: 0x0600195F RID: 6495 RVA: 0x000AF3E0 File Offset: 0x000AD5E0
	public Vector2 GridSize
	{
		get
		{
			return this._gridSize;
		}
		set
		{
			this._gridSize = value;
			this._grid.cellWidth = this._gridSize.x;
			this._grid.cellHeight = this._gridSize.y + (float)this.ItemSpacing;
		}
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x000AF420 File Offset: 0x000AD620
	public override void Awake()
	{
		base.Awake();
		this._grid = base.gameObject.GetComponentInChildren<UIGrid>();
		if (this._grid == null)
		{
			global::EB.Debug.LogError("Could not find UIGrid on dynamic list object", new object[0]);
		}
		else
		{
			this._gridSize = new Vector2(this._grid.cellWidth, this._grid.cellHeight);
		}
	}

	// Token: 0x04001A05 RID: 6661
	public int ItemSpacing;

	// Token: 0x04001A06 RID: 6662
	private UIGrid _grid;

	// Token: 0x04001A07 RID: 6663
	private Vector2 _gridSize;
}
