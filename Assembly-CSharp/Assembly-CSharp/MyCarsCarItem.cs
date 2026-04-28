using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C7 RID: 711
public class MyCarsCarItem : MonoBehaviour, FastWalletListener
{
	// Token: 0x060014DA RID: 5338 RVA: 0x00084B9C File Offset: 0x00082D9C
	private void Awake()
	{
		Setup.Instance.WalletListener.RegisterListener(this);
		this.labelName = Util.GetObjectExactMatch(base.gameObject, "Label").GetComponent<UILabel>();
		this.unknownObj = Util.GetObjectExactMatch(base.gameObject, "Unknown");
		this.knownObj = Util.GetObjectExactMatch(base.gameObject, "Known");
		this.bannerObj = Util.GetObjectExactMatch(base.gameObject, "MiniBanner");
		this.saleBannerObj = Util.GetObjectExactMatch(base.gameObject, "SaleBanner");
		this.lockedObj = Util.GetObjectExactMatch(this.knownObj, "Locked");
		this.lockedLabelName = Util.GetObjectExactMatch(this.lockedObj, "LabelName").GetComponent<UILabel>();
		this.selectedObj = Util.GetObjectExactMatch(this.knownObj, "Selected");
		this.unselectedObj = Util.GetObjectExactMatch(this.knownObj, "Unselected");
		this.hardcurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "HardCurrency");
		this.softcurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "SoftCurrency");
		this.tokencurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "CarTokenCurrency");
		this._prestigeObj = Util.GetObjectExactMatch(base.gameObject, "PrestigeIcon");
		this._testTrackBox = Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale");
		this._testTrackCheckmark = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale"), "CompletedCheckmark");
		this._testTrackCheckmarkBorder = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale"), "CheckBoxBorder");
		this.legendaryCarHint = Util.GetObjectExactMatch(base.gameObject, "LegendaryCarHint");
		this._eliteIcon = Util.GetObjectExactMatch(base.gameObject, "EliteIcon");
		this._timerObj = Util.GetObjectExactMatch(base.gameObject, "Timer");
		this._trialProgressLabel = Util.GetObjectExactMatch(base.gameObject, "ProgressLabel").GetComponent<UILabel>();
		this._thumbnailTexture = Util.GetObjectExactMatch(this.knownObj, "Texture").GetComponent<UITexture>();
		this._timerLabel = Util.FindComponent<UILabel>(this._timerObj);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "frameRegular");
		if (objectExactMatch != null)
		{
			this._bgSprite = objectExactMatch.GetComponent<UISprite>();
			if (this._bgSprite != null)
			{
				this._originalColor = this._bgSprite.color;
			}
		}
		this.parent = null;
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00084E14 File Offset: 0x00083014
	private void Start()
	{
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			UILabel component = Util.GetObjectExactMatch(this.bannerObj, "LabelName").GetComponent<UILabel>();
			UIUtils.ResizeLabelForText(component);
		}));
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x00084E30 File Offset: 0x00083030
	public void CarTokensUpdated()
	{
		this.Init(this.parent, this.carInfo);
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x00084E44 File Offset: 0x00083044
	public void Init(MyCarsUI parentScreen, MyCarsCarItem.MyCarInfo info)
	{
		this.parent = parentScreen;
		global::EB.Debug.Log("Creating tutorial hook for " + info.carMetaData.name, new object[0]);
		TutorialHook component = base.GetComponent<TutorialHook>();
		if (component != null)
		{
			component._tutorialId = info.carMetaData.name;
		}
		this.carInfo = info;
		this._isHeroOrLegend = this.carInfo.carMetaData.isLegendary || this.carInfo.carMetaData.isHero;
		this.labelName.text = this.carInfo.carMetaData.friendlyName;
		if ((double)this.labelName.relativeSize.y > 1.1)
		{
			this.labelName.font = this.fontSelector;
			this.labelName.MakePixelPerfect();
		}
		this.lockedLabelName.text = this.carInfo.carMetaData.friendlyName;
		if ((double)this.lockedLabelName.relativeSize.y > 1.1)
		{
			this.lockedLabelName.font = this.fontSelector;
			this.lockedLabelName.MakePixelPerfect();
		}
		UIUtils.CenterSpriteAndLabel(this.lockedObj, "IconLock", "LabelName");
		UIUtils.CenterSpriteAndLabel(this.hardcurrencyobj, "spriteHardCurrency", "LabelHardCurrency");
		UIUtils.CenterSpriteAndLabel(this.softcurrencyobj, "spriteSoftCurrency", "LabelSoftCurrency");
		UIUtils.CenterSpriteAndLabel(this.unselectedObj, "HardCurrency", "SoftCurrency");
		int num = (int)this.carInfo.record.recipe.CarClass;
		num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.knownObj, "PI");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "iconPI");
			if (objectExactMatch2 != null)
			{
				UISprite component2 = objectExactMatch2.GetComponent<UISprite>();
				if (component2 != null)
				{
					component2.color = Tuning.Instance.TierColors[num];
				}
			}
			GameObject gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelPI");
			if (gameObject != null)
			{
				UILabel component3 = gameObject.GetComponent<UILabel>();
				if (component3 != null && info.state != MyCarsCarItem.MyCarInfo.CarState.Unknown)
				{
					component3.text = CarStatsDisplayHelper.Instance.GetPI(info.carMetaData.name, info.record.carId, info.carMetaData.hash).ToString();
				}
			}
			gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelMaxPI");
			if (gameObject != null)
			{
				UILabel component4 = gameObject.GetComponent<UILabel>();
				if (component4 != null && info.state != MyCarsCarItem.MyCarInfo.CarState.Unknown)
				{
					component4.text = "/" + ((!string.IsNullOrEmpty(info.record.recipe.PrestigeCar)) ? CarStatsDisplayHelper.Instance.GetMaxPIForPrestigeCar(info.record) : CarStatsDisplayHelper.Instance.GetMaxPiForDefaultClass(info.carMetaData)).ToString();
				}
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "iconLogo");
		if (objectExactMatch3 != null)
		{
			UISprite component5 = objectExactMatch3.GetComponent<UISprite>();
			if (component5 != null)
			{
				component5.spriteName = this.carInfo.carMetaData.logoSpriteName;
				component5.MakePixelPerfect();
				component5.transform.localScale *= 0.63f;
			}
		}
		bool flag = this.carInfo.carMetaData.softCostSale > 0 || this.carInfo.carMetaData.hardCostSale > 0;
		bool flag2 = this.carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this.carInfo.carMetaData.carTokenOnSalePrice > 0;
		bool flag3 = this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Unselected || this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked;
		this.UpdateState();
		if ((flag2 || flag) && flag3)
		{
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "bgBottom");
			if (objectExactMatch4 != null)
			{
				NGUITools.SetActive(objectExactMatch4, false);
			}
			GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "Timer");
			if (objectExactMatch5 != null && !flag2)
			{
				NGUITools.SetActive(objectExactMatch5, false);
			}
			GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "NewBanner");
			if (!info.carMetaData.IsGachaOnly())
			{
				NGUITools.SetActive(objectExactMatch6, false);
			}
		}
		else
		{
			if (this.saleBannerObj != null)
			{
				NGUITools.SetActive(this.saleBannerObj, false);
			}
			GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "bgBottomSale");
			if (objectExactMatch7 != null)
			{
				NGUITools.SetActive(objectExactMatch7, false);
			}
			GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Timer");
			if (objectExactMatch8 != null)
			{
				NGUITools.SetActive(objectExactMatch8, false);
			}
			GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "NewBanner");
			if (!info.carMetaData.IsGachaOnly())
			{
				NGUITools.SetActive(objectExactMatch9, false);
			}
		}
		bool flag4 = TutorialManager.Instance.IsTutorialCompleted();
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent && TournamentManager.Instance.Latest.IsActive() && flag4)
		{
			NGUITools.SetActive(this._testTrackBox, true);
			if (TournamentManager.Instance.Latest.IsActive())
			{
				bool flag5 = TournamentCarUseTracker.Instance.IsCarComplete(this.carInfo.record.carId);
				NGUITools.SetActive(this._testTrackCheckmark, flag5);
				NGUITools.SetActive(this._testTrackCheckmarkBorder, flag5);
				NGUITools.SetActive(this._trialProgressLabel.gameObject, !flag5);
				if (!flag5)
				{
					this._trialProgressLabel.text = TournamentCarUseTracker.Instance.GetCarProgress(this.carInfo.record.carId).ToString() + "/" + 6.ToString();
				}
			}
		}
		else
		{
			NGUITools.SetActive(this._testTrackBox, false);
		}
		if (info.record.recipe.IsCurrentlyElite())
		{
			NGUITools.SetActive(this._eliteIcon, true);
			TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
		}
		bool flag6 = Profile.Instance.IsRecipeOwned(this.carInfo.record.carId, this.carInfo.record.recipe.hash) && this.carInfo.record.recipe.CarClass > (CarClass.CAR_CLASS)CarDB.GetCarMetaData(this.carInfo.record.recipe.hash).carClass;
		NGUITools.SetActive(this._prestigeObj, flag6);
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "LabelSoftCurrency");
		if (objectExactMatch10 != null)
		{
			UILabel component6 = objectExactMatch10.GetComponent<UILabel>();
			if (component6 != null)
			{
				bool flag7 = this.carInfo.carMetaData.softCostSale > 0;
				int num2 = ((!flag7) ? this.carInfo.carMetaData.softCost : this.carInfo.carMetaData.softCostSale);
				component6.text = Localizer.FormatNumber((float)num2, true);
			}
		}
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "LabelHardCurrency");
		if (objectExactMatch11 != null)
		{
			UILabel component7 = objectExactMatch11.GetComponent<UILabel>();
			if (component7 != null)
			{
				bool flag8 = this.carInfo.carMetaData.hardCostSale > 0;
				int num3 = ((!flag8) ? this.carInfo.carMetaData.hardCost : this.carInfo.carMetaData.hardCostSale);
				component7.text = Localizer.FormatNumber((float)num3, true);
			}
		}
		GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "CarTokenCurrency");
		GameObject objectExactMatch13 = Util.GetObjectExactMatch(objectExactMatch12, "CarTokenProgress");
		if (objectExactMatch12 != null)
		{
			int num4 = ((!flag2) ? this.carInfo.carMetaData.carTokenBuyPrice : this.carInfo.carMetaData.carTokenOnSalePrice);
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch12);
			string text = Localizer.FormatNumber((float)num4, true);
			string text2 = text;
			uilabel.text = text2;
			UIUtils.CenterSpriteAndLabel(objectExactMatch12, "spriteCarTokenCurrency", "CarTokenLabel");
		}
		NGUITools.SetActive(this.softcurrencyobj, false);
		if ((float)this.carInfo.carMetaData.hardCost <= 0f)
		{
			NGUITools.SetActive(this.hardcurrencyobj, false);
		}
		if ((this.carInfo.carMetaData.isHero && !flag2) || (this.carInfo.carMetaData.carTokenBuyPrice <= 0 && !flag2))
		{
			NGUITools.SetActive(this.tokencurrencyobj, false);
		}
		if ((!this.carInfo.carMetaData.isHero || flag2) && !this.carInfo.carMetaData.IsGachaOnly())
		{
			NGUITools.SetActive(this.legendaryCarHint, false);
		}
		GameObject objectExactMatch14 = Util.GetObjectExactMatch(base.gameObject, "HeroTag");
		NGUITools.SetActive(objectExactMatch14, this.carInfo.carMetaData.name.Contains("ff6") || this.carInfo.carMetaData.ShowHeroFlag);
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x00085804 File Offset: 0x00083A04
	private void UpdateCarThumbnail()
	{
		if (this.carInfo.record.recipe.IsEliteCar())
		{
			TexturePoolManager.Instance.LoadTexture(this.EliteThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteTextureLoaded));
		}
		else if (Profile.Instance.IsRecipeOwned(this.carInfo.record.carId, this.carInfo.record.recipe.hash))
		{
			TexturePoolManager.Instance.LoadTexture(this.UserThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this.StockThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x000858C0 File Offset: 0x00083AC0
	private void Update()
	{
		if (this.carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this.carInfo.carMetaData.carTokenOnSalePrice > 0 && this._timerLabel != null)
		{
			this._timerLabel.text = Localizer.FormatTime(this.carInfo.carMetaData.carTokenSaleExpiryTime, true);
		}
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x060014E0 RID: 5344 RVA: 0x0008592C File Offset: 0x00083B2C
	private string StockThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this.carInfo.carMetaData.name;
		}
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x060014E1 RID: 5345 RVA: 0x00085948 File Offset: 0x00083B48
	private string EliteThumbnailTexturePath
	{
		get
		{
			return "ui_elite_thumbnails/" + this.carInfo.carMetaData.name;
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x060014E2 RID: 5346 RVA: 0x00085964 File Offset: 0x00083B64
	private string UserThumbnailTexturePath
	{
		get
		{
			return string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				this.carInfo.record.carId,
				"_",
				this.carInfo.record.recipe.GetVisualUpgradeString(),
				".jpg"
			});
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x060014E3 RID: 5347 RVA: 0x000859F8 File Offset: 0x00083BF8
	private string UserOldThumbnailTexturePath
	{
		get
		{
			return string.Concat(new object[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				this.carInfo.record.recipe.hash,
				".jpg"
			});
		}
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x00085A74 File Offset: 0x00083C74
	private void UpdateState()
	{
		bool flag = false;
		WalletManager walletManager = Hub.Instance.WalletManager;
		if (walletManager.Sale != null)
		{
			RedeemerItem redeemerItem = new RedeemerItem("car", this.carInfo.carMetaData.name.Replace("car_attribute_", string.Empty), 1);
			flag = walletManager.PayoutsContainRedeemer(redeemerItem);
			UIUtils.SetLabelContents(this.bannerObj, "LabelName", walletManager.Sale.Banner.Title);
		}
		this._bgSprite.color = this._originalColor;
		NGUITools.SetActive(this.labelName.gameObject, true);
		if (this.carInfo.carMetaData.isLegendary || this.carInfo.carMetaData.ShowHeroFlag)
		{
			this._bgSprite.color = this.legendaryCarColor;
		}
		else if (this.carInfo.carMetaData.isHero)
		{
			this._bgSprite.color = this.heroCarColor;
		}
		else
		{
			this._bgSprite.color = this._originalColor;
		}
		bool flag2 = this.carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this.carInfo.carMetaData.carTokenOnSalePrice > 0;
		switch (this.carInfo.state)
		{
		case MyCarsCarItem.MyCarInfo.CarState.Unselected:
			NGUITools.SetActive(this.bannerObj, SaleManager.Instance.IsSaleAvailable && flag);
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this._timerObj, flag2);
			NGUITools.SetActive(this.saleBannerObj, flag2);
			NGUITools.SetActive(this.selectedObj, false);
			NGUITools.SetActive(this.unselectedObj, true);
			this.UpdateCarThumbnail();
			break;
		case MyCarsCarItem.MyCarInfo.CarState.Selected:
			this._bgSprite.color = this.selectedColor;
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, true);
			NGUITools.SetActive(this.unselectedObj, false);
			NGUITools.SetActive(this.bannerObj, false);
			this.UpdateCarThumbnail();
			break;
		case MyCarsCarItem.MyCarInfo.CarState.Locked:
		{
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this._timerObj, flag2);
			NGUITools.SetActive(this.lockedObj, !this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.labelName.gameObject, this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.selectedObj, false);
			NGUITools.SetActive(this.unselectedObj, this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.bannerObj, SaleManager.Instance.IsSaleAvailable && flag);
			NGUITools.SetActive(this.legendaryCarHint, this.carInfo.carMetaData.isHero && !flag2);
			NGUITools.SetActive(this.tokencurrencyobj, flag2);
			GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "bgBottom");
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, true);
			}
			gameObject = Util.GetObjectExactMatch(base.gameObject, "bgBottomSale");
			if (gameObject != null && flag2)
			{
				NGUITools.SetActive(gameObject, true);
			}
			else
			{
				NGUITools.SetActive(gameObject, false);
			}
			this.UpdateCarThumbnail();
			break;
		}
		case MyCarsCarItem.MyCarInfo.CarState.Owned:
		{
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this._timerObj, false);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, true);
			NGUITools.SetActive(this.unselectedObj, false);
			NGUITools.SetActive(this.bannerObj, false);
			this._bgSprite.color = this.ownedColor;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.selectedObj, "LabelSelected");
			if (objectExactMatch != null)
			{
				UILabel component = objectExactMatch.GetComponent<UILabel>();
				if (component != null)
				{
					component.text = "ID_UI_MYCAR_OWNED";
					component.color = this.ownedLabelColor;
				}
			}
			this.UpdateCarThumbnail();
			break;
		}
		case MyCarsCarItem.MyCarInfo.CarState.Unknown:
			NGUITools.SetActive(this.unknownObj, true);
			NGUITools.SetActive(this.knownObj, false);
			break;
		}
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00085EEC File Offset: 0x000840EC
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.carInfo.carMetaData.name))
		{
			CarDB.Recipe recipe = this.carInfo.record.recipe;
			if (recipe == null)
			{
				global::EB.Debug.LogWarning("Getting default recipe!", new object[0]);
				this.carInfo.record.recipe = CarDB.GetRecipe(this.carInfo.carMetaData);
				recipe = this.carInfo.record.recipe;
				recipe.quartermile = this.carInfo.record.quartermile;
			}
			if (this.parent != null)
			{
				this.parent.SwapCar(recipe, false);
			}
			else
			{
				global::EB.Debug.LogError("No parent screen! Sending message instead, but this will break the details screen!", new object[0]);
				base.SendMessageUpwards("SwapCar", recipe);
			}
			Hashtable hashtable = new Hashtable();
			hashtable.Add("CarSelected", true);
			UICameraController.Instance.SendMessage("BackSelectedParam", hashtable);
			GameObject gameObject = ScreenManager.Instance.OpenScreen("CarDetailsUI", false);
			if (gameObject != null)
			{
				CarDetailsUI component = gameObject.GetComponent<CarDetailsUI>();
				if (component != null)
				{
					component.Init(this.carInfo);
				}
			}
		}
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00086024 File Offset: 0x00084224
	public void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			TexturePoolManager.Instance.LoadTexture(this.UserOldThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserOldTextureLoaded));
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
		this._thumbnailTexture.MakePixelPerfect();
		this._curTexturePath = this.UserThumbnailTexturePath;
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00086080 File Offset: 0x00084280
	public void OnUserOldTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			TexturePoolManager.Instance.LoadTexture(this.StockThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
		this._thumbnailTexture.MakePixelPerfect();
		this._curTexturePath = this.UserOldThumbnailTexturePath;
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x000860DC File Offset: 0x000842DC
	public void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnailTexture.mainTexture = texture;
			this._curTexturePath = this.StockThumbnailTexturePath;
		}
		else
		{
			global::EB.Debug.LogWarning("failed to load thumbnail for " + this.carInfo.carMetaData.name, new object[0]);
		}
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x00086138 File Offset: 0x00084338
	public void OnEliteTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnailTexture.mainTexture = texture;
			this._curTexturePath = this.EliteThumbnailTexturePath;
		}
		else
		{
			global::EB.Debug.LogWarning("failed to load thumbnail for " + this.carInfo.carMetaData.name, new object[0]);
		}
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x00086194 File Offset: 0x00084394
	private void OnEliteIconLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteIcon.GetComponent<UITexture>().mainTexture = texture;
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite car Icon texture", new object[0]);
		}
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x000861D4 File Offset: 0x000843D4
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x000861E8 File Offset: 0x000843E8
	private void OnDestroy()
	{
		this.ReleaseTexture();
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x00086200 File Offset: 0x00084400
	public void OnOffersFetched()
	{
		this.UpdateState();
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x00086208 File Offset: 0x00084408
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x0008620C File Offset: 0x0008440C
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x00086210 File Offset: 0x00084410
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x040014D1 RID: 5329
	private UILabel labelName;

	// Token: 0x040014D2 RID: 5330
	private UILabel lockedLabelName;

	// Token: 0x040014D3 RID: 5331
	private UILabel _timerLabel;

	// Token: 0x040014D4 RID: 5332
	private MyCarsCarItem.MyCarInfo carInfo;

	// Token: 0x040014D5 RID: 5333
	private GameObject bannerObj;

	// Token: 0x040014D6 RID: 5334
	private GameObject unknownObj;

	// Token: 0x040014D7 RID: 5335
	private GameObject knownObj;

	// Token: 0x040014D8 RID: 5336
	private GameObject lockedObj;

	// Token: 0x040014D9 RID: 5337
	private GameObject selectedObj;

	// Token: 0x040014DA RID: 5338
	private GameObject unselectedObj;

	// Token: 0x040014DB RID: 5339
	private GameObject hardcurrencyobj;

	// Token: 0x040014DC RID: 5340
	private GameObject softcurrencyobj;

	// Token: 0x040014DD RID: 5341
	private GameObject tokencurrencyobj;

	// Token: 0x040014DE RID: 5342
	private GameObject saleBannerObj;

	// Token: 0x040014DF RID: 5343
	private GameObject _prestigeObj;

	// Token: 0x040014E0 RID: 5344
	private GameObject _testTrackCheckmark;

	// Token: 0x040014E1 RID: 5345
	private GameObject _testTrackCheckmarkBorder;

	// Token: 0x040014E2 RID: 5346
	private GameObject _testTrackBox;

	// Token: 0x040014E3 RID: 5347
	private GameObject _eliteIcon;

	// Token: 0x040014E4 RID: 5348
	private GameObject legendaryCarHint;

	// Token: 0x040014E5 RID: 5349
	private GameObject _timerObj;

	// Token: 0x040014E6 RID: 5350
	public Color ownedColor = Color.cyan;

	// Token: 0x040014E7 RID: 5351
	public Color selectedColor = Color.green;

	// Token: 0x040014E8 RID: 5352
	public Color heroCarColor = new Color(1f, 0.6509804f, 0f);

	// Token: 0x040014E9 RID: 5353
	public Color legendaryCarColor = new Color(0.623529434f, 1f, 1f);

	// Token: 0x040014EA RID: 5354
	public Color ownedLabelColor = Color.green;

	// Token: 0x040014EB RID: 5355
	public Color saleColor = Color.red;

	// Token: 0x040014EC RID: 5356
	public UIFontBase fontSelector;

	// Token: 0x040014ED RID: 5357
	private MyCarsUI parent;

	// Token: 0x040014EE RID: 5358
	private UILabel _trialProgressLabel;

	// Token: 0x040014EF RID: 5359
	private UITexture _thumbnailTexture;

	// Token: 0x040014F0 RID: 5360
	private string _curTexturePath;

	// Token: 0x040014F1 RID: 5361
	private UISprite _bgSprite;

	// Token: 0x040014F2 RID: 5362
	private Color _originalColor;

	// Token: 0x040014F3 RID: 5363
	private bool _isHeroOrLegend;

	// Token: 0x020002C8 RID: 712
	public class MyCarInfo
	{
		// Token: 0x040014F4 RID: 5364
		public CarDB.CarMetaData carMetaData;

		// Token: 0x040014F5 RID: 5365
		public MyCarsCarItem.MyCarInfo.CarState state;

		// Token: 0x040014F6 RID: 5366
		public CarManager.CarRecord record;

		// Token: 0x020002C9 RID: 713
		public enum CarState
		{
			// Token: 0x040014F8 RID: 5368
			Unselected,
			// Token: 0x040014F9 RID: 5369
			Selected,
			// Token: 0x040014FA RID: 5370
			Locked,
			// Token: 0x040014FB RID: 5371
			Owned,
			// Token: 0x040014FC RID: 5372
			Unknown
		}
	}
}
