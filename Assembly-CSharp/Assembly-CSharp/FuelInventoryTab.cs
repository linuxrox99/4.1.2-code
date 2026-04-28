using System;
using EB;
using UnityEngine;

// Token: 0x02000285 RID: 645
public class FuelInventoryTab : MonoBehaviour
{
	// Token: 0x060011B7 RID: 4535 RVA: 0x0006AA38 File Offset: 0x00068C38
	private void Awake()
	{
		this._selectedObj = Util.GetObjectExactMatch(base.gameObject, "selected");
		this._unselectedObj = Util.GetObjectExactMatch(base.gameObject, "unselected");
		if (this._selectedObj != null)
		{
			UILabel componentInChildren = this._selectedObj.GetComponentInChildren<UILabel>();
			if (componentInChildren != null)
			{
				componentInChildren.text = componentInChildren.text;
			}
			UIUtils.CenterSpriteAndLabel(this._selectedObj, "icon", "Label");
		}
		if (this._unselectedObj != null)
		{
			UILabel componentInChildren2 = this._unselectedObj.GetComponentInChildren<UILabel>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.text = componentInChildren2.text;
			}
			UIUtils.CenterSpriteAndLabel(this._unselectedObj, "icon", "Label");
		}
		this.Deselect();
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0006AB0C File Offset: 0x00068D0C
	private void Start()
	{
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0006AB10 File Offset: 0x00068D10
	public void Select()
	{
		if (this._selectedObj != null && this._unselectedObj != null)
		{
			NGUITools.SetActive(this._selectedObj, true);
			NGUITools.SetActive(this._unselectedObj, false);
		}
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x0006AB58 File Offset: 0x00068D58
	public void Deselect()
	{
		if (this._selectedObj != null && this._unselectedObj != null)
		{
			NGUITools.SetActive(this._selectedObj, false);
			NGUITools.SetActive(this._unselectedObj, true);
		}
	}

	// Token: 0x04001180 RID: 4480
	private GameObject _selectedObj;

	// Token: 0x04001181 RID: 4481
	private GameObject _unselectedObj;

	// Token: 0x04001182 RID: 4482
	public FuelInventoryTab.FuelType _tabType;

	// Token: 0x02000286 RID: 646
	public enum FuelType
	{
		// Token: 0x04001184 RID: 4484
		None,
		// Token: 0x04001185 RID: 4485
		PVE,
		// Token: 0x04001186 RID: 4486
		PVP
	}
}
