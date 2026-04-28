using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000283 RID: 643
public class FuelInventoryConsume : MonoBehaviour
{
	// Token: 0x0600119A RID: 4506 RVA: 0x00069C38 File Offset: 0x00067E38
	private void Awake()
	{
		this._labelObj = Util.GetObjectExactMatch(base.gameObject, "LabelCount");
		this._iconObj = Util.GetObjectExactMatch(base.gameObject, "Texture");
		this._source = "fuelinventory";
		this._cachedFuelCount = Profile.Instance.EnergyMax;
		if (this._labelObj != null)
		{
			this._labelCount = this._labelObj.GetComponent<UILabel>();
		}
		if (this._iconObj != null)
		{
			UIWidget component = this._iconObj.GetComponent<UIWidget>();
			this._iconColorDefault = component.color;
		}
		string text = "ui_gacha/Gacha_Icons_";
		string inventoryItem = this.InventoryItem;
		switch (inventoryItem)
		{
		case "fuel":
			this._textureToLoad = text + "Fuel";
			break;
		case "jcan":
			this._textureToLoad = text + "Jerrytank";
			break;
		case "refill":
			this._textureToLoad = text + "Refill";
			break;
		}
		this.LoadTexture();
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x00069D9C File Offset: 0x00067F9C
	private int GetCurrentFuelCount()
	{
		string inventoryItem = this.InventoryItem;
		if (inventoryItem != null)
		{
			if (FuelInventoryConsume.<>f__switch$map10 == null)
			{
				FuelInventoryConsume.<>f__switch$map10 = new Dictionary<string, int>(3)
				{
					{ "fuel", 0 },
					{ "jcan", 1 },
					{ "refill", 1 }
				};
			}
			int num;
			if (FuelInventoryConsume.<>f__switch$map10.TryGetValue(inventoryItem, out num))
			{
				if (num == 0)
				{
					return Profile.Instance.Energy;
				}
				if (num == 1)
				{
					return Profile.Instance.OnlineFuel;
				}
			}
		}
		return 0;
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x00069E2C File Offset: 0x0006802C
	private void SetSourceInternal(string source)
	{
		this._source = source;
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x00069E38 File Offset: 0x00068038
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._textureToLoad, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x00069E58 File Offset: 0x00068058
	private void OnTextureLoaded(Texture2D tex)
	{
		if (this._iconObj != null)
		{
			UITexture component = this._iconObj.GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = tex;
			}
		}
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x00069E98 File Offset: 0x00068098
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._textureToLoad);
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00069EAC File Offset: 0x000680AC
	private void Start()
	{
		this.Refresh();
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x00069EB4 File Offset: 0x000680B4
	private void Update()
	{
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x00069EB8 File Offset: 0x000680B8
	private bool IsFullTank()
	{
		bool flag = false;
		string inventoryItem = this.InventoryItem;
		switch (inventoryItem)
		{
		case "fuel":
			flag = Profile.Instance.IsEnergyFull;
			break;
		case "jcan":
			flag = Profile.Instance.IsOnlineFuelFull;
			break;
		case "refill":
			flag = Profile.Instance.IsOnlineFuelFull;
			break;
		}
		return flag;
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x00069F6C File Offset: 0x0006816C
	private void Refresh()
	{
		int num = Mathf.Min(Hub.Instance.InventoryManager.GetCount(this.InventoryItem), 999);
		if (this._labelCount != null)
		{
			this._labelCount.text = Localizer.Format("ID_UI_GACHA_MULTIPLIER", new object[] { num });
			this._labelCount.color = ((num <= 0) ? this.emptyLabelColor : (this.IsFullTank() ? this.emptyIconColor : this.defaultLabelColor));
		}
		UIUtils.CenterSpriteAndLabel(base.gameObject, "Texture", "LabelCount");
		if (this._iconObj != null)
		{
			if (num > 0 && !this.IsFullTank())
			{
				UIUtils.SetWidgetColor(this._iconObj, this._iconColorDefault);
			}
			else
			{
				UIUtils.SetWidgetColor(this._iconObj, this.emptyIconColor);
			}
		}
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x0006A068 File Offset: 0x00068268
	private void OnInventoryUpdated(int requestId)
	{
		this.Refresh();
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x0006A070 File Offset: 0x00068270
	private void OnButtonPressed(GameObject go)
	{
		if (!this._inFlight)
		{
			int count = Hub.Instance.InventoryManager.GetCount(this.InventoryItem);
			if (count > 0 && !this.IsFullTank())
			{
				this._inFlight = true;
				int num = ((!this.InventoryItem.Equals("fuel")) ? Profile.Instance.OnlineFuelMax : Profile.Instance.EnergyMax);
				global::UnityEngine.Debug.LogWarning(string.Concat(new object[] { "consumeFuelToken: ", this.InventoryItem, ", max is ", num }));
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
				this._cachedFuelCount = this.GetCurrentFuelCount();
				base.StartCoroutine(this.WaitForProfileUpdate());
				CurrencyManager.Instance.ConsumeFuelToken(this.InventoryItem, num, SafeAction.Wrap<string>(this, delegate(string err)
				{
					if (string.IsNullOrEmpty(err))
					{
						global::UnityEngine.Debug.LogWarning("Successfully consumed fuel token!");
						this.ReportTelemetry(count - 1);
						UnlocksManager.Instance.Unlock("fuelinventory_consume");
					}
					else
					{
						ScreenManager.Instance.HideBlockingOperationUI();
						global::UnityEngine.Debug.LogError("Error! " + err);
						this._inFlight = false;
						string text = ((!err.Equals("nsf")) ? err : "ID_UI_FUEL_INVENTORY_ERROR_NSF");
						ScreenManager.Instance.ShowError(text, delegate(PopupScript.CALLBACK_BUTTON obj)
						{
						});
					}
				}));
			}
			else if (this.IsFullTank())
			{
				this.fullCounter++;
				if (this.fullCounter >= this.fullWarningCount)
				{
					ScreenManager.Instance.ShowConfirmation("ID_UI_FUEL_INVENTORY_FULLTANK_TITLE", "ID_UI_FUEL_INVENTORY_FULLTANK_DESC", true, null);
				}
			}
		}
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x0006A1C8 File Offset: 0x000683C8
	private IEnumerator WaitForProfileUpdate()
	{
		if (this._inFlight)
		{
			while (!this.IsFullTank() && this.GetCurrentFuelCount() <= this._cachedFuelCount)
			{
				yield return new WaitForFixedUpdate();
			}
			this._inFlight = false;
			ScreenManager.Instance.HideBlockingOperationUI();
			this.Refresh();
			yield break;
		}
		yield break;
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x0006A1E4 File Offset: 0x000683E4
	private void ReportTelemetry(int count)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		hashtable["inventory"] = count;
		hashtable["source"] = this._source;
		string text = "fuel/consume_" + this.InventoryItem.ToString().ToLower();
		Telemetry.Event(text, 1, hashtable);
	}

	// Token: 0x04001163 RID: 4451
	public string InventoryItem = string.Empty;

	// Token: 0x04001164 RID: 4452
	public Color defaultLabelColor = Color.white;

	// Token: 0x04001165 RID: 4453
	public Color emptyLabelColor = Color.red;

	// Token: 0x04001166 RID: 4454
	public Color emptyIconColor = Color.white;

	// Token: 0x04001167 RID: 4455
	private GameObject _labelObj;

	// Token: 0x04001168 RID: 4456
	private GameObject _iconObj;

	// Token: 0x04001169 RID: 4457
	private UILabel _labelCount;

	// Token: 0x0400116A RID: 4458
	private Color _iconColorDefault;

	// Token: 0x0400116B RID: 4459
	private bool _inFlight;

	// Token: 0x0400116C RID: 4460
	private string _textureToLoad = string.Empty;

	// Token: 0x0400116D RID: 4461
	private int fullCounter;

	// Token: 0x0400116E RID: 4462
	public int fullWarningCount = 2;

	// Token: 0x0400116F RID: 4463
	private int _cachedFuelCount;

	// Token: 0x04001170 RID: 4464
	private string _source;
}
