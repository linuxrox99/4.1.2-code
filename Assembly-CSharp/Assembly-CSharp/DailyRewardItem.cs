using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200032D RID: 813
public class DailyRewardItem : MonoBehaviour
{
	// Token: 0x17000301 RID: 769
	// (get) Token: 0x0600193E RID: 6462 RVA: 0x000AE0E8 File Offset: 0x000AC2E8
	// (set) Token: 0x0600193F RID: 6463 RVA: 0x000AE0F0 File Offset: 0x000AC2F0
	public DailyRewardManager.LoginReward RewardData { get; private set; }

	// Token: 0x06001940 RID: 6464 RVA: 0x000AE0FC File Offset: 0x000AC2FC
	private void Awake()
	{
		this._loadedTextures = new List<string>();
		this._dayLabel = Util.GetObjectExactMatch(base.gameObject, "DaysLabel").GetComponent<UILabel>();
		this._quantity = Util.GetObjectExactMatch(base.gameObject, "RewardQtyLabel").GetComponent<UILabel>();
		this._prizeTexture = Util.GetObjectExactMatch(base.gameObject, "RewardTexture").GetComponent<UITexture>();
		this._prizeSprite = Util.GetObjectExactMatch(base.gameObject, "RewardSprite").GetComponent<UISprite>();
		this._bgGlow = Util.GetObjectExactMatch(base.gameObject, "BGGlow").GetComponent<UISprite>();
		this._border = Util.GetObjectExactMatch(base.gameObject, "Border").GetComponent<UISprite>();
		this._collectableGlow = Util.GetObjectExactMatch(base.gameObject, "CollectableGlow").GetComponent<UISprite>();
		this._collectedLabel = Util.GetObjectExactMatch(base.gameObject, "CollectedLabel");
		this._completeFlag = Util.GetObjectExactMatch(base.gameObject, "CompleteFlag");
		this._piPanel = Util.GetObjectExactMatch(base.gameObject, "PI");
		this._piLabel = Util.GetObjectExactMatch(base.gameObject, "PI_Label").GetComponent<UILabel>();
		this._piIcon = Util.GetObjectExactMatch(base.gameObject, "PI_Icon").GetComponent<UISprite>();
		this._piBG = Util.GetObjectExactMatch(base.gameObject, "PI_BG").GetComponent<UISprite>();
		NGUITools.SetActive(this._collectableGlow.gameObject, false);
		NGUITools.SetActive(this._collectedLabel, false);
		NGUITools.SetActive(this._completeFlag, false);
		NGUITools.SetActive(this._prizeTexture.gameObject, false);
		NGUITools.SetActive(this._prizeSprite.gameObject, false);
		NGUITools.SetActive(this._piPanel, false);
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x000AE2BC File Offset: 0x000AC4BC
	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this._loadedTextureName))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._loadedTextureName);
		}
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x000AE2EC File Offset: 0x000AC4EC
	public void SetAsCollected()
	{
		NGUITools.SetActive(this._collectedLabel, true);
		NGUITools.SetActive(this._completeFlag, true);
		this._border.color = Color.white;
		this._dayLabel.color = Color.white;
		this.SetAsInactive(90f);
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x000AE33C File Offset: 0x000AC53C
	public void AnimateToCenter()
	{
		NGUITools.SetActive(this._dayLabel.gameObject, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Container");
		TweenPosition component = base.gameObject.GetComponent<TweenPosition>();
		TweenPosition component2 = Util.GetObjectExactMatch(base.gameObject, "Container").GetComponent<TweenPosition>();
		Vector3 vector = new Vector3(0f - base.gameObject.transform.parent.transform.localPosition.x, 60f, -250f);
		base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, base.gameObject.transform.localPosition.y, -250f);
		component.from = base.gameObject.transform.localPosition;
		component.to = new Vector3(vector.x, base.gameObject.transform.localPosition.y, base.gameObject.transform.localPosition.z);
		component.enabled = true;
		component2.from = objectExactMatch.transform.localPosition;
		component2.to = new Vector3(objectExactMatch.transform.localPosition.x, vector.y, objectExactMatch.transform.localPosition.z);
		component2.enabled = true;
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x000AE4C8 File Offset: 0x000AC6C8
	public void SetupItem(DailyRewardManager.LoginReward rewardData, int itemAlphaValue)
	{
		this.RewardData = rewardData;
		this._dayLabel.text = Localizer.Format("ID_UI_DAILY_REWARD_DAY", new object[] { rewardData.Day + DailyRewardManager.Instance.LoginOffset });
		this._quantity.text = Localizer.FormatNumber((float)rewardData.RewardItem.Quantity, true);
		this._alphaValue = (float)itemAlphaValue;
		if (rewardData.State == DailyRewardManager.RewardState.COLLECTABLE)
		{
			this._border.color = this.CollectColor;
			this._dayLabel.color = this.CollectColor;
			if (rewardData.RewardItem.Type != "car")
			{
				NGUITools.SetActive(this._collectableGlow.gameObject, true);
			}
		}
		if (rewardData.State == DailyRewardManager.RewardState.COLLECTED)
		{
			NGUITools.SetActive(this._collectedLabel, true);
			NGUITools.SetActive(this._completeFlag, true);
		}
		if (rewardData.RewardItem.Type == "car")
		{
			this.SetCarMode();
		}
		else
		{
			string rewardTextureName = rewardData.RewardTextureName;
			if (!string.IsNullOrEmpty(rewardTextureName))
			{
				this._loadedTextureName = rewardTextureName;
				TexturePoolManager.Instance.LoadTexture(this._loadedTextureName, this, new global::EB.Action<Texture2D>(this.OnPrizeTextureLoaded));
			}
			this._bgGlow.color = rewardData.RewardBackgroundColour;
			this._quantity.color = rewardData.RewardQuantityColour;
			NGUITools.SetActive(this._prizeTexture.gameObject, true);
		}
		if (rewardData.State == DailyRewardManager.RewardState.LOCKED || rewardData.State == DailyRewardManager.RewardState.COLLECTED)
		{
			this.SetAsInactive(-1f);
		}
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x000AE664 File Offset: 0x000AC864
	private void SetCarMode()
	{
		if (string.IsNullOrEmpty(DailyRewardManager.Instance.ChasePrizeName))
		{
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "bg");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "PI_Label");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "PI_Icon");
		UIAnchor component = this._completeFlag.GetComponent<UIAnchor>();
		NGUITools.SetActive(objectExactMatch, false);
		NGUITools.SetActive(this._bgGlow.gameObject, false);
		NGUITools.SetActive(this._quantity.gameObject, false);
		NGUITools.SetActive(this._prizeSprite.gameObject, false);
		NGUITools.SetActive(this._prizeTexture.gameObject, true);
		NGUITools.SetActive(this._piPanel, true);
		component.relativeOffset.x = 0.074f;
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData("car_attribute_" + this.RewardData.RewardItem.Data);
		string text = "ui_thumbnails/" + carMetaData.name;
		CarDB.Recipe recipe = CarDB.GetRecipe(carMetaData);
		objectExactMatch2.GetComponent<UILabel>().text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe).ToString();
		objectExactMatch3.GetComponent<UISprite>().color = Tuning.Instance.TierColors[carMetaData.carClass];
		objectExactMatch2.GetComponent<UILabel>().color = Tuning.Instance.TierColors[carMetaData.carClass];
		UIGrid component2 = base.gameObject.transform.parent.GetComponent<UIGrid>();
		if (component2 != null)
		{
			float cellWidth = base.gameObject.transform.parent.GetComponent<UIGrid>().cellWidth;
		}
		TexturePoolManager.Instance.LoadTexture(text, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._prizeTexture.mainTexture = t;
				this._prizeTexture.gameObject.transform.localScale = new Vector3(332f, 166f, 1f);
				this._prizeTexture.gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			}
		}));
		this._border.transform.localScale = this._carPrizeBorderSize;
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000AE84C File Offset: 0x000ACA4C
	private void SetAsInactive(float overrideAlpha = -1f)
	{
		if (overrideAlpha > -1f)
		{
			this._alphaValue = overrideAlpha;
		}
		this._dayLabel.color = new Color(this._dayLabel.color.r, this._dayLabel.color.g, this._dayLabel.color.b, this._alphaValue / 255f);
		this._border.color = new Color(this._border.color.r, this._border.color.g, this._border.color.b, this._alphaValue / 255f);
		this._prizeTexture.color = new Color(this._prizeTexture.color.r, this._prizeTexture.color.g, this._prizeTexture.color.b, this._alphaValue / 255f);
		this._prizeSprite.color = new Color(this._prizeSprite.color.r, this._prizeSprite.color.g, this._prizeSprite.color.b, this._alphaValue / 255f);
		this._bgGlow.color = new Color(this._bgGlow.color.r, this._bgGlow.color.g, this._bgGlow.color.b, this._alphaValue / 255f);
		this._quantity.color = new Color(this._quantity.color.r, this._quantity.color.g, this._quantity.color.b, this._alphaValue / 255f);
		this._piBG.color = new Color(this._piBG.color.r, this._piBG.color.g, this._piBG.color.b, this._alphaValue / 255f);
		this._piIcon.color = new Color(this._piIcon.color.r, this._piIcon.color.g, this._piIcon.color.b, this._alphaValue / 255f);
		this._piLabel.color = new Color(this._piLabel.color.r, this._piLabel.color.g, this._piLabel.color.b, this._alphaValue / 255f);
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x000AEB80 File Offset: 0x000ACD80
	private void OnPrizeTextureLoaded(Texture2D t)
	{
		if (t != null)
		{
			this._prizeTexture.mainTexture = t;
		}
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x000AEB9C File Offset: 0x000ACD9C
	private void OnShowInfo()
	{
		if (this.OnClickForInfo != null)
		{
			this.OnClickForInfo(this.RewardData);
		}
	}

	// Token: 0x040019E7 RID: 6631
	public Color CollectColor;

	// Token: 0x040019E8 RID: 6632
	public global::EB.Action<DailyRewardManager.LoginReward> OnClickForInfo;

	// Token: 0x040019E9 RID: 6633
	private GameObject _collectedLabel;

	// Token: 0x040019EA RID: 6634
	private GameObject _completeFlag;

	// Token: 0x040019EB RID: 6635
	private GameObject _piPanel;

	// Token: 0x040019EC RID: 6636
	private UILabel _dayLabel;

	// Token: 0x040019ED RID: 6637
	private UILabel _quantity;

	// Token: 0x040019EE RID: 6638
	private UILabel _piLabel;

	// Token: 0x040019EF RID: 6639
	private UISprite _piIcon;

	// Token: 0x040019F0 RID: 6640
	private UISprite _piBG;

	// Token: 0x040019F1 RID: 6641
	private UITexture _prizeTexture;

	// Token: 0x040019F2 RID: 6642
	private UISprite _bgGlow;

	// Token: 0x040019F3 RID: 6643
	private UISprite _border;

	// Token: 0x040019F4 RID: 6644
	private UISprite _collectableGlow;

	// Token: 0x040019F5 RID: 6645
	private UISprite _prizeSprite;

	// Token: 0x040019F6 RID: 6646
	private List<string> _loadedTextures;

	// Token: 0x040019F7 RID: 6647
	private string _loadedTextureName = string.Empty;

	// Token: 0x040019F8 RID: 6648
	private float _alphaValue;

	// Token: 0x040019F9 RID: 6649
	private Vector3 _prizeBorderSize = new Vector3(176f, 176f, 1f);

	// Token: 0x040019FA RID: 6650
	private Vector3 _carPrizeBorderSize = new Vector3(342f, 176f, 1f);
}
