using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000284 RID: 644
public class FuelInventoryPurchase : MonoBehaviour
{
	// Token: 0x060011A9 RID: 4521 RVA: 0x0006A28C File Offset: 0x0006848C
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (objectExactMatch != null)
		{
			this._texture = objectExactMatch.GetComponent<UITexture>();
		}
		this._source = "fuelinventory";
		this.InitializeData();
		this.LoadTextures();
		this.Refresh();
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x0006A2E0 File Offset: 0x000684E0
	private void SetSourceInternal(string source)
	{
		this._source = source;
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0006A2EC File Offset: 0x000684EC
	public void SetFuelType(FuelInventoryTab.FuelType fuelType)
	{
		this.itemType = fuelType;
		this.InitializeData();
		this.Refresh();
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x0006A304 File Offset: 0x00068504
	private void LoadTextures()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		switch (this.Index)
		{
		case 1:
			text = "ui_gacha/Fuel_refill";
			text2 = "ui_gacha/Gacha_Icons_Refill";
			break;
		case 2:
			text = "ui_misc/Fuel_refill_medium";
			text2 = "ui_misc/onlinefuel_refill_medium";
			break;
		case 3:
			text = "ui_misc/Fuel_refill_large";
			text2 = "ui_misc/onlinefuel_refill_large";
			break;
		default:
			global::EB.Debug.LogError("Unknown index", new object[0]);
			break;
		}
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTextureLoadedPvE));
		this._texturesLoaded.Add(text);
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnTextureLoadedPvP));
		this._texturesLoaded.Add(text2);
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x0006A3D0 File Offset: 0x000685D0
	private void OnTextureLoadedPvE(Texture2D tex)
	{
		this._pveTexture = tex;
		this.RefreshTexture();
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0006A3E0 File Offset: 0x000685E0
	private void OnTextureLoadedPvP(Texture2D tex)
	{
		this._pvpTexture = tex;
		this.RefreshTexture();
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0006A3F0 File Offset: 0x000685F0
	private void RefreshTexture()
	{
		if (this._texture != null)
		{
			FuelInventoryTab.FuelType fuelType = this.itemType;
			if (fuelType != FuelInventoryTab.FuelType.PVE)
			{
				if (fuelType == FuelInventoryTab.FuelType.PVP)
				{
					if (this._pvpTexture != null)
					{
						this._texture.mainTexture = this._pvpTexture;
					}
				}
			}
			else if (this._pveTexture != null)
			{
				this._texture.mainTexture = this._pveTexture;
			}
		}
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x0006A478 File Offset: 0x00068678
	private void OnDestroy()
	{
		foreach (string text in this._texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x0006A4E4 File Offset: 0x000686E4
	public void Refresh()
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelCount", Localizer.Format("ID_UI_GACHA_MULTIPLIER", new object[] { this._count }));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "SaleBannerHard");
			if (this._onSale)
			{
				NGUITools.SetActive(objectExactMatch2, true);
				UIUtils.SetLabelContents(objectExactMatch2, "LabelCostSale", this._basePrice);
				UIUtils.SetLabelContents(objectExactMatch, "Amount", this._salePrice);
			}
			else
			{
				NGUITools.SetActive(objectExactMatch2, false);
				UIUtils.SetLabelContents(objectExactMatch, "Amount", this._basePrice);
			}
			this._xp = Economy.CalculateXPForHardSpent(this._basePrice, true);
			UIUtils.SetLabelContents(objectExactMatch, "XPLabel", Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { this._xp }));
		}
		this.RefreshTexture();
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x0006A5F0 File Offset: 0x000687F0
	public void InitializeData()
	{
		switch (this.Index)
		{
		case 1:
			if (this.itemType == FuelInventoryTab.FuelType.PVE)
			{
				this._count = Tuning.Instance.FuelInventory_FuelBundle1_Count;
				this._onSale = Tuning.Instance.FuelInventory_FuelBundle1_OnSale;
				this._basePrice = Tuning.Instance.FuelInventory_FuelBundle1_Price_Base;
				this._salePrice = Tuning.Instance.FuelInventory_FuelBundle1_Price_Current;
			}
			else if (this.itemType == FuelInventoryTab.FuelType.PVP)
			{
				this._count = Tuning.Instance.FuelInventory_OnlineFuelBundle1_Count;
				this._onSale = Tuning.Instance.FuelInventory_OnlineFuelBundle1_OnSale;
				this._basePrice = Tuning.Instance.FuelInventory_OnlineFuelBundle1_Price_Base;
				this._salePrice = Tuning.Instance.FuelInventory_OnlineFuelBundle1_Price_Current;
			}
			break;
		case 2:
			if (this.itemType == FuelInventoryTab.FuelType.PVE)
			{
				this._count = Tuning.Instance.FuelInventory_FuelBundle2_Count;
				this._onSale = Tuning.Instance.FuelInventory_FuelBundle2_OnSale;
				this._basePrice = Tuning.Instance.FuelInventory_FuelBundle2_Price_Base;
				this._salePrice = Tuning.Instance.FuelInventory_FuelBundle2_Price_Current;
			}
			else if (this.itemType == FuelInventoryTab.FuelType.PVP)
			{
				this._count = Tuning.Instance.FuelInventory_OnlineFuelBundle2_Count;
				this._onSale = Tuning.Instance.FuelInventory_OnlineFuelBundle2_OnSale;
				this._basePrice = Tuning.Instance.FuelInventory_OnlineFuelBundle2_Price_Base;
				this._salePrice = Tuning.Instance.FuelInventory_OnlineFuelBundle2_Price_Current;
			}
			break;
		case 3:
			if (this.itemType == FuelInventoryTab.FuelType.PVE)
			{
				this._count = Tuning.Instance.FuelInventory_FuelBundle3_Count;
				this._onSale = Tuning.Instance.FuelInventory_FuelBundle3_OnSale;
				this._basePrice = Tuning.Instance.FuelInventory_FuelBundle3_Price_Base;
				this._salePrice = Tuning.Instance.FuelInventory_FuelBundle3_Price_Current;
			}
			else if (this.itemType == FuelInventoryTab.FuelType.PVP)
			{
				this._count = Tuning.Instance.FuelInventory_OnlineFuelBundle3_Count;
				this._onSale = Tuning.Instance.FuelInventory_OnlineFuelBundle3_OnSale;
				this._basePrice = Tuning.Instance.FuelInventory_OnlineFuelBundle3_Price_Base;
				this._salePrice = Tuning.Instance.FuelInventory_OnlineFuelBundle3_Price_Current;
			}
			break;
		default:
			global::UnityEngine.Debug.LogError("Unknown refill index");
			break;
		}
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x0006A814 File Offset: 0x00068A14
	private void OnPurchase(GameObject go)
	{
		string text = Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { Localizer.Format("ID_UI_REDEEMER_REWARDTYPE_REFILL", new object[0]) });
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", text, true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON obj)
		{
			if (obj == PopupScript.CALLBACK_BUTTON.OK)
			{
				int price = ((!this._onSale) ? this._basePrice : this._salePrice);
				ScreenManager.Instance.EnableQueue = false;
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
				string text2 = ((this.itemType != FuelInventoryTab.FuelType.PVE) ? "refill" : "fuel");
				Hashtable hashtable = new Hashtable();
				hashtable[text2] = this._count;
				InventoryListener.PurchaseHard(hashtable, this._source, price, this._xp, SafeAction.Wrap<InventoryListener.PurchaseResult>(this, delegate(InventoryListener.PurchaseResult result)
				{
					ScreenManager.Instance.HideBlockingOperationUI();
					if (result == InventoryListener.PurchaseResult.Ok)
					{
						this.ReportTelemetry(price, this._xp, this._count);
					}
					else
					{
						ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					}
					ScreenManager.Instance.EnableQueue = true;
				}));
			}
		}));
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x0006A868 File Offset: 0x00068A68
	private void ReportTelemetry(int price, int xp, int count)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["hard"] = price;
		hashtable["xp"] = xp;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		hashtable["source"] = this._source;
		if (this.itemType == FuelInventoryTab.FuelType.PVE)
		{
			hashtable["pveFuelBalance"] = Profile.Instance.Energy;
		}
		else if (this.itemType == FuelInventoryTab.FuelType.PVP)
		{
			hashtable["pvpFuelBalance"] = Profile.Instance.OnlineFuel;
		}
		hashtable["count"] = count;
		string text = "fuel/purchase_" + this.itemType.ToString().ToLower();
		Telemetry.Event(text, 1, hashtable);
	}

	// Token: 0x04001174 RID: 4468
	private FuelInventoryTab.FuelType itemType;

	// Token: 0x04001175 RID: 4469
	public int Index = 1;

	// Token: 0x04001176 RID: 4470
	private int _count;

	// Token: 0x04001177 RID: 4471
	private bool _onSale;

	// Token: 0x04001178 RID: 4472
	private int _basePrice;

	// Token: 0x04001179 RID: 4473
	private int _salePrice;

	// Token: 0x0400117A RID: 4474
	private int _xp;

	// Token: 0x0400117B RID: 4475
	private List<string> _texturesLoaded = new List<string>();

	// Token: 0x0400117C RID: 4476
	private UITexture _texture;

	// Token: 0x0400117D RID: 4477
	private Texture2D _pveTexture;

	// Token: 0x0400117E RID: 4478
	private Texture2D _pvpTexture;

	// Token: 0x0400117F RID: 4479
	private string _source;
}
