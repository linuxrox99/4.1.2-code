using System;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000262 RID: 610
public abstract class SaleBannerBase : MonoBehaviour, FastWalletListener
{
	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06001057 RID: 4183 RVA: 0x000612AC File Offset: 0x0005F4AC
	protected SaleBannerBase.BannerWidgets Widgets
	{
		get
		{
			return this._widgets;
		}
	}

	// Token: 0x06001058 RID: 4184
	protected abstract void InitializeWidgets();

	// Token: 0x06001059 RID: 4185 RVA: 0x000612B4 File Offset: 0x0005F4B4
	protected void LoadTexture(string textureName, global::EB.Action<Texture2D> cb)
	{
		TexturePoolManager.Instance.LoadTexture(textureName, this, cb);
		this._texturesLoaded.Add(textureName);
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x000612D0 File Offset: 0x0005F4D0
	protected virtual void OnAwake()
	{
		this._texturesLoaded = new List<string>();
		this._widgets = new SaleBannerBase.BannerWidgets();
		this.InitializeWidgets();
		this.Enable(false);
		this.RefreshSaleInfo();
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x000612FC File Offset: 0x0005F4FC
	protected virtual void OnStart()
	{
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x00061300 File Offset: 0x0005F500
	protected virtual void OnUpdate()
	{
		if (this.Widgets.LabelTimer != null)
		{
			if (this._wm.Sale != null)
			{
				PayoutSale.PayoutBanner banner = this._wm.Sale.Banner;
				if (banner != null)
				{
					string text = Localizer.FormatTime(this._wm.Sale.SecondsRemaining, true);
					if (this.Widgets.LabelDescription != null)
					{
						this.Widgets.LabelDescription.text = string.Format(banner.SubTitle, text);
					}
					if (this.Widgets.LabelTimer != null)
					{
						this.Widgets.LabelTimer.text = string.Format(banner.Title, text);
					}
					return;
				}
			}
			this.Enable(false);
		}
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x000613D0 File Offset: 0x0005F5D0
	private void Awake()
	{
		this._wm = Hub.Instance.WalletManager;
		Setup.Instance.WalletListener.RegisterListener(this);
		this.OnAwake();
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x00061404 File Offset: 0x0005F604
	private void Start()
	{
		this.OnStart();
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x0006140C File Offset: 0x0005F60C
	private void Update()
	{
		this.OnUpdate();
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x00061414 File Offset: 0x0005F614
	private void OnDestroy()
	{
		foreach (string text in this._texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x00061490 File Offset: 0x0005F690
	protected virtual void RefreshSaleInfo()
	{
		bool flag = false;
		if (this._wm.Sale != null)
		{
			PayoutSale.PayoutBanner banner = this._wm.Sale.Banner;
			if (banner != null)
			{
				this.Enable(true);
				string text = Localizer.FormatTime(this._wm.Sale.SecondsRemaining, true);
				if (this.Widgets.LabelDescription != null)
				{
					this.Widgets.LabelDescription.text = string.Format(banner.SubTitle, text);
				}
				if (this.Widgets.LabelTimer != null)
				{
					this.Widgets.LabelTimer.text = string.Format(banner.Title, text);
				}
				if (!string.IsNullOrEmpty(banner.Image))
				{
					this.LoadTexture(banner.Image, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
				}
				this.Widgets.Backing.color = this._wm.Sale.Colour;
				UIEventListener.Get(base.gameObject).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
				flag = true;
			}
		}
		this.Enable(flag);
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x000615B8 File Offset: 0x0005F7B8
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (this.Widgets.Texture != null)
			{
				this.Widgets.Texture.mainTexture = texture;
				this.Widgets.Texture.MakePixelPerfect();
			}
			if (this.Widgets.BeforeLoading != null)
			{
				NGUITools.SetActive(this.Widgets.BeforeLoading, false);
			}
		}
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x00061630 File Offset: 0x0005F830
	public void Enable(bool enabled)
	{
		global::EB.Debug.LogWarning("BannerEnable: " + enabled, new object[0]);
		NGUITools.SetActive(base.gameObject, enabled);
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x0006165C File Offset: 0x0005F85C
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("SaleUI", true);
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x00061670 File Offset: 0x0005F870
	public void OnOffersFetched()
	{
		this.RefreshSaleInfo();
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x00061678 File Offset: 0x0005F878
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x0006167C File Offset: 0x0005F87C
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x00061680 File Offset: 0x0005F880
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04001043 RID: 4163
	protected SaleBannerBase.BannerWidgets _widgets;

	// Token: 0x04001044 RID: 4164
	private string _bannerTimerText = string.Empty;

	// Token: 0x04001045 RID: 4165
	protected List<string> _texturesLoaded = new List<string>();

	// Token: 0x04001046 RID: 4166
	protected WalletManager _wm;

	// Token: 0x02000263 RID: 611
	protected class BannerWidgets
	{
		// Token: 0x04001047 RID: 4167
		public GameObject BeforeLoading;

		// Token: 0x04001048 RID: 4168
		public UITexture Texture;

		// Token: 0x04001049 RID: 4169
		public UILabel LabelDescription;

		// Token: 0x0400104A RID: 4170
		public UILabel LabelTimer;

		// Token: 0x0400104B RID: 4171
		public UISprite Backing;
	}
}
