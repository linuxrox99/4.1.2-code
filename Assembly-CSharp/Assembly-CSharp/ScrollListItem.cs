using System;
using EB;
using UnityEngine;

// Token: 0x02000351 RID: 849
public class ScrollListItem : MonoBehaviour
{
	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06001A18 RID: 6680 RVA: 0x000B3854 File Offset: 0x000B1A54
	// (set) Token: 0x06001A19 RID: 6681 RVA: 0x000B385C File Offset: 0x000B1A5C
	public bool ShowTextureOnClick { get; set; }

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06001A1A RID: 6682 RVA: 0x000B3868 File Offset: 0x000B1A68
	// (set) Token: 0x06001A1B RID: 6683 RVA: 0x000B3870 File Offset: 0x000B1A70
	public ScrollListPanel ParentPanel
	{
		get
		{
			return this._parentPanel;
		}
		set
		{
			this._parentPanel = value;
		}
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x000B387C File Offset: 0x000B1A7C
	protected virtual void Awake()
	{
		this.ShowTextureOnClick = false;
		this._glow = Util.GetObjectExactMatch(base.gameObject, "Glow");
		if (this._glow != null)
		{
			NGUITools.SetActive(this._glow, false);
		}
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x000B38C4 File Offset: 0x000B1AC4
	private void OnClick()
	{
		this.OnScrollItemClicked();
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x000B38CC File Offset: 0x000B1ACC
	public virtual void OnScrollItemClicked()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this._parentPanel.OnNewItemSelected(this);
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x000B3908 File Offset: 0x000B1B08
	public virtual void ToggleItemSelected(bool selected)
	{
		if (this.ShowTextureOnClick && this._glow != null)
		{
			NGUITools.SetActive(this._glow, selected);
		}
	}

	// Token: 0x04001AF1 RID: 6897
	private ScrollListPanel _parentPanel;

	// Token: 0x04001AF2 RID: 6898
	protected GameObject _glow;

	// Token: 0x04001AF3 RID: 6899
	private bool _selected;
}
