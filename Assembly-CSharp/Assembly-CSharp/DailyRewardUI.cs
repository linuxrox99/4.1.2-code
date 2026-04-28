using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200027B RID: 635
public class DailyRewardUI : PopupScript
{
	// Token: 0x06001144 RID: 4420 RVA: 0x0006776C File Offset: 0x0006596C
	private void Awake()
	{
		this._rewardGameObjectList = Util.GetObjectExactMatch(base.gameObject, "RewardItemList");
		this._infoPanel = Util.GetObjectExactMatch(base.gameObject, "InfoPopup");
		this._collectPanel = Util.GetObjectExactMatch(base.gameObject, "CollectPopup");
		this._rewardDataList = DailyRewardManager.Instance.GetRewards();
		this.OnCloseCallback = new global::EB.Action<DailyRewardUI.REWARDS_CLOSE_ACTION>(DailyRewardManager.Instance.OnCloseUI);
		this._rewardedCar = CarDB.GetCarMetaData("car_attribute_" + DailyRewardManager.Instance.ChasePrizeName);
		this._carTexture = Util.GetObjectExactMatch(base.gameObject, "PrizeTexture").GetComponent<UITexture>();
		this._titleLabel = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		this._topDescLabel = Util.GetObjectExactMatch(base.gameObject, "desc").GetComponent<UILabel>();
		this._bottomDescLabel = Util.GetObjectExactMatch(base.gameObject, "bottom_desc").GetComponent<UILabel>();
		this._carPrizeLabel = Util.GetObjectExactMatch(base.gameObject, "Title").GetComponent<UILabel>();
		this._btnLabel = Util.GetObjectExactMatch(base.gameObject, "LabelBtnOk").GetComponent<UILabel>();
		this.audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		NGUITools.SetActive(this._infoPanel, false);
		NGUITools.SetActive(this._collectPanel, false);
		this._piIcon = Util.GetObjectExactMatch(base.gameObject, "PI_Icon").GetComponent<UISprite>();
		this._piLabel = Util.GetObjectExactMatch(base.gameObject, "PI_Label").GetComponent<UILabel>();
		this._titleLabel.text = Localizer.Format("ID_UI_DAILY_REWARD_TITLE", new object[] { DailyRewardManager.Instance.LoginCount });
		int nextRewardDay = DailyRewardManager.Instance.GetNextRewardDay();
		if (nextRewardDay > 0)
		{
			this._bottomDescLabel.text = Localizer.Format("ID_UI_DAILY_REWARD_BOTTOM_DESCRIPTION", new object[] { nextRewardDay });
		}
		else
		{
			this._bottomDescLabel.text = string.Empty;
		}
		int num = DailyRewardManager.Instance.ChasePrizePosition + DailyRewardManager.Instance.LoginOffset;
		this._topDescLabel.text = Localizer.Format("ID_UI_DAILY_REWARD_TOP_DESCRIPTION", new object[] { num - DailyRewardManager.Instance.LoginCount });
		if (this._rewardedCar != null)
		{
			this.ShowCarChasePrize();
		}
		else
		{
			this.ShowNonCarChasePrize();
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x000679DC File Offset: 0x00065BDC
	private void Start()
	{
		this.SetupItemList();
		this.SetupListPosition();
		if (NGUIMath.CalculateRelativeWidgetBounds(this._carPrizeLabel.gameObject.transform).size.x > 16f)
		{
			this._carPrizeLabel.gameObject.transform.localScale = new Vector3(28f, 28f, 1f);
		}
		base.StartCoroutine("RepositionAroundChasePrize");
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x00067A5C File Offset: 0x00065C5C
	private void SetupItemList()
	{
		int num = Mathf.Max(0, DailyRewardManager.Instance.CurrentPosition - 3);
		int num2 = Mathf.Min(this._rewardDataList.Count, DailyRewardManager.Instance.CurrentPosition + 5);
		this._totalShowingTiles = num2 - num;
		this._currentPositionInList = this._rewardDataList.Count - 1;
		for (int i = num; i < num2; i++)
		{
			int num3 = Mathf.Abs(i - DailyRewardManager.Instance.CurrentPosition);
			int num4 = ((num3 >= this.AlphasForNonSelectedItems.Length) ? 0 : this.AlphasForNonSelectedItems[num3]);
			DailyRewardManager.LoginReward loginReward = this._rewardDataList[i];
			if (loginReward.State == DailyRewardManager.RewardState.COLLECTABLE)
			{
				this._btnLabel.text = "ID_UI_ONLINE_COLLECT";
				this._isCollectable = true;
			}
			if (loginReward.State == DailyRewardManager.RewardState.COLLECTABLE || loginReward.State == DailyRewardManager.RewardState.NEXT)
			{
				this._currentPositionInList = i - num;
			}
			GameObject gameObject = NGUITools.AddChild(this._rewardGameObjectList, this.RewardItemPrefab);
			this._gridObjects.Add(gameObject);
			DailyRewardItem component = gameObject.GetComponent<DailyRewardItem>();
			component.SetupItem(loginReward, num4);
			component.OnClickForInfo = new global::EB.Action<DailyRewardManager.LoginReward>(this.ShowInfo);
			if (loginReward.State == DailyRewardManager.RewardState.COLLECTABLE)
			{
				this._collectItem = gameObject;
			}
			GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Border");
			if (loginReward.RewardItem.Type != "car")
			{
				this._normalPrizeWidth = objectExactMatch.transform.localScale.x;
			}
			else
			{
				this._carPrizeWidth = objectExactMatch.transform.localScale.x;
			}
		}
		this._rewardGameObjectList.GetComponent<UIGrid>().Reposition();
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x00067C2C File Offset: 0x00065E2C
	private void SetupListPosition()
	{
		int num = Mathf.Max(0, this._currentPositionInList - 2);
		num = Mathf.Min(num, this._totalShowingTiles - 2);
		float cellWidth = this._rewardGameObjectList.GetComponent<UIGrid>().cellWidth;
		this._rewardGameObjectList.transform.localPosition = new Vector3(this._listTransformXLimit - cellWidth * (float)num, this._rewardGameObjectList.transform.localPosition.y, this._rewardGameObjectList.transform.localPosition.z);
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x00067CB8 File Offset: 0x00065EB8
	private IEnumerator RepositionAroundChasePrize()
	{
		UIGrid rewardGrid = this._rewardGameObjectList.GetComponent<UIGrid>();
		rewardGrid.Reposition();
		while (rewardGrid.repositionNow)
		{
			yield return null;
		}
		bool previousItemWasCar = false;
		for (int i = 0; i < this._gridObjects.Count; i++)
		{
			DailyRewardItem rewardItem = this._gridObjects[i].GetComponent<DailyRewardItem>();
			if (rewardItem.RewardData != null && rewardItem.RewardData.RewardItem.Type == "car")
			{
				this._gridObjects[i].transform.localPosition = new Vector3(this._gridObjects[i].transform.localPosition.x + (this._carPrizeWidth - this._normalPrizeWidth) / 2f, 0f, 0f);
				previousItemWasCar = true;
			}
			else if (previousItemWasCar)
			{
				this._gridObjects[i].transform.localPosition = new Vector3(this._gridObjects[i].transform.localPosition.x + (this._carPrizeWidth - this._normalPrizeWidth), 0f, 0f);
			}
		}
		yield break;
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x00067CD4 File Offset: 0x00065ED4
	private void ShowInfo(DailyRewardManager.LoginReward rewardItem)
	{
		if (!this._showingCollect)
		{
			UILabel component = Util.GetObjectExactMatch(this._infoPanel, "InfoDescription").GetComponent<UILabel>();
			UILabel component2 = Util.GetObjectExactMatch(this._infoPanel, "InfoTitle").GetComponent<UILabel>();
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._infoPanel, "InfoRewardContainer");
			NGUITools.SetActive(this._infoPanel, true);
			GameObject gameObject = NGUITools.AddChild(objectExactMatch, this.RewardItemPrefab);
			gameObject.GetComponent<DailyRewardItem>().SetupItem(rewardItem, 255);
			NGUITools.SetActive(Util.GetObjectExactMatch(gameObject, "DaysLabel"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(gameObject, "CollectedLabel"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(gameObject, "CompleteFlag"), false);
			component2.text = rewardItem.RewardName;
			component.text = rewardItem.RewardDescription;
		}
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x00067DA0 File Offset: 0x00065FA0
	private void ShowCarChasePrize()
	{
		if (this._rewardedCar != null)
		{
			this._carPrizeLabel.text = Localizer.Format("ID_UI_DAILY_REWARD_CAR_PRIZE", new object[] { this._rewardedCar.friendlyName });
		}
		else
		{
			this._carPrizeLabel.text = string.Empty;
		}
		if (this._rewardedCar != null)
		{
			this._piIcon.color = Tuning.Instance.TierColors[this._rewardedCar.carClass];
			this._piLabel.color = Tuning.Instance.TierColors[this._rewardedCar.carClass];
			CarDB.Recipe recipe = CarDB.GetRecipe(this._rewardedCar);
			this._piLabel.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe).ToString();
		}
		this._chasePrizeTextureName = this.GetCarThumbnail();
		TexturePoolManager.Instance.LoadTexture(this._chasePrizeTextureName, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._carTexture.mainTexture = t;
			}
		}));
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x00067EB0 File Offset: 0x000660B0
	private void ShowNonCarChasePrize()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "PrizeTexture");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "PrizeBox");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch2, "Border");
		if (this._rewardDataList.Count > 0)
		{
			DailyRewardManager.LoginReward loginReward = this._rewardDataList[this._rewardDataList.Count - 1];
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "PI_BG"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "PI_Icon"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "PI_Label"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "PrizeBG"), true);
			objectExactMatch2.transform.localPosition = new Vector3(-190f, objectExactMatch2.transform.localPosition.y, base.transform.localPosition.z);
			string text = Localizer.Format("ID_UI_DAILY_REWARD_CAR_PRIZE", new object[] { loginReward.RewardName });
			this._carPrizeLabel.text = text.ToUpper();
			objectExactMatch.transform.localScale = this._nonCarChasePrizeSize;
			objectExactMatch3.transform.localScale = new Vector3(this._nonCarChasePrizeSize.x + this._chasePrizeBorderWidth, this._nonCarChasePrizeSize.y + this._chasePrizeBorderWidth, 1f);
			this._chasePrizeTextureName = loginReward.RewardTextureName;
			TexturePoolManager.Instance.LoadTexture(this._chasePrizeTextureName, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
			{
				if (t != null)
				{
					this._carTexture.mainTexture = t;
				}
			}));
		}
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x00068050 File Offset: 0x00066250
	private void OnHidePopup()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._infoPanel, "InfoRewardContainer");
		foreach (object obj in objectExactMatch.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		NGUITools.SetActive(this._infoPanel, false);
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x000680E0 File Offset: 0x000662E0
	private void OnHideCollect()
	{
		this._showingCollect = false;
		this._collectItem.GetComponent<DailyRewardItem>().SetAsCollected();
		Vector3 from = this._collectItem.GetComponent<TweenPosition>().from;
		this._collectItem.transform.localPosition = new Vector3(from.x, from.y, 0f);
		Util.GetObjectExactMatch(this._collectItem, "Container").transform.localPosition = Vector3.zero;
		NGUITools.SetActive(Util.GetObjectExactMatch(this._collectItem, "DaysLabel"), true);
		NGUITools.SetActive(this._collectPanel, false);
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x00068180 File Offset: 0x00066380
	private IEnumerator ShowCollectAnimation()
	{
		this._showingCollect = true;
		DailyRewardManager.LoginReward reward = this._collectItem.GetComponent<DailyRewardItem>().RewardData;
		NGUITools.SetActive(this._collectPanel, true);
		ParticleSystem particles = Util.GetObjectExactMatch(this._collectPanel, "fx_p_reward").GetComponent<ParticleSystem>();
		GameObject blocker = Util.GetObjectExactMatch(this._collectPanel, "Blocker");
		GameObject flare = Util.GetObjectExactMatch(this._collectPanel, "Flare");
		GameObject continueButton = Util.GetObjectExactMatch(this._collectPanel, "Continue_btn");
		GameObject collectDesc = Util.GetObjectExactMatch(this._collectPanel, "CollectDescription");
		TweenAlpha blockerTA = blocker.GetComponent<TweenAlpha>();
		TweenAlpha headerTA = Util.GetObjectExactMatch(this._collectPanel, "CollectHeader").GetComponent<TweenAlpha>();
		TweenAlpha descTA = collectDesc.GetComponent<TweenAlpha>();
		blockerTA.enabled = true;
		string rewardName = ((!reward.RewardName.Contains("ID_")) ? reward.RewardName : Localizer.GetString(reward.RewardName));
		collectDesc.GetComponent<UILabel>().text = rewardName.ToUpper();
		this._collectItem.GetComponent<DailyRewardItem>().AnimateToCenter();
		yield return new WaitForSeconds(1.3f);
		NGUITools.SetActive(particles.gameObject, true);
		particles.Play();
		this.PlayRewardAudio();
		yield return new WaitForSeconds(0.75f);
		descTA.enabled = true;
		headerTA.enabled = true;
		NGUITools.SetActive(continueButton, true);
		this._btnLabel.text = "ID_UI_CONTINUE";
		this.SyncInventory();
		this._isCollectable = false;
		yield break;
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0006819C File Offset: 0x0006639C
	private void PlayRewardAudio()
	{
		if (this.audioEmitter != null && this.RewardAudioEvent != null)
		{
			this.audioEmitter.Play(this.RewardAudioEvent);
		}
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x000681E0 File Offset: 0x000663E0
	private string GetCarThumbnail()
	{
		if (this._rewardedCar == null)
		{
			return string.Empty;
		}
		return "ui_thumbnails/" + this._rewardedCar.name;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x00068214 File Offset: 0x00066414
	private void SyncInventory()
	{
		Hub.Instance.InventoryManager.Sync();
		CarManager.Instance.RefreshCars();
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0006823C File Offset: 0x0006643C
	private new void OnBackClicked()
	{
		this.OnContinue();
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x00068244 File Offset: 0x00066444
	public void OnContinue()
	{
		DailyRewardManager.Instance.UserHasSeenRewards = true;
		if (this._isCollectable)
		{
			Hub.Instance.LoginRewardsManager.ClaimPrizes();
			base.StartCoroutine("ShowCollectAnimation");
		}
		else
		{
			if (this.OnCloseCallback != null)
			{
				this.OnCloseCallback(DailyRewardUI.REWARDS_CLOSE_ACTION.NEXT);
			}
			ScreenManager.Instance.ClosePopup("DailyRewardUI");
		}
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x000682B0 File Offset: 0x000664B0
	private new void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._chasePrizeTextureName);
	}

	// Token: 0x04001110 RID: 4368
	public AudioEvent RewardAudioEvent;

	// Token: 0x04001111 RID: 4369
	public GameObject RewardItemPrefab;

	// Token: 0x04001112 RID: 4370
	public global::EB.Action<DailyRewardUI.REWARDS_CLOSE_ACTION> OnCloseCallback;

	// Token: 0x04001113 RID: 4371
	private int[] AlphasForNonSelectedItems = new int[] { 255, 80, 40, 10, 5 };

	// Token: 0x04001114 RID: 4372
	private GameObject _rewardGameObjectList;

	// Token: 0x04001115 RID: 4373
	private GameObject _infoPanel;

	// Token: 0x04001116 RID: 4374
	private GameObject _collectPanel;

	// Token: 0x04001117 RID: 4375
	private GameObject _collectItem;

	// Token: 0x04001118 RID: 4376
	private List<DailyRewardManager.LoginReward> _rewardDataList;

	// Token: 0x04001119 RID: 4377
	private CarDB.CarMetaData _rewardedCar;

	// Token: 0x0400111A RID: 4378
	private UITexture _carTexture;

	// Token: 0x0400111B RID: 4379
	private UILabel _titleLabel;

	// Token: 0x0400111C RID: 4380
	private UILabel _topDescLabel;

	// Token: 0x0400111D RID: 4381
	private UILabel _bottomDescLabel;

	// Token: 0x0400111E RID: 4382
	private UILabel _carPrizeLabel;

	// Token: 0x0400111F RID: 4383
	private UILabel _btnLabel;

	// Token: 0x04001120 RID: 4384
	private float _listTransformXLimit = -306f;

	// Token: 0x04001121 RID: 4385
	private float _normalPrizeWidth;

	// Token: 0x04001122 RID: 4386
	private float _carPrizeWidth;

	// Token: 0x04001123 RID: 4387
	private int _totalShowingTiles;

	// Token: 0x04001124 RID: 4388
	private int _currentPositionInList;

	// Token: 0x04001125 RID: 4389
	private List<GameObject> _gridObjects = new List<GameObject>();

	// Token: 0x04001126 RID: 4390
	private bool _repositioned;

	// Token: 0x04001127 RID: 4391
	private bool _isCollectable;

	// Token: 0x04001128 RID: 4392
	private bool _showingCollect;

	// Token: 0x04001129 RID: 4393
	private Vector3 _nonCarChasePrizeSize = new Vector3(112f, 112f, 1f);

	// Token: 0x0400112A RID: 4394
	private float _chasePrizeBorderWidth = 26f;

	// Token: 0x0400112B RID: 4395
	private string _chasePrizeTextureName;

	// Token: 0x0400112C RID: 4396
	private AudioEmitter audioEmitter;

	// Token: 0x0400112D RID: 4397
	private UISprite _piIcon;

	// Token: 0x0400112E RID: 4398
	private UILabel _piLabel;

	// Token: 0x0200027C RID: 636
	public enum REWARDS_CLOSE_ACTION
	{
		// Token: 0x04001130 RID: 4400
		NEXT,
		// Token: 0x04001131 RID: 4401
		COLLECT
	}
}
