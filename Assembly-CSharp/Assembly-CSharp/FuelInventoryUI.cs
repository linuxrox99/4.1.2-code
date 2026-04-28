using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000287 RID: 647
public class FuelInventoryUI : MonoBehaviour
{
	// Token: 0x060011BC RID: 4540 RVA: 0x0006ABDC File Offset: 0x00068DDC
	private void Awake()
	{
		this._selectedTab = FuelInventoryTab.FuelType.None;
		this._source = "fuelinventory";
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Layer1");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "LabelTitle");
			if (objectExactMatch2 != null)
			{
				this._titleLabel = objectExactMatch2.GetComponent<UILabel>();
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "TabPanel");
		if (objectExactMatch3 != null)
		{
			this._tabs = objectExactMatch3.GetComponentsInChildren<FuelInventoryTab>();
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "InventoryDropDown");
		this._dropDownPvE = Util.GetObjectExactMatch(objectExactMatch4, "InventoryPvE");
		this._dropDownPvP = Util.GetObjectExactMatch(objectExactMatch4, "InventoryPvP");
		this._refillContainer = Util.GetObjectExactMatch(base.gameObject, "RefillContainer");
		if (this._refillContainer != null)
		{
			this._purchaseButtons = this._refillContainer.GetComponentsInChildren<FuelInventoryPurchase>();
		}
		this._upgradeContainer = Util.GetObjectExactMatch(base.gameObject, "UpgradeContainer");
		if (this._upgradeContainer != null)
		{
			GameObject objectExactMatch5 = Util.GetObjectExactMatch(this._upgradeContainer, "Texture");
			if (objectExactMatch5 != null)
			{
				this._upgradeTexture = objectExactMatch5.GetComponent<UITexture>();
			}
		}
		this._bannerContainer = Util.GetObjectExactMatch(base.gameObject, "BannerPremiumAccount");
		this._closeButton = Util.GetObjectExactMatch(base.gameObject, "CloseButton");
		if (this._closeButton != null)
		{
			NGUITools.SetActive(this._closeButton, false);
		}
		TexturePoolManager.Instance.LoadTexture(this._upgradePvETextureName, this, new global::EB.Action<Texture2D>(this.OnPvEUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(this._upgradePvPTextureName, this, new global::EB.Action<Texture2D>(this.OnPvPUpgradeTextureLoaded));
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x0006ADA8 File Offset: 0x00068FA8
	public void SetSource(string source)
	{
		this._source = source;
		base.gameObject.BroadcastMessage("SetSourceInternal", source, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x0006ADC4 File Offset: 0x00068FC4
	private void OnPvEUpgradeTextureLoaded(Texture2D tex)
	{
		this._upgradePvETexture = tex;
		this.RefreshUpgrades();
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x0006ADD4 File Offset: 0x00068FD4
	private void OnPvPUpgradeTextureLoaded(Texture2D tex)
	{
		this._upgradePvPTexture = tex;
		this.RefreshUpgrades();
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x0006ADE4 File Offset: 0x00068FE4
	private void Start()
	{
		if (this._selectedTab == FuelInventoryTab.FuelType.None)
		{
			this.SetTab(FuelInventoryTab.FuelType.PVE);
		}
		base.transform.localPosition = new Vector3(0f, 0f, -200f);
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x0006AE24 File Offset: 0x00069024
	private void OnDestroy()
	{
		if (this._disableBackButtonOnClose)
		{
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false, SendMessageOptions.DontRequireReceiver);
		}
		TexturePoolManager.Instance.ReleaseTexture(this._upgradePvETextureName);
		TexturePoolManager.Instance.ReleaseTexture(this._upgradePvPTextureName);
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x0006AE74 File Offset: 0x00069074
	public void SetDisableBackButtonOnClose(bool disable)
	{
		this._disableBackButtonOnClose = disable;
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x0006AE80 File Offset: 0x00069080
	public void SetTab(FuelInventoryTab.FuelType fuelType)
	{
		this._selectedTab = fuelType;
		this.Refresh();
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0006AE90 File Offset: 0x00069090
	public void EnableCloseButton()
	{
		global::UnityEngine.Debug.LogWarning("EnableCloseButton");
		if (this._closeButton != null)
		{
			NGUITools.SetActive(this._closeButton, true);
		}
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0006AEBC File Offset: 0x000690BC
	private void Refresh()
	{
		foreach (FuelInventoryTab fuelInventoryTab in this._tabs)
		{
			if (fuelInventoryTab._tabType == this._selectedTab)
			{
				fuelInventoryTab.Select();
			}
			else
			{
				fuelInventoryTab.Deselect();
			}
		}
		if (this._selectedTab == FuelInventoryTab.FuelType.PVE)
		{
			this.DisplayPvE();
		}
		else if (this._selectedTab == FuelInventoryTab.FuelType.PVP)
		{
			this.DisplayPvP();
		}
		else
		{
			global::UnityEngine.Debug.LogError("No fuel type???");
		}
		this.RefreshUpgrades();
		this.UpdateHints();
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0006AF50 File Offset: 0x00069150
	private void DisplayPvE()
	{
		if (this._titleLabel != null)
		{
			this._titleLabel.text = "ID_UI_FUEL_INVENTORY_TITLE_FUEL";
		}
		if (this._dropDownPvE != null)
		{
			NGUITools.SetActive(this._dropDownPvE, true);
		}
		if (this._dropDownPvP != null)
		{
			NGUITools.SetActive(this._dropDownPvP, false);
		}
		if (this._purchaseButtons != null)
		{
			foreach (FuelInventoryPurchase fuelInventoryPurchase in this._purchaseButtons)
			{
				fuelInventoryPurchase.SetFuelType(FuelInventoryTab.FuelType.PVE);
				fuelInventoryPurchase.Refresh();
			}
		}
		this.ShowBanner(true);
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x0006AFF8 File Offset: 0x000691F8
	private void DisplayPvP()
	{
		if (this._titleLabel != null)
		{
			this._titleLabel.text = "ID_UI_FUEL_INVENTORY_TITLE_ONLINEFUEL";
		}
		if (this._dropDownPvE != null)
		{
			NGUITools.SetActive(this._dropDownPvE, false);
		}
		if (this._dropDownPvP != null)
		{
			NGUITools.SetActive(this._dropDownPvP, true);
		}
		if (this._purchaseButtons != null)
		{
			foreach (FuelInventoryPurchase fuelInventoryPurchase in this._purchaseButtons)
			{
				fuelInventoryPurchase.SetFuelType(FuelInventoryTab.FuelType.PVP);
			}
		}
		this.ShowBanner(false);
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x0006B098 File Offset: 0x00069298
	private void OnFuelTabClicked(GameObject target)
	{
		if (target != null)
		{
			FuelInventoryTab component = target.GetComponent<FuelInventoryTab>();
			if (component != null)
			{
				this._selectedTab = component._tabType;
			}
			this.Refresh();
		}
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x0006B0D8 File Offset: 0x000692D8
	private void ShowBanner(bool show)
	{
		bool flag = Profile.Instance.LastCompletedTutorialId == 17 && Tuning.Instance.PremiumAccountOn;
		if (this._bannerContainer != null)
		{
			NGUITools.SetActive(this._bannerContainer, flag && show);
		}
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x0006B12C File Offset: 0x0006932C
	private void OnBackClicked()
	{
		global::UnityEngine.Debug.LogWarning("OnBackClicked");
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x0006B144 File Offset: 0x00069344
	private void OnClose()
	{
		this.OnBackClicked();
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x0006B14C File Offset: 0x0006934C
	private void UpdateUpgradeBtn(bool isSale, int basePrice, int salePrice)
	{
		if (this._upgradeContainer != null)
		{
			NGUITools.SetActive(this._upgradeContainer, true);
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._upgradeContainer, "HardCur_btn");
		if (objectExactMatch != null)
		{
			this._upgradePrice = ((!isSale) ? basePrice : salePrice);
			UIUtils.SetLabelContents(objectExactMatch, "Amount", this._upgradePrice);
			this._upgradeXp = Economy.CalculateXPForHardSpent(basePrice, true);
			UIUtils.SetLabelContents(objectExactMatch, "XPLabel", Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { this._upgradeXp }));
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "SaleBannerHard");
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, isSale);
				UIUtils.SetLabelContents(objectExactMatch2, "LabelCostSale", basePrice);
			}
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0006B228 File Offset: 0x00069428
	private void RefreshUpgrades()
	{
		if (this._selectedTab == FuelInventoryTab.FuelType.PVE)
		{
			if (Profile.Instance.IsEnergyUpgraded)
			{
				this.HideUpgradeContainer();
			}
			else
			{
				bool flag = Tuning.Instance.FuelUpgradeCostSale != 0;
				this.UpdateUpgradeBtn(flag, Tuning.Instance.FuelUpgradeCost, Tuning.Instance.FuelUpgradeCostSale);
				if (this._upgradePvETexture != null && this._upgradeTexture != null)
				{
					this._upgradeTexture.mainTexture = this._upgradePvETexture;
				}
				if (this._refillContainer != null)
				{
					this._refillContainer.transform.localPosition = this.RefillContainerShowUpgradePosition;
				}
			}
		}
		else if (this._selectedTab == FuelInventoryTab.FuelType.PVP)
		{
			if (Profile.Instance.IsOnlineFuelUpgraded)
			{
				this.HideUpgradeContainer();
			}
			else
			{
				bool flag2 = Tuning.Instance.OnlineFuelUpgradeCostSale != 0;
				this.UpdateUpgradeBtn(flag2, Tuning.Instance.OnlineFuelUpgradeCost, Tuning.Instance.OnlineFuelUpgradeCostSale);
				if (this._upgradePvPTexture != null && this._upgradeTexture != null)
				{
					this._upgradeTexture.mainTexture = this._upgradePvPTexture;
				}
				if (this._refillContainer != null)
				{
					this._refillContainer.transform.localPosition = this.RefillContainerShowUpgradePosition;
				}
			}
		}
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x0006B394 File Offset: 0x00069594
	private void HideUpgradeContainer()
	{
		if (this._upgradeContainer != null)
		{
			NGUITools.SetActive(this._upgradeContainer, false);
		}
		if (this._refillContainer != null)
		{
			this._refillContainer.transform.localPosition = this.RefillContainerHideUpgradePosition;
		}
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x0006B3E8 File Offset: 0x000695E8
	private void OnUpgrade()
	{
		string text = Localizer.Format("ID_UI_UPGRADE_CONFIRM_DESC", new object[0]);
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", text, true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON obj)
		{
			if (obj == PopupScript.CALLBACK_BUTTON.OK)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
				string text2 = ((this._selectedTab != FuelInventoryTab.FuelType.PVE) ? "onlinefuelUpgrade" : "fuelUpgrade");
				global::WalletListener.Instance.Debit(this._upgradePrice, text2, this._upgradeXp, SafeAction.Wrap<bool>(this, delegate(bool result)
				{
					ScreenManager.Instance.HideBlockingOperationUI();
					if (result)
					{
						Hashtable hashtable = new Hashtable();
						hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
						hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
						hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
						hashtable["hard"] = this._upgradePrice;
						hashtable["xp"] = this._upgradeXp;
						hashtable["source"] = this._source;
						hashtable["totalXp"] = Profile.Instance.XP;
						hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
						if (this._selectedTab == FuelInventoryTab.FuelType.PVE)
						{
							hashtable["fuelCount"] = Hub.Instance.InventoryManager.GetCount("fuel");
						}
						else if (this._selectedTab == FuelInventoryTab.FuelType.PVP)
						{
							hashtable["jcanCount"] = Hub.Instance.InventoryManager.GetCount("jcan");
							hashtable["refillCont"] = Hub.Instance.InventoryManager.GetCount("refill");
						}
						if (this._selectedTab == FuelInventoryTab.FuelType.PVE)
						{
							Profile.Instance.UpgradeEnergyCap();
							Profile.Instance.RefillEnergy();
							Telemetry.Event("customer/energy_upgrade", 1, hashtable);
						}
						else if (this._selectedTab == FuelInventoryTab.FuelType.PVP)
						{
							Profile.Instance.UpgradeOnlineFuelCap();
							Profile.Instance.RefillOnlineFuel();
							Telemetry.Event("customer/onlinefuel_upgrade", 1, hashtable);
						}
						this.Refresh();
					}
					else
					{
						ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					}
				}));
			}
		}));
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x0006B42C File Offset: 0x0006962C
	private void UpdateHints()
	{
		bool flag = !UnlocksManager.Instance.IsUnlocked("fuelinventory_consume");
		if (this._selectedTab == FuelInventoryTab.FuelType.PVE && this._dropDownPvE != null)
		{
			flag &= Hub.Instance.InventoryManager.GetCount("fuel") > 0;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._dropDownPvE, "HintContainer");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, flag);
			}
		}
		if (this._selectedTab == FuelInventoryTab.FuelType.PVP && this._dropDownPvP != null)
		{
			flag &= Hub.Instance.InventoryManager.GetCount("jcan") > 0 || Hub.Instance.InventoryManager.GetCount("refill") > 0;
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._dropDownPvP, "HintContainer");
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, flag);
			}
		}
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x0006B520 File Offset: 0x00069720
	private void OnInventoryUpdated(int requestId)
	{
		this.UpdateHints();
	}

	// Token: 0x04001187 RID: 4487
	public const string FUELINVENTORY_CONSUMED = "fuelinventory_consume";

	// Token: 0x04001188 RID: 4488
	private FuelInventoryTab.FuelType _selectedTab;

	// Token: 0x04001189 RID: 4489
	private FuelInventoryTab[] _tabs;

	// Token: 0x0400118A RID: 4490
	private UILabel _titleLabel;

	// Token: 0x0400118B RID: 4491
	private bool _disableBackButtonOnClose;

	// Token: 0x0400118C RID: 4492
	private GameObject _dropDownPvE;

	// Token: 0x0400118D RID: 4493
	private GameObject _dropDownPvP;

	// Token: 0x0400118E RID: 4494
	private GameObject _upgradeContainer;

	// Token: 0x0400118F RID: 4495
	private GameObject _refillContainer;

	// Token: 0x04001190 RID: 4496
	private GameObject _bannerContainer;

	// Token: 0x04001191 RID: 4497
	private FuelInventoryPurchase[] _purchaseButtons;

	// Token: 0x04001192 RID: 4498
	private Texture2D _upgradePvETexture;

	// Token: 0x04001193 RID: 4499
	private Texture2D _upgradePvPTexture;

	// Token: 0x04001194 RID: 4500
	private UITexture _upgradeTexture;

	// Token: 0x04001195 RID: 4501
	private string _upgradePvETextureName = "ui_gacha/Gacha_Icons_Fuel";

	// Token: 0x04001196 RID: 4502
	private string _upgradePvPTextureName = "ui_misc/online_fuel";

	// Token: 0x04001197 RID: 4503
	private int _upgradeXp;

	// Token: 0x04001198 RID: 4504
	private int _upgradePrice = -1;

	// Token: 0x04001199 RID: 4505
	public Vector3 RefillContainerShowUpgradePosition = Vector3.zero;

	// Token: 0x0400119A RID: 4506
	public Vector3 RefillContainerHideUpgradePosition = Vector3.zero;

	// Token: 0x0400119B RID: 4507
	private GameObject _closeButton;

	// Token: 0x0400119C RID: 4508
	private string _source;
}
