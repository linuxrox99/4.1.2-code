using System;
using EB;
using UnityEngine;

// Token: 0x02000321 RID: 801
public class VisualPurchaseConfirmUI : PopupScript
{
	// Token: 0x060018BB RID: 6331 RVA: 0x000A9F7C File Offset: 0x000A817C
	private void Start()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.gameObject, "VisualUpgradeUI");
		this.vui = Util.FindComponent<VisualUpgradeUI>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "HardCur_btn");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch2, "Amount");
		UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch3);
		this._HardCurrency.text = uilabel.text;
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch2, "XPLabel");
		UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch4);
		this._hardXPRewardLbl.text = uilabel2.text;
		NGUITools.SetActive(this._HardCurrency.transform.parent.gameObject, objectExactMatch2.activeSelf);
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(objectExactMatch, "SoftCur_btn");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch5, "Amount");
		UILabel uilabel3 = Util.FindComponent<UILabel>(objectExactMatch6);
		this._SoftCurrency.text = uilabel3.text;
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "XPLabel");
		UILabel uilabel4 = Util.FindComponent<UILabel>(objectExactMatch7);
		this._softXPRewardLbl.text = uilabel4.text;
		NGUITools.SetActive(this._SoftCurrency.transform.parent.gameObject, objectExactMatch5.activeSelf);
		if (!objectExactMatch5.activeSelf)
		{
			GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Leave_btn");
			if (objectExactMatch8 != null)
			{
				objectExactMatch8.transform.localPosition = this._leaveBtnPosition;
			}
			this._HardCurrency.transform.parent.localPosition = this._hardBtnPosition;
		}
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x000AA108 File Offset: 0x000A8308
	protected override void Close(GameObject caller)
	{
		this.vui.CloseScreen();
		base.Close(caller);
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x000AA11C File Offset: 0x000A831C
	private void OnPurchaseWithHardCurrency()
	{
		this.vui.OnPurchaseWithHardCurrency();
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x000AA12C File Offset: 0x000A832C
	private void OnPurchaseWithSoftCurrency()
	{
		this.vui.OnPurchaseWithSoftCurrency();
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x000AA13C File Offset: 0x000A833C
	private void OnLeave()
	{
		this.Close(base.gameObject);
	}

	// Token: 0x0400194D RID: 6477
	private VisualUpgradeUI vui;

	// Token: 0x0400194E RID: 6478
	public UILabel _SoftCurrency;

	// Token: 0x0400194F RID: 6479
	public UILabel _HardCurrency;

	// Token: 0x04001950 RID: 6480
	public UILabel _softXPRewardLbl;

	// Token: 0x04001951 RID: 6481
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001952 RID: 6482
	public Vector3 _leaveBtnPosition;

	// Token: 0x04001953 RID: 6483
	public Vector3 _hardBtnPosition;
}
