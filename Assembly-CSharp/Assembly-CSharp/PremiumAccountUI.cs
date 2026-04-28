using System;
using EB;
using UnityEngine;

// Token: 0x020002E5 RID: 741
public class PremiumAccountUI : PopupScript
{
	// Token: 0x06001621 RID: 5665 RVA: 0x00090AF0 File Offset: 0x0008ECF0
	protected override void OnStart()
	{
		base.OnStart();
		this._joinButton = Util.GetObjectExactMatch(base.gameObject, "ButtonJoin");
		if (this._joinButton != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(this._joinButton);
			buttonScript.onButtonClick += this.OnJoin;
		}
		this._noButton = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (this._noButton != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(this._noButton);
			buttonScript2.onButtonClick += this.OnNo;
		}
		this._okButton = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (this._okButton != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(this._okButton);
			buttonScript3.onButtonClick += this.OnOk;
		}
		string text = string.Empty;
		if (Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			text = text + Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_FUEL", new object[0]) + "\n";
		}
		if (Tuning.Instance.PremiumAccountInstantDelivery)
		{
			text = text + Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_DELIVERY", new object[0]) + "\n";
		}
		if (Tuning.Instance.PremiumAccountXpBonus > 0f)
		{
			text = text + Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_BONUS", new object[] { Tuning.Instance.PremiumAccountXpBonus * 100f }) + "\n";
		}
		if (Tuning.Instance.PremiumAccountDiscount > 0f)
		{
			text = text + Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_DISCOUNT", new object[] { Tuning.Instance.PremiumAccountDiscount * 100f }) + "\n";
		}
		if (Tuning.Instance.PremiumAccountCoinsBonus > 0f)
		{
			text = text + Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_BONUS_SOFT", new object[] { Tuning.Instance.PremiumAccountCoinsBonus * 100f }) + "\n";
		}
		UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
		this._initialCostContainer = Util.GetObjectExactMatch(base.gameObject, "InitialCostContainer");
		UIUtils.SetLabelContents(this._initialCostContainer, "LabelCost", Tuning.Instance.PremiumAccountCost);
		this._realMoneyCostContainer = Util.GetObjectExactMatch(base.gameObject, "RealMoneyCostContainer");
		UIUtils.SetLabelContents(this._realMoneyCostContainer, "LabelCost", PremiumAccountManager.Instance.GetLocalizedCost());
		this._limitedOfferContainer = Util.GetObjectExactMatch(base.gameObject, "LimitedOfferContainer");
		this._labelSubTitle = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle");
		int num = Tuning.Instance.PremiumAccountDuration / 86400;
		UIUtils.SetLabelContents(this._initialCostContainer, "LabelDuration", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_MEMBERSHIP_LENGTH", new object[] { num }));
		UIUtils.SetLabelContents(this._realMoneyCostContainer, "LabelDuration", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_MEMBERSHIP_LENGTH", new object[] { num }));
		if (PremiumAccountManager.Instance.GetAccountStatus() == PremiumAccountManager.AccountStatus.Offer)
		{
			NGUITools.SetActive(this._initialCostContainer, false);
			NGUITools.SetActive(this._realMoneyCostContainer, false);
			UIUtils.SetLabelContents(this._limitedOfferContainer, "LabelOfferCost", Tuning.Instance.PremiumAccountOfferCost);
			UIUtils.SetLabelContents(this._limitedOfferContainer, "LabelCost", Tuning.Instance.PremiumAccountCost);
			UIUtils.SetLabelContents(this._limitedOfferContainer, "LabelDuration", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_DESC_MEMBERSHIP_LENGTH", new object[] { num }));
			UIUtils.SetLabelContents(this._labelSubTitle, "ID_UI_PREMIUM_ACCOUNT_SUBTITLE_OFFER");
			NGUITools.SetActive(this._okButton, false);
		}
		else if (PremiumAccountManager.Instance.GetAccountStatus() == PremiumAccountManager.AccountStatus.Member)
		{
			this.DisplayPurchaseConfirm();
			NGUITools.SetActive(this._limitedOfferContainer, false);
			NGUITools.SetActive(this._realMoneyCostContainer, false);
			NGUITools.SetActive(this._initialCostContainer, false);
			UIUtils.SetLabelContents(this._labelSubTitle, "ID_UI_PREMIUM_ACCOUNT_SUBTITLE_JOIN");
		}
		else
		{
			NGUITools.SetActive(this._limitedOfferContainer, false);
			NGUITools.SetActive(this._realMoneyCostContainer, PremiumAccountManager.Instance.UseRealMoney());
			NGUITools.SetActive(this._initialCostContainer, !PremiumAccountManager.Instance.UseRealMoney());
			UIUtils.SetLabelContents(this._labelSubTitle, "ID_UI_PREMIUM_ACCOUNT_SUBTITLE_JOIN");
			NGUITools.SetActive(this._okButton, false);
		}
		string text2 = "ui_misc/VIP_Image";
		if (!string.IsNullOrEmpty(text2))
		{
			TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnVipImageLoaded));
		}
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x00090F98 File Offset: 0x0008F198
	protected override void OnUpdate()
	{
		if (PremiumAccountManager.Instance.IsMember())
		{
			this.UpdateTimeRemaining();
		}
		else if (PremiumAccountManager.Instance.IsOffer())
		{
			this.UpdateOfferTimeRemaining();
		}
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00090FD4 File Offset: 0x0008F1D4
	private void UpdateTimeRemaining()
	{
		int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
		int num = timeRemaining / 86400;
		string text = Localizer.FormatTime(timeRemaining % 86400, true);
		UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text }));
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x00091030 File Offset: 0x0008F230
	private void UpdateOfferTimeRemaining()
	{
		int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
		string text = Localizer.FormatTime(offerTimeRemaining % 86400, true);
		UIUtils.SetLabelContents(this._limitedOfferContainer, "LabelTimeCounter", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text }));
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x0009107C File Offset: 0x0008F27C
	private void DisplayPurchaseConfirm()
	{
		NGUITools.SetActive(this._initialCostContainer, false);
		NGUITools.SetActive(this._realMoneyCostContainer, false);
		NGUITools.SetActive(this._noButton, false);
		NGUITools.SetActive(this._joinButton, false);
		NGUITools.SetActive(this._okButton, true);
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x000910C8 File Offset: 0x0008F2C8
	private void OnVipImageLoaded(Texture2D texture)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "VIPTexture");
		UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
		if (uitexture != null)
		{
			uitexture.mainTexture = texture;
		}
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x00091100 File Offset: 0x0008F300
	private void OnJoin(GameObject caller)
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		PremiumAccountManager.Instance.BuyMembership(SafeAction.Wrap<InventoryListener.PurchaseResult>(this, delegate(InventoryListener.PurchaseResult result)
		{
			if (result == InventoryListener.PurchaseResult.Ok)
			{
				this.DisplayPurchaseConfirm();
			}
			ScreenManager.Instance.HideBlockingOperationUI();
		}));
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00091140 File Offset: 0x0008F340
	private void OnNo(GameObject caller)
	{
		base.ClosePopup();
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x00091148 File Offset: 0x0008F348
	private void OnOk(GameObject caller)
	{
		base.ClosePopup();
	}

	// Token: 0x04001613 RID: 5651
	private const int secondsInDay = 86400;

	// Token: 0x04001614 RID: 5652
	private GameObject _initialCostContainer;

	// Token: 0x04001615 RID: 5653
	private GameObject _limitedOfferContainer;

	// Token: 0x04001616 RID: 5654
	private GameObject _realMoneyCostContainer;

	// Token: 0x04001617 RID: 5655
	private GameObject _labelSubTitle;

	// Token: 0x04001618 RID: 5656
	private GameObject _joinButton;

	// Token: 0x04001619 RID: 5657
	private GameObject _noButton;

	// Token: 0x0400161A RID: 5658
	private GameObject _okButton;
}
