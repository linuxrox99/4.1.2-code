using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000315 RID: 789
public class TournamentInfoTab : MonoBehaviour
{
	// Token: 0x170002FA RID: 762
	// (get) Token: 0x0600184B RID: 6219 RVA: 0x000A6D28 File Offset: 0x000A4F28
	// (set) Token: 0x0600184C RID: 6220 RVA: 0x000A6D30 File Offset: 0x000A4F30
	public int TournamentClickedIndex { get; private set; }

	// Token: 0x0600184D RID: 6221 RVA: 0x000A6D3C File Offset: 0x000A4F3C
	private void Awake()
	{
		global::LeaderboardManager.Instance.SetupLeaderboardData();
		this._latest = TournamentManager.Instance.Latest;
		this._restXp = TournamentManager.Instance.RestXpInfo;
		this._header = Util.GetObjectExactMatch(base.gameObject, "HeaderHolder");
		this._labelBonus = Util.GetObjectExactMatch(base.gameObject, "Label_BonusPool").GetComponent<UILabel>();
		this._labelPoints = Util.GetObjectExactMatch(base.gameObject, "Label_Points").GetComponent<UILabel>();
		this._labelRank = Util.GetObjectExactMatch(base.gameObject, "RankLabel").GetComponent<UILabel>();
		this._bonusPoolHolder = Util.GetObjectExactMatch(base.gameObject, "BonusPoolInfo");
		this._infoBtn = Util.GetObjectExactMatch(base.gameObject, "InfoButton");
		this._dots = Util.GetObjectExactMatch(base.gameObject, "Dots");
		this._animation = Util.GetObjectExactMatch(base.gameObject, "GlobalHolder").GetComponent<TweenPosition>();
		this._currentEventIndex = 0;
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x000A6E40 File Offset: 0x000A5040
	private void Start()
	{
		this._events = Hub.Instance.EventsManager.GetAllEvents();
		this._labelPoints.text = "ID_UI_TOURNAMENT_BONUS_POOL";
		UILabel labelPoints = this._labelPoints;
		string text;
		if (this._restXp.Current > 0)
		{
			int num = this._restXp.Current;
			text = num.ToString();
		}
		else
		{
			text = "0";
		}
		labelPoints.text = text;
		if (this._restXp == null || !this._restXp.Active)
		{
			NGUITools.SetActive(this._bonusPoolHolder, false);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "BG");
			objectExactMatch.transform.localScale = new Vector3(objectExactMatch.transform.localScale.x, 107f, objectExactMatch.transform.localScale.z);
			this._infoBtn.transform.localPosition = new Vector3(this._infoBtn.transform.localPosition.x, -88f, this._infoBtn.transform.localPosition.z);
		}
		if (this._events.Count <= 0 || global::LeaderboardManager.Instance.AllEventsOver())
		{
			NGUITools.SetActive(this._header, false);
			NGUITools.SetActive(this._labelRank.gameObject, false);
			this._infoBtn.gameObject.transform.localPosition = new Vector3(this._infoBtn.transform.localPosition.x, 20f, this._infoBtn.transform.localPosition.z);
			UILabel component = Util.GetObjectExactMatch(this._infoBtn, "Label").GetComponent<UILabel>();
			if (component != null)
			{
				if (global::LeaderboardManager.Instance.GetPrizeCount(true) > 0)
				{
					component.text = "ID_UI_LEADERBOARD_CLAIM";
				}
				else
				{
					component.text = "ID_UI_LEADERBOARD_ENDED";
				}
			}
		}
		for (int i = 0; i < 3; i++)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._dots, "Dot" + i.ToString());
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, false);
			}
		}
		if (this._events != null && this._events.Count > 0)
		{
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "TournyInfoContainer0");
			this._currentEventData = objectExactMatch3;
			for (int j = 0; j < 3; j++)
			{
				if (j < this._events.Count)
				{
					EventsEvent eventsEvent = this._events[j];
					GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "TournyInfoContainer" + j.ToString());
					GameObject objectExactMatch5 = Util.GetObjectExactMatch(objectExactMatch4, "Icon_Racewars");
					GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch4, "Icon_Tournament");
					GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch4, "Icon_Trials");
					UILabel component2 = Util.GetObjectExactMatch(objectExactMatch4, "Label_Title").GetComponent<UILabel>();
					if (eventsEvent.Type == "racewars")
					{
						component2.text = "ID_UI_RACEWARS_RACEWARS";
						NGUITools.SetActive(objectExactMatch5, true);
						NGUITools.SetActive(objectExactMatch6, false);
						NGUITools.SetActive(objectExactMatch7, false);
					}
					else if (eventsEvent.Type == "fast_trials")
					{
						component2.text = "ID_UI_MAP_TITLE_RACE_WARS_TRIALS";
						NGUITools.SetActive(objectExactMatch5, false);
						NGUITools.SetActive(objectExactMatch6, false);
						NGUITools.SetActive(objectExactMatch7, true);
					}
					else
					{
						component2.text = "ID_UI_TOURNAMENT";
						NGUITools.SetActive(objectExactMatch5, false);
						NGUITools.SetActive(objectExactMatch6, true);
						NGUITools.SetActive(objectExactMatch7, false);
						this.LoadBannerTexture(objectExactMatch4, this._tournamentTextureName);
					}
				}
			}
			this.UpdateBonusPool();
			this.UpdateRankLabel();
			this.SetupMultiEventDots();
			base.StartCoroutine("RunMultiEventTween");
		}
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x000A7224 File Offset: 0x000A5424
	private void LoadBannerTexture(GameObject tournyInfo, string textureName)
	{
		if (tournyInfo != null)
		{
			UITexture texture = Util.GetObjectExactMatch(tournyInfo, "Icon_Tournament").GetComponent<UITexture>();
			this._loadedTextures.Add(textureName);
			TexturePoolManager.Instance.LoadTexture(textureName, this, delegate(Texture2D t)
			{
				texture.mainTexture = t;
			});
		}
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x000A7280 File Offset: 0x000A5480
	private void Update()
	{
		this.UpdateTimeRemaining();
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x000A7288 File Offset: 0x000A5488
	private void SetupMultiEventDots()
	{
		if (this._events == null || this._events.Count <= 1)
		{
			NGUITools.SetActive(this._dots, false);
			return;
		}
		for (int i = 0; i < this._events.Count; i++)
		{
			if (this._events.Count > i)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._dots, "Dot" + i.ToString());
				if (objectExactMatch != null)
				{
					NGUITools.SetActive(objectExactMatch, true);
				}
				if (i == this._currentEventIndex)
				{
					objectExactMatch.GetComponent<UISprite>().alpha = 1f;
				}
				else
				{
					objectExactMatch.GetComponent<UISprite>().alpha = 0.5f;
				}
			}
		}
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x000A734C File Offset: 0x000A554C
	private void UpdateTimeRemaining()
	{
		if (this._events == null || this._events.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < this._events.Count; i++)
		{
			int num = this.TimeLeft(i);
			int num2 = num / this._secondsInDay;
			if (num <= 0)
			{
				num = 0;
				num2 = 0;
			}
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TournyInfoContainer" + i.ToString());
			string text = Localizer.FormatTime(num % this._secondsInDay, true);
			UIUtils.SetLabelContents(objectExactMatch, "Label_Time", Localizer.Format("ID_UI_RACEWARS_INFO_TIME_LEFT", new object[] { num2, text }));
		}
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x000A7408 File Offset: 0x000A5608
	private int TimeLeft(int eventIndex)
	{
		if (this._events.Count <= eventIndex)
		{
			return 0;
		}
		return this._events[eventIndex].End - global::EB.Time.Now;
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x000A7440 File Offset: 0x000A5640
	private void UpdateRankLabel()
	{
		global::LeaderboardManager.Leaderboard leaderboard = null;
		if (this._events.Count > this._currentEventIndex)
		{
			leaderboard = global::LeaderboardManager.Instance.GetLeaderboardByID(this._events[this._currentEventIndex].Id);
		}
		this._labelRank.text = ((leaderboard == null || leaderboard.CurrentPlayerData.Rank <= 0) ? "-" : leaderboard.CurrentPlayerData.Rank.ToString());
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x000A74C8 File Offset: 0x000A56C8
	private void UpdateBonusPool()
	{
		if (this._events[this._currentEventIndex].Type != "racewars" && this._restXp.Active)
		{
			NGUITools.SetActive(this._bonusPoolHolder, true);
			UILabel labelPoints = this._labelPoints;
			string text;
			if (this._restXp.Current > 0)
			{
				int num = this._restXp.Current;
				text = num.ToString();
			}
			else
			{
				text = "0";
			}
			labelPoints.text = text;
		}
		else
		{
			NGUITools.SetActive(this._bonusPoolHolder, false);
			this._labelPoints.text = "-";
		}
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x000A7570 File Offset: 0x000A5770
	private IEnumerator RunMultiEventTween()
	{
		if (this._events.Count <= 1)
		{
			yield break;
		}
		for (;;)
		{
			yield return new WaitForSeconds(this._showEventSeconds);
			this._currentEventIndex = (this._currentEventIndex + 1) % this._events.Count;
			this.TournamentClickedIndex = this._currentEventIndex;
			GameObject nextEventData = Util.GetObjectExactMatch(base.gameObject, "TournyInfoContainer" + this._currentEventIndex.ToString());
			TweenPosition currentTP = this._currentEventData.GetComponent<TweenPosition>();
			TweenPosition nextTP = nextEventData.GetComponent<TweenPosition>();
			if (currentTP != null)
			{
				currentTP.enabled = false;
				currentTP.from = this._multiEventOnPoint;
				currentTP.to = this._multiEventEndPoint;
				currentTP.Reset();
				currentTP.enabled = true;
			}
			if (nextTP != null)
			{
				nextTP.enabled = false;
				nextTP.from = this._multiEventStartPoint;
				nextTP.to = this._multiEventOnPoint;
				nextTP.Reset();
				nextTP.enabled = true;
			}
			yield return new WaitForSeconds(currentTP.delay);
			this.UpdateBonusPool();
			this.UpdateRankLabel();
			this.SetupMultiEventDots();
			this._currentEventData = nextEventData;
		}
		yield break;
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x000A758C File Offset: 0x000A578C
	public void DisplayTournamentInfo()
	{
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			Coroutines.Run(this.AnimateTournamentTab());
		}
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x000A75AC File Offset: 0x000A57AC
	public IEnumerator AnimateTournamentTab()
	{
		if (this._animation == null || this._isAnimating)
		{
			this._rerunAnimation = !this._rerunAnimation;
			yield break;
		}
		while (this._rerunAnimation)
		{
			this._rerunAnimation = false;
			this._isAnimating = true;
			this._isTabOpen = !this._isTabOpen;
			this._animation.Play(this._isTabOpen);
			yield return new WaitForSeconds(this._animation.duration);
			this._isAnimating = false;
		}
		this._rerunAnimation = true;
		yield break;
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x000A75C8 File Offset: 0x000A57C8
	public void OnInfoClicked()
	{
		if (!this._allowInput || this._isAnimating || !this._isTabOpen)
		{
			return;
		}
		ScreenManager.Instance.OpenScreen("LeaderboardUI", true);
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x000A7600 File Offset: 0x000A5800
	public void OnDestroy()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x040018D5 RID: 6357
	private TournamentManager.TournamentInfo _latest;

	// Token: 0x040018D6 RID: 6358
	private TournamentManager.RestXp _restXp;

	// Token: 0x040018D7 RID: 6359
	private UILabel _labelBonus;

	// Token: 0x040018D8 RID: 6360
	private UILabel _labelPoints;

	// Token: 0x040018D9 RID: 6361
	private UILabel _labelRank;

	// Token: 0x040018DA RID: 6362
	private GameObject _bonusPoolHolder;

	// Token: 0x040018DB RID: 6363
	private GameObject _infoBtn;

	// Token: 0x040018DC RID: 6364
	private GameObject _dots;

	// Token: 0x040018DD RID: 6365
	private GameObject _header;

	// Token: 0x040018DE RID: 6366
	private TweenPosition _animation;

	// Token: 0x040018DF RID: 6367
	private bool _isAnimating;

	// Token: 0x040018E0 RID: 6368
	private bool _rerunAnimation = true;

	// Token: 0x040018E1 RID: 6369
	private string _tournamentTextureName = "ui_misc/tournament_icon";

	// Token: 0x040018E2 RID: 6370
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x040018E3 RID: 6371
	private int _secondsInDay = 86400;

	// Token: 0x040018E4 RID: 6372
	private Vector3 _multiEventStartPoint = new Vector3(260f, 0f, 0f);

	// Token: 0x040018E5 RID: 6373
	private Vector3 _multiEventOnPoint = new Vector3(0f, 0f, 0f);

	// Token: 0x040018E6 RID: 6374
	private Vector3 _multiEventEndPoint = new Vector3(-260f, 0f, 0f);

	// Token: 0x040018E7 RID: 6375
	private bool _isTabOpen;

	// Token: 0x040018E8 RID: 6376
	public bool _allowInput;

	// Token: 0x040018E9 RID: 6377
	private GameObject _currentEventData;

	// Token: 0x040018EA RID: 6378
	private List<EventsEvent> _events;

	// Token: 0x040018EB RID: 6379
	private int _currentEventIndex;

	// Token: 0x040018EC RID: 6380
	private float _showEventSeconds = 5f;
}
