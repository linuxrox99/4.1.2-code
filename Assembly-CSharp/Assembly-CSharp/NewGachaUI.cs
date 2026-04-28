using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002CF RID: 719
public class NewGachaUI : MonoBehaviour
{
	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06001523 RID: 5411 RVA: 0x00087574 File Offset: 0x00085774
	// (set) Token: 0x06001524 RID: 5412 RVA: 0x0008757C File Offset: 0x0008577C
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

	// Token: 0x06001525 RID: 5413 RVA: 0x00087588 File Offset: 0x00085788
	public void SetSelectedBox(GachaBoxObject box)
	{
		if (this.ActiveTab == null || !this._allowInput || ScreenManager.Instance.GetActiveScreen() != base.gameObject)
		{
			return;
		}
		List<GachaBoxObject> list = this.ActiveTab.Boxes.FindAll((GachaBoxObject item) => item.Selected != GachaBoxObject.Selection.Unselected && item != box);
		foreach (GachaBoxObject gachaBoxObject in list)
		{
			gachaBoxObject.Selected = GachaBoxObject.Selection.Unselected;
		}
		if (box != null)
		{
			if (this._showConfirmationPopup)
			{
				this.ConfirmPurchase();
			}
			else
			{
				this.DoPurchase();
			}
		}
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x0008767C File Offset: 0x0008587C
	private void Awake()
	{
		this._showConfirmationPopup = Tuning.Instance.ShowGachaConfirmationPopUp;
		this._infoBtnHolder = Util.GetObjectExactMatch(base.gameObject, "Button_Info");
		this._tabHolder = Util.GetObjectExactMatch(base.gameObject, "Tab_Holder");
		this._headerHolder = Util.GetObjectExactMatch(base.gameObject, "Panel_Header");
		this._footerHolder = Util.GetObjectExactMatch(base.gameObject, "Panel_TabSelector");
		this._titleLabel = Util.GetObjectExactMatch(base.gameObject, "Label_Title").GetComponent<UILabel>();
		this._descLabel = Util.GetObjectExactMatch(base.gameObject, "Label_Description").GetComponent<UILabel>();
		if (this._bonusBoxPrefab != null)
		{
			this._boxTypeToPrefab.Add(GachaBoxObject.BOX_TYPE.BONUS, this._bonusBoxPrefab);
		}
		if (this._eventBoxPrefab != null)
		{
			this._boxTypeToPrefab.Add(GachaBoxObject.BOX_TYPE.EVENT, this._eventBoxPrefab);
		}
		this._tabButtons = base.gameObject.GetComponentsInChildren<GachaTabButton>();
		this._topBarUi = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		this._goalProgressUi = Util.FindComponent<GoalProgressPanel>(ScreenManager.Instance.gameObject);
		this._itemDeliveredUi = Util.FindComponent<ItemDeliveredPanelUI>(ScreenManager.Instance.gameObject);
		this._audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this._headerHolder.transform.localPosition += Vector3.right * 2500f;
		this._footerHolder.transform.localPosition += Vector3.down * 128f;
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x00087824 File Offset: 0x00085A24
	private void Start()
	{
		this._allowBack = false;
		this._allowInput = false;
		this._topBarUi.DisableBanners();
		this.RefreshInfo(true);
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x00087854 File Offset: 0x00085A54
	private IEnumerator DoAnimations(bool open = true)
	{
		this.ToggleInfoButton(false);
		TweenPosition animation = this._headerHolder.GetComponent<TweenPosition>();
		animation.Toggle();
		animation = this._footerHolder.GetComponent<TweenPosition>();
		animation.delay = ((!open) ? 0f : 0.5f);
		animation.Toggle();
		if (open)
		{
			if (this.ActiveTab != null)
			{
				yield return base.StartCoroutine(this.ActiveTab.DoInitalAnimations());
			}
			this._allowBack = true;
			this._allowInput = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGachaStart", typeof(SequenceEvent_GameEvent));
			this.OnGachaTabButtonClicked(this.DefaultBoxType);
		}
		else
		{
			yield return new WaitForSeconds(animation.duration + animation.delay);
			ScreenManager.Instance.CloseScreen();
		}
		yield break;
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x00087880 File Offset: 0x00085A80
	public void UpdateHeaderLabels(string title, string description)
	{
		if (this._titleLabel != null)
		{
			this._titleLabel.text = title;
		}
		if (this._descLabel != null)
		{
			this._descLabel.text = description;
		}
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x000878C8 File Offset: 0x00085AC8
	public void RefreshInfo(bool initalLoad = false)
	{
		if (initalLoad)
		{
			this.InitTabs();
			base.StartCoroutine(this.DoAnimations(true));
		}
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.GachaManager.SyncTokens(delegate(Dictionary<string, int> tokens)
		{
			this.RefreshBoxes();
			this.UpdateTokenDisplays();
			ScreenManager.Instance.HideBlockingOperationUI();
		});
		if (!initalLoad)
		{
			Hub.Instance.GachaManager.Refresh(delegate(bool shouldRefresh)
			{
				if (shouldRefresh)
				{
					this.InitTabs();
					this.OnGachaTabButtonClicked(this.DefaultBoxType);
				}
			});
		}
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x00087944 File Offset: 0x00085B44
	public void InitTabs()
	{
		if (this._tabPrefab == null)
		{
			global::EB.Debug.LogError("Could not init tabs because _tabPrefab is not set. Returning to Garage.", new object[0]);
			ScreenManager.Instance.ShowError("ID_UI_GACHA_NOT_AVAILABLE", null, false, 1f);
			this._allowBack = true;
			this.OnBackClicked();
			return;
		}
		if (this._tabs.Length == 0)
		{
			global::EB.Debug.LogError("Could not init tabs because _tabs[] is empty. Returning to Garage.", new object[0]);
			ScreenManager.Instance.ShowError("ID_UI_GACHA_NOT_AVAILABLE", null, false, 1f);
			this._allowBack = true;
			this.OnBackClicked();
			return;
		}
		foreach (GachaTab.TabInfo tabInfo in this._tabs)
		{
			GachaTab gachaTab = tabInfo.TabComponent;
			if (gachaTab == null)
			{
				GameObject gameObject = NGUITools.AddChild(this._tabHolder, this._tabPrefab);
				gachaTab = gameObject.GetComponent<GachaTab>();
			}
			if (this._boxTypeToPrefab != null && this._boxTypeToPrefab.ContainsKey(tabInfo.boxType))
			{
				gachaTab.Init(tabInfo, this);
				foreach (GachaTabButton gachaTabButton in this._tabButtons)
				{
					if (gachaTabButton._BoxType == tabInfo.boxType)
					{
						tabInfo.TabComponent._myButton = gachaTabButton;
						gachaTabButton.SetNameLabels(tabInfo.name);
					}
				}
			}
		}
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00087AA4 File Offset: 0x00085CA4
	public void ToggleInfoButton(bool enable)
	{
		if (this._infoBtnHolder == null)
		{
			return;
		}
		NGUITools.SetActive(this._infoBtnHolder, enable);
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x00087AC4 File Offset: 0x00085CC4
	private void OnInfoClicked()
	{
		ScreenManager.Instance.OpenPopup("GachaInfoUI", true);
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x00087AD8 File Offset: 0x00085CD8
	public void OnEventBoxesClicked()
	{
		this.OnGachaTabButtonClicked(GachaBoxObject.BOX_TYPE.EVENT);
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x00087AE4 File Offset: 0x00085CE4
	public void OnBonusBoxesClicked()
	{
		this.OnGachaTabButtonClicked(GachaBoxObject.BOX_TYPE.BONUS);
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x00087AF0 File Offset: 0x00085CF0
	public void OnGachaTabButtonClicked(GachaBoxObject.BOX_TYPE boxType)
	{
		foreach (GachaTab.TabInfo tabInfo in this._tabs)
		{
			if (tabInfo.boxType == boxType)
			{
				this.ActiveTab = tabInfo.TabComponent;
				if (tabInfo.TabComponent != null)
				{
					tabInfo.TabComponent.ToggleSelected(true);
				}
			}
			else if (tabInfo.TabComponent != null)
			{
				tabInfo.TabComponent.ToggleSelected(false);
			}
		}
		if (this.ActiveTab != null && this.ActiveTab.Boxes.Count == 0)
		{
			GachaTab activeTab = this.ActiveTab;
			this.ActiveTab.ToggleSelected(false);
			foreach (GachaTab.TabInfo tabInfo2 in this._tabs)
			{
				if (tabInfo2.TabComponent == activeTab || tabInfo2.TabComponent.Boxes.Count == 0)
				{
					tabInfo2.TabComponent._myButton.ToggleActive(false);
				}
				else if (tabInfo2.TabComponent.Boxes.Count > 0)
				{
					tabInfo2.TabComponent._myButton.ToggleActive(true);
					this.ActiveTab = tabInfo2.TabComponent;
					this.ActiveTab.ToggleSelected(true);
				}
			}
			if (this.ActiveTab == activeTab)
			{
				global::EB.Debug.LogError("All tabs are empty, where are all the boxes? Returning to garage.", new object[0]);
				ScreenManager.Instance.ShowError("ID_UI_GACHA_NOT_AVAILABLE", null, false, 1f);
				this._allowBack = true;
				this.OnBackClicked();
				return;
			}
		}
		this.ToggleInfoButton(this.ActiveTab != null && this.ActiveTab.Info.boxType == GachaBoxObject.BOX_TYPE.BONUS);
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x00087CC8 File Offset: 0x00085EC8
	private void RefreshBoxes()
	{
		foreach (GachaTab.TabInfo tabInfo in this._tabs)
		{
			foreach (GachaBoxObject gachaBoxObject in tabInfo.TabComponent.Boxes)
			{
				gachaBoxObject.RefreshCost();
			}
		}
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x00087D54 File Offset: 0x00085F54
	private void UpdateTokenDisplays()
	{
		foreach (GachaTab.TabInfo tabInfo in this._tabs)
		{
			int num = 0;
			foreach (GachaBoxObject gachaBoxObject in tabInfo.TabComponent.Boxes)
			{
				num += gachaBoxObject._availableTokens;
			}
			tabInfo.TabComponent._myButton.UpdateTokenCountDisplay(num);
		}
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x00087DF8 File Offset: 0x00085FF8
	private void ConfirmPurchase()
	{
		if (this.ActiveTab == null)
		{
			return;
		}
		GachaBoxObject gachaBoxObject = this.ActiveTab.Boxes.Find((GachaBoxObject item) => item.Selected != GachaBoxObject.Selection.Unselected);
		if (gachaBoxObject == null)
		{
			return;
		}
		if (ScreenManager.Instance.GetActivePopup() != null)
		{
			this.SetSelectedBox(null);
			return;
		}
		string @string = Localizer.GetString("ID_UI_GACHA_PURCHASE_NAME");
		string text = Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { @string });
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", text, true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON btn)
		{
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				if (btn == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoPurchase();
				}
				else
				{
					this.SetSelectedBox(null);
				}
			}));
		}));
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x00087EB4 File Offset: 0x000860B4
	private void DoPurchase()
	{
		if (this.ActiveTab == null)
		{
			return;
		}
		GachaBoxObject selected = this.ActiveTab.Boxes.Find((GachaBoxObject item) => item.Selected != GachaBoxObject.Selection.Unselected);
		if (selected == null)
		{
			return;
		}
		this._allowInput = false;
		this._selectedBox = selected.gameObject;
		string text = "gachaspin_" + selected._box.Index;
		switch (selected.Selected)
		{
		case GachaBoxObject.Selection.SelectedHard:
		{
			int num = ((!selected._box.HardCurrency.IsOnSale) ? selected._box.HardCurrency.Cost : selected._box.HardCurrency.Sale);
			ScreenManager.Instance.EnableQueue = false;
			if (Profile.Instance.HardCurrency >= num)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
				this.RequestServerPick(this.ActiveTab.Info.gachaSet, selected._box, 0, "hc");
				Profile.Instance.AddXP(selected._box.HardCurrency.Xp);
			}
			else
			{
				this.SetSelectedBox(null);
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this._allowInput = true;
			}
			break;
		}
		case GachaBoxObject.Selection.SelectedSoft:
		{
			int cost = ((!selected._box.SoftCurrency.IsOnSale) ? selected._box.SoftCurrency.Cost : selected._box.SoftCurrency.Sale);
			ScreenManager.Instance.EnableQueue = false;
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(cost, text, 0, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					Coroutines.NextFrame(SafeAction.Wrap(this, delegate
					{
						this.RequestServerPick(this.ActiveTab.Info.gachaSet, selected._box, cost, "sc");
						Profile.Instance.AddXP(selected._box.SoftCurrency.Xp);
					}));
				}
				else
				{
					ScreenManager.Instance.HideBlockingOperationUI();
					this.SetSelectedBox(null);
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					ScreenManager.Instance.EnableQueue = true;
					this._allowInput = true;
				}
			})));
			break;
		}
		case GachaBoxObject.Selection.SelectedTokens:
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			this.RequestServerPick(this.ActiveTab.Info.gachaSet, selected._box, 0, "token");
			this.UpdateTokenDisplays();
			break;
		default:
			global::EB.Debug.LogError("GachaUI > DoPurchase > Unhandled selection: " + selected.Selected.ToString(), new object[0]);
			this._allowInput = true;
			break;
		}
		this.RefreshInfo(false);
		this.PlayAudioEvent(this._boxClickedAudioEvent);
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x000881B8 File Offset: 0x000863B8
	private void RequestServerPick(string group, GachaBox box, int softPaid, string payment)
	{
		Hub.Instance.GachaManager.PickFromBox(group, box.Name, payment, delegate(string error, GachaPickResult pickResult)
		{
			bool flag = false;
			ScreenManager.Instance.HideBlockingOperationUI();
			if (pickResult != null)
			{
				GameObject gameObject = ScreenManager.Instance.OpenPopup("GachaRewardsUI", true);
				if (gameObject != null)
				{
					GachaRewardsUI component = gameObject.GetComponent<GachaRewardsUI>();
					if (component != null)
					{
						component.Init(pickResult, box);
						component._gachaUI = this;
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag || !string.IsNullOrEmpty(error))
			{
				ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					this.SetSelectedBox(null);
				});
				ScreenManager.Instance.EnableQueue = true;
			}
		});
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x00088204 File Offset: 0x00086404
	private void PlayAudioEvent(AudioEvent audioEvent)
	{
		if (this._audioEmitter != null && audioEvent != null)
		{
			this._audioEmitter.Play(audioEvent);
		}
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0008823C File Offset: 0x0008643C
	private void OnBackClicked()
	{
		if (!this._allowBack)
		{
			return;
		}
		this._allowInput = false;
		this._allowBack = false;
		ScreenManager.Instance.EnableQueue = true;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGachaBackClicked", typeof(SequenceEvent_GameEvent));
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			if (!ScreenManager.Instance.IsScreenOpen("PerformanceUpgradeUI") && !ScreenManager.Instance.IsScreenOpen("CarDetailsUI"))
			{
				ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
			}
			base.StartCoroutine(this.DoAnimations(false));
		}));
		this._topBarUi.EnableBanners();
	}

	// Token: 0x0400151E RID: 5406
	public GameObject _bonusBoxPrefab;

	// Token: 0x0400151F RID: 5407
	public GameObject _eventBoxPrefab;

	// Token: 0x04001520 RID: 5408
	public GameObject _tabPrefab;

	// Token: 0x04001521 RID: 5409
	public GameObject _selectedBox;

	// Token: 0x04001522 RID: 5410
	public GachaBoxObject.BOX_TYPE DefaultBoxType = GachaBoxObject.BOX_TYPE.EVENT;

	// Token: 0x04001523 RID: 5411
	public GachaTab.TabInfo[] _tabs = new GachaTab.TabInfo[0];

	// Token: 0x04001524 RID: 5412
	public GachaTab ActiveTab;

	// Token: 0x04001525 RID: 5413
	private GachaTabButton[] _tabButtons;

	// Token: 0x04001526 RID: 5414
	public Dictionary<GachaBoxObject.BOX_TYPE, GameObject> _boxTypeToPrefab = new Dictionary<GachaBoxObject.BOX_TYPE, GameObject>();

	// Token: 0x04001527 RID: 5415
	public AudioEvent _boxClickedAudioEvent;

	// Token: 0x04001528 RID: 5416
	private AudioEmitter _audioEmitter;

	// Token: 0x04001529 RID: 5417
	private GameObject _infoBtnHolder;

	// Token: 0x0400152A RID: 5418
	private GameObject _tabHolder;

	// Token: 0x0400152B RID: 5419
	private GameObject _headerHolder;

	// Token: 0x0400152C RID: 5420
	private GameObject _footerHolder;

	// Token: 0x0400152D RID: 5421
	private UILabel _titleLabel;

	// Token: 0x0400152E RID: 5422
	private UILabel _descLabel;

	// Token: 0x0400152F RID: 5423
	private TopBarUI _topBarUi;

	// Token: 0x04001530 RID: 5424
	private GoalProgressPanel _goalProgressUi;

	// Token: 0x04001531 RID: 5425
	private ItemDeliveredPanelUI _itemDeliveredUi;

	// Token: 0x04001532 RID: 5426
	private bool _showConfirmationPopup = true;

	// Token: 0x04001533 RID: 5427
	private bool _allowBack = true;

	// Token: 0x04001534 RID: 5428
	private bool _allowInput = true;
}
