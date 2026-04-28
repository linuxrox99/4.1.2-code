using System;
using EB;
using UnityEngine;

// Token: 0x0200032C RID: 812
public class CheckboxWidget : MonoBehaviour
{
	// Token: 0x17000300 RID: 768
	// (get) Token: 0x06001937 RID: 6455 RVA: 0x000ADF80 File Offset: 0x000AC180
	// (set) Token: 0x06001938 RID: 6456 RVA: 0x000ADF88 File Offset: 0x000AC188
	public Color OverrideCheckedLabelColor
	{
		get
		{
			return this._overrideColor;
		}
		set
		{
			this._overrideColor = value;
			this._checkboxLabel.color = this._overrideColor;
		}
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x000ADFA4 File Offset: 0x000AC1A4
	private void Awake()
	{
		this._checkboxLabel = Util.GetObjectExactMatch(base.gameObject, "LabelMessage").GetComponent<UILabel>();
		this._checkbox = Util.GetObjectExactMatch(base.gameObject, "CheckBox").GetComponent<UISlicedSprite>();
		this._checkmark = Util.GetObjectExactMatch(base.gameObject, "CheckMark").GetComponent<UISprite>();
		this._overrideColor = this._checkedColor;
		this.UnCheck();
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x000AE014 File Offset: 0x000AC214
	public void SetLabelText(string text)
	{
		this._checkboxLabel.text = text;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x000AE024 File Offset: 0x000AC224
	public void Check()
	{
		this._checkbox.color = this._checkedColor;
		this._checkboxLabel.color = this.OverrideCheckedLabelColor;
		NGUITools.SetActive(this._checkmark.gameObject, true);
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x000AE064 File Offset: 0x000AC264
	public void UnCheck()
	{
		NGUITools.SetActive(this._checkmark.gameObject, false);
		this._checkbox.color = this._uncheckedColor;
	}

	// Token: 0x040019E1 RID: 6625
	private UILabel _checkboxLabel;

	// Token: 0x040019E2 RID: 6626
	private UISlicedSprite _checkbox;

	// Token: 0x040019E3 RID: 6627
	private UISprite _checkmark;

	// Token: 0x040019E4 RID: 6628
	private Color _checkedColor = new Color(0.11f, 0.72f, 0.03f, 1f);

	// Token: 0x040019E5 RID: 6629
	private Color _uncheckedColor = Color.white;

	// Token: 0x040019E6 RID: 6630
	private Color _overrideColor;
}
