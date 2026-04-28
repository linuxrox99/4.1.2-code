using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000277 RID: 631
public class DailyGoalItem : MonoBehaviour
{
	// Token: 0x06001114 RID: 4372 RVA: 0x00065990 File Offset: 0x00063B90
	public void Awake()
	{
		this._goalView = Util.GetObjectExactMatch(base.gameObject, "GoalView");
		this._carListView = Util.GetObjectExactMatch(base.gameObject, "CarListView");
		this._carList = Util.GetObjectExactMatch(this._carListView, "CarList");
		this._newGoalBaner = Util.GetObjectExactMatch(base.gameObject, "NewGoal");
		this._description = Util.GetObjectExactMatch(base.gameObject, "Description");
		this._goalName = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "GoalTitle"), "Name");
		this._manufacturerBaner = Util.GetObjectExactMatch(base.gameObject, "ManufacturerBaner");
		this._manufacturerLogo = Util.GetObjectExactMatch(this._manufacturerBaner, "iconLogo");
		this._progressLabel = Util.GetObjectExactMatch(base.gameObject, "ProgressLabel");
		this._rewardLabel = Util.GetObjectExactMatch(base.gameObject, "qtyLabel");
		this._rewardSprite = Util.GetObjectExactMatch(base.gameObject, "sprite");
		this._rewardTexture = Util.GetObjectExactMatch(base.gameObject, "texture");
		this._progressBarFG = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ProgressBar"), "BlueBar");
		this._progressBarGreen = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ProgressBar"), "GreenBar");
		this._progressBarBG = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ProgressBar"), "BG");
		this._goalCompleteText = Util.GetObjectExactMatch(base.gameObject, "GoalCompleteText");
		this._goalCompleteLabelGlow = Util.GetObjectExactMatch(base.gameObject, "GoalCompleteLabelGlow");
		this._completeFlag = Util.GetObjectExactMatch(base.gameObject, "CompleteFlag");
		this._topGlow = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
		this._bottomGlow = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
		this._completeBlocker = Util.GetObjectExactMatch(base.gameObject, "CompleteBlocker");
		this._infoButton = Util.GetObjectExactMatch(base.gameObject, "Info_btn");
		NGUITools.SetActive(this._completeBlocker, false);
		NGUITools.SetActive(this._newGoalBaner, false);
		NGUITools.SetActive(this._manufacturerBaner, false);
		NGUITools.SetActive(this._carListView, false);
		NGUITools.SetActive(this._infoButton, false);
		NGUITools.SetActive(this._goalView, true);
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x00065BF4 File Offset: 0x00063DF4
	private void Start()
	{
		if (NGUIMath.CalculateRelativeWidgetBounds(this._goalName.transform).size.y > 2f)
		{
			this._goalName.transform.localScale = new Vector3(28f, 28f, 1f);
			this._goalName.GetComponent<UILabel>().lineWidth = 195;
		}
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x00065C64 File Offset: 0x00063E64
	private void OnDestroy()
	{
		foreach (string text in this._textureNames)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x00065CD0 File Offset: 0x00063ED0
	public void Setup(global::ObjectivesManager.ObjectiveData goalData)
	{
		this._goalData = goalData;
		bool flag = goalData.Objective.IsComplete && goalData.Rewarded;
		this._goalName.GetComponent<UILabel>().text = this._goalData.Name;
		this._description.GetComponent<UILabel>().text = this._goalData.Description;
		this._goalCompleteText.GetComponent<UILabel>().text = "ID_UI_DAILY_GOALS_GOAL_COMPLETE";
		if (!flag)
		{
			int num = ((this._goalData.LastProgressShown <= this._goalData.Objective.Target) ? this._goalData.LastProgressShown : this._goalData.Objective.Target);
			this._progressLabel.GetComponent<UILabel>().text = this._progressLabelIncompleteColor + num.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
		}
		else
		{
			int num = ((this._goalData.Objective.Current <= this._goalData.Objective.Target) ? this._goalData.Objective.Current : this._goalData.Objective.Target);
			this._progressLabel.GetComponent<UILabel>().text = this._progressLabelCompleteColor + num.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
		}
		this.ShowReward();
		if (this._goalData.Objective.IsNew)
		{
			NGUITools.SetActive(this._newGoalBaner, true);
			this._goalData.Objective.IsNew = false;
		}
		else
		{
			NGUITools.SetActive(this._newGoalBaner, false);
		}
		if (this._goalData.Manufacturer != string.Empty)
		{
			NGUITools.SetActive(this._manufacturerBaner, true);
			this._manufacturerLogo.GetComponent<UISprite>().spriteName = this._goalData.GetManufacturerLogoName();
			this._manufacturerLogo.GetComponent<UISprite>().MakePixelPerfect();
			this._manufacturerLogo.transform.localScale *= 0.63f;
			NGUITools.SetActive(this._infoButton, true);
		}
		if (!flag)
		{
			this._progressBarTotalWidth = this._progressBarBG.transform.localScale.x;
			float num2 = (float)this._goalData.LastProgressShown / (float)this._goalData.Objective.Target * this._progressBarTotalWidth + ((this._goalData.LastProgressShown <= 0) ? 0f : 23f);
			this._progressBarFG.transform.localScale = new Vector3(num2, this._progressBarFG.transform.localScale.y, this._progressBarFG.transform.localScale.z);
		}
		else
		{
			NGUITools.SetActive(this._progressBarGreen, true);
			NGUITools.SetActive(this._progressBarFG, false);
			NGUITools.SetActive(this._description, false);
			NGUITools.SetActive(this._goalCompleteText, true);
			NGUITools.SetActive(this._completeFlag, true);
			NGUITools.SetActive(this._completeBlocker, true);
			this._progressBarTotalWidth = this._progressBarBG.transform.localScale.x;
			float num3 = (float)this._goalData.Objective.Current / (float)this._goalData.Objective.Target * this._progressBarTotalWidth;
			this._progressBarGreen.transform.localScale = new Vector3(num3, this._progressBarGreen.transform.localScale.y, this._progressBarGreen.transform.localScale.z);
		}
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x000660BC File Offset: 0x000642BC
	public void RunProgressBarAnimations()
	{
		if (this._goalData.LastProgressShown != this._goalData.Objective.Current)
		{
			this.AnimateProgressBar();
			this._goalData.UpdateLastProgressShown();
		}
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x000660FC File Offset: 0x000642FC
	public void RunCompleteAnimations()
	{
		if (this._goalData.Objective.IsComplete)
		{
			base.StartCoroutine("AnimateComplete");
			this._goalData.Rewarded = true;
		}
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x00066138 File Offset: 0x00064338
	public void ToggleInfoView()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._infoButton, "CloseSprite");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._infoButton, "InfoSprite");
		NGUITools.SetActive(this._goalView, !this._goalView.activeSelf);
		NGUITools.SetActive(this._carListView, !this._carListView.activeSelf);
		bool activeSelf = this._carListView.activeSelf;
		if (activeSelf)
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch, true);
			this._manufacturerBaner.transform.localPosition = new Vector3(this._manufacturerBaner.transform.localPosition.x, this._manufacturerBannerListPosition, this._manufacturerBaner.transform.localPosition.z);
			this.BuildCarList();
		}
		else
		{
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch, false);
			this._manufacturerBaner.transform.localPosition = new Vector3(this._manufacturerBaner.transform.localPosition.x, this._manufacturerBannerGoalPosition, this._manufacturerBaner.transform.localPosition.z);
		}
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x0006626C File Offset: 0x0006446C
	private void ShowReward()
	{
		if (this._goalData.Reward.IsValid)
		{
			this._rewardLabel.GetComponent<UILabel>().text = this._goalData.Reward.Quantity.ToString() + " X";
			string rewardTexture = this._goalData.RewardTexture;
			this._rewardLabel.GetComponent<UILabel>().color = this._goalData.RewardColor;
			TexturePoolManager.Instance.LoadTexture(rewardTexture, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoadComplete));
			this._textureNames.Add(rewardTexture);
		}
		else
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x0006631C File Offset: 0x0006451C
	private void BuildCarList()
	{
		if (this.CarListItemPrefab == null)
		{
			global::EB.Debug.LogError("Car List Item Prefab is null. Cannot build car list.", new object[0]);
			return;
		}
		List<CarListItem.CarListItemData> manufacturerCarList = this.GetManufacturerCarList();
		if (manufacturerCarList != null && this._carList.transform.childCount <= 0)
		{
			foreach (CarListItem.CarListItemData carListItemData in manufacturerCarList)
			{
				CarListItem component = NGUITools.AddChild(this._carList, this.CarListItemPrefab).GetComponent<CarListItem>();
				component.GetComponent<UIDragPanelContents>().draggablePanel = this._carList.transform.parent.gameObject.GetComponent<UIDraggablePanel>();
				component.SetCar(carListItemData);
			}
			this._carList.GetComponent<UIGrid>().Reposition();
		}
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x00066414 File Offset: 0x00064614
	private List<CarListItem.CarListItemData> GetManufacturerCarList()
	{
		if (this._goalData.Manufacturer != string.Empty && this._usableCars == null)
		{
			this._usableCars = new List<CarListItem.CarListItemData>();
			List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
			string text = this._goalData.Manufacturer.ToLower();
			List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>();
			for (int i = 0; i < Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length; i++)
			{
				List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass((CarClass.CAR_CLASS)i);
				for (int j = 0; j < carDataForClass.Count; j++)
				{
					list.Add(carDataForClass[j]);
				}
			}
			CarDB.CarMetaData car;
			foreach (CarDB.CarMetaData carMetaData in list)
			{
				car = carMetaData;
				if (!car.isHidden || car.isUsed)
				{
					if (car.logoSpriteName.ToLower().Contains(text) || (text == "dodge" && car.logoSpriteName.ToLower().Contains("srt")))
					{
						bool flag = ownedCars.Find((CarManager.CarRecord x) => x.recipe.Name == car.name) != null;
						CarListItem.CarListItemData carListItemData = new CarListItem.CarListItemData(car.name, car.friendlyName, flag);
						this._usableCars.Add(carListItemData);
					}
				}
			}
		}
		return this._usableCars;
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x000665EC File Offset: 0x000647EC
	private void OnGachaBoxLoadComplete(Texture2D t)
	{
		if (t != null)
		{
			NGUITools.SetActive(this._rewardSprite, false);
			NGUITools.SetActive(this._rewardTexture, true);
			this._rewardTexture.transform.localScale = new Vector3(100f, 100f, 1f);
			this._rewardTexture.transform.localPosition = new Vector3(24f, -22f, -2f);
			this._rewardTexture.GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x00066678 File Offset: 0x00064878
	private void AnimateProgressBar()
	{
		float num = (float)this._goalData.Objective.Current / (float)this._goalData.Objective.Target * this._progressBarTotalWidth + 23f;
		float num2 = (float)this._goalData.LastProgressShown / (float)this._goalData.Objective.Target * this._progressBarTotalWidth + 23f;
		float num3 = DailyGoalItem.TotalTimeFullBar * ((num - num2) / this._progressBarTotalWidth);
		if (num2 <= 0f)
		{
			num2 = 53f;
		}
		TweenScale tweenScale = this._progressBarFG.AddComponent<TweenScale>();
		tweenScale.from = new Vector3(num2, this._progressBarFG.transform.localScale.y, this._progressBarFG.transform.localScale.z);
		tweenScale.to = new Vector3(num, this._progressBarFG.transform.localScale.y, this._progressBarFG.transform.localScale.z);
		tweenScale.duration = num3;
		tweenScale.delay = 0f;
		tweenScale.enabled = true;
		tweenScale.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener obj)
		{
			if (this._goalData.Objective.IsComplete)
			{
				UILabel component = this._progressLabel.GetComponent<UILabel>();
				string progressLabelCompleteColor = this._progressLabelCompleteColor;
				int num4 = this._goalData.Objective.Current;
				component.text = progressLabelCompleteColor + num4.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
			}
			else
			{
				UILabel component2 = this._progressLabel.GetComponent<UILabel>();
				string progressLabelIncompleteColor = this._progressLabelIncompleteColor;
				int num5 = this._goalData.Objective.Current;
				component2.text = progressLabelIncompleteColor + num5.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
			}
		});
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x000667C0 File Offset: 0x000649C0
	private IEnumerator AnimateComplete()
	{
		yield return new WaitForSeconds(DailyGoalItem.TotalTimeFullBar);
		if (this._progressLabel.GetComponent<UILabel>().text.Contains(this._progressLabelIncompleteColor))
		{
			this._progressLabel.GetComponent<UILabel>().text = this._progressLabelCompleteColor + this._goalData.Objective.Target.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
		}
		Hub.Instance.InventoryManager.Sync();
		this._inventorySynced = true;
		this._progressBarTotalWidth = this._progressBarBG.transform.localScale.x;
		float currentProgressXScale = (float)this._goalData.Objective.Current / (float)this._goalData.Objective.Target * this._progressBarTotalWidth;
		this._progressBarGreen.transform.localScale = new Vector3(currentProgressXScale, this._progressBarGreen.transform.localScale.y, this._progressBarGreen.transform.localScale.z);
		NGUITools.SetActive(this._progressBarGreen, true);
		NGUITools.SetActive(this._progressBarFG, false);
		NGUITools.SetActive(this._topGlow, true);
		NGUITools.SetActive(this._bottomGlow, true);
		NGUITools.SetActive(this._goalCompleteText, true);
		NGUITools.SetActive(this._description, false);
		NGUITools.SetActive(this._goalCompleteLabelGlow, true);
		NGUITools.SetActive(this._completeFlag, true);
		base.StartCoroutine(this.AnimateGlows());
		yield return new WaitForFixedUpdate();
		for (int i = 0; i < 4; i++)
		{
			this.GlowText(this._goalCompleteText.GetComponent<UILabel>(), i == 0);
			yield return new WaitForSeconds(0.25f);
		}
		yield break;
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x000667DC File Offset: 0x000649DC
	protected void GlowText(UILabel label, bool useOriginal = false)
	{
		float num = 1.7f;
		float num2 = 1f;
		float num3 = 0f;
		float num4 = 0.8f;
		float num5 = 0.3f;
		GameObject gameObject = label.gameObject;
		GameObject bonusFX = gameObject;
		if (!useOriginal)
		{
			bonusFX = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		}
		bonusFX.name = gameObject.name + "GlowClone";
		bonusFX.transform.parent = gameObject.transform.parent;
		bonusFX.transform.localPosition = gameObject.transform.localPosition;
		bonusFX.transform.localScale = gameObject.transform.localScale;
		bonusFX.transform.localRotation = gameObject.transform.localRotation;
		UITweener[] components = bonusFX.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = bonusFX.AddComponent<TweenScale>();
		tweenScale.from = bonusFX.transform.localScale * num;
		tweenScale.to = bonusFX.transform.localScale * num2;
		tweenScale.duration = num5;
		tweenScale.enabled = true;
		tweenScale.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener obj)
		{
			if (!useOriginal)
			{
				global::UnityEngine.Object.Destroy(bonusFX);
			}
		});
		TweenAlpha tweenAlpha = bonusFX.AddComponent<TweenAlpha>();
		tweenAlpha.from = num3;
		tweenAlpha.to = num4;
		tweenAlpha.duration = num5;
		tweenAlpha.enabled = true;
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x000669B8 File Offset: 0x00064BB8
	private IEnumerator AnimateGlows()
	{
		float showRate = 0.1f;
		float hideRate = 0.1f;
		float duration = 0.6f;
		float timer = 0f;
		GameObject topGlow = Util.GetObjectExactMatch(base.gameObject, "TopAnimGlow");
		GameObject bottomGlow = Util.GetObjectExactMatch(base.gameObject, "BottomAnimGlow");
		Color finalColor = topGlow.GetComponent<UISprite>().color;
		topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "AnimatedGlows"), true);
		if (topGlow != null)
		{
			AnimatePosition.Do(topGlow, EZAnimation.ANIM_MODE.By, new Vector3(-90f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		if (bottomGlow != null)
		{
			AnimatePosition.Do(bottomGlow, EZAnimation.ANIM_MODE.By, new Vector3(90f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		while (topGlow.GetComponent<UISprite>().color.a < 1f)
		{
			timer += global::UnityEngine.Time.fixedDeltaTime;
			float newAlpha = topGlow.GetComponent<UISprite>().color.a + showRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSeconds(duration - (timer + 0.1f));
		while (topGlow.GetComponent<UISprite>().color.a > 0f)
		{
			float newAlpha2 = topGlow.GetComponent<UISprite>().color.a - hideRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x040010CE RID: 4302
	public Color RewardTokensColor;

	// Token: 0x040010CF RID: 4303
	public Color RewardHardCurrencyColor;

	// Token: 0x040010D0 RID: 4304
	public Color RewardGachaColor;

	// Token: 0x040010D1 RID: 4305
	public Color RewardSoftCurrencyColor = Color.white;

	// Token: 0x040010D2 RID: 4306
	public GameObject CarListItemPrefab;

	// Token: 0x040010D3 RID: 4307
	public static float TotalTimeFullBar = 1f;

	// Token: 0x040010D4 RID: 4308
	private GameObject _goalView;

	// Token: 0x040010D5 RID: 4309
	private GameObject _carListView;

	// Token: 0x040010D6 RID: 4310
	private GameObject _carList;

	// Token: 0x040010D7 RID: 4311
	private GameObject _newGoalBaner;

	// Token: 0x040010D8 RID: 4312
	private GameObject _description;

	// Token: 0x040010D9 RID: 4313
	private GameObject _goalName;

	// Token: 0x040010DA RID: 4314
	private GameObject _manufacturerBaner;

	// Token: 0x040010DB RID: 4315
	private GameObject _manufacturerLogo;

	// Token: 0x040010DC RID: 4316
	private GameObject _progressLabel;

	// Token: 0x040010DD RID: 4317
	private GameObject _progressBarFG;

	// Token: 0x040010DE RID: 4318
	private GameObject _progressBarGreen;

	// Token: 0x040010DF RID: 4319
	private GameObject _progressBarBG;

	// Token: 0x040010E0 RID: 4320
	private GameObject _rewardLabel;

	// Token: 0x040010E1 RID: 4321
	private GameObject _rewardSprite;

	// Token: 0x040010E2 RID: 4322
	private GameObject _rewardTexture;

	// Token: 0x040010E3 RID: 4323
	private GameObject _goalCompleteText;

	// Token: 0x040010E4 RID: 4324
	private GameObject _goalCompleteLabelGlow;

	// Token: 0x040010E5 RID: 4325
	private GameObject _completeFlag;

	// Token: 0x040010E6 RID: 4326
	private GameObject _topGlow;

	// Token: 0x040010E7 RID: 4327
	private GameObject _bottomGlow;

	// Token: 0x040010E8 RID: 4328
	private GameObject _completeBlocker;

	// Token: 0x040010E9 RID: 4329
	private GameObject _infoButton;

	// Token: 0x040010EA RID: 4330
	private string _progressLabelIncompleteColor = "[3AB1EA]";

	// Token: 0x040010EB RID: 4331
	private string _progressLabelCompleteColor = "[80BD00]";

	// Token: 0x040010EC RID: 4332
	private List<CarListItem.CarListItemData> _usableCars;

	// Token: 0x040010ED RID: 4333
	private global::ObjectivesManager.ObjectiveData _goalData;

	// Token: 0x040010EE RID: 4334
	private float _progressBarTotalWidth;

	// Token: 0x040010EF RID: 4335
	private bool _inventorySynced;

	// Token: 0x040010F0 RID: 4336
	private float _manufacturerBannerListPosition = 124f;

	// Token: 0x040010F1 RID: 4337
	private float _manufacturerBannerGoalPosition = 34f;

	// Token: 0x040010F2 RID: 4338
	private List<string> _textureNames = new List<string>();
}
