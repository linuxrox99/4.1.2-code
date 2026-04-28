using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000294 RID: 660
public class GachaTab : MonoBehaviour
{
	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06001254 RID: 4692 RVA: 0x0006F518 File Offset: 0x0006D718
	// (set) Token: 0x06001255 RID: 4693 RVA: 0x0006F520 File Offset: 0x0006D720
	public GachaTab.TabInfo Info { get; private set; }

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06001256 RID: 4694 RVA: 0x0006F52C File Offset: 0x0006D72C
	public List<GachaBoxObject> Boxes
	{
		get
		{
			return this._boxes;
		}
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x0006F534 File Offset: 0x0006D734
	private void Awake()
	{
		this._dragPanel = Util.GetObjectExactMatch(base.gameObject, "DraggablePanel").GetComponent<UIDraggablePanel>();
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		TutorialHook component = base.gameObject.GetComponent<TutorialHook>();
		if (component != null)
		{
			component._tutorialId = this.Info.name;
		}
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x0006F5A0 File Offset: 0x0006D7A0
	public void Init(GachaTab.TabInfo info, NewGachaUI parent)
	{
		info.TabComponent = this;
		info.Parent = parent;
		this.Info = info;
		this._grid.cellWidth = this.Info.cellSize.x + this.Info.spacing * 0.5f;
		this._grid.cellHeight = this.Info.cellSize.y + this.Info.spacing * 0.5f;
		this._grid.maxPerLine = this.Info.numColumns;
		this._grid.reverseOrder = true;
		float num = this.Info.cellSize.x / (float)this.Info.numColumns - this.Info.cellSize.x;
		float num2 = this.Info.cellSize.y / 2f - this._verticalOffset;
		this._grid.transform.localPosition = new Vector3(num, num2, base.transform.localPosition.z);
		this.AddBoxes();
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x0006F6BC File Offset: 0x0006D8BC
	private void AddBoxes()
	{
		foreach (GachaBoxObject gachaBoxObject in this._boxes)
		{
			global::UnityEngine.Object.Destroy(gachaBoxObject.gameObject);
		}
		this._boxes.Clear();
		List<GachaBox> boxes = Hub.Instance.GachaManager.GetGachaSet(this.Info.gachaSet).Boxes;
		foreach (GachaBox gachaBox in boxes)
		{
			if (gachaBox != null && (gachaBox.EndTime >= global::EB.Time.Now || gachaBox.EndTime == -1 || this.Info.boxType != GachaBoxObject.BOX_TYPE.EVENT))
			{
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.Info.Parent._boxTypeToPrefab[this.Info.boxType]);
				GachaBoxObject component = gameObject.GetComponent<GachaBoxObject>();
				this._boxes.Add(component);
				component._gachaUI = this.Info.Parent;
				component.InitBox(gachaBox, gachaBox.Index);
				if (this.Info.isScrollable)
				{
					BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
					boxCollider.size = this.Info.cellSize;
					UIDragPanelContents uidragPanelContents = gameObject.AddComponent<UIDragPanelContents>();
					uidragPanelContents.draggablePanel = this._dragPanel;
				}
			}
		}
		this._dragPanel.disableDragIfFits = true;
		this.RepositionTab();
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x0006F894 File Offset: 0x0006DA94
	public void ToggleSelected(bool enable)
	{
		NGUITools.SetActiveChildren(base.gameObject, enable);
		this._myButton.Selected = enable;
		if (enable)
		{
			this.RepositionTab();
			this.Info.Parent.UpdateHeaderLabels(this.Info.name, this.Info.description);
		}
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x0006F8EC File Offset: 0x0006DAEC
	private void RepositionTab()
	{
		float num = this.Info.cellSize.x / (float)this.Info.numColumns - this.Info.cellSize.x - this.Info.spacing * (float)this.Info.numColumns * 0.25f;
		float num2 = this.Info.cellSize.y / 2f - this._verticalOffset;
		this._dragPanel.transform.localPosition = Vector3.zero;
		this._dragPanel.repositionClipping = true;
		this._grid.transform.localPosition = new Vector3(num, num2, base.transform.localPosition.z);
		this._grid.Reposition();
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0006F9BC File Offset: 0x0006DBBC
	public IEnumerator DoInitalAnimations()
	{
		foreach (GachaBoxObject boxObject in this.Boxes)
		{
			NGUITools.SetActive(boxObject._globalHolder, false);
		}
		yield return new WaitForSeconds(0.2f);
		for (int i = this.Boxes.Count - 1; i >= 0; i--)
		{
			GachaBoxObject boxObject2 = this.Boxes[i];
			yield return new WaitForSeconds(0.25f);
			TweenPosition boxAnimation = boxObject2.gameObject.GetComponent<TweenPosition>();
			boxAnimation.from = boxObject2.transform.localPosition + Vector3.right * 2000f;
			boxAnimation.to = boxAnimation.from + Vector3.left * 2000f;
			boxAnimation.Play(true);
			yield return new WaitForEndOfFrame();
			NGUITools.SetActive(boxObject2._globalHolder, true);
		}
		yield break;
	}

	// Token: 0x0400124B RID: 4683
	public float _verticalOffset = 48f;

	// Token: 0x0400124C RID: 4684
	public GachaTabButton _myButton;

	// Token: 0x0400124D RID: 4685
	private List<GachaBoxObject> _boxes = new List<GachaBoxObject>();

	// Token: 0x0400124E RID: 4686
	private int _boxCount;

	// Token: 0x0400124F RID: 4687
	private UIDraggablePanel _dragPanel;

	// Token: 0x04001250 RID: 4688
	private UIGrid _grid;

	// Token: 0x02000295 RID: 661
	[global::System.Serializable]
	public class TabInfo
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x0006F9E0 File Offset: 0x0006DBE0
		// (set) Token: 0x0600125F RID: 4703 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
		public GachaTab TabComponent
		{
			get
			{
				return this.tabComponent;
			}
			set
			{
				this.tabComponent = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x0006F9F4 File Offset: 0x0006DBF4
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x0006F9FC File Offset: 0x0006DBFC
		public NewGachaUI Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x04001252 RID: 4690
		public string gachaSet;

		// Token: 0x04001253 RID: 4691
		public GachaBoxObject.BOX_TYPE boxType;

		// Token: 0x04001254 RID: 4692
		public string name;

		// Token: 0x04001255 RID: 4693
		public string description;

		// Token: 0x04001256 RID: 4694
		public bool isScrollable;

		// Token: 0x04001257 RID: 4695
		public Vector2 cellSize;

		// Token: 0x04001258 RID: 4696
		public int numColumns;

		// Token: 0x04001259 RID: 4697
		public float spacing;

		// Token: 0x0400125A RID: 4698
		private GachaTab tabComponent;

		// Token: 0x0400125B RID: 4699
		private NewGachaUI parent;
	}
}
