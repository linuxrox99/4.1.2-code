using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002AB RID: 683
public class LeaderboardUI : MonoBehaviour
{
	// Token: 0x06001335 RID: 4917 RVA: 0x000757C4 File Offset: 0x000739C4
	private void Awake()
	{
		this._loadedTextures = new List<string>();
		this._header = Util.GetObjectExactMatch(base.gameObject, "Header");
		this._titleObject = Util.GetObjectExactMatch(base.gameObject, "Title");
		this._titleLabel = Util.GetObjectExactMatch(this._header, "TitleLabel");
		this._bonusPoolObj = Util.GetObjectExactMatch(this._header, "BonusPool");
		this._timerObj = Util.GetObjectExactMatch(this._header, "Timer");
		this._currentRankObj = Util.GetObjectExactMatch(this._header, "CurrentRank");
		this._timerLabel = Util.GetObjectExactMatch(this._header, "TimerLabel");
		this._tournyDescLabel = Util.GetObjectExactMatch(this._header, "TournyDesc");
		this._tournyTexture = Util.GetObjectExactMatch(this._header, "TournyTexture");
		this._bonusPoolLabelValue = Util.GetObjectExactMatch(this._header, "BonusValue");
		this._racewarsLogo = Util.GetObjectExactMatch(this._header, "RaceWars_Logo");
		this._tournamentLogo = Util.GetObjectExactMatch(this._header, "Tournament_Logo");
		this._prizeListLogo = Util.GetObjectExactMatch(this._header, "PrizeList_Logo");
		this._trialsLogo = Util.GetObjectExactMatch(this._header, "Trials_Logo");
		this._claimAllButton = Util.GetObjectExactMatch(this._header, "ButtonClaimAll");
		this._globalLBPlayerContainer = Util.GetObjectExactMatch(base.gameObject, "GlobalLBPlayerContainer");
		this._leaderboardTab = Util.GetObjectExactMatch(base.gameObject, "LeaderboardMainTab");
		this._arrows = Util.GetObjectExactMatch(this._header, "Arrows");
		this._imageBar = Util.GetObjectExactMatch(this._header, "ImageBar");
		this._scrollBarObj = Util.GetObjectExactMatch(base.gameObject, "ScrollBar");
		this._scrollBar = this._scrollBarObj.GetComponent<UIScrollBar>();
		this._mainPanelContainer = Util.GetObjectExactMatch(base.gameObject, "DynamicListPanel");
		this._longDescriptionContainer = Util.GetObjectExactMatch(base.gameObject, "LongDescriptionContainer");
		this._longDescription = Util.GetObjectExactMatch(this._longDescriptionContainer, "LongDescription").GetComponent<UILabel>();
		this._mainPanel = this._mainPanelContainer.GetComponent<UIPanel>();
		this._listObject = this._mainPanelContainer.GetComponent<DynamicListObject>();
		this._dragPanel = this._listObject.gameObject.GetComponent<UIDraggablePanel>();
		this._grid = Util.GetObjectExactMatch(base.gameObject, "DynamicListGrid").GetComponent<UIGrid>();
		this._panelClipRange = this._mainPanel.clipRange;
		this._panelOrigPos = this._mainPanel.gameObject.transform.localPosition;
		this._tabs = Util.GetObjectExactMatch(base.gameObject, "Tabs");
		this._activeTabGlow = Util.GetObjectExactMatch(this._tabs, "ActiveGlow");
		this._leaderboardTabImage = Util.GetObjectExactMatch(base.gameObject, "LeaderboardTab").GetComponentInChildren<UITexture>();
		this._prizeListTabImage = Util.GetObjectExactMatch(base.gameObject, "PrizeListTab").GetComponentInChildren<UITexture>();
		this._globalRankTabImage = Util.GetObjectExactMatch(base.gameObject, "RankListTab").GetComponentInChildren<UITexture>();
		this._prizeClaimTabImage = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ClaimPrizeTab"), "TabImage").GetComponent<UITexture>();
		this._infoTabImage = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "InfoTab"), "TabImage").GetComponent<UISprite>();
		this._prizeBadge = Util.GetObjectExactMatch(base.gameObject, "PrizeBadgeHolder").GetComponent<NotificationBadge>();
		this._draggablePanel = this._mainPanel.gameObject.GetComponent<UIDraggablePanel>();
		this._claimAllButtonSprite = this._claimAllButton.GetComponentInChildren<UISprite>();
		NGUITools.SetActive(this._tournyTexture, false);
		NGUITools.SetActive(this._arrows, false);
		NGUITools.SetActive(this._claimAllButton, false);
		UICameraController.Instance.ToggleEnableInput(false);
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x00075BA4 File Offset: 0x00073DA4
	private void Start()
	{
		LeaderboardManager.Instance.LoadLeaderboardData(SafeAction.Wrap<bool, bool>(this, new global::EB.Action<bool, bool>(this.OnLeaderboardSetup)));
		this.LoadTextures();
		this.AnimateIn();
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x00075BDC File Offset: 0x00073DDC
	private void Update()
	{
		float num = this.GetScrollAmount();
		num = Mathf.Clamp(num, 0f, 1f);
		if (this._scrollBar.scrollValue != num)
		{
			this._scrollBar.scrollValue = num;
		}
		this.DisplayTimer();
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x00075C24 File Offset: 0x00073E24
	private void OnLeaderboardSetup(bool success, bool prizeSuccess)
	{
		this._leaderboardIDs = LeaderboardManager.Instance.GetAllLeaderboardIds();
		this._loadComplete = true;
		int num = 0;
		TournamentInfoTab componentInChildren = ScreenManager.Instance.GetScreen("MapUI").GetComponentInChildren<TournamentInfoTab>();
		if (componentInChildren != null && componentInChildren.TournamentClickedIndex < this._leaderboardIDs.Count)
		{
			num = componentInChildren.TournamentClickedIndex;
		}
		this._currentLeaderboardIndex = num;
		this.InitHeader();
		this.ShowCurrentLeaderboard(LeaderboardUI.LeaderboardState.LEADERBOARD);
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x00075C9C File Offset: 0x00073E9C
	private void InitHeader()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		NGUITools.SetActive(this._racewarsLogo, false);
		NGUITools.SetActive(this._tournamentLogo, false);
		NGUITools.SetActive(this._imageBar, true);
		if (TournamentManager.Instance.RestXpInfo != null && TournamentManager.Instance.RestXpInfo.Current >= 0)
		{
			int num = ((TournamentManager.Instance.RestXpInfo == null) ? 0 : TournamentManager.Instance.RestXpInfo.Current);
			this._bonusPoolLabelValue.GetComponent<UILabel>().text = ((num <= 0) ? "-" : num.ToString());
		}
		else
		{
			NGUITools.SetActive(this._bonusPoolObj, false);
		}
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._currentRankObj, "CurrentRankLabel"));
		if (uilabel != null)
		{
			int num2 = ((TournamentManager.Instance.Latest == null) ? 0 : TournamentManager.Instance.Latest.rank);
			uilabel.text = ((TournamentManager.Instance.Latest.rank <= 0) ? "-" : Localizer.FormatNumber((float)TournamentManager.Instance.Latest.rank, true));
		}
		this.InitArrows();
		this.LoadTexture(this._tournamentTextureName, new global::EB.Action<Texture2D>(this.OnTournamentIconLoaded));
		this.SetPrizeBadge();
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x00075E00 File Offset: 0x00074000
	private void InitArrows()
	{
		if (this._leaderboardIDs.Count > 1 && this._contentState != LeaderboardUI.LeaderboardState.PRIZE_CLAIM)
		{
			NGUITools.SetActive(this._arrows, true);
			return;
		}
		NGUITools.SetActive(this._arrows, false);
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x00075E40 File Offset: 0x00074040
	private void NextLeaderboard()
	{
		this._currentLeaderboardIndex = (this._currentLeaderboardIndex + 1) % this._leaderboardIDs.Count;
		this.ShowCurrentLeaderboard(this._currentState);
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x00075E74 File Offset: 0x00074074
	private void PreviousLeaderboard()
	{
		this._currentLeaderboardIndex = ((this._currentLeaderboardIndex - 1 >= 0) ? (this._currentLeaderboardIndex - 1) : (this._leaderboardIDs.Count - 1));
		this.ShowCurrentLeaderboard(this._currentState);
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x00075EBC File Offset: 0x000740BC
	private void ShowCurrentLeaderboard(LeaderboardUI.LeaderboardState showInState)
	{
		this._currentLeaderboard = ((this._currentLeaderboardIndex < 0 || this._currentLeaderboardIndex >= this._leaderboardIDs.Count) ? null : LeaderboardManager.Instance.GetLeaderboardByID(this._leaderboardIDs[this._currentLeaderboardIndex]));
		this._lastTimerSeconds = 0;
		if (this._currentLeaderboard != null && (!this._currentLeaderboard.IsOver() || (this._currentLeaderboard.IsOver() && LeaderboardManager.Instance.GetPrizeCount(false) <= 0) || !this._isInit))
		{
			this.ReplaceMainContent(showInState, true);
		}
		else
		{
			this.ReplaceMainContent(LeaderboardUI.LeaderboardState.PRIZE_CLAIM, true);
		}
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x00075F78 File Offset: 0x00074178
	private void SetPrizeBadge()
	{
		int prizeCount = LeaderboardManager.Instance.GetPrizeCount(true);
		if (prizeCount > 0)
		{
			this._prizeBadge.Notifications = LeaderboardManager.Instance.GetPrizeCount(true);
		}
		else
		{
			NGUITools.SetActive(this._prizeBadge.gameObject, false);
		}
	}

	// Token: 0x0600133F RID: 4927 RVA: 0x00075FC4 File Offset: 0x000741C4
	private void AnimateIn()
	{
		TweenPosition component = Util.GetObjectExactMatch(base.gameObject, "RaceLeaderboard").GetComponent<TweenPosition>();
		TweenPosition component2 = Util.GetObjectExactMatch(base.gameObject, "Tabs").GetComponent<TweenPosition>();
		TweenPosition component3 = Util.GetObjectExactMatch(base.gameObject, "CloseTab").GetComponent<TweenPosition>();
		if (component != null)
		{
			component.gameObject.transform.localPosition = component.from;
			component.enabled = true;
		}
		if (component2 != null)
		{
			component2.gameObject.transform.localPosition = component2.from;
			component2.enabled = true;
		}
		if (component3 != null)
		{
			component3.gameObject.transform.localPosition = component3.from;
			component3.enabled = true;
		}
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x00076090 File Offset: 0x00074290
	private void UpdateLeaderboardBorder()
	{
		Vector3 vector = new Vector3(-80.5f, 0f, 0f);
		Vector3 vector2 = new Vector3(-310f, 0f, 0f);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LeaderboardTopBar");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "RewardLabel");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "NameLabel");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch, "ScoreLabel");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(objectExactMatch, "ExpiresLabel");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch, "RankLabel");
		if (this._contentState == LeaderboardUI.LeaderboardState.PRIZE_LIST)
		{
			objectExactMatch2.gameObject.transform.localPosition = vector;
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch5, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch6, true);
		}
		else if (this._contentState == LeaderboardUI.LeaderboardState.INFO)
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch5, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch6, false);
		}
		else if (this._contentState == LeaderboardUI.LeaderboardState.PRIZE_CLAIM)
		{
			objectExactMatch2.gameObject.transform.localPosition = vector2;
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch5, true);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch6, false);
		}
		else
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch5, false);
			NGUITools.SetActive(objectExactMatch3, true);
			NGUITools.SetActive(objectExactMatch4, true);
			NGUITools.SetActive(objectExactMatch6, true);
		}
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "MainContentBorder");
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "LeaderboardMainTab");
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "DynamicListPanel");
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(this._scrollBarObj, "BG");
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(this._scrollBarObj, "FG");
		Vector4 clipRange = objectExactMatch9.GetComponent<UIPanel>().clipRange;
		if (this._contentState == LeaderboardUI.LeaderboardState.GLOBAL_RANKING)
		{
			objectExactMatch7.transform.localPosition = new Vector3(objectExactMatch7.transform.localPosition.x, -4f, 0f);
			objectExactMatch8.transform.localPosition = new Vector3(objectExactMatch8.transform.localPosition.x, -204f, -1f);
			objectExactMatch9.GetComponent<UIPanel>().clipRange = new Vector4(clipRange.x, clipRange.y, clipRange.z, 356f);
			objectExactMatch10.transform.localScale = new Vector3(objectExactMatch10.transform.localScale.x, 355f, objectExactMatch10.transform.localScale.z);
			objectExactMatch11.transform.localScale = new Vector3(objectExactMatch11.transform.localScale.x, 355f, objectExactMatch11.transform.localScale.z);
		}
		else
		{
			objectExactMatch7.transform.localPosition = new Vector3(objectExactMatch7.transform.localPosition.x, 47f, 0f);
			objectExactMatch8.transform.localPosition = new Vector3(objectExactMatch8.transform.localPosition.x, -180f, -1f);
			objectExactMatch9.GetComponent<UIPanel>().clipRange = new Vector4(clipRange.x, clipRange.y, clipRange.z, 413f);
			objectExactMatch10.transform.localScale = new Vector3(objectExactMatch10.transform.localScale.x, 404f, objectExactMatch10.transform.localScale.z);
			objectExactMatch11.transform.localScale = new Vector3(objectExactMatch11.transform.localScale.x, 404f, objectExactMatch11.transform.localScale.z);
		}
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x0007649C File Offset: 0x0007469C
	private void UpdateHeaderInfo()
	{
		UILabel component = this._titleLabel.GetComponent<UILabel>();
		NGUITools.SetActive(this._tournyTexture, false);
		string text = ((this._currentLeaderboard == null) ? string.Empty : this._currentLeaderboard.Banner);
		if (this._currentLeaderboard != null && this._currentLeaderboard.Type == "racewars" && this._contentState != LeaderboardUI.LeaderboardState.PRIZE_CLAIM)
		{
			NGUITools.SetActive(this._racewarsLogo, true);
			NGUITools.SetActive(this._tournamentLogo, false);
			NGUITools.SetActive(this._bonusPoolObj, false);
			NGUITools.SetActive(this._prizeListLogo, false);
			NGUITools.SetActive(this._trialsLogo, false);
		}
		else if (this._contentState != LeaderboardUI.LeaderboardState.PRIZE_CLAIM && !this._currentLeaderboard.IsTestTrack())
		{
			NGUITools.SetActive(this._tournamentLogo, true);
			NGUITools.SetActive(this._racewarsLogo, false);
			NGUITools.SetActive(this._bonusPoolObj, true);
			NGUITools.SetActive(this._prizeListLogo, false);
			NGUITools.SetActive(this._trialsLogo, false);
		}
		else if (this._currentLeaderboard != null && this._currentLeaderboard.IsTestTrack() && this._contentState != LeaderboardUI.LeaderboardState.PRIZE_CLAIM)
		{
			NGUITools.SetActive(this._trialsLogo, true);
			NGUITools.SetActive(this._racewarsLogo, false);
			NGUITools.SetActive(this._tournamentLogo, false);
			NGUITools.SetActive(this._bonusPoolObj, false);
			NGUITools.SetActive(this._prizeListLogo, false);
		}
		else
		{
			NGUITools.SetActive(this._trialsLogo, false);
			NGUITools.SetActive(this._tournamentLogo, false);
			NGUITools.SetActive(this._racewarsLogo, false);
			NGUITools.SetActive(this._prizeListLogo, true);
		}
		if (this._contentState == LeaderboardUI.LeaderboardState.PRIZE_LIST)
		{
			NGUITools.SetActive(this._bonusPoolObj, false);
			NGUITools.SetActive(this._timerObj, true);
			NGUITools.SetActive(this._currentRankObj, true);
			NGUITools.SetActive(this._claimAllButton, false);
			NGUITools.SetActive(this._titleObject, true);
			component.text = this._currentLeaderboard.DescriptionData.Name.ToUpper();
			this._tournyDescLabel.GetComponent<UILabel>().text = this._currentLeaderboard.DescriptionData.ShortDescription;
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._currentRankObj, "CurrentRankLabel"));
			if (uilabel != null)
			{
				int num = ((this._currentLeaderboard.CurrentPlayerData == null) ? 0 : this._currentLeaderboard.CurrentPlayerData.Rank);
				uilabel.text = ((num <= 0) ? "-" : Localizer.FormatNumber((float)num, true));
			}
			this.LoadTexture(text, new global::EB.Action<Texture2D>(this.OnHeaderImageLoaded));
		}
		else if (this._contentState == LeaderboardUI.LeaderboardState.PRIZE_CLAIM)
		{
			NGUITools.SetActive(this._bonusPoolObj, false);
			NGUITools.SetActive(this._timerObj, false);
			NGUITools.SetActive(this._currentRankObj, true);
			NGUITools.SetActive(this._claimAllButton, true);
			NGUITools.SetActive(this._titleObject, true);
			this.LoadTexture(this._prizeTabHeaderBG, new global::EB.Action<Texture2D>(this.OnHeaderImageLoaded));
			component.text = "ID_UI_RACEWARS_REWARDS";
			this._tournyDescLabel.GetComponent<UILabel>().text = Localizer.Format("ID_UI_LEADERBOARD_PRIZE_CLAIM_TIME", new object[] { 30 });
			this._claimAllButtonSprite.spriteName = ((LeaderboardManager.Instance.GetPrizeCount(true) <= 0) ? "Button_Grey" : "Button_Green");
			this._claimAllButton.GetComponentInChildren<UIButton>().isEnabled = LeaderboardManager.Instance.GetPrizeCount(true) > 0;
		}
		else
		{
			NGUITools.SetActive(this._timerObj, true);
			NGUITools.SetActive(this._currentRankObj, false);
			NGUITools.SetActive(this._claimAllButton, false);
			NGUITools.SetActive(this._titleObject, true);
			component.text = this._currentLeaderboard.DescriptionData.Name.ToUpper();
			this._tournyDescLabel.GetComponent<UILabel>().text = this._currentLeaderboard.DescriptionData.ShortDescription;
			this.LoadTexture(text, new global::EB.Action<Texture2D>(this.OnHeaderImageLoaded));
		}
		if (UIUtils.GetLabelTextSize(component, true).y > 32f)
		{
			component.gameObject.transform.localScale = new Vector3(28f, 28f, 1f);
		}
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x000768EC File Offset: 0x00074AEC
	private void LoadTextures()
	{
		string text = "ui_misc/leaderboard_icon";
		string text2 = "ui_misc/t_prizes_icon";
		string text3 = "ui_misc/top_50_icon";
		string text4 = "ui_misc/prize_icon";
		this._loadedTextures.Add(text);
		this._loadedTextures.Add(text2);
		this._loadedTextures.Add(text3);
		this._loadedTextures.Add(text4);
		this.LoadTexture(text, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._leaderboardTabImage.mainTexture = t;
			}
		}));
		this.LoadTexture(text2, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._prizeListTabImage.mainTexture = t;
			}
		}));
		this.LoadTexture(text3, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._globalRankTabImage.mainTexture = t;
			}
		}));
		this.LoadTexture(text4, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._prizeClaimTabImage.mainTexture = t;
			}
			this._prizeListLogo.GetComponent<UITexture>().mainTexture = t;
		}));
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x000769A8 File Offset: 0x00074BA8
	private void OnDestory()
	{
		this.ReleaseTextures();
		UICameraController.Instance.ToggleEnableInput(true);
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x000769BC File Offset: 0x00074BBC
	private void ReleaseTextures()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x00076A28 File Offset: 0x00074C28
	private void OnClaimPrizeTabClicked()
	{
		this.ReplaceMainContent(LeaderboardUI.LeaderboardState.PRIZE_CLAIM, false);
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x00076A34 File Offset: 0x00074C34
	private void OnLeaderboardTabClicked()
	{
		if (this._currentLeaderboard != null)
		{
			this.ReplaceMainContent(LeaderboardUI.LeaderboardState.LEADERBOARD, false);
		}
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x00076A4C File Offset: 0x00074C4C
	private void OnPrizeListTabClicked()
	{
		if (this._currentLeaderboard != null)
		{
			this.ReplaceMainContent(LeaderboardUI.LeaderboardState.PRIZE_LIST, false);
		}
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x00076A64 File Offset: 0x00074C64
	private void OnRankTabClicked()
	{
		if (this._currentLeaderboard != null)
		{
			this.ReplaceMainContent(LeaderboardUI.LeaderboardState.GLOBAL_RANKING, false);
		}
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x00076A7C File Offset: 0x00074C7C
	private void OnInfoClicked()
	{
		if (this._currentLeaderboard != null)
		{
			this.ReplaceMainContent(LeaderboardUI.LeaderboardState.INFO, false);
		}
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x00076A94 File Offset: 0x00074C94
	private void ReplaceMainContent(LeaderboardUI.LeaderboardState contentState, bool forceUpdate)
	{
		this._isInit = false;
		if ((this._contentState == contentState && !forceUpdate) || !this._loadComplete)
		{
			return;
		}
		this._contentState = contentState;
		this.InitArrows();
		this._tournyTexture.GetComponent<UITexture>().mainTexture = null;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "NoPrizes");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "GlobalLBPlayerContainer");
		NGUITools.SetActive(objectExactMatch2, false);
		NGUITools.SetActive(objectExactMatch, false);
		this.GreyAllTabIcons();
		float x = this._activeTabGlow.gameObject.transform.localPosition.x;
		float z = this._activeTabGlow.gameObject.transform.localPosition.z;
		switch (contentState)
		{
		case LeaderboardUI.LeaderboardState.LEADERBOARD:
			this._activeTabGlow.gameObject.transform.localPosition = new Vector3(x, 230f, z);
			this._leaderboardTabImage.color = Color.white;
			break;
		case LeaderboardUI.LeaderboardState.PRIZE_LIST:
			this._activeTabGlow.gameObject.transform.localPosition = new Vector3(x, 90f, z);
			this._prizeListTabImage.color = Color.white;
			break;
		case LeaderboardUI.LeaderboardState.GLOBAL_RANKING:
			this._activeTabGlow.gameObject.transform.localPosition = new Vector3(x, -60f, z);
			this._globalRankTabImage.color = Color.white;
			NGUITools.SetActive(objectExactMatch2, true);
			this.ShowPlayerGlobalRanking();
			break;
		case LeaderboardUI.LeaderboardState.PRIZE_CLAIM:
		{
			this._activeTabGlow.gameObject.transform.localPosition = new Vector3(x, -205f, z);
			this._prizeClaimTabImage.color = Color.white;
			UILabel uilabel = Util.FindComponent<UILabel>(this._claimAllButton);
			if (uilabel != null)
			{
				uilabel.color = Color.white;
			}
			if (LeaderboardManager.Instance.GetPrizeCount(false) <= 0)
			{
				this.SetNoPrizes();
			}
			break;
		}
		case LeaderboardUI.LeaderboardState.INFO:
			this._activeTabGlow.gameObject.transform.localPosition = new Vector3(x, -345f, z);
			this._infoTabImage.color = Color.white;
			break;
		}
		this.SetLeaderboardState(contentState, forceUpdate);
		this.UpdateLeaderboardBorder();
		this.UpdateHeaderInfo();
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x00076CE8 File Offset: 0x00074EE8
	private void SetLeaderboardState(LeaderboardUI.LeaderboardState newState, bool forceUpdate)
	{
		this._currentState = newState;
		base.StartCoroutine(this.UpdateLeaderboardState(forceUpdate));
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x00076D00 File Offset: 0x00074F00
	private IEnumerator UpdateLeaderboardState(bool forceUpdate)
	{
		if (this._currentState == this._previousState && !forceUpdate)
		{
			yield break;
		}
		this._previousState = this._currentState;
		this.ClearExistingContent();
		NGUITools.SetActive(this._mainPanelContainer, true);
		NGUITools.SetActive(this._longDescriptionContainer, false);
		LeaderboardListItem playerItem = null;
		yield return new WaitForFixedUpdate();
		GameObject calculating = Util.GetObjectExactMatch(base.gameObject, "CalculatingResults");
		NGUITools.SetActive(calculating, false);
		List<LeaderboardManager.LeaderboardItem> leaderboardList = new List<LeaderboardManager.LeaderboardItem>();
		switch (this._currentState)
		{
		case LeaderboardUI.LeaderboardState.LEADERBOARD:
		{
			List<string> leaderboardIds = LeaderboardManager.Instance.GetAllLeaderboardIds();
			LeaderboardManager.Leaderboard board = LeaderboardManager.Instance.GetLeaderboardByID(leaderboardIds[this._currentLeaderboardIndex]);
			leaderboardList = board.LeaderboardList;
			if (leaderboardList.Count <= 1 && board.CurrentPlayerScore <= 0)
			{
				NGUITools.SetActive(calculating, true);
				yield break;
			}
			break;
		}
		case LeaderboardUI.LeaderboardState.PRIZE_LIST:
			leaderboardList = LeaderboardManager.Instance.GetTournamentPrizeList(this._currentLeaderboard.LeaderboardID);
			break;
		case LeaderboardUI.LeaderboardState.GLOBAL_RANKING:
			leaderboardList = LeaderboardManager.Instance.GetGlobalRankList(this._currentLeaderboard.LeaderboardID);
			if (leaderboardList.Count <= 0)
			{
				NGUITools.SetActive(calculating, true);
				yield break;
			}
			break;
		case LeaderboardUI.LeaderboardState.PRIZE_CLAIM:
			if (LeaderboardManager.Instance.GetPrizeCount(false) > 0)
			{
				leaderboardList = LeaderboardManager.Instance.GetPrizeClaimList();
			}
			break;
		case LeaderboardUI.LeaderboardState.INFO:
			NGUITools.SetActive(this._mainPanelContainer, false);
			NGUITools.SetActive(this._longDescriptionContainer, true);
			break;
		}
		if (this._currentState == LeaderboardUI.LeaderboardState.PRIZE_CLAIM)
		{
			for (int i = 0; i < leaderboardList.Count; i++)
			{
				LeaderboardManager.TournamentPrizeClaimItem itemData = leaderboardList[i] as LeaderboardManager.TournamentPrizeClaimItem;
				if (itemData.ExpireTime == -1 || itemData.ExpireTime - global::EB.Time.Now > 0)
				{
					PrizeClaimListItem prizeListItem = NGUITools.AddChild(this._grid.gameObject, this.PrizeClaimPrefab.gameObject).GetComponent<PrizeClaimListItem>();
					if (i == 0)
					{
						this._grid.cellHeight = itemData.GridHeight;
						yield return new WaitForFixedUpdate();
					}
					prizeListItem.transform.localPosition = new Vector3(0f, 0f, -1f);
					prizeListItem.PrizeData = itemData;
					prizeListItem.SetDraggablePanel(this._dragPanel);
					prizeListItem.OnPrizeClaim = SafeAction.Wrap(this, new global::EB.Action(this.OnPrizeClaimed));
					this._listObject.AddElement(prizeListItem);
				}
			}
		}
		else if (this._contentState != LeaderboardUI.LeaderboardState.INFO)
		{
			for (int j = 0; j < leaderboardList.Count; j++)
			{
				LeaderboardManager.LeaderboardItem itemData2 = leaderboardList[j];
				LeaderboardListItem listItem = NGUITools.AddChild(this._grid.gameObject, this.ListItemPrefab.gameObject).GetComponent<LeaderboardListItem>();
				if (j == 0)
				{
					this._grid.cellHeight = itemData2.GridHeight;
					yield return new WaitForFixedUpdate();
				}
				listItem.LeaderboardData = itemData2;
				listItem.SetState(itemData2.Type);
				listItem.SetDraggablePanel(this._dragPanel);
				this._listObject.AddElement(listItem);
				if (itemData2.Type == LeaderboardManager.LeaderboardItemType.PLAYER)
				{
					playerItem = listItem;
				}
			}
		}
		if (this._contentState != LeaderboardUI.LeaderboardState.INFO)
		{
			this._grid.Reposition();
			yield return new WaitForFixedUpdate();
			this._dragPanel.RestrictWithinBounds(true);
			if (playerItem != null && leaderboardList.Count > 8)
			{
				UICenterOnChild center;
				if (this._currentState != LeaderboardUI.LeaderboardState.GLOBAL_RANKING)
				{
					center = Util.FindComponent<UICenterOnChild>(playerItem.gameObject);
				}
				else
				{
					center = Util.FindComponent<UICenterOnChild>(this._listObject.GetElementAt(0).gameObject);
				}
				if (center != null)
				{
					center.enabled = true;
					yield return new WaitForFixedUpdate();
					center.enabled = false;
					this._dragPanel.onDragFinished = null;
				}
			}
			yield return new WaitForSeconds(0.5f);
			UIPanel panel = Util.FindComponent<UIPanel>(this._dragPanel.gameObject);
			if (panel != null)
			{
				Vector3 constraint = panel.CalculateConstrainOffset(this._dragPanel.bounds.min, this._dragPanel.bounds.max);
				SpringPanel.Begin(this._dragPanel.gameObject, this._dragPanel.gameObject.transform.localPosition + constraint, 13f, false);
			}
		}
		else
		{
			this.SetLeaderboardLongDescription();
			yield return new WaitForFixedUpdate();
			GameObject descGrid = Util.GetObjectExactMatch(this._longDescriptionContainer, "LongDescriptionGrid");
			descGrid.GetComponent<UIGrid>().Reposition();
			this._longDescriptionContainer.GetComponent<UIDraggablePanel>().RestrictWithinBounds(true);
		}
		this.SetupScrollbar();
		yield break;
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x00076D2C File Offset: 0x00074F2C
	private void SetLeaderboardLongDescription()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._longDescriptionContainer, "LongDescriptionGrid");
		string[] array = this._currentLeaderboard.DescriptionData.LongDescription.Split(new char[] { '|' });
		NGUITools.SetActive(this._longDescription.gameObject, false);
		NGUITools.SetActive(objectExactMatch, false);
		foreach (object obj in objectExactMatch.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		if (array.Length <= 1)
		{
			NGUITools.SetActive(this._longDescription.gameObject, true);
			this._longDescription.text = (string.IsNullOrEmpty(this._currentLeaderboard.DescriptionData.LongDescription) ? string.Empty : this._currentLeaderboard.DescriptionData.LongDescription);
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this._longDescriptionContainer.transform, this._longDescription.gameObject.transform);
			this._longDescription.gameObject.GetComponent<BoxCollider>().size = bounds.size;
		}
		else
		{
			NGUITools.SetActive(objectExactMatch, true);
			foreach (string text in array)
			{
				GameObject gameObject = NGUITools.AddChild(objectExactMatch, this.LBDescriptionBulletPoint);
				gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, -1f);
				UILabel componentInChildren = gameObject.GetComponentInChildren<UILabel>();
				if (componentInChildren != null)
				{
					componentInChildren.text = text;
				}
				else
				{
					NGUITools.SetActive(gameObject, false);
				}
			}
		}
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x00076F2C File Offset: 0x0007512C
	private void OnPrizeClaimed()
	{
		this.SetupScrollbar();
		this.SetPrizeBadge();
		if (this._listObject.ListSize <= 0)
		{
			this.SetNoPrizes();
		}
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x00076F54 File Offset: 0x00075154
	private void SetNoPrizes()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "NoPrizes");
		UITexture noPrizesTexture = Util.FindComponent<UITexture>(objectExactMatch);
		NGUITools.SetActive(objectExactMatch, true);
		this.LoadTexture("ui_misc/leaderboard_prizes", delegate(Texture2D tag)
		{
			if (tag != null && noPrizesTexture != null)
			{
				noPrizesTexture.mainTexture = tag;
			}
		});
		this._claimAllButtonSprite.spriteName = "Button_Grey";
		UIButton uibutton = Util.FindComponent<UIButton>(this._claimAllButton);
		UILabel uilabel = Util.FindComponent<UILabel>(this._claimAllButton);
		if (uibutton != null)
		{
			uibutton.isEnabled = false;
		}
		if (uilabel != null)
		{
			uilabel.color = new Color(0.5f, 0.5f, 0.5f);
		}
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x00077004 File Offset: 0x00075204
	private void OnClaimAllClicked()
	{
		if (this._listObject.ListSize <= 0)
		{
			return;
		}
		LeaderboardCollectUI component = ScreenManager.Instance.OpenPopup("LeaderboardCollectUI", true).GetComponent<LeaderboardCollectUI>();
		for (int i = 0; i < this._listObject.ListSize; i++)
		{
			LeaderboardManager.TournamentPrizeClaimItem prizeData = (this._listObject.GetElementAt(i) as PrizeClaimListItem).PrizeData;
			if (prizeData.Claimed <= 0)
			{
				component.AddPrize(prizeData);
			}
		}
		component.ShowArrows(this._listObject.ListSize > 1);
		component.OnCollectAll = SafeAction.Wrap<int>(this, new global::EB.Action<int>(this.OnAllClaimed));
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x000770AC File Offset: 0x000752AC
	private void OnAllClaimed(int claimCount)
	{
		ScreenManager.Instance.HideBlockingOperationUI();
		if (claimCount > 0)
		{
			LeaderboardManager.Instance.SyncInventory();
			int prizeCount = LeaderboardManager.Instance.GetPrizeCount(false);
			for (int i = prizeCount - 1; i >= 0; i--)
			{
				LeaderboardManager.TournamentPrizeClaimItem prizeData = (this._listObject.GetElementAt(i) as PrizeClaimListItem).PrizeData;
				if (prizeData.Claimed <= 0)
				{
					this._listObject.RemoveElement(i);
					LeaderboardManager.Instance.RemovePrizeAt(i);
				}
			}
			this.SetupScrollbar();
			this.SetPrizeBadge();
			if (LeaderboardManager.Instance.GetPrizeCount(false) <= 0)
			{
				this.SetNoPrizes();
			}
		}
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x00077158 File Offset: 0x00075358
	private void SetupScrollbar()
	{
		UIPanel uipanel = ((this._contentState != LeaderboardUI.LeaderboardState.INFO) ? this._mainPanel : this._longDescriptionContainer.GetComponent<UIPanel>());
		Vector4 clipRange = uipanel.clipRange;
		float leaderboardSize = this.GetLeaderboardSize();
		float w = clipRange.w;
		this._scrollBar.barSize = ((w >= leaderboardSize) ? 1f : (w / leaderboardSize));
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x000771C0 File Offset: 0x000753C0
	private void ClearExistingContent()
	{
		foreach (object obj in this._grid.gameObject.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		this._listObject.ClearList();
		this.RepositionGrid();
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x00077250 File Offset: 0x00075450
	private void RepositionGrid()
	{
		this._draggablePanel.currentMomentum = Vector3.zero;
		this._draggablePanel.ResetPosition();
		this._mainPanel.clipRange = this._panelClipRange;
		this._mainPanel.gameObject.transform.localPosition = this._panelOrigPos;
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x000772A4 File Offset: 0x000754A4
	private void ShowPlayerGlobalRanking()
	{
		foreach (object obj in this._globalLBPlayerContainer.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		DynamicListItem listItemPrefab = this.ListItemPrefab;
		LeaderboardListItem component = NGUITools.AddChild(this._globalLBPlayerContainer, listItemPrefab.gameObject).GetComponent<LeaderboardListItem>();
		component.LeaderboardData = this._currentLeaderboard.CurrentPlayerData;
		component.SetState(LeaderboardManager.LeaderboardItemType.PLAYER);
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x00077358 File Offset: 0x00075558
	private void DisplayTimer()
	{
		if (this._currentLeaderboard != null)
		{
			int num = this._currentLeaderboard.End - global::EB.Time.Now;
			int num2 = 86400;
			if ((num < this._lastTimerSeconds || this._lastTimerSeconds <= 0) && num > 0)
			{
				this._lastTimerSeconds = num;
				int num3 = Mathf.FloorToInt((float)this._lastTimerSeconds / (float)num2);
				int num4 = Mathf.FloorToInt((float)this._lastTimerSeconds % (float)num2 / 3600f);
				int num5 = Mathf.FloorToInt((float)(this._lastTimerSeconds - num3 * num2 - num4 * 60 * 60) / 60f);
				int num6 = this._lastTimerSeconds - num3 * num2 - num4 * 60 * 60 - num5 * 60;
				this._timerLabel.GetComponent<UILabel>().text = string.Concat(new string[]
				{
					(num3 <= 0) ? string.Empty : (num3.ToString() + "D "),
					num4.ToString(),
					":",
					(num5 >= 10) ? num5.ToString() : ("0" + num5.ToString()),
					":",
					(num6 >= 10) ? num6.ToString() : ("0" + num6.ToString())
				});
			}
			else if (this._currentLeaderboard.IsOver())
			{
				this._timerLabel.GetComponent<UILabel>().text = "ID_UI_LEADERBOARD_ENDED";
			}
			else if (num <= 0)
			{
				this._timerLabel.GetComponent<UILabel>().text = "-";
			}
		}
	}

	// Token: 0x06001357 RID: 4951 RVA: 0x00077508 File Offset: 0x00075708
	private float GetLeaderboardSize()
	{
		if (this._contentState != LeaderboardUI.LeaderboardState.INFO)
		{
			return this._listObject.ListHeight;
		}
		if (this._longDescription != null)
		{
			return NGUIMath.CalculateRelativeWidgetBounds(this._longDescriptionContainer.gameObject.transform, this._longDescription.gameObject.transform).size.y;
		}
		return 0f;
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x0007757C File Offset: 0x0007577C
	private float GetScrollAmount()
	{
		UIPanel uipanel = ((this._contentState != LeaderboardUI.LeaderboardState.INFO) ? this._mainPanel : this._longDescriptionContainer.GetComponent<UIPanel>());
		float num = ((uipanel.clipRange.y <= 1f) ? uipanel.clipRange.y : 1f);
		float w = uipanel.clipRange.w;
		float leaderboardSize = this.GetLeaderboardSize();
		return Mathf.Abs(num) / (leaderboardSize - w);
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x00077600 File Offset: 0x00075800
	private void GreyAllTabIcons()
	{
		this._leaderboardTabImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		this._prizeListTabImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		this._globalRankTabImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		this._prizeClaimTabImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		this._infoTabImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x000776C4 File Offset: 0x000758C4
	private void LoadTexture(string textureName, global::EB.Action<Texture2D> callback)
	{
		TexturePoolManager.Instance.LoadTexture(textureName, this, callback);
		if (!this._loadedTextures.Contains(textureName))
		{
			this._loadedTextures.Add(textureName);
		}
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x000776FC File Offset: 0x000758FC
	private void OnLeaderboardClosed()
	{
		this._closed = true;
		ScreenManager.Instance.CloseScreen("LeaderboardUI");
		this.OnDestory();
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x0007771C File Offset: 0x0007591C
	private void OnBackClicked()
	{
		this.OnLeaderboardClosed();
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x00077724 File Offset: 0x00075924
	private void OnTournamentIconLoaded(Texture2D t)
	{
		if (this._tournamentLogo != null && t != null)
		{
			this._tournamentLogo.GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x00077760 File Offset: 0x00075960
	private void OnHeaderImageLoaded(Texture2D t)
	{
		if (t != null)
		{
			NGUITools.SetActive(this._tournyTexture, true);
			this._tournyTexture.GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x04001323 RID: 4899
	public const int CLAIM_PRIZE_TIME = 30;

	// Token: 0x04001324 RID: 4900
	private const float _leaderboardTabGlowYPos = 230f;

	// Token: 0x04001325 RID: 4901
	private const float _prizeListTabGlowYPos = 90f;

	// Token: 0x04001326 RID: 4902
	private const float _globalRankTabGlowYPos = -60f;

	// Token: 0x04001327 RID: 4903
	private const float _claimPrizeTabGlowYPos = -205f;

	// Token: 0x04001328 RID: 4904
	private const float _infoTabGlowYPos = -345f;

	// Token: 0x04001329 RID: 4905
	public GameObject LeaderboardPanelPrefab;

	// Token: 0x0400132A RID: 4906
	public DynamicListItem ListItemPrefab;

	// Token: 0x0400132B RID: 4907
	public DynamicListItem PrizeClaimPrefab;

	// Token: 0x0400132C RID: 4908
	public GameObject LBDescriptionBulletPoint;

	// Token: 0x0400132D RID: 4909
	public global::EB.Action OnLeaderboardLoaded;

	// Token: 0x0400132E RID: 4910
	private string _tournamentTextureName = "ui_misc/tournament_icon";

	// Token: 0x0400132F RID: 4911
	private string _prizeTabHeaderBG = "ui_misc/LH_prizes_1024";

	// Token: 0x04001330 RID: 4912
	private NotificationBadge _prizeBadge;

	// Token: 0x04001331 RID: 4913
	private UISprite _claimAllButtonSprite;

	// Token: 0x04001332 RID: 4914
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x04001333 RID: 4915
	private bool _extended;

	// Token: 0x04001334 RID: 4916
	private GameObject _leaderboardTab;

	// Token: 0x04001335 RID: 4917
	private LeaderboardUI.LeaderboardState _contentState;

	// Token: 0x04001336 RID: 4918
	private LeaderboardManager.Leaderboard _currentLeaderboard;

	// Token: 0x04001337 RID: 4919
	private UIDraggablePanel _dragPanel;

	// Token: 0x04001338 RID: 4920
	private GameObject _mainPanelContainer;

	// Token: 0x04001339 RID: 4921
	private GameObject _longDescriptionContainer;

	// Token: 0x0400133A RID: 4922
	private UILabel _longDescription;

	// Token: 0x0400133B RID: 4923
	private UIPanel _mainPanel;

	// Token: 0x0400133C RID: 4924
	private DynamicListObject _listObject;

	// Token: 0x0400133D RID: 4925
	private UIGrid _grid;

	// Token: 0x0400133E RID: 4926
	private Vector4 _panelClipRange;

	// Token: 0x0400133F RID: 4927
	private Vector3 _panelOrigPos;

	// Token: 0x04001340 RID: 4928
	private int _lastTimerSeconds;

	// Token: 0x04001341 RID: 4929
	private List<string> _leaderboardIDs;

	// Token: 0x04001342 RID: 4930
	private int _currentLeaderboardIndex;

	// Token: 0x04001343 RID: 4931
	private bool _isInit = true;

	// Token: 0x04001344 RID: 4932
	private bool _closed;

	// Token: 0x04001345 RID: 4933
	private bool _loadComplete;

	// Token: 0x04001346 RID: 4934
	private UIDraggablePanel _draggablePanel;

	// Token: 0x04001347 RID: 4935
	private float _scrollDampFactor = 0.05f;

	// Token: 0x04001348 RID: 4936
	private LeaderboardUI.LeaderboardState _currentState;

	// Token: 0x04001349 RID: 4937
	private LeaderboardUI.LeaderboardState _previousState = LeaderboardUI.LeaderboardState.PRIZE_LIST;

	// Token: 0x0400134A RID: 4938
	private GameObject _header;

	// Token: 0x0400134B RID: 4939
	private GameObject _titleObject;

	// Token: 0x0400134C RID: 4940
	private GameObject _titleLabel;

	// Token: 0x0400134D RID: 4941
	private GameObject _tournyLogo;

	// Token: 0x0400134E RID: 4942
	private GameObject _bonusPoolObj;

	// Token: 0x0400134F RID: 4943
	private GameObject _timerObj;

	// Token: 0x04001350 RID: 4944
	private GameObject _currentRankObj;

	// Token: 0x04001351 RID: 4945
	private GameObject _timerLabel;

	// Token: 0x04001352 RID: 4946
	private GameObject _tournyDescLabel;

	// Token: 0x04001353 RID: 4947
	private GameObject _tournyTexture;

	// Token: 0x04001354 RID: 4948
	private GameObject _bonusPoolLabelValue;

	// Token: 0x04001355 RID: 4949
	private GameObject _racewarsLogo;

	// Token: 0x04001356 RID: 4950
	private GameObject _tournamentLogo;

	// Token: 0x04001357 RID: 4951
	private GameObject _prizeListLogo;

	// Token: 0x04001358 RID: 4952
	private GameObject _trialsLogo;

	// Token: 0x04001359 RID: 4953
	private GameObject _claimAllButton;

	// Token: 0x0400135A RID: 4954
	private GameObject _globalLBPlayerContainer;

	// Token: 0x0400135B RID: 4955
	private GameObject _arrows;

	// Token: 0x0400135C RID: 4956
	private GameObject _imageBar;

	// Token: 0x0400135D RID: 4957
	private GameObject _tabs;

	// Token: 0x0400135E RID: 4958
	private GameObject _activeTabGlow;

	// Token: 0x0400135F RID: 4959
	private UITexture _leaderboardTabImage;

	// Token: 0x04001360 RID: 4960
	private UITexture _prizeListTabImage;

	// Token: 0x04001361 RID: 4961
	private UITexture _globalRankTabImage;

	// Token: 0x04001362 RID: 4962
	private UITexture _prizeClaimTabImage;

	// Token: 0x04001363 RID: 4963
	private UISprite _infoTabImage;

	// Token: 0x04001364 RID: 4964
	private GameObject _scrollBarObj;

	// Token: 0x04001365 RID: 4965
	private UIScrollBar _scrollBar;

	// Token: 0x020002AC RID: 684
	public enum LeaderboardState
	{
		// Token: 0x04001367 RID: 4967
		LEADERBOARD,
		// Token: 0x04001368 RID: 4968
		PRIZE_LIST,
		// Token: 0x04001369 RID: 4969
		GLOBAL_RANKING,
		// Token: 0x0400136A RID: 4970
		PRIZE_CLAIM,
		// Token: 0x0400136B RID: 4971
		INFO
	}
}
