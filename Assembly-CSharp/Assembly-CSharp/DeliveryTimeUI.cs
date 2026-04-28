using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200027D RID: 637
public class DeliveryTimeUI : PopupScript
{
	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06001159 RID: 4441 RVA: 0x00068358 File Offset: 0x00066558
	// (set) Token: 0x06001158 RID: 4440 RVA: 0x00068304 File Offset: 0x00066504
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

	// Token: 0x0600115A RID: 4442 RVA: 0x00068360 File Offset: 0x00066560
	protected override void OnStart()
	{
		this.StartTime = this.upgradeAttributes.StartDeliveryTime;
		this._recipe = Profile.Instance.Recipe;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		this._payButton = Util.GetObjectExactMatch(base.gameObject, "ButtonPay");
		if (this._payButton != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(this._payButton);
			buttonScript2.onButtonClick += this.Pay;
			this._xpLabel = Util.GetObjectExactMatch(base.gameObject, "XPLabel");
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonWait");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript3.onButtonClick += this.OnOk;
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.transform.parent.gameObject, "PerformanceUpgradeUI");
		this.pui = Util.FindComponent<PerformanceUpgradeUI>(objectExactMatch3);
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
		string text = "ID_UI_PERF_UPGRADE_" + this._SelectedCategory.ToString().ToUpper();
		string text2 = Localizer.Format(text, new object[0]);
		UIUtils.SetLabelContents(objectExactMatch4, Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TEXT", new object[] { text2.ToLower() }));
		base.StartCoroutine("UpdateClock");
		this._partName.text = "ID_UI_PERF_UPGRADE_" + this._SelectedCategory.ToString();
		this._levelNumber.text = (this._recipe._engineUpgradeList[(int)this._SelectedCategory] + 2).ToString();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(this._SelectedCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
		if (!this._transactionInProgress)
		{
			this.TransactionInProgress = true;
			this._recipe._upgradeTimesList[(int)this._SelectedCategory] = this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime;
			Profile.Instance.SaveActiveRecipe(this._recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				this.TransactionInProgress = false;
			}));
		}
		base.OnStart();
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x000685C4 File Offset: 0x000667C4
	protected override void OnDestroy()
	{
		if (this._transactionInProgress)
		{
			this.TransactionInProgress = false;
		}
		this.pui.RefreshScreen(this._SelectedCategory, false, true);
		base.OnDestroy();
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x000685F4 File Offset: 0x000667F4
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)this._SelectedCategory;
		num++;
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x00068638 File Offset: 0x00066838
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x00068654 File Offset: 0x00066854
	private IEnumerator UpdateClock()
	{
		for (;;)
		{
			this._remaining = Profile.Instance.TimeToDelivery(this.StartTime + this.upgradeAttributes._deliveryTime);
			if (this._remaining < 0)
			{
				this._remaining = 0;
			}
			string delvieryString = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(this._remaining, true) });
			UIUtils.SetLabelContents(base.gameObject, "LabelTime", delvieryString);
			if (this._payButton != null)
			{
				int newCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, this._remaining);
				if (newCost != this._cost)
				{
					this._cost = newCost;
					UIUtils.SetLabelContents(this._payButton, "LabelCost", this._cost);
					if (this._xpLabel != null)
					{
						UILabel xpLabel = this._xpLabel.GetComponent<UILabel>();
						xpLabel.text = "ID_UI_HUD_BONUS";
						UILabel uilabel = xpLabel;
						uilabel.text = uilabel.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(this._cost, true));
					}
				}
			}
			if (global::EB.Time.Now >= this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime)
			{
				break;
			}
			yield return new WaitForSeconds(1f);
		}
		this._recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			if (this._transactionInProgress)
			{
				this.TransactionInProgress = false;
			}
			this.pui.RefreshScreen(this._SelectedCategory, false, true);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
			if (this.isWaitingCallback != null)
			{
				this.isWaitingCallback(true);
			}
			if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
			{
				ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
			}
		}));
		yield break;
		yield break;
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x00068670 File Offset: 0x00066870
	private void OnOk(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
		if (!this._transactionInProgress)
		{
			this.TransactionInProgress = true;
			this._recipe._upgradeTimesList[(int)this._SelectedCategory] = this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime;
			Profile.Instance.SaveActiveRecipe(this._recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				this.TransactionInProgress = false;
				if (this.isWaitingCallback != null)
				{
					this.isWaitingCallback(true);
				}
				if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
				{
					ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
				}
			}));
		}
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x000686F4 File Offset: 0x000668F4
	private void Pay(GameObject caller)
	{
		this.TransactionInProgress = true;
		WalletListener.Instance.Debit(this._cost, "deliverytime", -1, SafeAction.Wrap<bool>(this, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				base.StopCoroutine("UpdateClock");
				this.upgradeAttributes.StartDeliveryTime = 0;
				this.pui.UpgradeCar(this._SelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool suc)
				{
					this.TransactionInProgress = false;
					if (this.isWaitingCallback != null)
					{
						this.isWaitingCallback(false);
					}
					ScreenManager.Instance.ClosePopup();
					Hashtable hashtable = new Hashtable();
					hashtable["car"] = this._recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable["type"] = this._SelectedCategory;
					hashtable["index"] = this._itemIndex;
					hashtable["hard"] = this._cost;
					hashtable["remaining"] = this._remaining;
					hashtable["xp"] = Economy.CalculateXPForHardSpent(this._cost, true);
					Telemetry.Event("custom/deliver", 1, hashtable);
				}));
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this.TransactionInProgress = false;
			}
		})));
	}

	// Token: 0x04001132 RID: 4402
	private PerformanceUpgradeUI pui;

	// Token: 0x04001133 RID: 4403
	public CarEngineUpgrade.UpgradeAttributes upgradeAttributes;

	// Token: 0x04001134 RID: 4404
	public CarDB.ENGINE_UPGRADE_CATEGORY _SelectedCategory;

	// Token: 0x04001135 RID: 4405
	public int _itemIndex;

	// Token: 0x04001136 RID: 4406
	public UILabel _levelNumber;

	// Token: 0x04001137 RID: 4407
	public UILabel _partName;

	// Token: 0x04001138 RID: 4408
	public UITexture _thumbnail;

	// Token: 0x04001139 RID: 4409
	private GameObject _payButton;

	// Token: 0x0400113A RID: 4410
	private GameObject _xpLabel;

	// Token: 0x0400113B RID: 4411
	private int StartTime;

	// Token: 0x0400113C RID: 4412
	private int _remaining;

	// Token: 0x0400113D RID: 4413
	private int _cost;

	// Token: 0x0400113E RID: 4414
	private CarDB.Recipe _recipe;

	// Token: 0x0400113F RID: 4415
	public global::EB.Action<bool> isWaitingCallback;

	// Token: 0x04001140 RID: 4416
	private bool _transactionInProgress;
}
