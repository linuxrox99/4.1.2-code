using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000322 RID: 802
public class VisualUpgradeUI : MonoBehaviour
{
	// Token: 0x170002FB RID: 763
	// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000AA1F4 File Offset: 0x000A83F4
	public CarDB.Recipe CarRecipe
	{
		get
		{
			return this._carCurrentRecipe;
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x060018C3 RID: 6339 RVA: 0x000AA250 File Offset: 0x000A8450
	// (set) Token: 0x060018C2 RID: 6338 RVA: 0x000AA1FC File Offset: 0x000A83FC
	private bool TransactionInProgress
	{
		get
		{
			return this._transactionInProgress;
		}
		set
		{
			if (value == this._transactionInProgress)
			{
				return;
			}
			this._transactionInProgress = value;
			if (this._transactionInProgress)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
			}
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x060018C4 RID: 6340 RVA: 0x000AA258 File Offset: 0x000A8458
	// (set) Token: 0x060018C5 RID: 6341 RVA: 0x000AA260 File Offset: 0x000A8460
	public bool AllowInput
	{
		get
		{
			return this._allowInput;
		}
		set
		{
			this._allowInput = value;
		}
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x000AA26C File Offset: 0x000A846C
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "contents");
		this._nonCustomizableLabel = Util.GetObjectExactMatch(base.gameObject, "NonCustomizableLabel").GetComponent<UILabel>();
		this._nonCustomizableLabel.text = string.Empty;
		this._grid = Util.FindComponent<UIGrid>(objectExactMatch);
		this._info = Util.GetObjectExactMatch(base.gameObject, "VisualUpgradeItemInfo");
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this._uiCameraController = GameObject.Find("3D_UI_MANAGER(Clone)").GetComponent<UICameraController>();
		this._isElite = Profile.Instance.Recipe.IsEliteCar();
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x000AA330 File Offset: 0x000A8530
	private void Start()
	{
		this.InitializePlayerCar();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnVisualUpgradeUIOpened", typeof(SequenceEvent_GameEvent));
		this._record = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		this._rimPaintBarGameObj = Util.GetObjectExactMatch(base.gameObject, "RimPaintBar");
		NGUITools.SetActive(this._rimPaintBarGameObj, false);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Name_lbl");
		this._labelVUName = Util.FindComponent<UILabel>(gameObject);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "CashAward_lbl");
		this._labelVUCashAward = Util.FindComponent<UILabel>(gameObject);
		this._hardCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		this._softCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "SoftCur_btn");
		this._gachaUpgradeBtn = Util.GetObjectExactMatch(base.gameObject, "GachaCur_btn");
		this._installBtn = Util.GetObjectExactMatch(base.gameObject, "Install_btn");
		this._removeBtn = Util.GetObjectExactMatch(base.gameObject, "Remove_btn");
		this._rightAnchor = Util.GetObjectExactMatch(base.gameObject, "Right").GetComponent<UIAnchor>();
		this._gachaTexture = Util.GetObjectExactMatch(base.gameObject, "gacha_texture").GetComponent<UITexture>();
		this._gachaLabel = Util.GetObjectExactMatch(base.gameObject, "gacha_label").GetComponent<UILabel>();
		this.ToggleButtons(false, false, false, false);
		this._cameraRotation = Camera.mainCamera.GetComponent<CameraRotation>();
		this._uiCamera = GameObject.Find("Camera").camera;
		this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		this._carCurrentRecipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
		}));
		NGUITools.SetActive(this._info, false);
		this.DisplayMainVisualUpgradeList();
		if (this._gachaTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture("ui_gacha/Gacha_Icons_Visual", this, new global::EB.Action<Texture2D>(this.OnGachaTexture));
		}
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x000AA554 File Offset: 0x000A8754
	private void StopTextAnimations()
	{
		this._doGlowAfterTextAnimationsComplete = false;
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		this._doGlowAfterTextAnimationsComplete = true;
		this._textAnimations.Clear();
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x000AA5D4 File Offset: 0x000A87D4
	private void OnGachaTexture(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaTexture.mainTexture = texture;
		}
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x000AA5F0 File Offset: 0x000A87F0
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_gacha/Gacha_Icons_Visual");
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x000AA604 File Offset: 0x000A8804
	private void ToggleButtons(bool softCur, bool hardCur, bool installVU, bool removeVU)
	{
		int num = Convert.ToInt32(this._softCurrencyLbl.text);
		int num2 = Convert.ToInt32(this._hardCurrencyLbl.text);
		int numFreeVisualUpgrades = Setup.Instance.InventoryListener.NumFreeVisualUpgrades;
		if (numFreeVisualUpgrades > 0 && (softCur || hardCur))
		{
			NGUITools.SetActive(this._gachaUpgradeBtn, true);
			NGUITools.SetActive(this._softCurrencyBtn, false);
			NGUITools.SetActive(this._hardCurrencyBtn, false);
			if (this._gachaLabel != null)
			{
				this._gachaLabel.text = Localizer.Format("ID_VISUAL_UPGRADE_GACHA_COUNT", new object[] { numFreeVisualUpgrades });
			}
		}
		else
		{
			NGUITools.SetActive(this._gachaUpgradeBtn, false);
			NGUITools.SetActive(this._softCurrencyBtn, num > 0 && softCur);
			NGUITools.SetActive(this._hardCurrencyBtn, num2 > 0 && hardCur);
		}
		NGUITools.SetActive(this._installBtn, installVU);
		NGUITools.SetActive(this._removeBtn, removeVU);
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x000AA708 File Offset: 0x000A8908
	private void DisplayMainVisualUpgradeList()
	{
		this.InitializeVisualUpgradeScrollList(this._scrollListItem);
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = null;
		for (int i = 0; i < length; i++)
		{
			if (i != 8)
			{
				if (i != 10)
				{
					if (i != 9)
					{
						if (i != 6)
						{
							scrollListItemVisualUpgrade = this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeListClicked", Localizer.GetString("ID_VISUAL_UPGRADE_" + ((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString()), "vu_icon_" + ((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString().ToLower(), (CarDB.VISUAL_UPGRADE_CATEGORY)i, 2f);
							scrollListItemVisualUpgrade.ShowTextureOnClick = true;
						}
					}
				}
			}
		}
		this._cameraRotation._touchYCutoff = this._uiCamera.GetScreenHeight() / 2f + this._uiCamera.WorldToScreenPoint(this._scrollBar.transform.position).y - scrollListItemVisualUpgrade.GetSize().y * 0.5f;
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x000AA838 File Offset: 0x000A8A38
	private void OnVisualUpgradeListClicked(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._uiCameraController.MoveCameraToVisualUpgradeLocator(visualUpgradeCategory);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("RotateCarToVisualUpgradeAngle", visualUpgradeCategory);
		}
		this._inMainMenu = false;
		List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList = CarDB.GetVisualUpgradeMetaDataList(visualUpgradeCategory);
		visualUpgradeMetaDataList.Sort(new Comparison<CarDB.VisualUpgradeMetaData>(this.CompareVUItems));
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = null;
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM:
		{
			this.InitializeVisualUpgradeScrollList(this._scrollListItem);
			this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			for (int i = 0; i < visualUpgradeMetaDataList.Count; i++)
			{
				if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory) || this._isElite)
				{
					break;
				}
				if (this.MatchDeviceType((CarDB.VISUAL_UPGRADE_DEVICE_TYPE)visualUpgradeMetaDataList[i].visualUpgradeDeviceType))
				{
					bool flag = true;
					if (!this.IsStockPart(visualUpgradeMetaDataList[i], null))
					{
						List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList2 = CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL);
						for (int j = 0; j < visualUpgradeMetaDataList2.Count; j++)
						{
							flag = Profile.RimOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[i], visualUpgradeMetaDataList2[j]);
							if (flag)
							{
								break;
							}
						}
					}
					if (visualUpgradeMetaDataList[i].visualUpgradeOEM)
					{
						if (this.IsStockPart(visualUpgradeMetaDataList[i], null))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[i], true, 2f));
						}
					}
					else if ((flag || !visualUpgradeMetaDataList[i].visualUpgradeHidden || DebugMenu.debugUnlock) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[i].Hash))
					{
						this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[i], Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[i]), 2f));
					}
					if (this.IsInstalledPart(visualUpgradeMetaDataList[i]) && this._visualUpgradeItems.Count > 0 && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[i].Hash))
					{
						scrollListItemVisualUpgrade = this._visualUpgradeItems[this._visualUpgradeItems.Count - 1];
					}
				}
			}
			this._setInitialRimMat = true;
			if (scrollListItemVisualUpgrade != null && this.IsStockPart(scrollListItemVisualUpgrade.VisualUpgradeMetadata, null) && this.IsInstalledPart(scrollListItemVisualUpgrade.VisualUpgradeMetadata) && this.IsCustomizable(scrollListItemVisualUpgrade.VisualUpgradeMetadata))
			{
				this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this.ToggleOwnedIcon(scrollListItemVisualUpgrade.VisualUpgradeMetadata, true);
			}
			else
			{
				this.ToggleRimPaintBar(true, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL:
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL_REAR:
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_REAR:
			break;
		default:
		{
			this.InitializeVisualUpgradeScrollList(this._scrollListItem);
			this.AddDeleteVisualUpgradeButtonIfNeeded(visualUpgradeCategory);
			for (int k = 0; k < visualUpgradeMetaDataList.Count; k++)
			{
				if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory) || this._isElite)
				{
					break;
				}
				if (this.MatchDeviceType((CarDB.VISUAL_UPGRADE_DEVICE_TYPE)visualUpgradeMetaDataList[k].visualUpgradeDeviceType))
				{
					if (visualUpgradeMetaDataList[k].visualUpgradeOEM)
					{
						if (this.IsStockPart(visualUpgradeMetaDataList[k], null))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[k], true, 2f));
						}
					}
					else
					{
						bool flag2 = true;
						if (!this.IsStockPart(visualUpgradeMetaDataList[k], null))
						{
							flag2 = Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[k]);
						}
						if ((flag2 || !visualUpgradeMetaDataList[k].visualUpgradeHidden || DebugMenu.debugUnlock) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[k].Hash))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[k], flag2, 2f));
						}
					}
					if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.BODY && this._visualUpgradeItems.Count > 0)
					{
						this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].MoveTextureUpOnSelection = true;
					}
					if (this._visualUpgradeItems.Count > 0)
					{
						this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowTextureOnClick = true;
						this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowShadow = visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.BODY;
						if (this.IsInstalledPart(visualUpgradeMetaDataList[k]) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[k].Hash))
						{
							scrollListItemVisualUpgrade = this._visualUpgradeItems[this._visualUpgradeItems.Count - 1];
						}
					}
				}
			}
			break;
		}
		}
		if (scrollListItemVisualUpgrade != null)
		{
			scrollListItemVisualUpgrade.OnScrollItemClicked();
		}
		if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory))
		{
			NGUITools.SetActive(this._scrollBar.gameObject, false);
			this.ToggleRimPaintBar(false, null);
			this._nonCustomizableLabel.text = "ID_VISUAL_UPGRADE_NON_CUSTOMIZABLE_" + visualUpgradeCategory.ToString();
		}
		else if (Profile.Instance.Recipe.IsEliteCar())
		{
			NGUITools.SetActive(this._scrollBar.gameObject, false);
			this.ToggleRimPaintBar(false, null);
			this._nonCustomizableLabel.text = "ID_VISUAL_UPGRADE_NON_CUSTOMIZABLE_" + visualUpgradeCategory.ToString();
		}
		else
		{
			NGUITools.SetActive(this._scrollBar.gameObject, true);
			this._nonCustomizableLabel.text = string.Empty;
		}
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x000AAEA8 File Offset: 0x000A90A8
	private bool MatchDeviceType(CarDB.VISUAL_UPGRADE_DEVICE_TYPE visualUpgradeDeviceType)
	{
		switch (visualUpgradeDeviceType)
		{
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.ALL:
			return true;
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.SAMSUNG:
			return SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper());
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.ANDROID:
			return true;
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.APPLE:
			return false;
		default:
			return true;
		}
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x000AAEF8 File Offset: 0x000A90F8
	private void AddDeleteVisualUpgradeButtonIfNeeded(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = new CarDB.VisualUpgradeMetaData();
		visualUpgradeMetaData.visualUpgradeCategory = (int)visualUpgradeCategory;
		visualUpgradeMetaData.visualUpgradeUIIconName = "Vinyl_Nothing";
		visualUpgradeMetaData.visualUpgradePrefabPath = string.Empty;
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
		case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
			this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaData, false, 2f));
			this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowTextureOnClick = true;
			break;
		}
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x000AAF9C File Offset: 0x000A919C
	public void OnVisualUpgradeClicked(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (!this._allowInput)
		{
			return;
		}
		base.StartCoroutine(this.DoVisualUpgradeClicked(visualUpgradeMetadata));
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x000AAFB8 File Offset: 0x000A91B8
	private IEnumerator DoVisualUpgradeClicked(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (this._isElite)
		{
			yield break;
		}
		string bonus = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
		if (visualUpgradeMetadata.visualUpgradePrefabPath.Equals(string.Empty))
		{
			NGUITools.SetActive(this._info, false);
			this._labelVUName.text = string.Empty;
			this._labelVUCashAward.text = string.Format("{0}", 0);
			this._carCurrentRecipe.RemoveVisualUpgrade(visualUpgradeMetadata.VisualUpgradeCategory);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
			this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
			this.ToggleButtons(false, false, false, true);
			yield break;
		}
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 || visualUpgradeMetadata.visualUpgradeCategory == 9 || visualUpgradeMetadata.visualUpgradeCategory == 8 || visualUpgradeMetadata.visualUpgradeCategory == 10)
		{
			base.StartCoroutine(this.OnRimOrRimMaterialSelected(visualUpgradeMetadata));
			this._softCurrencyBtn.transform.localPosition = this._softButtonPositionRim;
			this._hardCurrencyBtn.transform.localPosition = this._hardButtonPositionRim;
			this._installBtn.transform.localPosition = this._installButtonPositionRim;
			this._removeBtn.transform.localPosition = this._installButtonPositionRim;
		}
		else
		{
			NGUITools.SetActive(this._info, true);
			this.StopTextAnimations();
			this._labelVUName.text = Localizer.GetString(visualUpgradeMetadata.visualUpgradeUIName);
			int styleBonus = Mathf.RoundToInt(Tuning.Instance.CashBonusCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrencyStyleBonus);
			this._labelVUCashAward.text = Localizer.Format("ID_UI_VIS_UPGRADE_AWARDTEXT", new object[] { styleBonus.ToString() });
			NGUITools.SetActive(this._softCurrencyBtn, visualUpgradeMetadata.visualUpgradeSoftCurrency > 0f);
			NGUITools.SetActive(this._hardCurrencyBtn, visualUpgradeMetadata.visualUpgradeHardCurrency > 0f);
			this._softCurrencyBtn.transform.localPosition = this._softButtonPositionDefault;
			this._hardCurrencyBtn.transform.localPosition = (this._softCurrencyBtn.activeSelf ? this._hardButtonPositionDefault : this._hardButtonPositionDefaultNoSoft);
			this._installBtn.transform.localPosition = this._installButtonPositionDefault;
			this._removeBtn.transform.localPosition = this._installButtonPositionDefault;
			if (visualUpgradeMetadata.visualUpgradeCategory == 0)
			{
				this._softCurrencyBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._hardCurrencyBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._installBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._removeBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
			}
			bool softSale = visualUpgradeMetadata.visualUpgradeSoftCurrencySale > 0f;
			float softCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : (visualUpgradeMetadata.visualUpgradeSoftCurrency * Tuning.Instance.PremiumAccountDiscount));
			int softCost = ((!softSale) ? ((int)visualUpgradeMetadata.visualUpgradeSoftCurrency) : ((int)visualUpgradeMetadata.visualUpgradeSoftCurrencySale));
			softCost -= (int)softCostPremiumDiscount;
			this._softCurrencyLbl.text = string.Format("{0:0}", Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * (float)softCost);
			int softCostForXp = Mathf.RoundToInt(Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrency);
			float originalSoftXp = (float)Economy.CalculateXPForSoftSpent(softCostForXp, false);
			this._softXPRewardLbl.text = bonus + " +" + originalSoftXp.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumSoftXp = (float)Economy.CalculateXPForSoftSpent(softCostForXp, true);
				global::EB.Action<UILabel> cbSoft = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumSoftXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, originalSoftXp, premiumSoftXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbSoft, null));
			}
			if ((float)softCost != visualUpgradeMetadata.visualUpgradeSoftCurrency)
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelSoftCostSale", Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrency);
			}
			GameObject softSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
			if (softSaleBanner != null)
			{
				NGUITools.SetActive(softSaleBanner, (float)softCost != visualUpgradeMetadata.visualUpgradeSoftCurrency);
			}
			bool vipIconRequired = !softSale;
			NGUITools.SetActive(Util.GetObjectExactMatch(softSaleBanner, "LabelSale"), softSale);
			if (softSale)
			{
				UIUtils.SetLabelContents(softSaleBanner, "LabelSale", "ID_INVENTORY_SALE");
			}
			GameObject vipIcon = Util.GetObjectExactMatch(softSaleBanner, "VipIcon");
			if (vipIcon != null)
			{
				vipIcon.SetActive(vipIconRequired);
			}
			bool hardSale = visualUpgradeMetadata.visualUpgradeHardCurrencySale > 0f;
			float hardCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : (visualUpgradeMetadata.visualUpgradeHardCurrency * Tuning.Instance.PremiumAccountDiscount));
			int hardCost = ((!hardSale) ? ((int)visualUpgradeMetadata.visualUpgradeHardCurrency) : ((int)visualUpgradeMetadata.visualUpgradeHardCurrencySale));
			hardCost -= (int)hardCostPremiumDiscount;
			this._hardCurrencyLbl.text = string.Format("{0:0}", Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * (float)hardCost);
			if ((float)hardCost != visualUpgradeMetadata.visualUpgradeHardCurrency)
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelHardCostSale", visualUpgradeMetadata.visualUpgradeHardCurrency);
			}
			GameObject hardSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
			if (hardSaleBanner != null)
			{
				NGUITools.SetActive(hardSaleBanner, (float)hardCost != visualUpgradeMetadata.visualUpgradeHardCurrency);
			}
			vipIconRequired = !hardSale;
			NGUITools.SetActive(Util.GetObjectExactMatch(hardSaleBanner, "LabelSale"), hardSale);
			if (hardSale)
			{
				UIUtils.SetLabelContents(hardSaleBanner, "LabelSale", "ID_INVENTORY_SALE");
			}
			vipIcon = Util.GetObjectExactMatch(hardSaleBanner, "VipIcon");
			if (vipIcon != null)
			{
				vipIcon.SetActive(vipIconRequired);
			}
			this._hardXPRewardLbl.text = string.Empty;
			float originalHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, false);
			this._hardXPRewardLbl.text = bonus + " +" + originalHardXp.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
				global::EB.Action<UILabel> cbHard = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumHardXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, originalHardXp, premiumHardXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbHard, null));
			}
			if (this.IsEquipped(visualUpgradeMetadata) || (visualUpgradeMetadata.visualUpgradeName.Contains("_tutorial_") && !Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata)))
			{
				this.ToggleButtons(false, false, false, false);
			}
			else if (Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata) || this.IsStockPart(visualUpgradeMetadata, null))
			{
				this.ToggleButtons(false, false, true, false);
			}
			else
			{
				this.ToggleButtons(true, true, false, false);
			}
			this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
			this._curVUMetaData = visualUpgradeMetadata;
			this._curRimPaintVUMetaData = null;
		}
		this._carCreator.Cleanup(visualUpgradeMetadata.VisualUpgradeCategory);
		Assets.UnloadUnusedAssets();
		this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
		yield break;
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x000AAFE4 File Offset: 0x000A91E4
	private IEnumerator OnRimOrRimMaterialSelected(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (!this._allowInput)
		{
			yield break;
		}
		string bonus = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 || visualUpgradeMetadata.visualUpgradeCategory == 9)
		{
			this.StopTextAnimations();
			this._curVUMetaData = visualUpgradeMetadata;
			if (this.IsStockPart(visualUpgradeMetadata, null))
			{
				global::EB.Debug.Log("StockPart: " + visualUpgradeMetadata.visualUpgradeName, new object[0]);
				this.ToggleRimPaintBar(this._carMetaData.isFurious, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this._curRimPaintVUMetaData = this.GetStockVisualUpgardeMetadata(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL);
			}
			else if (!this.IsCustomizable(visualUpgradeMetadata))
			{
				global::EB.Debug.Log("Not customizable: " + visualUpgradeMetadata.visualUpgradeName, new object[0]);
				this.ToggleRimPaintBar(false, null);
				this._curRimPaintVUMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeMetadata.visualUpgradeDefaultMaterialHash);
			}
			else
			{
				global::EB.Debug.Log("dunno what this is: " + visualUpgradeMetadata.visualUpgradeName, new object[0]);
				this.ToggleRimPaintBar(true, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this._curRimPaintVUMetaData = this._rimPaintPanelItems[0].VisualUpgradeMetadata;
			}
			this._carCurrentRecipe.SetVisualUpgrade(this._curRimPaintVUMetaData);
			this.ToggleOwnedIcons();
			NGUITools.SetActive(this._info, true);
			this._labelVUName.text = Localizer.GetString(visualUpgradeMetadata.visualUpgradeUIName);
			int styleBonus = Mathf.RoundToInt(Tuning.Instance.CashBonusCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrencyStyleBonus);
			this._labelVUCashAward.text = Localizer.Format("ID_UI_VIS_UPGRADE_AWARDTEXT", new object[] { styleBonus.ToString() });
			float softCurrency = 0f;
			softCurrency += ((visualUpgradeMetadata.visualUpgradeSoftCurrencySale <= 0f) ? visualUpgradeMetadata.visualUpgradeSoftCurrency : visualUpgradeMetadata.visualUpgradeSoftCurrencySale);
			softCurrency += ((this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? this._curRimPaintVUMetaData.visualUpgradeSoftCurrency : this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale);
			softCurrency *= Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			float softCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : ((visualUpgradeMetadata.visualUpgradeSoftCurrency + this._curRimPaintVUMetaData.visualUpgradeSoftCurrency) * Tuning.Instance.PremiumAccountDiscount));
			softCurrency -= softCostPremiumDiscount;
			float softCurrencyBase = visualUpgradeMetadata.visualUpgradeSoftCurrency + this._curRimPaintVUMetaData.visualUpgradeSoftCurrency;
			softCurrencyBase *= Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			GameObject saleBannerSoft = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
			if (saleBannerSoft != null)
			{
				bool showBanner = softCurrency != softCurrencyBase;
				NGUITools.SetActive(saleBannerSoft, showBanner);
				bool isSale = visualUpgradeMetadata.visualUpgradeSoftCurrency > 0f || this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale > 0f;
				GameObject vipIcon = Util.GetObjectExactMatch(saleBannerSoft, "VipIcon");
				if (showBanner)
				{
					UIUtils.SetLabelContents(saleBannerSoft, "LabelHardCostSale", string.Format("{0:0}", softCurrencyBase));
				}
				if (isSale)
				{
					UIUtils.SetLabelContents(saleBannerSoft, "LabelSale", "ID_INVENTORY_SALE");
				}
				else
				{
					UIUtils.SetLabelContents(saleBannerSoft, "LabelSale", string.Empty);
				}
				if (vipIcon != null)
				{
					vipIcon.SetActive(!isSale);
				}
			}
			float hardCurrency = 0f;
			hardCurrency += ((visualUpgradeMetadata.visualUpgradeHardCurrencySale <= 0f) ? visualUpgradeMetadata.visualUpgradeHardCurrency : visualUpgradeMetadata.visualUpgradeHardCurrencySale);
			hardCurrency += ((this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? this._curRimPaintVUMetaData.visualUpgradeHardCurrency : this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale);
			hardCurrency *= Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			float hardCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : ((visualUpgradeMetadata.visualUpgradeHardCurrency + this._curRimPaintVUMetaData.visualUpgradeHardCurrency) * Tuning.Instance.PremiumAccountDiscount));
			hardCurrency -= hardCostPremiumDiscount;
			float hardCurrencyBase = visualUpgradeMetadata.visualUpgradeHardCurrency + this._curRimPaintVUMetaData.visualUpgradeHardCurrency;
			hardCurrencyBase *= Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			GameObject saleBannerHard = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
			if (saleBannerHard != null)
			{
				bool showBanner2 = hardCurrency != hardCurrencyBase;
				NGUITools.SetActive(saleBannerHard, showBanner2);
				bool isSale2 = visualUpgradeMetadata.visualUpgradeHardCurrencySale > 0f || this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale > 0f;
				GameObject vipIcon2 = Util.GetObjectExactMatch(saleBannerHard, "VipIcon");
				if (showBanner2)
				{
					UIUtils.SetLabelContents(saleBannerHard, "LabelHardCostSale", string.Format("{0:0}", hardCurrencyBase));
				}
				if (isSale2)
				{
					UIUtils.SetLabelContents(saleBannerHard, "LabelSale", "ID_INVENTORY_SALE");
				}
				else
				{
					UIUtils.SetLabelContents(saleBannerHard, "LabelSale", string.Empty);
				}
				if (vipIcon2 != null)
				{
					vipIcon2.SetActive(!isSale2);
				}
			}
			NGUITools.SetActive(this._softCurrencyBtn, softCurrency > 0f);
			NGUITools.SetActive(this._hardCurrencyBtn, hardCurrency > 0f);
			this._softCurrencyLbl.text = string.Format("{0:0}", softCurrency);
			if (softCurrency >= 0f)
			{
				float originalSoftXp = (float)Economy.CalculateXPForSoftSpent((int)softCurrencyBase, true);
				this._softXPRewardLbl.text = bonus + " +" + originalSoftXp.ToString();
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumMultiplier = 1f + Tuning.Instance.PremiumAccountXpBonus;
					float premiumSoftXp = Mathf.Round(premiumMultiplier * originalSoftXp);
					global::EB.Action<UILabel> cbSoft = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, premiumSoftXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, originalSoftXp, premiumSoftXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbSoft, null));
				}
			}
			int hardXp = Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
			this._hardCurrencyLbl.text = string.Format("{0:0}", hardCurrency);
			this._hardXPRewardLbl.text = string.Empty;
			UILabel hardXPRewardLbl = this._hardXPRewardLbl;
			hardXPRewardLbl.text = hardXPRewardLbl.text + " +" + string.Format("{0:0}", hardXp);
			float originalHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
			this._hardXPRewardLbl.text = bonus + " +" + originalHardXp.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumMultiplier2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				float premiumHardXp = Mathf.Round(premiumMultiplier2 * originalHardXp);
				global::EB.Action<UILabel> cbHard = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumHardXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, originalHardXp, premiumHardXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbHard, null));
			}
			this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
			if (this._setInitialRimMat)
			{
				this._setInitialRimMat = false;
				for (int e = 0; e < this._rimPaintPanelItems.Count; e++)
				{
					CarDB.VisualUpgradeMetaData metadata = this._rimPaintPanelItems[e].VisualUpgradeMetadata;
					if (this.IsEquipped(this._curVUMetaData) && this.IsEquipped(metadata))
					{
						this._rimPaintPanelItems[e].SelectItemWithNoCallback();
						this._curRimPaintVUMetaData = metadata;
						this._carCurrentRecipe.SetVisualUpgrade(metadata);
						ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
						yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
						ScreenManager.Instance.ClosePopup("LoadingVuUI");
					}
				}
			}
			else
			{
				this._rimPaintPanelItems[0].SelectItemWithNoCallback();
			}
		}
		else if (visualUpgradeMetadata.visualUpgradeCategory == 8)
		{
			this._curRimPaintVUMetaData = visualUpgradeMetadata;
			this._carCurrentRecipe.SetVisualUpgrade(this._curRimPaintVUMetaData);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
		}
		if ((this.IsEquipped(this._curVUMetaData) && this.IsEquipped(this._curRimPaintVUMetaData)) || (this._curVUMetaData.visualUpgradeName.Contains("_tutorial_") && !Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData)))
		{
			this.ToggleButtons(false, false, false, false);
		}
		else if (Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData) || this.IsStockPart(this._curVUMetaData, this._curRimPaintVUMetaData))
		{
			this.ToggleButtons(false, false, true, false);
		}
		else
		{
			this.ToggleButtons(true, true, false, false);
		}
		yield break;
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x000AB010 File Offset: 0x000A9210
	private void ToggleOwnedIcons()
	{
		for (int i = 0; i < this._visualUpgradeItems.Count; i++)
		{
			if (this._visualUpgradeItems[i].VisualUpgradeMetadata.VisualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
			{
				for (int j = 0; j < this._rimPaintPanelItems.Count; j++)
				{
					if (this.RimOwned(this._visualUpgradeItems[i].VisualUpgradeMetadata, this._rimPaintPanelItems[j].VisualUpgradeMetadata))
					{
						this.ToggleOwnedIcon(this._visualUpgradeItems[i].VisualUpgradeMetadata, true);
						break;
					}
				}
			}
			else
			{
				this._visualUpgradeItems[i].ToggleOwned(this.ItemOwned(this._visualUpgradeItems[i].VisualUpgradeMetadata));
			}
		}
		if (this._curVUMetaData.VisualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
		{
			for (int k = 0; k < this._rimPaintPanelItems.Count; k++)
			{
				bool flag = this.RimOwned(this._curVUMetaData, this._rimPaintPanelItems[k].VisualUpgradeMetadata);
				bool flag2 = this.IsStockPart(this._curVUMetaData, this._rimPaintPanelItems[k].VisualUpgradeMetadata);
				this._rimPaintPanelItems[k].ToggleOwned(flag || flag2);
			}
		}
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x000AB170 File Offset: 0x000A9370
	private void ToggleOwnedIcon(CarDB.VisualUpgradeMetaData visualUpgradeMetadata, bool visible)
	{
		for (int i = 0; i < this._visualUpgradeItems.Count; i++)
		{
			if (this._visualUpgradeItems[i].VisualUpgradeMetadata == visualUpgradeMetadata)
			{
				this._visualUpgradeItems[i].ToggleOwned(visible);
				return;
			}
		}
		for (int j = 0; j < this._rimPaintPanelItems.Count; j++)
		{
			if (this._rimPaintPanelItems[j].VisualUpgradeMetadata == visualUpgradeMetadata)
			{
				this._rimPaintPanelItems[j].ToggleOwned(visible);
				return;
			}
		}
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x000AB20C File Offset: 0x000A940C
	private bool ItemOwned(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata);
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x000AB224 File Offset: 0x000A9424
	private bool RimOwned(CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		return Profile.RimOwned(Profile.Instance.Recipe.Name, rimVUMetadata, rimPaintVUMetadata);
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x000AB248 File Offset: 0x000A9448
	private void DoTakeScreenShot(string fileName)
	{
		Camera camera = GameObject.Find("UICarScreenShotCam").camera;
		if (!global::TextureUtils.SavePictureToFile(camera, 300, 152, fileName, null))
		{
			global::EB.Debug.LogWarning("Screenshot failed!", new object[0]);
		}
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x000AB28C File Offset: 0x000A948C
	private void InitializeVisualUpgradeScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(this._ScrollListPanel) as GameObject;
		this._scrollBar = gameObject.GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.BottomLeft;
		if (!this._inMainMenu || this._startAnimating)
		{
			uianchor.relativeOffset = new Vector2(0.099f, -0.25f);
		}
		else
		{
			uianchor.relativeOffset = new Vector2(0.099f, -0.41f);
			this._draggablePanelBg.transform.localPosition = new Vector3(0f, -435f, 0f);
		}
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x000AB3F8 File Offset: 0x000A95F8
	private IEnumerator AnimateIn()
	{
		if (!this._inMainMenu || this._startAnimating)
		{
			yield return new WaitForSeconds(0.3f);
		}
		else
		{
			this._startAnimating = true;
		}
		yield return null;
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		AnimatePosition.Do(this._draggablePanelBg, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._draggablePanelBg.transform.localPosition.x, -307f, this._draggablePanelBg.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._scrollBar.transform.localPosition.x, -575f, this._scrollBar.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		anchor.relativeOffset = new Vector2(0.099f, -0.25f);
		anchor.enabled = true;
		yield break;
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x000AB414 File Offset: 0x000A9614
	private IEnumerator AnimateOut()
	{
		yield return new WaitForEndOfFrame();
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		AnimatePosition.Do(this._draggablePanelBg, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._draggablePanelBg.transform.localPosition.x, -435f, this._draggablePanelBg.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._scrollBar.transform.localPosition.x, -699f, this._scrollBar.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		yield break;
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x000AB430 File Offset: 0x000A9630
	private void Update()
	{
		if (this._allowInput)
		{
			if (Input.GetKeyDown(KeyCode.P))
			{
				this._vuBodyPaintIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.BODY, ref this._vuBodyPaintIndex);
			}
			else if (Input.GetKeyDown(KeyCode.B))
			{
				this._vuDecalBodyIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY, ref this._vuDecalBodyIndex);
			}
			else if (Input.GetKeyDown(KeyCode.H))
			{
				this._vuDecalHoodIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD, ref this._vuDecalHoodIndex);
			}
			else if (Input.GetKeyDown(KeyCode.V))
			{
				this._vuVinylIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.VINYL, ref this._vuVinylIndex);
			}
			else if (Input.GetKeyDown(KeyCode.S))
			{
				this._vuSpoilerIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL, ref this._vuSpoilerIndex);
			}
			else if (Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.G))
			{
				this._vuUnderglowIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW, ref this._vuUnderglowIndex);
			}
			else if (Input.GetKeyDown(KeyCode.W))
			{
				this._vuWheelIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.RIM, ref this._vuWheelIndex);
			}
			else if (Input.GetKeyDown(KeyCode.R))
			{
				this._vuRimPaintIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL, ref this._vuRimPaintIndex);
			}
		}
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x000AB5B0 File Offset: 0x000A97B0
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = this._scrollBar.contents.gameObject;
		UIPanel panel = this._scrollBar.contents;
		while (panel == null)
		{
			panel = contents.GetComponent<UIPanel>();
			yield return null;
		}
		GameObject[] ListItems = Util.GetObjects(contents, "ScrollListItem");
		panel.clipping = UIDrawCall.Clipping.HardClip;
		int MovementCorrection = ListItems.Length - 5;
		panel.clipRange = new Vector4(441.68f, -58.9f, 201.5f * (float)(ListItems.Length + MovementCorrection), 400f);
		yield break;
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x000AB5CC File Offset: 0x000A97CC
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carModelAttributes = this._playerCar.GetComponent<CarModelAttributes>();
		this._carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x000AB63C File Offset: 0x000A983C
	private void OnCarRebuilt()
	{
		this.InitializePlayerCar();
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x000AB644 File Offset: 0x000A9844
	private void DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY vuCategory, ref int upgradeIndex)
	{
		List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList = CarDB.GetVisualUpgradeMetaDataList(vuCategory);
		float num = (float)upgradeIndex;
		upgradeIndex %= visualUpgradeMetaDataList.Count;
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		if (num == (float)visualUpgradeMetaDataList.Count)
		{
			upgradeIndex = -1;
			recipe.RemoveVisualUpgrade(vuCategory);
		}
		else
		{
			recipe.SetVisualUpgrade(visualUpgradeMetaDataList[upgradeIndex]);
		}
		ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		ScreenManager.Instance.ClosePopup("LoadingVuUI");
		string text = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		base.StartCoroutine(this.TakeScreenShot(text));
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x000AB750 File Offset: 0x000A9950
	private IEnumerator TakeScreenShot(string fileName)
	{
		yield return new WaitForFixedUpdate();
		this.DoTakeScreenShot(fileName);
		yield break;
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x000AB77C File Offset: 0x000A997C
	private void OnPurchaseForFree(GameObject caller)
	{
		NGUITools.SetActive(caller, false);
		if (this._curRimPaintVUMetaData == null)
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData);
		}
		else
		{
			Profile.AddRimToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData);
		}
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleOwnedIcon(this._curVUMetaData, true);
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x000AB7F0 File Offset: 0x000A99F0
	private void OnBackClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		if (!this.TransactionInProgress)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnVisualUpgradeBackClicked", typeof(SequenceEvent_GameEvent));
			this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
			string text = this.tempvisual;
			this.DebugPrintVisualUpgradeList(Profile.Instance.Recipe);
			string text2 = this.tempvisual;
			if (text != text2 && (this._softCurrencyBtn.activeSelf || this._hardCurrencyBtn.activeSelf))
			{
				ScreenManager.Instance.OpenPopup("VisualPurchaseConfirmUI", true);
			}
			else
			{
				this.CloseScreen();
			}
		}
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x000AB8A0 File Offset: 0x000A9AA0
	public void CloseScreen()
	{
		this._nonCustomizableLabel.text = string.Empty;
		this.ResetUnpurchasedVisualUpgradeChanges();
		this.ToggleButtons(false, false, false, false);
		if (this._rimPaintBarGameObj.activeSelf)
		{
			this.ToggleRimPaintBar(false, null);
		}
		this._visualUpgradeItems.Clear();
		NGUITools.SetActive(this._info, false);
		if (this._inMainMenu)
		{
			this._cameraRotation._touchYCutoff = 0f;
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
		else
		{
			this._inMainMenu = true;
			this.DisplayMainVisualUpgradeList();
			UICameraController.Instance.SendMessage("MoveCameraToVisualUpgradeLocator", CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW);
		}
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x000AB958 File Offset: 0x000A9B58
	private void ResetUnpurchasedVisualUpgradeChanges()
	{
		this._carCreator.BuildVisualUpgrade(Profile.Instance.Recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		this._carCurrentRecipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
		}));
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x000AB9CC File Offset: 0x000A9BCC
	private void DebugPrintVisualUpgradeList(CarDB.Recipe playerRecipe)
	{
		string text = string.Empty;
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			text = text + playerRecipe.GetVisualUpgradeHash((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString() + "&";
		}
		text = text.TrimEnd(new char[] { '&' });
		global::EB.Debug.Log("Current Visual Upgrade String: " + text, new object[0]);
		this.tempvisual = text;
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x000ABA50 File Offset: 0x000A9C50
	public void OnPurchaseWithSoftCurrency()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.Purchase(Profile.CURRENCY_TYPE.SOFT);
			}
		});
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x000ABA80 File Offset: 0x000A9C80
	public void OnPurchaseWithHardCurrency()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.Purchase(Profile.CURRENCY_TYPE.HARD);
			}
		});
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x000ABAB0 File Offset: 0x000A9CB0
	public void OnPurchaseWithToken()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this._audioEmitter.Play(this._purchaseHard);
				Hub.Instance.InventoryManager.UseItem("vu", 1);
				this.DoPurchase(0, 0, 1, 0);
			}
		});
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x000ABAE0 File Offset: 0x000A9CE0
	private void Purchase(Profile.CURRENCY_TYPE currencyType)
	{
		if (Profile.ItemOwned(Profile.Instance.Recipe.Name, this._curVUMetaData))
		{
			return;
		}
		if (this._curRimPaintVUMetaData != null && Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData))
		{
			return;
		}
		int actualCurrencyAmount = 0;
		int num;
		if (currencyType == Profile.CURRENCY_TYPE.HARD)
		{
			num = (int)this._curVUMetaData.visualUpgradeHardCurrency;
			actualCurrencyAmount = ((this._curVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? ((int)this._curVUMetaData.visualUpgradeHardCurrency) : ((int)this._curVUMetaData.visualUpgradeHardCurrencySale));
		}
		else
		{
			num = (int)this._curVUMetaData.visualUpgradeSoftCurrency;
			actualCurrencyAmount = ((this._curVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? ((int)this._curVUMetaData.visualUpgradeSoftCurrency) : ((int)this._curVUMetaData.visualUpgradeSoftCurrencySale));
		}
		if (this._curRimPaintVUMetaData != null)
		{
			if (currencyType == Profile.CURRENCY_TYPE.HARD)
			{
				num += (int)this._curRimPaintVUMetaData.visualUpgradeHardCurrency;
				actualCurrencyAmount += ((this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? ((int)this._curRimPaintVUMetaData.visualUpgradeHardCurrency) : ((int)this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale));
			}
			else
			{
				num += (int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrency;
				actualCurrencyAmount += ((this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? ((int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrency) : ((int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale));
			}
		}
		if (PremiumAccountManager.Instance.IsMember())
		{
			float num2 = Mathf.Max(0.05f, 1f - Tuning.Instance.PremiumAccountDiscount);
			global::EB.Debug.LogWarning("discount is " + num2, new object[0]);
			actualCurrencyAmount = Mathf.RoundToInt((float)actualCurrencyAmount * num2);
		}
		num *= (int)((currencyType != Profile.CURRENCY_TYPE.HARD) ? Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass] : Tuning.Instance.HardCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass]);
		actualCurrencyAmount *= (int)((currencyType != Profile.CURRENCY_TYPE.HARD) ? Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass] : Tuning.Instance.HardCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass]);
		if (currencyType == Profile.CURRENCY_TYPE.HARD)
		{
			this.TransactionInProgress = true;
			ScreenManager.Instance.EnableQueue = false;
			int xpAward2 = Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, this._curVUMetaData, true);
			if (PremiumAccountManager.Instance.IsMember())
			{
				xpAward2 = Mathf.RoundToInt((float)xpAward2 * Mathf.Max(1f, 1f + Tuning.Instance.PremiumAccountXpBonus));
			}
			string text = string.Empty;
			if (this._curRimPaintVUMetaData == null)
			{
				text = CarDB.TrimCarNamePrefix(Profile.Instance.Recipe.Name) + "_" + this._curVUMetaData.Hash.ToString();
			}
			else
			{
				text = string.Concat(new string[]
				{
					CarDB.TrimCarNamePrefix(Profile.Instance.Recipe.Name),
					"_",
					this._curVUMetaData.Hash.ToString(),
					"_",
					this._curRimPaintVUMetaData.Hash.ToString()
				});
			}
			CarManager.Instance.VisualUpgrade(text, actualCurrencyAmount, this._curVUMetaData.visualUpgradeName, xpAward2, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (!success)
				{
					this.TransactionInProgress = false;
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				else
				{
					this.ReportTelemetry(0, actualCurrencyAmount, 0, xpAward2);
					this.OnPurchase();
				}
			}));
		}
		else
		{
			int xpAward = Economy.CalculateXPForSoftSpent(num, true);
			if (PremiumAccountManager.Instance.IsMember())
			{
				xpAward = Mathf.RoundToInt((float)xpAward * Mathf.Max(1f, 1f + Tuning.Instance.PremiumAccountXpBonus));
			}
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(actualCurrencyAmount, this._curVUMetaData.visualUpgradeName, xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					this._audioEmitter.Play(this._purchaseSoft);
					this.DoPurchase(actualCurrencyAmount, 0, 0, xpAward);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				ScreenManager.Instance.HideBlockingOperationUI();
			})));
		}
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x000ABFB0 File Offset: 0x000AA1B0
	private void OnInventoryUpdated(int requestId)
	{
		if (this.TransactionInProgress)
		{
			this.TransactionInProgress = false;
		}
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x000ABFC4 File Offset: 0x000AA1C4
	private void DoPurchase(int softPaid, int hardPaid, int tokensPaid, int xpAward)
	{
		if (this._curRimPaintVUMetaData == null)
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData);
		}
		else
		{
			Profile.AddRimToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData);
		}
		this.OnPurchase();
		this.ReportTelemetry(softPaid, hardPaid, tokensPaid, xpAward);
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x000AC02C File Offset: 0x000AA22C
	private void ReportTelemetry(int softPaid, int hardPaid, int tokensPaid, int xpAward)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["part"] = this._curVUMetaData.hashName;
		hashtable["soft"] = softPaid;
		hashtable["hard"] = hardPaid;
		hashtable["gacha"] = tokensPaid;
		hashtable["type"] = this._curVUMetaData.VisualUpgradeCategory;
		hashtable["xp"] = xpAward;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/vu_purchased", 1, hashtable);
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x000AC138 File Offset: 0x000AA338
	private void OnPurchase()
	{
		AchievementManager.AddPurchasedVisualUpgrade(this._curVUMetaData);
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleOwnedIcon(this._curVUMetaData, true);
		if (this._curRimPaintVUMetaData != null)
		{
			this.ToggleOwnedIcon(this._curRimPaintVUMetaData, true);
		}
		this.ToggleButtons(false, false, false, false);
		global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE, true, null);
		global::ObjectivesManager.Instance.Report();
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x000AC19C File Offset: 0x000AA39C
	private void OnInstallClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleButtons(false, false, false, false);
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x000AC1BC File Offset: 0x000AA3BC
	private void UpgradeCarAndStoreNewRecipe()
	{
		if (this._curVUMetaData == null)
		{
			return;
		}
		switch (this._curVUMetaData.visualUpgradeCategory)
		{
		case 0:
			this._audioEmitter.Play(this._equipSprayPaint);
			break;
		case 1:
		case 2:
		case 3:
			this._audioEmitter.Play(this._equipDecal);
			break;
		case 4:
			this._audioEmitter.Play(this._equipUnderglow);
			break;
		case 5:
			this._audioEmitter.Play(this._equipDecal);
			break;
		case 7:
			this._audioEmitter.Play(this._equipRims);
			break;
		}
		string text = string.Concat(new string[]
		{
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		FileInfo fileInfo = new FileInfo(text);
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
		this.TransactionInProgress = true;
		Profile.Instance.SaveActiveRecipe(this._carCurrentRecipe, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
			this.TransactionInProgress = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFreeVisualUpgrade", typeof(SequenceEvent_GameEvent));
		}));
		this._playerCarLocator.transform.localEulerAngles = this.CarRotationForScreenshot;
		string text2 = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		base.StartCoroutine(this.TakeScreenShot(text2));
		if (ScreenManager.Instance.IsPopupOpen("VisualPurchaseConfirmUI"))
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.gameObject, "VisualPurchaseConfirmUI");
			VisualPurchaseConfirmUI visualPurchaseConfirmUI = Util.FindComponent<VisualPurchaseConfirmUI>(objectExactMatch);
			visualPurchaseConfirmUI.ClosePopup();
			this.CloseScreen();
		}
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x000AC40C File Offset: 0x000AA60C
	private void ToggleRimPaintBar(bool visible, List<CarDB.VisualUpgradeMetaData> visualUpgradeList)
	{
		this.CreateRimPaintGrid(visualUpgradeList);
		NGUITools.SetActive(this._rimPaintBarGameObj, visible);
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x000AC424 File Offset: 0x000AA624
	private void CreateRimPaintGrid(List<CarDB.VisualUpgradeMetaData> visualUpgradeList)
	{
		if (this._rimPaintPanelItems.Count > 0)
		{
			return;
		}
		if (visualUpgradeList == null)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < visualUpgradeList.Count; i++)
		{
			if (!visualUpgradeList[i].visualUpgradeOEM)
			{
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._visualUpgradeRimPaintItem);
				gameObject.name = "visualUpgradeRimPaintItem";
				VisualUpgradeRimPaintItem visualUpgradeRimPaintItem = Util.FindComponent<VisualUpgradeRimPaintItem>(gameObject);
				this._grid.cellWidth = visualUpgradeRimPaintItem.GetSize().x;
				num += this._grid.cellWidth;
				num2 = this._grid.cellWidth;
				visualUpgradeRimPaintItem.SetParameters(base.gameObject, "OnVisualUpgradeClicked", visualUpgradeList[i]);
				this._rimPaintPanelItems.Add(visualUpgradeRimPaintItem);
			}
		}
		this._grid.repositionNow = true;
		this._grid.gameObject.transform.localPosition = new Vector3(this._grid.gameObject.transform.localPosition.x - num * 0.5f + num2, this._grid.gameObject.transform.localPosition.y, this._grid.gameObject.transform.localPosition.z);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._rimPaintBarGameObj.gameObject, "BG");
		objectExactMatch.gameObject.transform.localScale = new Vector3(num + 100f, objectExactMatch.gameObject.transform.localScale.y, objectExactMatch.gameObject.transform.localScale.z);
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x000AC5FC File Offset: 0x000AA7FC
	private bool IsStockPart(CarDB.VisualUpgradeMetaData visualUpgradeMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetaData = null)
	{
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 && rimPaintVUMetaData != null)
		{
			return CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM) == visualUpgradeMetadata.Hash && CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL) == rimPaintVUMetaData.Hash;
		}
		return CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x000AC674 File Offset: 0x000AA874
	private bool IsCustomizable(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return visualUpgradeMetadata.visualUpgradeCustomizable;
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x000AC67C File Offset: 0x000AA87C
	private CarDB.VisualUpgradeMetaData GetStockVisualUpgardeMetadata(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		int visualUpgradeHashFromString = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeCategory);
		return CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString);
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x000AC6A4 File Offset: 0x000AA8A4
	private bool IsInstalledPart(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return this._carCurrentRecipe.GetVisualUpgradeHash(visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x000AC6CC File Offset: 0x000AA8CC
	private bool IsEquipped(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		return recipe.GetVisualUpgradeHash(visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x000AC6F8 File Offset: 0x000AA8F8
	private int CompareVUItems(CarDB.VisualUpgradeMetaData x, CarDB.VisualUpgradeMetaData y)
	{
		if (x.visualUpgradeUIScreenOrder > y.visualUpgradeUIScreenOrder)
		{
			return 1;
		}
		if (x.visualUpgradeUIScreenOrder < y.visualUpgradeUIScreenOrder)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x000AC724 File Offset: 0x000AA924
	private void OnTournamentXPScore(int score)
	{
		base.StartCoroutine(this.AnimateTournamentXp(score));
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x000AC734 File Offset: 0x000AA934
	private IEnumerator AnimateTournamentXp(int score)
	{
		NGUITools.SetActive(this._tournamentXp, true);
		UIUtils.SetLabelContents(this._tournamentXp, "Label_TournamentXp", Localizer.Format("ID_UI_TOURNAMENT_XP", new object[] { score }));
		StampAnimation anim = this._tournamentXp.GetComponent<StampAnimation>();
		anim.Begin(1f, false);
		float waitTime = anim._downScaleDuration + anim._bounceDuration + this.tournamentXpHoldTime;
		yield return new WaitForSeconds(waitTime);
		NGUITools.SetActive(this._tournamentXp, false);
		yield break;
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x000AC760 File Offset: 0x000AA960
	private void GlowText(UILabel label, string labelText = null, bool scaleGlow = false)
	{
		if (label == null)
		{
			return;
		}
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		if (labelText != null)
		{
			gameObject2.GetComponent<UILabel>().text = labelText;
		}
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		if (scaleGlow)
		{
			TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
			tweenScale.from = gameObject2.transform.localScale * 1f;
			tweenScale.to = gameObject2.transform.localScale * 2.5f;
			tweenScale.duration = 0.4f;
			tweenScale.enabled = true;
		}
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.4f;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = SafeAction.Wrap<UITweener>(tweenAlpha, delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		});
	}

	// Token: 0x04001954 RID: 6484
	public GameObject _scrollListItem;

	// Token: 0x04001955 RID: 6485
	public GameObject _visualUpgradeRimPaintItem;

	// Token: 0x04001956 RID: 6486
	public GameObject _hardCurrencyBtn;

	// Token: 0x04001957 RID: 6487
	public GameObject _softCurrencyBtn;

	// Token: 0x04001958 RID: 6488
	public GameObject _gachaUpgradeBtn;

	// Token: 0x04001959 RID: 6489
	public GameObject _installBtn;

	// Token: 0x0400195A RID: 6490
	public GameObject _removeBtn;

	// Token: 0x0400195B RID: 6491
	public GameObject _draggablePanelBg;

	// Token: 0x0400195C RID: 6492
	public GameObject _ScrollListPanel;

	// Token: 0x0400195D RID: 6493
	public UIAnchor _rightAnchor;

	// Token: 0x0400195E RID: 6494
	private UITexture _gachaTexture;

	// Token: 0x0400195F RID: 6495
	private UILabel _gachaLabel;

	// Token: 0x04001960 RID: 6496
	public AudioEvent _equipSprayPaint;

	// Token: 0x04001961 RID: 6497
	public AudioEvent _equipDecal;

	// Token: 0x04001962 RID: 6498
	public AudioEvent _equipUnderglow;

	// Token: 0x04001963 RID: 6499
	public AudioEvent _equipSpoiler;

	// Token: 0x04001964 RID: 6500
	public AudioEvent _equipRims;

	// Token: 0x04001965 RID: 6501
	public AudioEvent _purchaseSoft;

	// Token: 0x04001966 RID: 6502
	public AudioEvent _purchaseHard;

	// Token: 0x04001967 RID: 6503
	public Vector3 _softButtonPositionDefault;

	// Token: 0x04001968 RID: 6504
	public Vector3 _hardButtonPositionDefault;

	// Token: 0x04001969 RID: 6505
	public Vector3 _hardButtonPositionDefaultNoSoft;

	// Token: 0x0400196A RID: 6506
	public Vector3 _installButtonPositionDefault;

	// Token: 0x0400196B RID: 6507
	public Vector3 _softButtonPositionRim;

	// Token: 0x0400196C RID: 6508
	public Vector3 _hardButtonPositionRim;

	// Token: 0x0400196D RID: 6509
	public Vector3 _installButtonPositionRim;

	// Token: 0x0400196E RID: 6510
	public float tournamentXpHoldTime = 1f;

	// Token: 0x0400196F RID: 6511
	private GameObject _info;

	// Token: 0x04001970 RID: 6512
	public UILabel _softCurrencyLbl;

	// Token: 0x04001971 RID: 6513
	public UILabel _hardCurrencyLbl;

	// Token: 0x04001972 RID: 6514
	public UILabel _softXPRewardLbl;

	// Token: 0x04001973 RID: 6515
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001974 RID: 6516
	private UILabel _labelVUName;

	// Token: 0x04001975 RID: 6517
	private UILabel _labelVUCashAward;

	// Token: 0x04001976 RID: 6518
	public Vector3 CarRotationForScreenshot = new Vector3(0f, 135f, 0f);

	// Token: 0x04001977 RID: 6519
	private GameObject _playerCarLocator;

	// Token: 0x04001978 RID: 6520
	private GameObject _playerCar;

	// Token: 0x04001979 RID: 6521
	private CarCreator _carCreator;

	// Token: 0x0400197A RID: 6522
	private CarModelAttributes _carModelAttributes;

	// Token: 0x0400197B RID: 6523
	private CarDB.CarMetaData _carMetaData;

	// Token: 0x0400197C RID: 6524
	private GameObject _rimPaintBarGameObj;

	// Token: 0x0400197D RID: 6525
	private UIGrid _grid;

	// Token: 0x0400197E RID: 6526
	private bool _doGlowAfterTextAnimationsComplete = true;

	// Token: 0x0400197F RID: 6527
	private bool _isElite;

	// Token: 0x04001980 RID: 6528
	private List<VisualUpgradeRimPaintItem> _rimPaintPanelItems = new List<VisualUpgradeRimPaintItem>();

	// Token: 0x04001981 RID: 6529
	private List<ScrollListItemVisualUpgrade> _visualUpgradeItems = new List<ScrollListItemVisualUpgrade>();

	// Token: 0x04001982 RID: 6530
	private int _vuBodyPaintIndex = -1;

	// Token: 0x04001983 RID: 6531
	private int _vuDecalBodyIndex = -1;

	// Token: 0x04001984 RID: 6532
	private int _vuDecalHoodIndex = -1;

	// Token: 0x04001985 RID: 6533
	private int _vuVinylIndex = -1;

	// Token: 0x04001986 RID: 6534
	private int _vuUnderglowIndex = -1;

	// Token: 0x04001987 RID: 6535
	private int _vuSpoilerIndex = -1;

	// Token: 0x04001988 RID: 6536
	private int _vuWheelIndex = -1;

	// Token: 0x04001989 RID: 6537
	private int _vuRimPaintIndex = -1;

	// Token: 0x0400198A RID: 6538
	private ScrollListPanel _scrollBar;

	// Token: 0x0400198B RID: 6539
	private bool _startAnimating;

	// Token: 0x0400198C RID: 6540
	private bool _setInitialRimMat;

	// Token: 0x0400198D RID: 6541
	private bool _inMainMenu = true;

	// Token: 0x0400198E RID: 6542
	private CameraRotation _cameraRotation;

	// Token: 0x0400198F RID: 6543
	private Camera _uiCamera;

	// Token: 0x04001990 RID: 6544
	private CarDB.VisualUpgradeMetaData _curVUMetaData;

	// Token: 0x04001991 RID: 6545
	private CarDB.VisualUpgradeMetaData _curRimPaintVUMetaData;

	// Token: 0x04001992 RID: 6546
	private CarDB.Recipe _carCurrentRecipe;

	// Token: 0x04001993 RID: 6547
	private CarManager.CarRecord _record;

	// Token: 0x04001994 RID: 6548
	private AudioEmitter _audioEmitter;

	// Token: 0x04001995 RID: 6549
	private Vector3 DraggablePanelSize;

	// Token: 0x04001996 RID: 6550
	private ScrollListPanel listpanelscript;

	// Token: 0x04001997 RID: 6551
	private UICameraController _uiCameraController;

	// Token: 0x04001998 RID: 6552
	private UILabel _nonCustomizableLabel;

	// Token: 0x04001999 RID: 6553
	private GameObject _tournamentXp;

	// Token: 0x0400199A RID: 6554
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x0400199B RID: 6555
	private bool _transactionInProgress;

	// Token: 0x0400199C RID: 6556
	private bool _allowInput = true;

	// Token: 0x0400199D RID: 6557
	private string tempvisual;
}
