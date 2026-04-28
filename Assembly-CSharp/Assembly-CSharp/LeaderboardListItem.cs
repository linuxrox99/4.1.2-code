using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Facebook;
using UnityEngine;

// Token: 0x02000332 RID: 818
public class LeaderboardListItem : DynamicListItem
{
	// Token: 0x06001962 RID: 6498 RVA: 0x000AF4F8 File Offset: 0x000AD6F8
	private void Awake()
	{
		this._completeMilestoneState = Util.GetObjectExactMatch(base.gameObject, "CompleteMilestoneState");
		this._friendState = Util.GetObjectExactMatch(base.gameObject, "FriendState");
		this._milestoneState = Util.GetObjectExactMatch(base.gameObject, "MilestoneState");
		this._playerState = Util.GetObjectExactMatch(base.gameObject, "PlayerState");
		this._prizeRankState = Util.GetObjectExactMatch(base.gameObject, "PrizeRankState");
		this._profilePic = Util.GetObjectExactMatch(base.gameObject, "ProfilePic");
		NGUITools.SetActive(this._completeMilestoneState, false);
		NGUITools.SetActive(this._friendState, false);
		NGUITools.SetActive(this._milestoneState, false);
		NGUITools.SetActive(this._playerState, false);
		NGUITools.SetActive(this._prizeRankState, false);
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x000AF5C8 File Offset: 0x000AD7C8
	private void OnDestroy()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x000AF634 File Offset: 0x000AD834
	public void SetState(global::LeaderboardManager.LeaderboardItemType state)
	{
		if (this.LeaderboardData == null)
		{
			global::EB.Debug.LogError("Leaderboard Data should be set before setting it's state", new object[0]);
			return;
		}
		switch (state)
		{
		case global::LeaderboardManager.LeaderboardItemType.PLAYER:
			this.SetPlayerState();
			break;
		case global::LeaderboardManager.LeaderboardItemType.FRIEND:
			this.SetFriendState();
			break;
		case global::LeaderboardManager.LeaderboardItemType.COMPLETE_MILESTONE:
			this.SetCompleteMilestoneState();
			break;
		case global::LeaderboardManager.LeaderboardItemType.MILESTONE:
			this.SetMilestoneState();
			break;
		case global::LeaderboardManager.LeaderboardItemType.PRIZE_LIST:
			this.SetTournamentPrizeState();
			break;
		case global::LeaderboardManager.LeaderboardItemType.GLOBAL_RANK:
			this.SetGlobalRankState();
			break;
		default:
			global::EB.Debug.LogError("Unknown Leaderboard Item state", new object[0]);
			break;
		}
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x000AF6DC File Offset: 0x000AD8DC
	private void SetCompleteMilestoneState()
	{
		NGUITools.SetActive(this._completeMilestoneState, true);
		global::LeaderboardManager.LeaderboardMilestone leaderboardMilestone = this.LeaderboardData as global::LeaderboardManager.LeaderboardMilestone;
		UILabel component = Util.GetObjectExactMatch(this._completeMilestoneState, "RewardLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._completeMilestoneState, "ScoreLabel").GetComponent<UILabel>();
		UITexture component3 = Util.GetObjectExactMatch(this._completeMilestoneState, "RewardImage").GetComponent<UITexture>();
		if (leaderboardMilestone.Reward != null)
		{
			if (leaderboardMilestone.Reward.Type == "car" || leaderboardMilestone.Reward.Type == "elite")
			{
				component3.gameObject.transform.localScale = new Vector3(70f, 40f, 1f);
			}
			else
			{
				component3.gameObject.transform.localScale = new Vector3(60f, 60f, 1f);
			}
			component.text = Localizer.FormatNumber((float)leaderboardMilestone.Reward.Quantity, true);
			string textureName = Hub.Instance.RedeemerManager.GetTextureName(leaderboardMilestone.Reward, false);
			this.LoadRankPrizeTexture(component3, textureName);
		}
		component2.text = Localizer.FormatNumber((float)leaderboardMilestone.Score, true);
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x000AF824 File Offset: 0x000ADA24
	private void SetFriendState()
	{
		NGUITools.SetActive(this._friendState, true);
		NGUITools.SetActive(this._profilePic, true);
		global::LeaderboardManager.LeaderboardPlayer leaderboardPlayer = this.LeaderboardData as global::LeaderboardManager.LeaderboardPlayer;
		UILabel component = Util.GetObjectExactMatch(this._friendState, "PositionLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._friendState, "NameLabel").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(this._friendState, "ScoreLabel").GetComponent<UILabel>();
		UITexture component4 = Util.GetObjectExactMatch(this._friendState, "PlayerTexture").GetComponent<UITexture>();
		component2.text = leaderboardPlayer.PlayerName.ToUpper();
		component3.text = ((leaderboardPlayer.Score <= 0) ? "-" : Localizer.FormatNumber((float)leaderboardPlayer.Score, true));
		component.text = ((leaderboardPlayer.Rank <= 0) ? "-" : leaderboardPlayer.Rank.ToString());
		if (!string.IsNullOrEmpty(leaderboardPlayer.PlayerFBUID) && leaderboardPlayer.PlayerFBUID != "0")
		{
			this.ShowProfilePic(leaderboardPlayer.PlayerFBUID);
		}
		else
		{
			this.ShowProfilePlaceholder();
		}
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x000AF950 File Offset: 0x000ADB50
	private void SetMilestoneState()
	{
		NGUITools.SetActive(this._milestoneState, true);
		global::LeaderboardManager.LeaderboardMilestone leaderboardMilestone = this.LeaderboardData as global::LeaderboardManager.LeaderboardMilestone;
		UILabel component = Util.GetObjectExactMatch(this._milestoneState, "RewardLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._milestoneState, "ScoreLabel").GetComponent<UILabel>();
		UITexture component3 = Util.GetObjectExactMatch(this._milestoneState, "RewardImage").GetComponent<UITexture>();
		if (leaderboardMilestone.Reward != null)
		{
			if (leaderboardMilestone.Reward.Type == "car" || leaderboardMilestone.Reward.Type == "elite")
			{
				component3.gameObject.transform.localScale = new Vector3(70f, 40f, 1f);
			}
			else
			{
				component3.gameObject.transform.localScale = new Vector3(60f, 60f, 1f);
			}
			component.text = Localizer.FormatNumber((float)leaderboardMilestone.Reward.Quantity, true);
			string textureName = Hub.Instance.RedeemerManager.GetTextureName(leaderboardMilestone.Reward, false);
			this.LoadRankPrizeTexture(component3, textureName);
		}
		component2.text = Localizer.FormatNumber((float)leaderboardMilestone.Score, true);
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x000AFA98 File Offset: 0x000ADC98
	private void SetPlayerState()
	{
		NGUITools.SetActive(this._playerState, true);
		NGUITools.SetActive(this._profilePic, true);
		global::LeaderboardManager.LeaderboardPlayer leaderboardPlayer = this.LeaderboardData as global::LeaderboardManager.LeaderboardPlayer;
		UILabel component = Util.GetObjectExactMatch(this._playerState, "PositionLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._playerState, "NameLabel").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(this._playerState, "ScoreLabel").GetComponent<UILabel>();
		UITexture component4 = Util.GetObjectExactMatch(this._playerState, "PlayerTexture").GetComponent<UITexture>();
		component2.text = "ID_UI_LEADERBOARD_YOU";
		component3.text = ((leaderboardPlayer.Score <= 0) ? "-" : Localizer.FormatNumber((float)leaderboardPlayer.Score, true));
		component.text = ((leaderboardPlayer.Rank <= 0) ? "-" : leaderboardPlayer.Rank.ToString());
		if (!string.IsNullOrEmpty(leaderboardPlayer.PlayerFBUID) && leaderboardPlayer.PlayerFBUID != "0")
		{
			this.ShowProfilePic(leaderboardPlayer.PlayerFBUID);
		}
		else
		{
			this.ShowProfilePlaceholder();
		}
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x000AFBC0 File Offset: 0x000ADDC0
	private void SetTournamentPrizeState()
	{
		NGUITools.SetActive(this._prizeRankState, true);
		global::LeaderboardManager.PrizeListItem prizeListItem = this.LeaderboardData as global::LeaderboardManager.PrizeListItem;
		UILabel component = Util.GetObjectExactMatch(this._prizeRankState, "RankLabel").GetComponent<UILabel>();
		if (prizeListItem.LowRank == prizeListItem.HighRank)
		{
			component.text = prizeListItem.LowRank.ToString();
		}
		else
		{
			component.text = prizeListItem.LowRank.ToString() + "-" + prizeListItem.HighRank.ToString();
		}
		for (int i = 0; i < 3; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._prizeRankState, "Prize" + (i + 1).ToString());
			if (prizeListItem.Prizes.Count <= i)
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				UITexture componentInChildren = objectExactMatch.GetComponentInChildren<UITexture>();
				string textureName = Hub.Instance.RedeemerManager.GetTextureName(prizeListItem.Prizes[i], false);
				objectExactMatch.GetComponentInChildren<UILabel>().text = Localizer.FormatNumber((float)prizeListItem.Prizes[i].Quantity, true);
				if (prizeListItem.Prizes[i].Type == "car" || prizeListItem.Prizes[i].Type == "elite")
				{
					componentInChildren.gameObject.transform.localScale = this._carPrizeSize;
					componentInChildren.gameObject.transform.localPosition = new Vector3(-25f, -2.5f, -1f);
				}
				else if (prizeListItem.Prizes[i].Type == "inv" && (prizeListItem.Prizes[i].Data == "vu" || prizeListItem.Prizes[i].Data == "pu"))
				{
					componentInChildren.gameObject.transform.localScale = this._upgradeSize;
				}
				this.LoadRankPrizeTexture(componentInChildren, textureName);
			}
		}
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x000AFDF8 File Offset: 0x000ADFF8
	private void SetGlobalRankState()
	{
		NGUITools.SetActive(this._friendState, true);
		NGUITools.SetActive(this._profilePic, true);
		global::LeaderboardManager.LeaderboardPlayer leaderboardPlayer = this.LeaderboardData as global::LeaderboardManager.LeaderboardPlayer;
		UILabel component = Util.GetObjectExactMatch(this._friendState, "NameLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._friendState, "ScoreLabel").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(this._friendState, "PositionLabel").GetComponent<UILabel>();
		UISprite component4 = Util.GetObjectExactMatch(this._friendState, "Background").GetComponent<UISprite>();
		UITexture component5 = Util.GetObjectExactMatch(this._friendState, "PlayerTexture").GetComponent<UITexture>();
		if (leaderboardPlayer.Rank == 1)
		{
			component4.color = this.FirstPlaceColor;
		}
		else if (leaderboardPlayer.Rank == 2)
		{
			component4.color = this.SecondPlaceColor;
		}
		else if (leaderboardPlayer.Rank == 3)
		{
			component4.color = this.ThirdPlaceColor;
		}
		component.text = leaderboardPlayer.PlayerName.ToUpper();
		component2.text = Localizer.FormatNumber((float)leaderboardPlayer.Score, true);
		component3.text = Localizer.FormatNumber((float)leaderboardPlayer.Rank, true);
		if (!string.IsNullOrEmpty(leaderboardPlayer.PlayerFBUID) && leaderboardPlayer.PlayerFBUID != "0")
		{
			this.ShowProfilePic(leaderboardPlayer.PlayerFBUID);
		}
		else
		{
			this.ShowProfilePlaceholder();
		}
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x000AFF64 File Offset: 0x000AE164
	private void ShowProfilePic(string fbuid)
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("type", "large");
		string text = "/" + fbuid + "/picture";
		Hub.Instance.FacebookManager.SDK.API(text, HttpMethod.GET, wwwform, SafeAction.Wrap<FBResult>(this, delegate(FBResult result)
		{
			if (string.IsNullOrEmpty(result.Error))
			{
				UITexture component = Util.GetObjectExactMatch(this._profilePic, "ProfileTexture").GetComponent<UITexture>();
				component.gameObject.transform.localScale = new Vector3(35f, 35f, 1f);
				component.mainTexture = result.Texture;
			}
			else
			{
				this.ShowProfilePlaceholder();
			}
		}));
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000AFFC8 File Offset: 0x000AE1C8
	private void ShowProfilePlaceholder()
	{
		string text = "ui_misc/profile_picture_placeholder";
		this._loadedTextures.Add(text);
		TexturePoolManager.Instance.LoadTexture(text, this, delegate(Texture2D obj)
		{
			UITexture component = Util.GetObjectExactMatch(this._profilePic, "ProfileTexture").GetComponent<UITexture>();
			component.gameObject.transform.localScale = new Vector3(55f, 55f, 1f);
			component.mainTexture = obj;
		});
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x000B0000 File Offset: 0x000AE200
	private void LoadRankPrizeTexture(UITexture textureContainer, string textureName)
	{
		TexturePoolManager.Instance.LoadTexture(textureName, this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._loadedTextures.Add(t.name);
				textureContainer.mainTexture = t;
			}
		});
	}

	// Token: 0x04001A08 RID: 6664
	public Color FirstPlaceColor;

	// Token: 0x04001A09 RID: 6665
	public Color SecondPlaceColor;

	// Token: 0x04001A0A RID: 6666
	public Color ThirdPlaceColor;

	// Token: 0x04001A0B RID: 6667
	private GameObject _completeMilestoneState;

	// Token: 0x04001A0C RID: 6668
	private GameObject _friendState;

	// Token: 0x04001A0D RID: 6669
	private GameObject _milestoneState;

	// Token: 0x04001A0E RID: 6670
	private GameObject _playerState;

	// Token: 0x04001A0F RID: 6671
	private GameObject _prizeRankState;

	// Token: 0x04001A10 RID: 6672
	private GameObject _profilePic;

	// Token: 0x04001A11 RID: 6673
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x04001A12 RID: 6674
	private Vector3 _carPrizeSize = new Vector3(103f, 50f, 1f);

	// Token: 0x04001A13 RID: 6675
	private Vector3 _upgradeSize = new Vector3(103f, 103f, 1f);

	// Token: 0x04001A14 RID: 6676
	private Vector3 _standardPrizeSize = new Vector3(61f, 61f, 1f);

	// Token: 0x04001A15 RID: 6677
	public global::LeaderboardManager.LeaderboardItem LeaderboardData;

	// Token: 0x02000333 RID: 819
	public enum LeaderboardItemState
	{
		// Token: 0x04001A17 RID: 6679
		MILESTONE,
		// Token: 0x04001A18 RID: 6680
		COMPLETE_MILESTONE,
		// Token: 0x04001A19 RID: 6681
		FRIEND,
		// Token: 0x04001A1A RID: 6682
		PLAYER,
		// Token: 0x04001A1B RID: 6683
		PRIZE_RANK
	}
}
