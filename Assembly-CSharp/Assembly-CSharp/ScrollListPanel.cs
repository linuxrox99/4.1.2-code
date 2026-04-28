using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000358 RID: 856
public class ScrollListPanel : MonoBehaviour
{
	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06001A5C RID: 6748 RVA: 0x000B4C58 File Offset: 0x000B2E58
	public List<GameObject> PanelItems
	{
		get
		{
			return this._panelItems;
		}
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x000B4C60 File Offset: 0x000B2E60
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "contents");
		this._grid = Util.FindComponent<UIGrid>(objectExactMatch);
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x000B4C8C File Offset: 0x000B2E8C
	public void Reposition(Vector3 newPosition, float strength)
	{
		SpringPanel.Begin(this._grid.gameObject, newPosition, strength, true);
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06001A60 RID: 6752 RVA: 0x000B4CB0 File Offset: 0x000B2EB0
	// (set) Token: 0x06001A5F RID: 6751 RVA: 0x000B4CA4 File Offset: 0x000B2EA4
	public GameObject GridItemPrefab
	{
		get
		{
			return this._gridItemPrefab;
		}
		set
		{
			this._gridItemPrefab = value;
		}
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x000B4CB8 File Offset: 0x000B2EB8
	public void OnNewItemSelected(ScrollListItem selectedItem)
	{
		if (!this._animateToMiddleOnSelection)
		{
			return;
		}
		Vector3 vector = UICamera.mainCamera.ScreenToWorldPoint(new Vector3(Util.ScreenSize.x * 0.5f, 0f, 0f));
		float num = selectedItem.gameObject.transform.position.x - vector.x;
		if (!(this._selectedItem == null))
		{
			this.Reposition(new Vector3(this._grid.gameObject.transform.position.x - num, this._grid.gameObject.transform.position.y, this._grid.gameObject.transform.position.z), 8f);
		}
		this._selectedItem = selectedItem;
		foreach (GameObject gameObject in this._panelItems)
		{
			ScrollListItem component = gameObject.GetComponent<ScrollListItem>();
			if (component != this._selectedItem)
			{
				component.ToggleItemSelected(false);
			}
		}
	}

	// Token: 0x06001A62 RID: 6754 RVA: 0x000B4E24 File Offset: 0x000B3024
	public void PadEnd(int amount = 1)
	{
		for (int i = 0; i < amount; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.ScrollListPaddingPrefab);
			gameObject.name = "padding";
			this._panelItems.Add(gameObject);
			ScrollListItem scrollListItem = Util.FindComponent<ScrollListItem>(gameObject);
			scrollListItem.ParentPanel = this;
		}
		this._grid.Reposition();
	}

	// Token: 0x06001A63 RID: 6755 RVA: 0x000B4E8C File Offset: 0x000B308C
	public ScrollListItemPerformanceUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade = Util.FindComponent<ScrollListItemPerformanceUpgrade>(gameObject);
		scrollListItemPerformanceUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemPerformanceUpgrade.Size.x + padding;
		scrollListItemPerformanceUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, engineUpgradeCategory, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemPerformanceUpgrade;
	}

	// Token: 0x06001A64 RID: 6756 RVA: 0x000B4F00 File Offset: 0x000B3100
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, spriteName, visualUpgradeCategory);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x06001A65 RID: 6757 RVA: 0x000B4F74 File Offset: 0x000B3174
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, spriteName, visualUpgradeMetadata);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x000B4FE8 File Offset: 0x000B31E8
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.VisualUpgradeMetaData visualUpgradeMetadata, bool owned, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, visualUpgradeMetadata.visualUpgradeUIIconName, visualUpgradeMetadata);
		scrollListItemVisualUpgrade.ToggleOwned(owned);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x06001A67 RID: 6759 RVA: 0x000B5068 File Offset: 0x000B3268
	public ScrollListItemOnline AddItemToPanel(float won, float lost, float currencyReward, float respect, string userTexturePath, string userOldTexturePath, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemOnline scrollListItemOnline = Util.FindComponent<ScrollListItemOnline>(gameObject);
		this._grid.cellWidth = scrollListItemOnline.Size.x + padding;
		scrollListItemOnline.SetParameters(won, lost, currencyReward, respect, userTexturePath, userOldTexturePath, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemOnline;
	}

	// Token: 0x06001A68 RID: 6760 RVA: 0x000B50D8 File Offset: 0x000B32D8
	public ScrollListItemRaceWars AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE carType, string userTexturePath, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemRaceWars scrollListItemRaceWars = Util.FindComponent<ScrollListItemRaceWars>(gameObject);
		this._grid.cellWidth = scrollListItemRaceWars.Size.x + padding;
		scrollListItemRaceWars.SetParameters(carType, userTexturePath, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemRaceWars;
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x000B5140 File Offset: 0x000B3340
	public ScrollListItemPUDelivered AddItemToPanel(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int upgradeLevel, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemPUDelivered scrollListItemPUDelivered = Util.FindComponent<ScrollListItemPUDelivered>(gameObject);
		this._grid.cellHeight = scrollListItemPUDelivered.Size.y + padding;
		scrollListItemPUDelivered.SetParameters(engineUpgradeCategory, upgradeLevel);
		this._panelItems.Add(gameObject);
		return scrollListItemPUDelivered;
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x000B51A8 File Offset: 0x000B33A8
	public void RemoveItemFromPanel(GameObject item, bool destroy = false)
	{
		if (this._panelItems.Contains(item))
		{
			this._panelItems.Remove(item);
			if (destroy)
			{
				NGUITools.Destroy(item);
			}
		}
	}

	// Token: 0x04001B42 RID: 6978
	public GameObject _emptyItemPrefab;

	// Token: 0x04001B43 RID: 6979
	public bool _animateToMiddleOnSelection;

	// Token: 0x04001B44 RID: 6980
	public GameObject ScrollListPaddingPrefab;

	// Token: 0x04001B45 RID: 6981
	private GameObject _gridItemPrefab;

	// Token: 0x04001B46 RID: 6982
	private ScrollListItem _selectedItem;

	// Token: 0x04001B47 RID: 6983
	private UIGrid _grid;

	// Token: 0x04001B48 RID: 6984
	private List<GameObject> _panelItems = new List<GameObject>();

	// Token: 0x04001B49 RID: 6985
	public UIPanel contents;
}
