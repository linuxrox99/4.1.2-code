using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002EE RID: 750
public class RaceWarsInventoryPopupUI : PopupScript
{
	// Token: 0x06001698 RID: 5784 RVA: 0x000952FC File Offset: 0x000934FC
	private void Awake()
	{
		this.InitOnlineFuel();
		this._reFills = Hub.Instance.InventoryManager.GetCount("refill");
		this._jerryCans = Hub.Instance.InventoryManager.GetCount("jcan");
		this._upgraded = Profile.Instance.IsOnlineFuelUpgraded;
		this._oneReFillsCost = Tuning.Instance.OnlineFuelOneReFillsCost;
		this._threeReFillsCost = Tuning.Instance.OnlineFuelThreeReFillsCost;
		this._fiveReFillsCost = Tuning.Instance.OnlineFuelFiveReFillsCost;
		if (this._upgraded && this._reFills > 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_REFILS;
		}
		else if (this._upgraded && this._reFills == 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_NO_REFILS;
		}
		else if (!this._upgraded && this._reFills > 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_REFILS;
		}
		else if (!this._upgraded && this._reFills == 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS;
		}
		this._header = Util.GetObjectExactMatch(base.gameObject, "Header");
		this._bgFader = Util.GetObjectExactMatch(base.gameObject, "BG_Fader");
		this._btnsFooter = Util.GetObjectExactMatch(base.gameObject, "ButtonsFooter");
		this._jerryCanHolder = Util.GetObjectExactMatch(this._btnsFooter, "JerryCanHolder");
		this._reFillHolder = Util.GetObjectExactMatch(this._btnsFooter, "ReFillHolder");
		this._upgradeHolder = Util.GetObjectExactMatch(this._btnsFooter, "UpgradeTankHolder");
		this._reFillOptionsHolder = Util.GetObjectExactMatch(this._btnsFooter, "ReFillOptionsHolder");
		this._useJerryCanBtn = Util.GetObjectExactMatch(this._jerryCanHolder, "UseJerryCan_btn");
		this._useReFillBtn = Util.GetObjectExactMatch(this._reFillHolder, "UseReFill_btn");
		this._useUpgradeBtn = Util.GetObjectExactMatch(this._upgradeHolder, "UseUpgrade_btn");
		this._buyOneBtn = Util.GetObjectExactMatch(this._reFillOptionsHolder, "BuyOne_btn");
		this._reFillOptionsBtns[0] = this._buyOneBtn;
		this._buyThreeBtn = Util.GetObjectExactMatch(this._reFillOptionsHolder, "BuyThree_btn");
		this._reFillOptionsBtns[1] = this._buyThreeBtn;
		this._buyFiveBtn = Util.GetObjectExactMatch(this._reFillOptionsHolder, "BuyFive_btn");
		this._reFillOptionsBtns[2] = this._buyFiveBtn;
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._upgradeHolder, "Info_Label"));
		uilabel.text = Localizer.Format("ID_UI_RACEWARS_INVENTORY_ADD_INFO", new object[] { 1 });
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._jerryCanHolder, "JCanDescription_Label"));
		uilabel2.text = Localizer.Format("ID_UI_RACEWARS_INVENTORY_SLOT", new object[] { 1 });
		UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._upgradeHolder, "UpgradeDescription_Label"));
		uilabel3.text = Localizer.Format("ID_UI_RACEWARS_INVENTORY_ADD", new object[] { 1 });
		this._refillsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "RefillsOwned_Label"));
		this._refillsLabel.text = "x " + Hub.Instance.InventoryManager.GetCount("refill").ToString();
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x0009563C File Offset: 0x0009383C
	private void Start()
	{
		this.SetupInventory();
		this.UpdateHeader();
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x0009564C File Offset: 0x0009384C
	protected override void OnClose()
	{
		ScreenManager.Instance.BroadcastMessage("OnRaceWarsInventoryClosed", SendMessageOptions.DontRequireReceiver);
		this.ReportItems();
		base.OnClose();
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x0009566C File Offset: 0x0009386C
	private void InitOnlineFuel()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
		hashtable["source"] = RaceWarsInventoryPopupUI.Source;
		Telemetry.Event("customer/onlinefuel_empty", 1, hashtable);
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x000956E0 File Offset: 0x000938E0
	private void UpdateHeader()
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._header, "HC_Label"));
		uilabel.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
		GameObject[] objects = Util.GetObjects(this._header, "FuelLight");
		if (!this._upgraded && objects.Length >= 3)
		{
			Util.FindComponent<UISprite>(objects[3]).alpha = 0f;
		}
		for (int i = 0; i < Profile.Instance.OnlineFuel; i++)
		{
			if (objects[i] != null)
			{
				Util.FindComponent<UISprite>(objects[i]).alpha = 1f;
			}
		}
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x0009578C File Offset: 0x0009398C
	private void SetupInventory()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._jerryCanHolder, "Icon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._reFillHolder, "Icon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._upgradeHolder, "Icon");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._jerryCanHolder, "DescriptionHolder");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(this._reFillHolder, "DescriptionHolder");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(this._upgradeHolder, "DescriptionHolder");
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(this._useReFillBtn, "Icon");
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._upgradeHolder, "Amount"));
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(this._reFillHolder, "Bonus");
		this.SetJerryCanBtn();
		switch (this._inventoryType)
		{
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_REFILS:
		{
			this._jerryCanHolder.transform.localPosition = this._jerryCanHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			this._reFillHolder.transform.localPosition = this._reFillHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			int num = 0;
			int num2 = 0;
			NGUITools.SetActive(this._reFillOptionsHolder, false);
			NGUITools.SetActive(this._upgradeHolder, false);
			NGUITools.SetActive(objectExactMatch7, false);
			NGUITools.SetActive(objectExactMatch8, false);
			break;
		}
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_NO_REFILS:
			this._jerryCanHolder.transform.localPosition = this._jerryCanHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			this._reFillHolder.transform.localPosition = this._reFillHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			this.SetUpReFillOptions();
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(this._upgradeHolder, false);
			break;
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_REFILS:
		{
			int num;
			int num2;
			this.GetUpgradeCost(out num2, out num);
			uilabel.text = num2.ToString();
			NGUITools.SetActive(this._reFillOptionsHolder, false);
			NGUITools.SetActive(objectExactMatch7, false);
			NGUITools.SetActive(objectExactMatch8, false);
			break;
		}
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS:
		{
			this.SetUpReFillOptions();
			int num;
			int num2;
			this.GetUpgradeCost(out num2, out num);
			uilabel.text = num2.ToString();
			NGUITools.SetActive(objectExactMatch2, false);
			break;
		}
		}
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x00095A00 File Offset: 0x00093C00
	private void SetUpReFillOptions()
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._buyOneBtn, "HC_Cost_Label"));
		uilabel.text = this._oneReFillsCost.ToString();
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._buyThreeBtn, "HC_Cost_Label"));
		uilabel2.text = this._threeReFillsCost.ToString();
		UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._buyFiveBtn, "HC_Cost_Label"));
		uilabel3.text = this._fiveReFillsCost.ToString();
		if (Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) < (float)this._oneReFillsCost)
		{
			uilabel.color = Color.red;
			uilabel2.color = Color.red;
			uilabel3.color = Color.red;
		}
		else if (Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) >= (float)this._oneReFillsCost && Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) < (float)this._threeReFillsCost)
		{
			uilabel2.color = Color.red;
			uilabel3.color = Color.red;
		}
		else if (Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) >= (float)this._threeReFillsCost && Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) < (float)this._fiveReFillsCost)
		{
			uilabel3.color = Color.red;
		}
		this.OnBuyOneClicked(this._buyOneBtn);
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00095B50 File Offset: 0x00093D50
	private void SetJerryCanBtn()
	{
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._useJerryCanBtn, "BG"));
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useJerryCanBtn, "Button_Label"));
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._jerryCanHolder, "Icon_Label"));
		this._jerryCans = Hub.Instance.InventoryManager.GetCount("jcan");
		if (this._jerryCans > 0 && Profile.Instance.OnlineFuel < Profile.Instance.OnlineFuelMax)
		{
			uislicedSprite.spriteName = "Button_Green";
			uilabel.alpha = 1f;
			this._useJerryCanBtn.collider.enabled = true;
			uilabel2.color = Color.white;
		}
		else
		{
			uislicedSprite.spriteName = "Button_Grey";
			uilabel.alpha = 0.5f;
			this._useJerryCanBtn.collider.enabled = false;
			uilabel2.color = Color.red;
		}
		uilabel2.text = "x " + this._jerryCans.ToString();
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00095C64 File Offset: 0x00093E64
	private void SetReFillBtn(int cost)
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useReFillBtn, "Button_Label"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._useReFillBtn, "Icon");
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useReFillBtn, "XPLabel"));
		uilabel2.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { Economy.CalculateXPForHardSpent(cost, true) });
		if (cost > Profile.Instance.HardCurrency)
		{
			this._canAffordReFill = false;
			uilabel.text = "ID_UI_RACEWARS_INVENTORY_BUY_MORE";
			NGUITools.SetActive(objectExactMatch, true);
		}
		else
		{
			this._canAffordReFill = true;
			uilabel.text = "ID_UI_RACEWARS_INVENTORY_REFILL";
			NGUITools.SetActive(objectExactMatch, false);
		}
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x00095D1C File Offset: 0x00093F1C
	private void OnUseJerryCanClicked()
	{
		Hub.Instance.InventoryManager.UseItem("jcan", 1);
		Profile.Instance.AddOnlineFuel(1);
		this.UpdateHeader();
		this._jerryCansUsed++;
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x00095D60 File Offset: 0x00093F60
	private void OnBuyOneClicked(GameObject caller)
	{
		this.ToggleItemSelected(true, caller);
		this.SetReFillBtn(this._oneReFillsCost);
		this._reFillType = RaceWarsInventoryPopupUI.REFILL_TYPE.ONE;
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x00095D80 File Offset: 0x00093F80
	private void OnBuyThreeClicked(GameObject caller)
	{
		this.ToggleItemSelected(true, caller);
		this.SetReFillBtn(this._threeReFillsCost);
		this._reFillType = RaceWarsInventoryPopupUI.REFILL_TYPE.THREE;
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x00095DA0 File Offset: 0x00093FA0
	private void OnBuyFiveClicked(GameObject caller)
	{
		this.ToggleItemSelected(true, caller);
		this.SetReFillBtn(this._fiveReFillsCost);
		this._reFillType = RaceWarsInventoryPopupUI.REFILL_TYPE.FIVE;
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x00095DC0 File Offset: 0x00093FC0
	private void OnReFillClicked()
	{
		if (this._inventoryType == RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS || this._inventoryType == RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_NO_REFILS)
		{
			if (this._canAffordReFill)
			{
				this.PurchaseRefill();
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}
		else
		{
			Profile.Instance.RefillOnlineFuel();
			Hub.Instance.InventoryManager.UseItem("refill", 1);
			this._refillsLabel.text = "x " + Hub.Instance.InventoryManager.GetCount("refill").ToString();
			this.OnClose();
		}
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x00095E68 File Offset: 0x00094068
	private void OnInventoryUpdated(int requestId)
	{
		this.SetJerryCanBtn();
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x00095E70 File Offset: 0x00094070
	private void OnUpgradeClicked()
	{
		this.UpgradeOnlineFuel();
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x00095E78 File Offset: 0x00094078
	private void GetUpgradeCost(out int actualCost, out int baseCost)
	{
		actualCost = ((Tuning.Instance.OnlineFuelUpgradeCostSale <= 0) ? Tuning.Instance.OnlineFuelUpgradeCost : Tuning.Instance.OnlineFuelUpgradeCostSale);
		baseCost = Tuning.Instance.OnlineFuelUpgradeCost;
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x00095EB4 File Offset: 0x000940B4
	private int GetRefillsCost(RaceWarsInventoryPopupUI.REFILL_TYPE refill)
	{
		switch (refill)
		{
		case RaceWarsInventoryPopupUI.REFILL_TYPE.ONE:
			return this._oneReFillsCost;
		case RaceWarsInventoryPopupUI.REFILL_TYPE.THREE:
			return this._threeReFillsCost;
		case RaceWarsInventoryPopupUI.REFILL_TYPE.FIVE:
			return this._fiveReFillsCost;
		}
		return 0;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x00095EFC File Offset: 0x000940FC
	private void ToggleItemSelected(bool selected, GameObject selectedObject)
	{
		foreach (GameObject gameObject in this._reFillOptionsBtns)
		{
			UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(gameObject, "BG"));
			GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Glow");
			if (gameObject == selectedObject)
			{
				if (objectExactMatch != null)
				{
					uislicedSprite.spriteName = ((!selected) ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
					NGUITools.SetActive(objectExactMatch, selected);
				}
			}
			else if (objectExactMatch != null)
			{
				uislicedSprite.spriteName = (selected ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
				NGUITools.SetActive(objectExactMatch, !selected);
			}
		}
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x00095FBC File Offset: 0x000941BC
	private void PurchaseRefill()
	{
		ScreenManager.Instance.EnableQueue = false;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		int refillsCost = this.GetRefillsCost(this._reFillType);
		int num = Economy.CalculateXPForHardSpent(refillsCost, true);
		global::WalletListener.Instance.Debit(refillsCost, "refillpack " + this._reFillType.ToString(), num, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				Hub.Instance.InventoryManager.AddItem("refill", this._reFillType - RaceWarsInventoryPopupUI.REFILL_TYPE.ONE);
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.HideBlockingOperationUI();
				this._purcahseMade = true;
				this.OnClose();
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			ScreenManager.Instance.EnableQueue = true;
		}));
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x00096038 File Offset: 0x00094238
	private void UpgradeOnlineFuel()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int actualCost;
		int num;
		this.GetUpgradeCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		global::WalletListener.Instance.Debit(actualCost, "onlinefuelUpgrade", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.UpgradeOnlineFuelCap();
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = RaceWarsInventoryPopupUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/onlinefuel_upgrade", 1, hashtable);
				this._upgraded = Profile.Instance.IsOnlineFuelUpgraded;
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x000960B0 File Offset: 0x000942B0
	private void ReportItems()
	{
		if (this._purcahseMade || this._jerryCansUsed > 0)
		{
			Hashtable hashtable = new Hashtable();
			int refillsCost = this.GetRefillsCost(this._reFillType);
			int num = Economy.CalculateXPForHardSpent(refillsCost, true);
			hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
			hashtable["totalXp"] = Profile.Instance.XP;
			hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
			hashtable["refill_used"] = this._reFillType.ToString();
			hashtable["jerry_cans_used"] = this._jerryCansUsed;
			hashtable["total_jerry_cans"] = Hub.Instance.InventoryManager.GetCount("jcan");
			Telemetry.Event("custom/racewars_inventory", 1, hashtable);
		}
	}

	// Token: 0x0400169A RID: 5786
	private const string REFILL_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x0400169B RID: 5787
	private const string REFILL_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x0400169C RID: 5788
	private const string JCAN_TEXTURE_NAME_ENABLED = "Button_Green";

	// Token: 0x0400169D RID: 5789
	private const string JCAN_TEXTURE_NAME_DISABLED = "Button_Grey";

	// Token: 0x0400169E RID: 5790
	public static string Source = string.Empty;

	// Token: 0x0400169F RID: 5791
	private int _reFills;

	// Token: 0x040016A0 RID: 5792
	private int _jerryCans;

	// Token: 0x040016A1 RID: 5793
	private bool _upgraded;

	// Token: 0x040016A2 RID: 5794
	private int _oneReFillsCost;

	// Token: 0x040016A3 RID: 5795
	private int _threeReFillsCost;

	// Token: 0x040016A4 RID: 5796
	private int _fiveReFillsCost;

	// Token: 0x040016A5 RID: 5797
	private bool _purcahseMade;

	// Token: 0x040016A6 RID: 5798
	private int _jerryCansUsed;

	// Token: 0x040016A7 RID: 5799
	private bool _canAffordReFill;

	// Token: 0x040016A8 RID: 5800
	private RaceWarsInventoryPopupUI.INVENTORY_TYPE _inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS;

	// Token: 0x040016A9 RID: 5801
	private RaceWarsInventoryPopupUI.REFILL_TYPE _reFillType;

	// Token: 0x040016AA RID: 5802
	private GameObject _header;

	// Token: 0x040016AB RID: 5803
	private GameObject _bgFader;

	// Token: 0x040016AC RID: 5804
	private GameObject _btnsFooter;

	// Token: 0x040016AD RID: 5805
	private GameObject _jerryCanHolder;

	// Token: 0x040016AE RID: 5806
	private GameObject _reFillHolder;

	// Token: 0x040016AF RID: 5807
	private GameObject _upgradeHolder;

	// Token: 0x040016B0 RID: 5808
	private GameObject _reFillOptionsHolder;

	// Token: 0x040016B1 RID: 5809
	private GameObject _useJerryCanBtn;

	// Token: 0x040016B2 RID: 5810
	private GameObject _useReFillBtn;

	// Token: 0x040016B3 RID: 5811
	private GameObject _useUpgradeBtn;

	// Token: 0x040016B4 RID: 5812
	private GameObject _buyOneBtn;

	// Token: 0x040016B5 RID: 5813
	private GameObject _buyThreeBtn;

	// Token: 0x040016B6 RID: 5814
	private GameObject _buyFiveBtn;

	// Token: 0x040016B7 RID: 5815
	private UILabel _refillsLabel;

	// Token: 0x040016B8 RID: 5816
	private GameObject[] _reFillOptionsBtns = new GameObject[3];

	// Token: 0x020002EF RID: 751
	public enum INVENTORY_TYPE
	{
		// Token: 0x040016BA RID: 5818
		UPGRADED_REFILS,
		// Token: 0x040016BB RID: 5819
		UPGRADED_NO_REFILS,
		// Token: 0x040016BC RID: 5820
		NOT_UPGRADED_REFILS,
		// Token: 0x040016BD RID: 5821
		NOT_UPGRADED_NO_REFILS
	}

	// Token: 0x020002F0 RID: 752
	public enum REFILL_TYPE
	{
		// Token: 0x040016BF RID: 5823
		NONE,
		// Token: 0x040016C0 RID: 5824
		ONE,
		// Token: 0x040016C1 RID: 5825
		TWO,
		// Token: 0x040016C2 RID: 5826
		THREE,
		// Token: 0x040016C3 RID: 5827
		FOUR,
		// Token: 0x040016C4 RID: 5828
		FIVE
	}
}
