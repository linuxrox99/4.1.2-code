using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E0 RID: 736
public class PerformanceUpgradeUI : MonoBehaviour
{
	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x060015C9 RID: 5577 RVA: 0x0008CF30 File Offset: 0x0008B130
	private bool canUpgradeSelectedCategory
	{
		get
		{
			return this.CanUpgradeCategory(this._currentSelectedCategory);
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x060015CA RID: 5578 RVA: 0x0008CF40 File Offset: 0x0008B140
	// (set) Token: 0x060015CB RID: 5579 RVA: 0x0008CF48 File Offset: 0x0008B148
	public global::EB.Action OnNextCallback
	{
		get
		{
			return this._onNext;
		}
		set
		{
			this._onNext = value;
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x060015CD RID: 5581 RVA: 0x0008CFA8 File Offset: 0x0008B1A8
	// (set) Token: 0x060015CC RID: 5580 RVA: 0x0008CF54 File Offset: 0x0008B154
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

	// Token: 0x060015CE RID: 5582 RVA: 0x0008CFB0 File Offset: 0x0008B1B0
	private void Awake()
	{
		this._thumbnail = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.InitializePerformanceUpgradeScrollList(this._scrollListItem);
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			this._upgradedPIs.Add(0);
		}
		this._staticBG = Util.GetObjectExactMatch(base.gameObject, "StaticBG");
		this._topInfo = Util.GetObjectExactMatch(base.gameObject, "TopInfo");
		this._iconBox = Util.GetObjectExactMatch(base.gameObject, "IconBox");
		this._upgradeLevel = Util.GetObjectExactMatch(base.gameObject, "Level");
		this._specBox = Util.GetObjectExactMatch(base.gameObject, "SpecBox");
		this._softCurrencyButton = Util.GetObjectExactMatch(base.gameObject, "SoftCur_btn");
		this._hardCurrencyButton = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		this._hardSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		this._softSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
		this._prestigeButton = Util.GetObjectExactMatch(base.gameObject, "Prestige_btn");
		this._freeButton = Util.GetObjectExactMatch(base.gameObject, "Free_btn");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "NextButtonAnchor");
		this._gachaButton = Util.GetObjectExactMatch(base.gameObject, "Gacha_panel");
		this._scrollBarBG = Util.GetObjectExactMatch(base.gameObject, "ScrollBarBG");
		this._missionPI = Util.GetObjectExactMatch(base.gameObject, "MissionPI");
		this._noMissionPI = Util.GetObjectExactMatch(base.gameObject, "NoMissionPI");
		this._upgradePI = Util.GetObjectExactMatch(base.gameObject, "UpgradePI");
		this._noUpgradePI = Util.GetObjectExactMatch(base.gameObject, "NoUpgradePI");
		this._currentPI = Util.GetObjectExactMatch(base.gameObject, "CurrentPI");
		this._originalPositions.Add(this._topInfo, this._topInfo.transform.localPosition);
		this._originalPositions.Add(this._iconBox, this._iconBox.transform.localPosition);
		this._originalPositions.Add(this._upgradeLevel, this._upgradeLevel.transform.localPosition);
		this._originalPositions.Add(this._specBox, this._specBox.transform.localPosition);
		this._originalPositions.Add(this._softCurrencyButton, this._softCurrencyButton.transform.localPosition);
		this._originalPositions.Add(this._hardCurrencyButton, this._hardCurrencyButton.transform.localPosition);
		this._originalPositions.Add(this._prestigeButton, this._prestigeButton.transform.localPosition);
		this._originalPositions.Add(this._freeButton, this._freeButton.transform.localPosition);
		this._originalPositions.Add(this._gachaButton, this._gachaButton.transform.localPosition);
		this._originalPositions.Add(this._deliveryTime, this._deliveryTime.transform.localPosition);
		this._originalPositions.Add(this._scrollBarBG, this._scrollBarBG.transform.localPosition);
		this._originalPositions.Add(this._nextButton, this._nextButton.transform.localPosition);
		this._topInfo.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._iconBox.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._upgradeLevel.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._specBox.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._softCurrencyButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._hardCurrencyButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._prestigeButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._freeButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._gachaButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._deliveryTime.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._scrollBarBG.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._nextButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		if (!PerformanceUpgradeUI.IsFromRaceComplete)
		{
			this._animBG = global::UnityEngine.Object.Instantiate(this._animBGPrefab) as GameObject;
			this._animBG.transform.parent = base.gameObject.transform;
			this._animBG.transform.localScale = Vector3.one;
			this._animBG.transform.localPosition = Vector3.zero;
		}
		else
		{
			NGUITools.SetActive(this._staticBG, true);
		}
		this._deliveryTimeLabel = Util.GetObjectExactMatch(this._deliveryTime, "LabelTime").GetComponent<UILabel>();
		this._lockPanel = Util.GetObjectExactMatch(base.gameObject, "Locked");
		this._purchasePanel = Util.GetObjectExactMatch(base.gameObject, "Purchase").GetComponent<UIPanel>();
		this._fadePanel = Util.GetObjectExactMatch(base.gameObject, "FadePanels");
		this._currentlyLockedCategory = -1;
		int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[0]);
		int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, num);
		UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
		this._greenColor = this._hardDeliveryLbl.color;
		this._redColor = this._softDeliveryLbl.color;
		this._gachaTexture = Util.GetObjectExactMatch(this._gachaButton, "gacha_texture").GetComponent<UITexture>();
		if (this._gachaTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture("ui_gacha/Gacha_Icons_Perf", this, new global::EB.Action<Texture2D>(this.OnGachaTexture));
		}
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x0008D6FC File Offset: 0x0008B8FC
	private void OnCarRebuilt()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._carEngineUpgrade = gameObject.GetComponentInChildren<CarEngineUpgrade>();
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x0008D720 File Offset: 0x0008B920
	private void Start()
	{
		if (TutorialManager.Instance.IsTutorialCompleted() && !PerformanceUpgradeUI.IsFromRaceComplete)
		{
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._carEngineUpgrade = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (this._carEngineUpgrade)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
			int carClass = (int)Profile.Instance.Recipe.CarClass;
			string text = ((carClass <= 0 || carClass >= carMetaData.prestigeUpgradeList.Count) ? string.Empty : carMetaData.prestigeUpgradeList[carClass]);
			this._carEngineUpgrade.LoadTuningData(text);
		}
		CarStatsDisplayHelper.Instance.Init();
		this.TogglePurchaseButtons(false);
		this.DisplayPerformanceUpgradeList();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnUpgradeScreenOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine(this.SetClipping());
		if (ScreenManager.Instance.IsPopupOpen("StoryPopupUI"))
		{
			ScreenManager.Instance.ClosePopup("StoryPopupUI");
		}
		base.StartCoroutine(this.AnimateIn());
		if (PerformanceUpgradeUI.IsFromRaceComplete)
		{
			base.StartCoroutine(this.CheckUpgrades());
		}
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x0008D868 File Offset: 0x0008BA68
	private void OnGachaTexture(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaTexture.mainTexture = texture;
		}
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x0008D884 File Offset: 0x0008BA84
	private IEnumerator AnimateIn()
	{
		yield return null;
		this._originalPositions.Add(this._scrollBar.gameObject, this._scrollBar.transform.localPosition);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(0f, 10000f, 0f);
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		UIAnchor nextBtnAnchor = Util.FindComponent<UIAnchor>(this._nextButton);
		nextBtnAnchor.enabled = false;
		this._scrollBar.gameObject.transform.localPosition = new Vector3(0f, 10000f, 0f);
		if (!PerformanceUpgradeUI.IsFromRaceComplete)
		{
			while (!this._animBG.GetComponent<ClosingBG>().AnimationFinished)
			{
				yield return new WaitForFixedUpdate();
			}
		}
		this._positionAnimations.Add(AnimatePosition.Do(this._topInfo, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._topInfo] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._topInfo], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
		})));
		this._positionAnimations.Add(AnimatePosition.Do(this._iconBox, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._iconBox] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._iconBox], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.2f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._upgradeLevel, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._upgradeLevel] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._upgradeLevel], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.2f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._specBox, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._specBox] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._specBox], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.4f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._softCurrencyButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._softCurrencyButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._softCurrencyButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._deliveryTime, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._deliveryTime] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._deliveryTime], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._freeButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._freeButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._freeButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._gachaButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._gachaButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._gachaButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._hardCurrencyButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._hardCurrencyButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._hardCurrencyButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.8f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._prestigeButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._prestigeButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._prestigeButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.8f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._scrollBarBG, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._scrollBarBG] + new Vector3(0f, -307f, 0f), this._originalPositions[this._scrollBarBG], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 1f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._scrollBar.gameObject] + new Vector3(0f, -575f, 0f), this._originalPositions[this._scrollBar.gameObject], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 1f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			anchor.enabled = true;
			this._isAnimatingInComplete = true;
			this.RefreshScreen(this._currentSelectedCategory, false, true);
		})));
		this._positionAnimations.Add(AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._nextButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._nextButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			nextBtnAnchor.enabled = true;
		})));
		yield break;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x0008D8A0 File Offset: 0x0008BAA0
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = Util.GetObjectExactMatch(base.gameObject, "contents");
		GameObject[] ListItems = Util.GetObjects(contents, "ScrollListItem");
		UIPanel panel = Util.FindComponent<UIPanel>(contents);
		panel.clipping = UIDrawCall.Clipping.HardClip;
		int MovementCorrection = ListItems.Length - 6;
		float clipCenter;
		float clipSize;
		if (!PerformanceUpgradeUI.IsFromRaceComplete)
		{
			clipCenter = 441.68f;
			clipSize = (float)(186 * (ListItems.Length + MovementCorrection));
		}
		else
		{
			clipCenter = 498.5f;
			clipSize = (float)(186 * (ListItems.Length + 2 + (MovementCorrection + 1)));
		}
		panel.clipRange = new Vector4(clipCenter, -58.9f, clipSize, 400f);
		yield break;
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x0008D8BC File Offset: 0x0008BABC
	private void OnCloseScreen()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x0008D8C8 File Offset: 0x0008BAC8
	private void DisplayPerformanceUpgradeList()
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		if (TutorialManager.Instance.IsTutorialCompleted() && UserGuideManager.Instance.MustLoadPerformanceUpgrade())
		{
			this._currentSelectedCategory = UserGuideManager.Instance.GetRecommendedEngineUpgrade();
			UserGuideManager.Instance.SetPerformanceUpgradeScreenLoaded();
		}
		else
		{
			this._currentSelectedCategory = CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE;
		}
		for (int i = 0; i < length; i++)
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)i;
			ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade = this._scrollBar.AddItemToPanel(base.gameObject, "OnEngineUpgradeListClicked", "ID_UI_PERF_UPGRADE_" + engine_UPGRADE_CATEGORY.ToString(), engine_UPGRADE_CATEGORY, this.GetSmallIconName(engine_UPGRADE_CATEGORY), 2f);
			scrollListItemPerformanceUpgrade.ShowTextureOnClick = true;
			scrollListItemPerformanceUpgrade.ToggleFullyUpgradeIcon(Profile.Instance.Recipe._engineUpgradeList[i] >= this._carEngineUpgrade.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1);
			this._scrollItemList.Add(scrollListItemPerformanceUpgrade);
			if (engine_UPGRADE_CATEGORY == this._currentSelectedCategory)
			{
				scrollListItemPerformanceUpgrade.OnScrollItemClicked();
			}
		}
		if (PerformanceUpgradeUI.IsFromRaceComplete)
		{
			this._scrollBar.PadEnd(2);
		}
		this.RefreshScreen(this._currentSelectedCategory, false, false);
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x0008D9F0 File Offset: 0x0008BBF0
	public IEnumerator OnPartDelivered()
	{
		while (!this._isAnimatingInComplete)
		{
			yield return new WaitForEndOfFrame();
		}
		this.SelectPerformanceUpgradeItem(this.PartDelivered);
		yield return null;
		yield break;
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x0008DA0C File Offset: 0x0008BC0C
	private void InitializePerformanceUpgradeScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		this._scrollBar = (global::UnityEngine.Object.Instantiate(Resources.Load("UI/Widgets/ScrollList/ScrollListPanel")) as GameObject).GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.BottomLeft;
		uianchor.relativeOffset = new Vector2(0.099f, -0.25f);
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x0008DB1C File Offset: 0x0008BD1C
	public ScrollListItemPerformanceUpgrade GetPerformanceUpgradeListItem(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		foreach (ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade in this._scrollItemList)
		{
			if (scrollListItemPerformanceUpgrade.EngineUpgradeCategory == engineUpgradeCategory)
			{
				return scrollListItemPerformanceUpgrade;
			}
		}
		return null;
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x0008DB94 File Offset: 0x0008BD94
	public void SelectPerformanceUpgradeItem(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		foreach (ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade in this._scrollItemList)
		{
			if (scrollListItemPerformanceUpgrade.EngineUpgradeCategory == engineUpgradeCategory)
			{
				scrollListItemPerformanceUpgrade.OnScrollItemClicked();
				break;
			}
		}
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x0008DC0C File Offset: 0x0008BE0C
	public void OnEngineUpgradeListClicked(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		this.deliveryTimeLabel.text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TEXT", new object[] { engineUpgradeCategory.ToString().ToLower() });
		this.RefreshScreen(engineUpgradeCategory, false, true);
		if (!PerformanceUpgradeUI.IsFromRaceComplete && !this._animBG.GetComponent<ClosingBG>().AnimationFinished)
		{
			this._animBG.GetComponent<ClosingBG>().FinishAnimations();
		}
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x0008DC80 File Offset: 0x0008BE80
	private void UpdateLockedStatus(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int nextUpgradeIndex)
	{
		if (nextUpgradeIndex >= Tuning.Instance.LockedUpgradeIndex)
		{
			int num = nextUpgradeIndex + 1;
			string text = "ID_UI_REWARD_" + engineUpgradeCategory.ToString() + "_UPGRADE_" + num.ToString();
			if (!UnlocksManager.Instance.IsUnlocked(text))
			{
				if (!this._lockPanel.activeSelf || this._lockPanel.transform.localScale == Vector3.zero || this._currentlyLockedCategory != (int)engineUpgradeCategory)
				{
					this._currentlyLockedCategory = (int)engineUpgradeCategory;
					NGUITools.SetActive(this._lockPanel, true);
					string text2 = string.Concat(new string[]
					{
						"ID_UI_",
						engineUpgradeCategory.ToString(),
						"_UPGRADE_",
						num.ToString(),
						"_LOCKED"
					});
					UIUtils.SetLabelContents(this._lockPanel, text2);
					this._purchasePanel.alpha = Tuning.Instance.LockedPriceAlpha;
					base.StopCoroutine("DoLockedAnim");
					base.StartCoroutine("DoLockedAnim", true);
				}
			}
			else
			{
				this.HideLockedPanel();
			}
		}
		else
		{
			this.HideLockedPanel();
		}
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x0008DDB4 File Offset: 0x0008BFB4
	private IEnumerator DoLockedAnim(bool fadeOut)
	{
		while (!this._isAnimatingInComplete)
		{
			yield return new WaitForFixedUpdate();
		}
		if (fadeOut)
		{
			UIPanel lockpanel = this._lockPanel.GetComponent<UIPanel>();
			if (lockpanel != null)
			{
				lockpanel.alpha = 0.99f;
			}
			StampAnimation stampAnim = this._lockPanel.GetComponent<StampAnimation>();
			if (stampAnim != null)
			{
				stampAnim.Begin(1f, false);
			}
		}
		float alphaTarget = ((!fadeOut) ? 1f : 0.6f);
		UIPanel panel = this._fadePanel.GetComponent<UIPanel>();
		float alphaStart = panel.alpha;
		float timeElapsed = 0f;
		while (panel.alpha != alphaTarget)
		{
			if (ScreenManager.Instance.GetActiveScreen() == base.gameObject && !ScreenManager.Instance.PopupOpen)
			{
				timeElapsed += global::UnityEngine.Time.deltaTime;
				panel.alpha = Mathf.Lerp(alphaStart, alphaTarget, timeElapsed / this._fadeTimeWhenLocked);
			}
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x0008DDE0 File Offset: 0x0008BFE0
	private void HideLockedPanel()
	{
		NGUITools.SetActive(this._lockPanel, false);
		this._purchasePanel.alpha = 1f;
		base.StopCoroutine("DoLockedAnim");
		base.StartCoroutine("DoLockedAnim", false);
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x0008DE28 File Offset: 0x0008C028
	public void RefreshScreen(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, bool bWasFromUpgrade = false, bool animateXp = true)
	{
		TexturePoolManager.Instance.ReleaseTexture(this.GetThumbnailPath(this._currentSelectedCategory));
		this._ignoreAnimCallbacks = true;
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		this._ignoreAnimCallbacks = false;
		this._textAnimations.Clear();
		this._currentCarClass = Profile.Instance.Recipe.CarClass;
		this._currentSelectedCategory = engineUpgradeCategory;
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)engineUpgradeCategory];
		int num2 = this._carEngineUpgrade.TotalUpgrades(engineUpgradeCategory);
		int num3 = num + 1;
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			ScrollListItemPerformanceUpgrade performanceUpgradeListItem = this.GetPerformanceUpgradeListItem(engine_UPGRADE_CATEGORY);
			if (performanceUpgradeListItem != null)
			{
				performanceUpgradeListItem.ToggleFullyUpgradeIcon(Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] >= this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1);
				int num4 = Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] + 1;
				int num5 = this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY);
				if (num4 >= num2)
				{
					performanceUpgradeListItem.ToggleCanUpgradeIconAndGlow(false);
					performanceUpgradeListItem.ToggleClockIcon(false);
				}
				else
				{
					CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(engine_UPGRADE_CATEGORY, num4) as CarEngineUpgrade.UpgradeAttributes;
					float num6 = 0f;
					if (Profile.Instance.Recipe.IsCurrentlyElite())
					{
						num6 = Tuning.Instance.EliteCarUpgradeDiscount;
					}
					int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, num4, num6);
					int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, num4, num6);
					int num7 = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[(int)engine_UPGRADE_CATEGORY]);
					bool flag = num7 > 0;
					performanceUpgradeListItem.ToggleClockIcon(flag);
					bool flag2 = Profile.Instance.SoftCurrency >= softCurrency || Profile.Instance.HardCurrency >= hardCurrency;
					performanceUpgradeListItem.ToggleCanUpgradeIconAndGlow(flag2 && !flag);
				}
			}
		}
		if (num3 >= num2)
		{
			this.ToggleUpgradeIsWaitingDelivery(false);
			this.TogglePurchaseButtons(false);
			this._currentUpgradeIndex = num3 - 1;
			this._upgradeLevelLbl.text = "-";
			this._upgradeLevelLblCurrent.text = Mathf.Min(num3 + 1, num2).ToString();
			this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
			this._descriptionLbl.text = string.Empty;
			if (bWasFromUpgrade)
			{
				this.GlowText(this._upgradeLevelLbl, null, false);
			}
			this.HideLockedPanel();
		}
		else
		{
			this._currentUpgradeIndex = num3;
			CarEngineUpgrade.UpgradeAttributes upgradeAttributes2 = this._carEngineUpgrade.GetUpgradeDetails(engineUpgradeCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
			int currentSelectedCategory = (int)this._currentSelectedCategory;
			if (Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory] == 0 || upgradeAttributes2._HasBeenDelivered)
			{
				this.ToggleUpgradeIsWaitingDelivery(false);
				float num8 = 0f;
				if (Profile.Instance.Recipe.IsCurrentlyElite())
				{
					num8 = Tuning.Instance.EliteCarUpgradeDiscount;
				}
				int softCurrency2 = upgradeAttributes2.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num8);
				int hardCurrency2 = upgradeAttributes2.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num8);
				this.SetupSaleBanner(upgradeAttributes2.OnSoftCurrencySale(Profile.Instance.Recipe.CarClass), upgradeAttributes2.GetOrigSoftCurrency(Profile.Instance.Recipe.CarClass), this._softSaleBanner);
				this.SetupSaleBanner(upgradeAttributes2.OnHardCurrencySale(Profile.Instance.Recipe.CarClass), upgradeAttributes2.GetOrigHardCurrency(Profile.Instance.Recipe.CarClass), this._hardSaleBanner);
				string text = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
				this._softCurrencyLbl.text = string.Format("{0:0}", softCurrency2);
				this._softXPRewardLbl.text = string.Empty;
				float num9 = (float)Economy.CalculateXPForSoftSpent(softCurrency2, false);
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumSoftXp = (float)Economy.CalculateXPForSoftSpent(softCurrency2, true);
					global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (this._ignoreAnimCallbacks)
						{
							return;
						}
						this.GlowText(l, premiumSoftXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, num9, premiumSoftXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null));
				}
				else
				{
					this._softXPRewardLbl.text = text + " +" + num9;
				}
				this._softDeliveryLbl.text = ((Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex) != 0) ? Localizer.FormatTime(Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex), true) : "ID_UI_PERF_UPGRADES_DELIVERY_INSTANT");
				this._softDeliveryLbl.color = ((Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex) != 0) ? new Color(this._redColor.r, this._redColor.g, this._redColor.b, this._softDeliveryLbl.color.a) : new Color(this._greenColor.r, this._greenColor.g, this._greenColor.b, this._softDeliveryLbl.color.a));
				this._hardCurrencyLbl.text = string.Format("{0:0}", hardCurrency2);
				this._hardXPRewardLbl.text = string.Empty;
				float num10 = (float)Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes2, this._currentUpgradeIndex, false);
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumHardXp = (float)Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes2, this._currentUpgradeIndex, true);
					global::EB.Action<UILabel> action2 = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (this._ignoreAnimCallbacks)
						{
							return;
						}
						this.GlowText(l, premiumHardXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, num10, premiumHardXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action2, null));
				}
				else
				{
					this._hardXPRewardLbl.text = text + " +" + num10;
				}
				this._hardDeliveryLbl.text = "ID_UI_PERF_UPGRADES_DELIVERY_INSTANT";
				this._hardDeliveryLbl.color = new Color(this._greenColor.r, this._greenColor.g, this._greenColor.b, this._softDeliveryLbl.color.a);
				NGUITools.SetActive(this._softCurrencyButton, softCurrency2 >= 0);
				NGUITools.SetActive(this._hardCurrencyButton, hardCurrency2 >= 0);
				this._descriptionLbl.text = Localizer.GetString(upgradeAttributes2._description);
				this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
				this.TogglePurchaseButtons(true);
				this._upgradeLevelLbl.text = (this._currentUpgradeIndex + 1).ToString();
				this._upgradeLevelLblCurrent.text = this._currentUpgradeIndex.ToString();
				if (bWasFromUpgrade)
				{
					this.GlowText(this._upgradeLevelLbl, null, false);
				}
			}
			else if (!upgradeAttributes2._HasBeenDelivered)
			{
				this.ToggleUpgradeIsWaitingDelivery(true);
				this._descriptionLbl.text = Localizer.GetString(upgradeAttributes2._description);
				this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
				this._upgradeLevelLbl.text = (this._currentUpgradeIndex + 1).ToString();
				this._upgradeLevelLblCurrent.text = this._currentUpgradeIndex.ToString();
				if (bWasFromUpgrade)
				{
					this.GlowText(this._upgradeLevelLbl, null, false);
				}
				int num11 = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory]);
				int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, num11);
				UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
				this._deliverNowXPRewardLbl.text = "ID_UI_HUD_BONUS";
				UILabel deliverNowXPRewardLbl = this._deliverNowXPRewardLbl;
				deliverNowXPRewardLbl.text = deliverNowXPRewardLbl.text + " +" + Economy.CalculateXPForHardSpent(deliveryCost, false).ToString();
			}
			this.UpdateLockedStatus(engineUpgradeCategory, num3);
		}
		this.UpdatePI();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(engineUpgradeCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x0008E798 File Offset: 0x0008C998
	private void SetupSaleBanner(bool onSale, int cost, GameObject saleBannerGameObj)
	{
		string text = string.Format("{0:0}", cost);
		GameObject objectExactMatch = Util.GetObjectExactMatch(saleBannerGameObj, "LabelCostSale");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(saleBannerGameObj, "VipIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(saleBannerGameObj, "LabelSale");
		bool flag = false;
		bool flag2 = true;
		if (objectExactMatch != null)
		{
			UIUtils.SetLabelContents(objectExactMatch, text);
		}
		bool flag3 = false;
		if (PremiumAccountManager.Instance.IsMember())
		{
			if (onSale)
			{
				flag3 = true;
			}
			else
			{
				flag2 = false;
				flag = true;
				int num = Mathf.RoundToInt((float)cost * (1f - Tuning.Instance.PremiumAccountDiscount));
				if (num != cost)
				{
					flag3 = true;
				}
			}
		}
		else
		{
			flag3 = onSale;
		}
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			objectExactMatch3.GetComponent<UILabel>().text = "ID_INVENTORY_ELITE";
		}
		if (objectExactMatch3 != null)
		{
			NGUITools.SetActive(objectExactMatch3, flag2);
		}
		if (saleBannerGameObj != null)
		{
			NGUITools.SetActive(saleBannerGameObj, flag3);
		}
		if (objectExactMatch2 != null)
		{
			objectExactMatch2.SetActive(flag);
		}
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x0008E8A8 File Offset: 0x0008CAA8
	private void UpdateDeliverNowCost(int remainingTime)
	{
		int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, remainingTime);
		UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x0008E8E8 File Offset: 0x0008CAE8
	private IEnumerator CheckUpgrades()
	{
		if (!ScreenManager.Instance.IsScreenOpen("GarageUI"))
		{
			for (;;)
			{
				bool noPopupOpen = ScreenManager.Instance.GetActivePopup() == null;
				if (noPopupOpen)
				{
					Profile.Instance.Recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
					{
					}));
				}
				if (!PerformanceUpgradeUI.IsFromRaceComplete)
				{
					break;
				}
				yield return new WaitForSeconds(1f);
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x0008E904 File Offset: 0x0008CB04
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
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x0008EA94 File Offset: 0x0008CC94
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x0008EAB0 File Offset: 0x0008CCB0
	private void OnDestroy()
	{
		PerformanceUpgradeUI.IsFromRaceComplete = false;
		TexturePoolManager.Instance.ReleaseTexture("ui_gacha/Gacha_Icons_Perf");
		TexturePoolManager.Instance.ReleaseTexture(this.GetThumbnailPath(this._currentSelectedCategory));
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x0008EAE8 File Offset: 0x0008CCE8
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x0008EB24 File Offset: 0x0008CD24
	private void TogglePurchaseButtons(bool visible)
	{
		bool flag = this.CanShowPrestigeButton();
		NGUITools.SetActive(this._prestigeButton, flag);
		NGUITools.SetActive(this._softCurrencyButton, !flag);
		NGUITools.SetActive(this._hardCurrencyButton, !flag);
		NGUITools.SetActive(this._freeButton, !flag);
		NGUITools.SetActive(this._gachaButton, !flag);
		NGUITools.SetActive(this._nextButton, PerformanceUpgradeUI.IsFromRaceComplete);
		if (flag)
		{
			return;
		}
		if (visible)
		{
			int num = Convert.ToInt32(this._softCurrencyLbl.text);
			if (num >= 0)
			{
				NGUITools.SetActive(this._softCurrencyLbl.transform.parent.transform.parent.gameObject, true);
			}
			if (TutorialManager.Instance.IsTutorialCompleted() && Setup.Instance.InventoryListener.NumFreePerformanceUpgrades > 0 && this.canUpgradeSelectedCategory)
			{
				NGUITools.SetActive(this._gachaButton, true);
				UIUtils.SetLabelContents(this._gachaButton, "gacha_label", Localizer.Format("ID_UI_PERF_GACHA_COUNT", new object[] { Setup.Instance.InventoryListener.NumFreePerformanceUpgrades }));
				NGUITools.SetActive(this._freeButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, false);
				NGUITools.SetActive(this._softCurrencyButton, false);
			}
			else if (!TutorialManager.Instance.IsTutorialCompleted())
			{
				bool flag2 = !this.HasUpgradedCar() && !this._tutorialFreeUpgradePurchased;
				NGUITools.SetActive(this._freeButton, flag2);
				NGUITools.SetActive(this._gachaButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, false);
				NGUITools.SetActive(this._softCurrencyButton, false);
			}
			else
			{
				NGUITools.SetActive(this._freeButton, false);
				NGUITools.SetActive(this._gachaButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, true);
				NGUITools.SetActive(this._softCurrencyButton, true);
			}
		}
		else
		{
			Util.GetObjectExactMatch(base.gameObject, "DeliveryTime").SetActive(false);
			NGUITools.SetActive(this._softCurrencyLbl.transform.parent.transform.parent.gameObject, false);
		}
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x0008ED44 File Offset: 0x0008CF44
	private string GetSmallIconName(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		return engineUpgradeCategory.ToString().ToLower() + "_small";
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x0008ED60 File Offset: 0x0008CF60
	private string GetBigIconName(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		return engineUpgradeCategory.ToString().ToLower() + "_small";
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x0008ED7C File Offset: 0x0008CF7C
	private bool HasUpgradedCar()
	{
		int[] engineUpgradeList = Profile.Instance.Recipe._engineUpgradeList;
		foreach (int num in engineUpgradeList)
		{
			if (num >= 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x0008EDC0 File Offset: 0x0008CFC0
	private void OnBackClicked()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 14 && !PerformanceUpgradeUI.IsFromRaceComplete)
		{
			base.StopAllCoroutines();
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
			global::EB.Sequence.Component.Activate(base.gameObject, "OnUpgradeBackClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x0008EE24 File Offset: 0x0008D024
	private void OnPurchaseWithToken()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationPerformance(this._currentSelectedCategory, "ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithToken();
			}
		}));
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x0008EE7C File Offset: 0x0008D07C
	private void OnPurchaseWithSoftCurrency()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationPerformance(this._currentSelectedCategory, "ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithSoftCurrency();
			}
		}));
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x0008EED4 File Offset: 0x0008D0D4
	private void OnPrestige()
	{
		CarDB.CarMetaData metaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		CarDB.CarMetaData prestigeCarMetaData = CarDB.GetCarMetaData(metaData.prestigeUpgradeList[(int)(Profile.Instance.Recipe.CarClass + 1)]);
		bool canPrestige = this.CanPrestige(metaData);
		bool isElite = Profile.Instance.Recipe.IsCurrentlyElite();
		PrestigeUI component = ScreenManager.Instance.OpenPopup("PrestigeUI", true).GetComponent<PrestigeUI>();
		if (component != null)
		{
			string text = string.Empty;
			if (canPrestige)
			{
				text = string.Empty;
			}
			else if (!this.FullyUpgraded())
			{
				text = "ID_UI_PRESTIGE_NO_UPGRADE_DESCRIPTION";
			}
			else if (metaData.isUsed && !Tuning.Instance.EnableUsedCarPrestige)
			{
				text = "ID_UI_PRESTIGE_NO_UPGRADE_USED";
				component.SetDescriptionLockedColor();
			}
			else if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass + 1))
			{
				text = Localizer.Format("ID_UI_PRESTIGE_NO_UPGRADE_UNLOCK", new object[]
				{
					metaData.friendlyName,
					(int)(Profile.Instance.Recipe.CarClass + 2)
				});
				component.SetDescriptionLockedColor();
			}
			else
			{
				text = Localizer.Format("ID_UI_PRESTIGE_NO_UPGRADE_LICENSE", new object[] { metaData.friendlyName });
			}
			int prestigeHardCost = ((prestigeCarMetaData.hardCostSale <= 0) ? prestigeCarMetaData.hardCost : prestigeCarMetaData.hardCostSale);
			int prestigeSoftCost = ((prestigeCarMetaData.softCostSale <= 0) ? prestigeCarMetaData.softCost : prestigeCarMetaData.softCostSale);
			string text2 = Localizer.Format("ID_UI_PRESTIGE_SUBTITLE", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) });
			PopupScript.POPUP_TYPE popup_TYPE = ((!canPrestige || isElite) ? PopupScript.POPUP_TYPE.OK : PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD);
			int softXPReward = ((!canPrestige || isElite) ? 0 : Tuning.Instance.SoftCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass]);
			int num = ((!canPrestige || isElite) ? 0 : Tuning.Instance.HardCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass]);
			string text3 = ((!canPrestige) ? "ID_UI_COMMON_OK" : ((!isElite) ? string.Format("{0:0}", prestigeHardCost) : "ID_UI_PRESTIGE_PROMOTE"));
			string text4 = string.Format("{0:0}", prestigeSoftCost);
			component.FromClass = (int)(Profile.Instance.Recipe.CarClass + 1);
			component.SetXPReward(softXPReward, num);
			component.SetupLevelLabels();
			component.SetupCategoryCheckboxes(!canPrestige || isElite, Profile.Instance.Recipe, this._carEngineUpgrade);
			if (isElite)
			{
				component.SetupEliteLicense(Profile.Instance.Recipe.CurrentEliteLicense, (int)(Profile.Instance.Recipe.CarClass + 1));
				component.OverrideMainTexture();
			}
			if (canPrestige && !isElite)
			{
				component.SetupSalePrices(prestigeCarMetaData);
			}
			else
			{
				component.ToggleSaleBanners(false);
			}
			component.SetParameters("ID_UI_PRESTIGE_YOUR_CAR", text2, text, "ui_performanceupgrade/prestige_upgrade", 0, false, popup_TYPE, text3, text4, "ID_UI_COMMON_CANCEL", delegate(PopupScript.CALLBACK_BUTTON pressedButton)
			{
				if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE || pressedButton == PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE || (pressedButton == PopupScript.CALLBACK_BUTTON.OK && isElite && canPrestige))
				{
					GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
					if (gameObject != null)
					{
						ConfirmationUI component2 = gameObject.GetComponent<ConfirmationUI>();
						if (component2 != null)
						{
							component2.SetParameters("ID_UI_PRESTIGE_YOUR_CAR", Localizer.Format("ID_UI_PRESTIGE_CONFIRMATION", new object[] { metaData.friendlyName }), PopupScript.POPUP_TYPE.OK_CANCEL, delegate(PopupScript.CALLBACK_BUTTON confirmedPressedButton)
							{
								if (confirmedPressedButton == PopupScript.CALLBACK_BUTTON.OK)
								{
									if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE || pressedButton == PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE)
									{
										Profile.CURRENCY_TYPE payment = Profile.CURRENCY_TYPE.HARD;
										bool flag;
										int num2;
										int num3;
										if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE)
										{
											flag = Profile.Instance.HardCurrency >= prestigeHardCost;
											payment = Profile.CURRENCY_TYPE.HARD;
											num2 = prestigeHardCost;
											num3 = Tuning.Instance.HardCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass];
										}
										else
										{
											flag = Profile.Instance.SoftCurrency >= prestigeSoftCost;
											payment = Profile.CURRENCY_TYPE.SOFT;
											num2 = prestigeSoftCost;
											num3 = Tuning.Instance.SoftCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass];
										}
										if (flag)
										{
											ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
											CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
											string text5 = metaData.prestigeUpgradeList[prestigeCarMetaData.carClass];
											CarManager.Instance.PrestigeCar(car, text5, prestigeCarMetaData.carClass, payment, num2, num3, SafeAction.Wrap<bool>(this, delegate(bool result)
											{
												this.TransactionInProgress = false;
												ScreenManager.Instance.EnableQueue = true;
												if (result)
												{
													this._audioEmitter.Play((payment != Profile.CURRENCY_TYPE.HARD) ? this._purchaseSoft : this._purchaseHard);
													GameObject gameObject2 = GameObject.Find("LOCATOR_PLAYER");
													this._carEngineUpgrade = gameObject2.GetComponentInChildren<CarEngineUpgrade>();
													if (this._carEngineUpgrade)
													{
														CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
														int carClass = (int)Profile.Instance.Recipe.CarClass;
														string text6 = ((carClass <= 0 || carClass >= carMetaData.prestigeUpgradeList.Count) ? string.Empty : carMetaData.prestigeUpgradeList[carClass]);
														this._carEngineUpgrade.LoadTuningData(text6);
														this.RefreshScreen(this._currentSelectedCategory, true, false);
													}
												}
												ScreenManager.Instance.HideBlockingOperationUI();
											}));
										}
										else
										{
											ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
										}
									}
									else if (isElite)
									{
										global::EB.Debug.LogWarning("isElite!!!", new object[0]);
										ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
										if (Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName) >= Profile.Instance.Recipe.RequiredEliteLicenses)
										{
											Hub.Instance.InventoryManager.UseItem(global::InventoryListener.EliteCarLicenseName, Profile.Instance.Recipe.RequiredEliteLicenses);
											this._audioEmitter.Play(this._purchaseSoft);
											this.PurchasePrestigeUpgrade(prestigeSoftCost, 0, softXPReward);
										}
										else
										{
											ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
										}
										ScreenManager.Instance.HideBlockingOperationUI();
									}
								}
							});
						}
					}
				}
				else if (pressedButton == PopupScript.CALLBACK_BUTTON.CLOSE)
				{
					ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
				}
			});
			if (canPrestige && !isElite)
			{
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE, prestigeCarMetaData.softCost != -1);
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.HARD_PURCHASE, prestigeCarMetaData.hardCost != -1);
			}
			else if (canPrestige && isElite)
			{
				component.ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON.OK, false);
				component.TogglePrestigeIcon(PopupScript.CALLBACK_BUTTON.OK, true);
			}
			else
			{
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.HARD_PURCHASE, true);
				component.ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON.OK, false);
			}
			component.SetupDescriptions(canPrestige && !isElite, metaData.friendlyName, Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_A", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_B", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_C", new object[] { (int)(Profile.Instance.Recipe.CarClass + 1) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_D", new object[] { (int)(Profile.Instance.Recipe.CarClass + 1) }), "ID_UI_PRESTIGE_DESCRIPTION_E");
		}
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x0008F458 File Offset: 0x0008D658
	private void PurchasePrestigeUpgrade(int softPaid, int hardPaid, int xp)
	{
		NGUITools.SetActive(this._prestigeButton, false);
		Profile.Instance.Recipe.ResetAllEngineUpgrades();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		int newCarClass = (int)(Profile.Instance.Recipe.CarClass + 1);
		this._carEngineUpgrade.PrestigeUpgradeCar(carMetaData.prestigeUpgradeList[newCarClass], (CarClass.CAR_CLASS)newCarClass, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this.ResetUpgradedPIs();
			if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && TournamentManager.Instance.Latest.isTestTrackEvent)
			{
				TournamentCarUseTracker.Instance.SetCarProgress(Profile.Instance.ActiveCarId, 0);
			}
			Hashtable hashtable = new Hashtable();
			hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
			hashtable["class"] = newCarClass;
			hashtable["soft"] = softPaid;
			hashtable["hard"] = hardPaid;
			hashtable["isElite"] = Profile.Instance.Recipe.IsCurrentlyElite();
			hashtable["xp"] = xp;
			hashtable["totalXp"] = Profile.Instance.XP;
			hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
			Telemetry.Event("custom/prestige_purchased", 1, hashtable);
		}));
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x0008F504 File Offset: 0x0008D704
	private void DoPurchaseWithSoftCurrency()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num);
		int num2 = Economy.CalculateXPForSoftSpent(softCurrency, true);
		base.StartCoroutine(Profile.Instance.DebitSoftCurrency(softCurrency, upgradeAttributes._description, num2, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				this._audioEmitter.Play(this._purchaseSoft);
				if (this._currentUpgradeIndex >= Tuning.Instance.UpgradeDeliveryStartIndex)
				{
					upgradeAttributes._deliveryTime = Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex);
				}
				if (upgradeAttributes._deliveryTime > 0)
				{
					ScreenManager.Instance.OpenPopup("DeliveryTimeUI", true);
					if (upgradeAttributes.StartDeliveryTime == 0)
					{
						upgradeAttributes.StartDeliveryTime = global::EB.Time.Now;
					}
					GameObject objectExactMatch = Util.GetObjectExactMatch(this.transform.parent.gameObject, "DeliveryTimeUI");
					DeliveryTimeUI deliveryTimeUI = Util.FindComponent<DeliveryTimeUI>(objectExactMatch);
					deliveryTimeUI.upgradeAttributes = upgradeAttributes;
					deliveryTimeUI._itemIndex = this._currentUpgradeIndex;
					deliveryTimeUI._SelectedCategory = this._currentSelectedCategory;
					deliveryTimeUI.isWaitingCallback = SafeAction.Wrap<bool>(this, delegate(bool waiting)
					{
						this.RefreshScreen(this._currentSelectedCategory, !waiting, true);
						this.TransactionInProgress = false;
					});
				}
				else
				{
					this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool waiting)
					{
						this.RefreshScreen(this._currentSelectedCategory, true, true);
						this.TransactionInProgress = false;
					}));
				}
				this.PurchaseTelemetry(upgradeAttributes, true, false, false);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this.TransactionInProgress = false;
			}
		})));
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x0008F5C8 File Offset: 0x0008D7C8
	private void DoPurchaseWithToken()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		Hub.Instance.InventoryManager.UseItem("pu", 1);
		UserGuideManager.Instance.ResetDisplayedGuideList();
		this._audioEmitter.Play(this._purchaseHard);
		this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this.TransactionInProgress = false;
			this.PurchaseTelemetry(upgradeAttributes, false, false, true);
		}));
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x0008F65C File Offset: 0x0008D85C
	private void PurchaseTelemetry(CarEngineUpgrade.UpgradeAttributes upgradeData, bool softPaid, bool hardPaid, bool gachaTokenPaid)
	{
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["class"] = Profile.Instance.Recipe.CarClass;
		hashtable["type"] = this._currentSelectedCategory;
		hashtable["index"] = this._currentUpgradeIndex;
		hashtable["soft"] = ((!softPaid) ? 0 : Mathf.RoundToInt((float)upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num)));
		hashtable["hard"] = ((!hardPaid) ? 0 : Mathf.RoundToInt((float)upgradeData.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num)));
		hashtable["gacha"] = ((!gachaTokenPaid) ? 0 : 1);
		hashtable["delivery"] = ((!softPaid) ? 0 : upgradeData._deliveryTime);
		hashtable["eliteCostMultiplier"] = num;
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		int num2 = 0;
		if (softPaid)
		{
			num2 += Economy.CalculateXPForSoftSpent(upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num), true);
		}
		if (hardPaid)
		{
			num2 += Economy.CalculateXPForEngineUpgradeHardSpent(upgradeData, this._currentUpgradeIndex, true);
		}
		hashtable["xp"] = num2;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/pu_purchased", 1, hashtable);
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x0008F884 File Offset: 0x0008DA84
	private void OnPurchaseWithHardCurrency()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationPerformance(this._currentSelectedCategory, "ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithHardCurrency();
			}
		}));
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x0008F8DC File Offset: 0x0008DADC
	private void DoPurchaseWithHardCurrency()
	{
		ScreenManager.Instance.EnableQueue = false;
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num);
		int num2 = Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes, this._currentUpgradeIndex, true);
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		int num3 = Profile.Instance.Recipe._engineUpgradeList[(int)this._currentSelectedCategory];
		int num4 = this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory);
		int num5 = num3 + 1;
		if (num5 >= num4)
		{
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", null);
			this.TransactionInProgress = false;
			ScreenManager.Instance.EnableQueue = true;
			return;
		}
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"Profile says ",
			Profile.Instance.HardCurrency,
			", cost is ",
			hardCurrency
		}), new object[0]);
		if (Profile.Instance.HardCurrency >= hardCurrency)
		{
			global::EB.Debug.Log("We have enough money", new object[0]);
			CarManager.Instance.PartUpgrade(car, (int)this._currentSelectedCategory, num5, hardCurrency, upgradeAttributes._description, num2, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE, true, null);
					global::ObjectivesManager.Instance.Report();
					this.RefreshScreen(this._currentSelectedCategory, true, true);
					UserGuideManager.Instance.ResetDisplayedGuideList();
					this._audioEmitter.Play(this._purchaseHard);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				this.ResetUpgradedPIs();
				this.UpdatePI();
				ScreenManager.Instance.EnableQueue = true;
				this.TransactionInProgress = false;
				this.PurchaseTelemetry(upgradeAttributes, false, true, false);
			}));
		}
		else
		{
			global::EB.Debug.Log("NSF", new object[0]);
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			this.TransactionInProgress = false;
			ScreenManager.Instance.EnableQueue = true;
		}
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x0008FAD4 File Offset: 0x0008DCD4
	private void OnDeliverNow()
	{
		int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[(int)this._currentSelectedCategory]);
		int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, num);
		if (num > 1)
		{
			this.TransactionInProgress = true;
			global::WalletListener.Instance.Debit(deliveryCost, "upgradetime", -1, SafeAction.Wrap<bool>(this, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable["type"] = this._currentSelectedCategory;
					hashtable["index"] = this._currentUpgradeIndex;
					hashtable["hard"] = deliveryCost;
					hashtable["remaining"] = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[(int)this._currentSelectedCategory]);
					hashtable["xp"] = Economy.CalculateXPForHardSpent(deliveryCost, true);
					hashtable["totalXp"] = Profile.Instance.XP;
					hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
					Telemetry.Event("custom/deliver", 1, hashtable);
					CarDB.Recipe recipe = Profile.Instance.Recipe;
					recipe._upgradeTimesList[(int)this._currentSelectedCategory] = global::EB.Time.Now;
					recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
					{
						this.ResetUpgradedPIs();
						this.RefreshScreen(this._currentSelectedCategory, true, true);
						this.TransactionInProgress = false;
					}));
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					this.TransactionInProgress = false;
				}
			})));
		}
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x0008FB6C File Offset: 0x0008DD6C
	private void OnPurchaseForFree()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._freeButton, false);
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			this._tutorialFreeUpgradePurchased = true;
		}
		this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFreeUpgrade", typeof(SequenceEvent_GameEvent));
		}));
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x0008FBCC File Offset: 0x0008DDCC
	private void OnNextClicked()
	{
		if (this._onNext != null)
		{
			this._onNext();
		}
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x0008FBE4 File Offset: 0x0008DDE4
	private void OnRedeemToken()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this.TogglePurchaseButtons(true);
		}));
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x0008FC18 File Offset: 0x0008DE18
	private void ToggleUpgradeIsWaitingDelivery(bool isBeingDelivering)
	{
		this.TogglePurchaseButtons(!isBeingDelivering);
		this._deliveryTime.SetActive(isBeingDelivering);
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x0008FC30 File Offset: 0x0008DE30
	private void Update()
	{
		if (this._UpdateDeliveryTime)
		{
			int currentSelectedCategory = (int)this._currentSelectedCategory;
			if (Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory] != 0)
			{
				this._UpdateDeliveryTime = false;
				base.StartCoroutine(this.DeliveryTimeUpdate());
				int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory]);
				if (num < 0)
				{
					num = 0;
				}
				UIUtils.SetLabelContents(this._deliveryTimeLabel.gameObject, Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(num, true) }));
				this.UpdateDeliverNowCost(num);
			}
		}
		if (PerformanceUpgradeUI.IsFromRaceComplete && ScreenManager.Instance.GetActivePopup() == null && this._isAnimatingInComplete && FastGamepad.ActivateButtonPressed())
		{
			this.OnNextClicked();
		}
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x0008FD0C File Offset: 0x0008DF0C
	private IEnumerator DeliveryTimeUpdate()
	{
		yield return new WaitForEndOfFrame();
		this._UpdateDeliveryTime = true;
		yield break;
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x0008FD28 File Offset: 0x0008DF28
	private void OnOpenLevelUpUI()
	{
		NGUITools.SetActive(this._fadePanel, false);
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x0008FD38 File Offset: 0x0008DF38
	private void OnCloseLevelUpUI()
	{
		NGUITools.SetActive(this._fadePanel, true);
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x0008FD48 File Offset: 0x0008DF48
	public void UpgradeCar(CarDB.ENGINE_UPGRADE_CATEGORY _currentSelectedCategory, global::EB.Action<bool> cb)
	{
		global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE, true, null);
		global::ObjectivesManager.Instance.Report();
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)_currentSelectedCategory];
		int num2 = this._carEngineUpgrade.TotalUpgrades(_currentSelectedCategory);
		int num3 = num + 1;
		if (num3 >= num2)
		{
			cb(false);
			return;
		}
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		recipe.SetUpgrade(_currentSelectedCategory, num3);
		AchievementManager.AddPurchasedEngineUpgrade();
		this._carEngineUpgrade.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		recipe._upgradeTimesList[(int)_currentSelectedCategory] = 0;
		Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this._audioEmitter.Play(this._equipUpgrade);
			this.ResetUpgradedPIs();
			this.UpdatePI();
			if (cb != null)
			{
				cb(success);
			}
		}));
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x0008FE14 File Offset: 0x0008E014
	private void OnRecipeChange()
	{
		this.ResetUpgradedPIs();
		this.RefreshScreen(this._currentSelectedCategory, true, true);
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x0008FE2C File Offset: 0x0008E02C
	private bool CanShowPrestigeButton()
	{
		if (this._carEngineUpgrade == null)
		{
			return false;
		}
		if (Profile.Instance.Recipe.CarClass == (CarClass.CAR_CLASS)(Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1))
		{
			return false;
		}
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		if (carMetaData.isUsed && !Tuning.Instance.EnableUsedCarPrestige)
		{
			return false;
		}
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		return Profile.Instance.Recipe._engineUpgradeList[(int)this._currentSelectedCategory] >= this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory) - 1;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x0008FEF0 File Offset: 0x0008E0F0
	private bool CanPrestige(CarDB.CarMetaData carMD = null)
	{
		if (this._carEngineUpgrade == null)
		{
			return false;
		}
		if (Profile.Instance.Recipe.CarClass == (CarClass.CAR_CLASS)(Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1))
		{
			return false;
		}
		if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass + 1))
		{
			return false;
		}
		if (!this.FullyUpgraded())
		{
			return false;
		}
		if (Profile.Instance.Recipe.IsCurrentlyElite() && !Profile.Instance.Recipe.EliteLicenseComplete())
		{
			return false;
		}
		if (carMD == null)
		{
			carMD = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		}
		return !carMD.isUsed || Tuning.Instance.EnableUsedCarPrestige;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x0008FFD0 File Offset: 0x0008E1D0
	private bool FullyUpgraded()
	{
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] < this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x00090070 File Offset: 0x0008E270
	private void OnTournamentXPScore(int score)
	{
		base.StartCoroutine(this.AnimateTournamentXp(score));
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x00090080 File Offset: 0x0008E280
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

	// Token: 0x06001604 RID: 5636 RVA: 0x000900AC File Offset: 0x0008E2AC
	private void UpdatePI()
	{
		if (this._upgradedPIs[(int)this._currentSelectedCategory] == 0)
		{
			this.CalculateUpgradedPI(this._currentSelectedCategory);
		}
		int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		if (!this.CanUpgradeCategory(this._currentSelectedCategory))
		{
			NGUITools.SetActive(this._upgradePI, false);
			NGUITools.SetActive(this._noUpgradePI, true);
			NGUITools.SetActive(this._currentPI, true);
			UIUtils.SetLabelContents(this._currentPI, "LabelCurrentPI", pifromRecipe);
		}
		else
		{
			NGUITools.SetActive(this._upgradePI, true);
			NGUITools.SetActive(this._noUpgradePI, false);
			NGUITools.SetActive(this._currentPI, false);
			UIUtils.SetLabelContents(this._upgradePI, "LabelCurrentPI", pifromRecipe);
			UIUtils.SetLabelContents(this._upgradePI, "LabelUpdatedPI", this._upgradedPIs[(int)this._currentSelectedCategory]);
		}
		string currentStoryRace = Profile.Instance.GetCurrentStoryRace();
		if (string.IsNullOrEmpty(currentStoryRace) || Profile.Instance.GetHighestUnlockedClass() != MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass))
		{
			NGUITools.SetActive(this._missionPI, false);
			NGUITools.SetActive(this._noMissionPI, true);
		}
		else
		{
			NGUITools.SetActive(this._missionPI, true);
			NGUITools.SetActive(this._noMissionPI, false);
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(currentStoryRace);
			if (raceDB != null)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._specBox, "LabelMissionPI");
				if (objectExactMatch != null)
				{
					UILabel component = objectExactMatch.GetComponent<UILabel>();
					if (component != null)
					{
						component.text = Localizer.FormatNumber((float)raceDB.GetRequiredPI(), true);
						Color color = this.MissionReqMetColor;
						if (pifromRecipe < raceDB.GetRequiredPI())
						{
							color = this.MissionReqNotMetColor;
						}
						component.color = color;
						UIUtils.SetWidgetColor(this._specBox, "SpriteMissionPI", color);
					}
				}
			}
		}
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x0009029C File Offset: 0x0008E49C
	private void ResetUpgradedPIs()
	{
		for (int i = 0; i < this._upgradedPIs.Count; i++)
		{
			this._upgradedPIs[i] = 0;
		}
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x000902D4 File Offset: 0x0008E4D4
	private void CalculateUpgradedPI(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCat)
	{
		if (this.CanUpgradeCategory(upgradeCat))
		{
			int num = Profile.Instance.Recipe._engineUpgradeList[(int)upgradeCat];
			int num2 = num + 1;
			CarDB.Recipe recipe = Profile.Instance.Recipe.Clone();
			recipe.SetUpgrade(upgradeCat, num2);
			this._upgradedPIs[(int)upgradeCat] = CarStatsDisplayHelper.Instance.GetPIAfterUpgrade(recipe);
		}
		else
		{
			this._upgradedPIs[(int)upgradeCat] = -1;
		}
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x00090344 File Offset: 0x0008E544
	private bool CanUpgradeCategory(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCat)
	{
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)upgradeCat];
		int num2 = this._carEngineUpgrade.TotalUpgrades(upgradeCat);
		return num < num2 - 1;
	}

	// Token: 0x040015B9 RID: 5561
	[HideInInspector]
	public static bool IsFromRaceComplete;

	// Token: 0x040015BA RID: 5562
	public GameObject _scrollListItem;

	// Token: 0x040015BB RID: 5563
	public GameObject _animBGPrefab;

	// Token: 0x040015BC RID: 5564
	public UILabel _titleLbl;

	// Token: 0x040015BD RID: 5565
	public UILabel _descriptionLbl;

	// Token: 0x040015BE RID: 5566
	public UILabel _softCurrencyLbl;

	// Token: 0x040015BF RID: 5567
	public UILabel _hardCurrencyLbl;

	// Token: 0x040015C0 RID: 5568
	public UILabel _upgradeLevelLbl;

	// Token: 0x040015C1 RID: 5569
	public UILabel _upgradeLevelLblCurrent;

	// Token: 0x040015C2 RID: 5570
	public UISprite _perfUpgradeSpr;

	// Token: 0x040015C3 RID: 5571
	public UILabel _softXPRewardLbl;

	// Token: 0x040015C4 RID: 5572
	public UILabel _hardXPRewardLbl;

	// Token: 0x040015C5 RID: 5573
	public UILabel _softDeliveryLbl;

	// Token: 0x040015C6 RID: 5574
	public UILabel _hardDeliveryLbl;

	// Token: 0x040015C7 RID: 5575
	public UILabel _deliverNowXPRewardLbl;

	// Token: 0x040015C8 RID: 5576
	private Color _greenColor;

	// Token: 0x040015C9 RID: 5577
	private Color _redColor;

	// Token: 0x040015CA RID: 5578
	public GameObject _deliveryTime;

	// Token: 0x040015CB RID: 5579
	public AudioEvent _purchaseSoft;

	// Token: 0x040015CC RID: 5580
	public AudioEvent _purchaseHard;

	// Token: 0x040015CD RID: 5581
	public AudioEvent _equipUpgrade;

	// Token: 0x040015CE RID: 5582
	public float tournamentXpHoldTime = 1f;

	// Token: 0x040015CF RID: 5583
	private ScrollListPanel _scrollBar;

	// Token: 0x040015D0 RID: 5584
	private CarEngineUpgrade _carEngineUpgrade;

	// Token: 0x040015D1 RID: 5585
	private CarDB.ENGINE_UPGRADE_CATEGORY _currentSelectedCategory;

	// Token: 0x040015D2 RID: 5586
	private int _currentUpgradeIndex;

	// Token: 0x040015D3 RID: 5587
	public CarClass.CAR_CLASS _currentCarClass;

	// Token: 0x040015D4 RID: 5588
	private bool _ignoreAnimCallbacks;

	// Token: 0x040015D5 RID: 5589
	private List<ScrollListItemPerformanceUpgrade> _scrollItemList = new List<ScrollListItemPerformanceUpgrade>();

	// Token: 0x040015D6 RID: 5590
	private UITexture _thumbnail;

	// Token: 0x040015D7 RID: 5591
	private AudioEmitter _audioEmitter;

	// Token: 0x040015D8 RID: 5592
	private UILabel _deliveryTimeLabel;

	// Token: 0x040015D9 RID: 5593
	private GameObject _animBG;

	// Token: 0x040015DA RID: 5594
	private GameObject _staticBG;

	// Token: 0x040015DB RID: 5595
	private GameObject _topInfo;

	// Token: 0x040015DC RID: 5596
	private GameObject _iconBox;

	// Token: 0x040015DD RID: 5597
	private GameObject _upgradeLevel;

	// Token: 0x040015DE RID: 5598
	private GameObject _specBox;

	// Token: 0x040015DF RID: 5599
	private GameObject _missionPI;

	// Token: 0x040015E0 RID: 5600
	private GameObject _noMissionPI;

	// Token: 0x040015E1 RID: 5601
	private GameObject _upgradePI;

	// Token: 0x040015E2 RID: 5602
	private GameObject _noUpgradePI;

	// Token: 0x040015E3 RID: 5603
	private GameObject _currentPI;

	// Token: 0x040015E4 RID: 5604
	private GameObject _softCurrencyButton;

	// Token: 0x040015E5 RID: 5605
	private GameObject _hardCurrencyButton;

	// Token: 0x040015E6 RID: 5606
	private GameObject _hardSaleBanner;

	// Token: 0x040015E7 RID: 5607
	private GameObject _softSaleBanner;

	// Token: 0x040015E8 RID: 5608
	private GameObject _prestigeButton;

	// Token: 0x040015E9 RID: 5609
	private GameObject _freeButton;

	// Token: 0x040015EA RID: 5610
	private GameObject _gachaButton;

	// Token: 0x040015EB RID: 5611
	private GameObject _scrollBarBG;

	// Token: 0x040015EC RID: 5612
	private GameObject _fadePanel;

	// Token: 0x040015ED RID: 5613
	private GameObject _nextButton;

	// Token: 0x040015EE RID: 5614
	private UITexture _gachaTexture;

	// Token: 0x040015EF RID: 5615
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x040015F0 RID: 5616
	private bool _isAnimatingInComplete;

	// Token: 0x040015F1 RID: 5617
	private bool _UpdateDeliveryTime = true;

	// Token: 0x040015F2 RID: 5618
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	// Token: 0x040015F3 RID: 5619
	private List<AnimatePosition> _positionAnimations = new List<AnimatePosition>();

	// Token: 0x040015F4 RID: 5620
	public UILabel deliveryTimeLabel;

	// Token: 0x040015F5 RID: 5621
	private GameObject _lockPanel;

	// Token: 0x040015F6 RID: 5622
	private UIPanel _purchasePanel;

	// Token: 0x040015F7 RID: 5623
	private int _currentlyLockedCategory;

	// Token: 0x040015F8 RID: 5624
	public Color MissionReqMetColor;

	// Token: 0x040015F9 RID: 5625
	public Color MissionReqNotMetColor;

	// Token: 0x040015FA RID: 5626
	private GameObject _tournamentXp;

	// Token: 0x040015FB RID: 5627
	public float _fadeTimeWhenLocked = 0.5f;

	// Token: 0x040015FC RID: 5628
	public bool _scaleGlowOnAnimation;

	// Token: 0x040015FD RID: 5629
	internal CarDB.ENGINE_UPGRADE_CATEGORY PartDelivered;

	// Token: 0x040015FE RID: 5630
	private bool _tutorialFreeUpgradePurchased;

	// Token: 0x040015FF RID: 5631
	private global::EB.Action _onNext;

	// Token: 0x04001600 RID: 5632
	private List<int> _upgradedPIs = new List<int>();

	// Token: 0x04001601 RID: 5633
	private bool _transactionInProgress;

	// Token: 0x020002E1 RID: 737
	public enum PERFORMANCE_BAR_TYPE
	{
		// Token: 0x04001604 RID: 5636
		GRIP,
		// Token: 0x04001605 RID: 5637
		POWER,
		// Token: 0x04001606 RID: 5638
		WEIGHT,
		// Token: 0x04001607 RID: 5639
		GEARBOX,
		// Token: 0x04001608 RID: 5640
		SUSPENSION
	}

	// Token: 0x020002E2 RID: 738
	private struct ProgressBarItem
	{
		// Token: 0x04001609 RID: 5641
		public UILabel _differenceLbl;

		// Token: 0x0400160A RID: 5642
		public UILabel _value;

		// Token: 0x0400160B RID: 5643
		public ProgressBar _progressBar;

		// Token: 0x0400160C RID: 5644
		public GameObject _difference_spr;
	}
}
