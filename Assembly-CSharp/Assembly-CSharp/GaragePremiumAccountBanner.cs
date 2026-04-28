using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000260 RID: 608
public class GaragePremiumAccountBanner : MonoBehaviour, GarageBannerManager.IGarageBanner
{
	// Token: 0x06001044 RID: 4164 RVA: 0x00060BBC File Offset: 0x0005EDBC
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
		if (objectExactMatch != null)
		{
			this._texture = objectExactMatch.GetComponent<UITexture>();
		}
		this._beforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
		this.Initialize();
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00060C24 File Offset: 0x0005EE24
	private void OnDestroy()
	{
		foreach (string text in this._texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00060C90 File Offset: 0x0005EE90
	public void Enable(bool enabled)
	{
		NGUITools.SetActive(base.gameObject, enabled);
		if (enabled)
		{
			this.Initialize();
		}
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00060CAC File Offset: 0x0005EEAC
	private void Initialize()
	{
		string text = string.Empty;
		text = "ui_misc/VIP_SmIcon";
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ClockIconContainer");
		NGUITools.SetActive(objectExactMatch, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "HCContainer");
		NGUITools.SetActive(objectExactMatch2, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelTimerValue");
		if (PremiumAccountManager.Instance.IsMember())
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
			string empty = string.Empty;
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", empty);
			int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
			int num = timeRemaining / 86400;
			string text2 = Localizer.FormatTime(timeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text2 }));
		}
		else if (PremiumAccountManager.Instance.IsOffer())
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch, false);
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
			string text3 = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_BANNER_RENEW", new object[0]);
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text3);
			int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
			string text4 = Localizer.FormatTime(offerTimeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text4 }));
		}
		else
		{
			if (PremiumAccountManager.Instance.UseRealMoney())
			{
				NGUITools.SetActive(objectExactMatch2, false);
				UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", PremiumAccountManager.Instance.GetLocalizedCost());
			}
			else
			{
				NGUITools.SetActive(objectExactMatch2, true);
				UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Tuning.Instance.PremiumAccountCost.ToString());
			}
			NGUITools.SetActive(objectExactMatch, false);
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
			string text5 = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_BANNER_JOIN", new object[0]);
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text5);
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "align");
		if (objectExactMatch5 != null)
		{
			AlignUIElements component = objectExactMatch5.GetComponent<AlignUIElements>();
			if (component != null)
			{
				component.Reposition();
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			this._texturesLoaded.Add(text);
			TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			UIEventListener.Get(base.gameObject).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00060FA8 File Offset: 0x0005F1A8
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (this._texture != null)
			{
				this._texture.mainTexture = texture;
				this._texture.MakePixelPerfect();
			}
			if (this._beforeLoading != null)
			{
				NGUITools.SetActive(this._beforeLoading, false);
			}
		}
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x00061008 File Offset: 0x0005F208
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("PremiumAccountUI", true);
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x0006101C File Offset: 0x0005F21C
	private void Update()
	{
		if (PremiumAccountManager.Instance.IsMember())
		{
			int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
			int num = timeRemaining / 86400;
			string text = Localizer.FormatTime(timeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text }));
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", string.Empty);
		}
		else if (PremiumAccountManager.Instance.IsOffer())
		{
			int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
			string text2 = Localizer.FormatTime(offerTimeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text2 }));
		}
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x000610F4 File Offset: 0x0005F2F4
	public void EnableBanner(bool enabled)
	{
		this.Enable(enabled);
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00061100 File Offset: 0x0005F300
	public void EnableCollider(bool enabled)
	{
		base.collider.enabled = enabled;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00061110 File Offset: 0x0005F310
	public void EnableTabs(bool enabled)
	{
		if (this._tabContainer != null)
		{
			NGUITools.SetActive(this._tabContainer, enabled);
		}
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00061130 File Offset: 0x0005F330
	public GameObject GetGameObject()
	{
		return base.gameObject;
	}

	// Token: 0x0400103D RID: 4157
	private const int secondsInDay = 86400;

	// Token: 0x0400103E RID: 4158
	private List<string> _texturesLoaded = new List<string>();

	// Token: 0x0400103F RID: 4159
	private UITexture _texture;

	// Token: 0x04001040 RID: 4160
	private GameObject _beforeLoading;

	// Token: 0x04001041 RID: 4161
	private GameObject _tabContainer;
}
