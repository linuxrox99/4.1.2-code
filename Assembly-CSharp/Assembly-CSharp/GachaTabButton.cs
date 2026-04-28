using System;
using EB;
using UnityEngine;

// Token: 0x02000296 RID: 662
[RequireComponent(typeof(Collider))]
public class GachaTabButton : MonoBehaviour
{
	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06001263 RID: 4707 RVA: 0x0006FA10 File Offset: 0x0006DC10
	// (set) Token: 0x06001264 RID: 4708 RVA: 0x0006FA18 File Offset: 0x0006DC18
	public bool Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
			if (this._glow != null)
			{
				NGUITools.SetActive(this._glow.gameObject, this._selected);
			}
			if (this._labelBig != null)
			{
				NGUITools.SetActive(this._labelBig.gameObject, this._selected);
			}
			if (this._labelSmall != null)
			{
				NGUITools.SetActive(this._labelSmall.gameObject, !this._selected);
			}
		}
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0006FAA4 File Offset: 0x0006DCA4
	private void Awake()
	{
		this._glow = Util.GetObjectExactMatch(base.gameObject, "Glow");
		this._labelBig = Util.GetObjectExactMatch(base.gameObject, "Label_Name_Big").GetComponent<UILabel>();
		this._labelSmall = Util.GetObjectExactMatch(base.gameObject, "Label_Name_Small").GetComponent<UILabel>();
		this._tokenDisplayHolder = Util.GetObjectExactMatch(base.gameObject, "Holder_TokenDisplay");
		this._tokenCountLbl = Util.GetObjectExactMatch(base.gameObject, "Label_TokenCount").GetComponent<UILabel>();
		this.Selected = false;
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x0006FB38 File Offset: 0x0006DD38
	private void Start()
	{
		this.SetNameLabels(this._buttonName);
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x0006FB48 File Offset: 0x0006DD48
	public void SetNameLabels(string name)
	{
		this._buttonName = name;
		if (this._labelSmall != null)
		{
			this._labelSmall.text = this._buttonName;
		}
		if (this._labelSmall != null)
		{
			this._labelBig.text = this._buttonName;
		}
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x0006FBA0 File Offset: 0x0006DDA0
	public void UpdateTokenCountDisplay(int tokenCount)
	{
		this._tokenCount = tokenCount;
		if (this._tokenDisplayHolder == null || this._tokenCountLbl == null)
		{
			return;
		}
		this._tokenCountLbl.text = this._tokenCount.ToString();
		NGUITools.SetActive(this._tokenDisplayHolder, this._tokenCount > 0);
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x0006FC04 File Offset: 0x0006DE04
	public void ToggleActive(bool active)
	{
		BoxCollider component = base.gameObject.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = active;
		}
		if (this._tokenDisplayHolder != null)
		{
			NGUITools.SetActive(this._tokenDisplayHolder, active && this._tokenCount > 0);
		}
		if (this._labelSmall != null)
		{
			this._labelSmall.alpha = ((!active) ? 0.5f : 1f);
		}
		this.Selected = false;
	}

	// Token: 0x0400125C RID: 4700
	public string _buttonName;

	// Token: 0x0400125D RID: 4701
	public GachaBoxObject.BOX_TYPE _BoxType;

	// Token: 0x0400125E RID: 4702
	private GameObject _glow;

	// Token: 0x0400125F RID: 4703
	private UILabel _labelBig;

	// Token: 0x04001260 RID: 4704
	private UILabel _labelSmall;

	// Token: 0x04001261 RID: 4705
	private int _tokenCount;

	// Token: 0x04001262 RID: 4706
	private GameObject _tokenDisplayHolder;

	// Token: 0x04001263 RID: 4707
	private UILabel _tokenCountLbl;

	// Token: 0x04001264 RID: 4708
	private bool _selected;
}
