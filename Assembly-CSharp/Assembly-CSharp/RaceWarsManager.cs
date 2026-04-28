using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000184 RID: 388
public class RaceWarsManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0002E6B4 File Offset: 0x0002C8B4
	// (set) Token: 0x060007FA RID: 2042 RVA: 0x0002E6BC File Offset: 0x0002C8BC
	public static RaceWarsManager Instance { get; private set; }

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060007FB RID: 2043 RVA: 0x0002E6C4 File Offset: 0x0002C8C4
	public float EliteCarMulti
	{
		get
		{
			return this._eliteCarMulti;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060007FC RID: 2044 RVA: 0x0002E6D4 File Offset: 0x0002C8D4
	// (set) Token: 0x060007FD RID: 2045 RVA: 0x0002E6E4 File Offset: 0x0002C8E4
	public bool CompletedFTE
	{
		get
		{
			return this._RaceWarsFTE;
		}
		set
		{
			this._RaceWarsFTE = value;
			this.Save();
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060007FE RID: 2046 RVA: 0x0002E6FC File Offset: 0x0002C8FC
	// (set) Token: 0x060007FF RID: 2047 RVA: 0x0002E70C File Offset: 0x0002C90C
	public bool ShowedDifficultyWarning
	{
		get
		{
			return this._showedDifficultyWarning;
		}
		set
		{
			this._showedDifficultyWarning = value;
			this.Save();
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000800 RID: 2048 RVA: 0x0002E724 File Offset: 0x0002C924
	// (set) Token: 0x06000801 RID: 2049 RVA: 0x0002E734 File Offset: 0x0002C934
	public bool RuningLastTutorial
	{
		get
		{
			return this._RuningLastTutorial;
		}
		set
		{
			this._RuningLastTutorial = value;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x06000802 RID: 2050 RVA: 0x0002E744 File Offset: 0x0002C944
	public bool Reporting
	{
		get
		{
			return this._reporting;
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x06000803 RID: 2051 RVA: 0x0002E74C File Offset: 0x0002C94C
	public bool ErrorReporting
	{
		get
		{
			return this._errorReporting;
		}
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x06000804 RID: 2052 RVA: 0x0002E754 File Offset: 0x0002C954
	// (set) Token: 0x06000805 RID: 2053 RVA: 0x0002E75C File Offset: 0x0002C95C
	public RaceWarsManager.RaceWarsOpponent CurrentOpponent
	{
		get
		{
			return this._raceWarsOpponent;
		}
		set
		{
			this._raceWarsOpponent = value;
			RaceManager.Instance.AiCarRecipe = this._raceWarsOpponent.carRecord.recipe;
		}
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000806 RID: 2054 RVA: 0x0002E780 File Offset: 0x0002C980
	public List<CarManager.CarRecord> Opponents
	{
		get
		{
			return this._opponentRecords;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000807 RID: 2055 RVA: 0x0002E788 File Offset: 0x0002C988
	public bool isSearchingOpponents
	{
		get
		{
			return this._searchingOpponents;
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0002E790 File Offset: 0x0002C990
	private void Awake()
	{
		RaceWarsManager.Instance = this;
		this._challengeInfo = new RaceWarsManager.ChallengeInfo(Tuning.Instance.RaceWarsOpponentsPerChallenge, Profile.Instance.Recipe.CarClass);
		global::EB.Debug.Log(this._challengeInfo.carClass, new object[0]);
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0002E7F4 File Offset: 0x0002C9F4
	private void Start()
	{
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			this._cachedFoundRecords[car_CLASS] = new List<CarManager.CarRecord>();
		}
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"Displayed Time = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			"  Challenge class = ",
			this.RWChallengeInfo.carClass
		}), new object[0]);
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x0002E8C4 File Offset: 0x0002CAC4
	public void Initialize()
	{
		global::EB.Debug.Log("Initializing", new object[0]);
		this.RaceWars();
		this.MyRaceWarsInfo();
		this.SetupPlayerAttributes();
		CarManager.Instance.UpdateEliteTuningData();
		if (this.RaceWarsOn && (this._challengeInfo.raceStarted || this._raceWarsPlayerInfo.currentStreak >= Tuning.Instance.RaceWarsStreakCap))
		{
			global::EB.Debug.Log("raceStarted", new object[0]);
			this.ReportReset();
		}
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x0002E950 File Offset: 0x0002CB50
	public void Refresh()
	{
		this.RefreshRaceWars();
		this.RefreshMyRaceWarsInfo();
		this.SetupPlayerAttributes();
		CarManager.Instance.UpdateEliteTuningData();
		if (this.RaceWarsOn && (this._challengeInfo.raceStarted || this._raceWarsPlayerInfo.currentStreak >= Tuning.Instance.RaceWarsStreakCap))
		{
			global::EB.Debug.Log("raceStarted", new object[0]);
			this.ReportReset();
		}
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x0002E9CC File Offset: 0x0002CBCC
	private void RaceWars()
	{
		Hashtable hashtable = new Hashtable();
		hashtable = Dot.Object("racewars", this._hub.LoginManager.LoginData, null);
		this.BuildRaceWarsData(hashtable);
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x0002EA04 File Offset: 0x0002CC04
	private void RefreshRaceWars()
	{
		Request request = this._hub.ApiEndPoint.Get("/racewars/latest");
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.BuildRaceWarsData(response.hashtable);
			}
		}));
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x0002EA4C File Offset: 0x0002CC4C
	private void BuildRaceWarsData(Hashtable racewars)
	{
		if (racewars == null)
		{
			return;
		}
		if (this._eventId != Dot.String("id", racewars, string.Empty))
		{
			this.ShowedDifficultyWarning = false;
		}
		this._eventId = Dot.String("id", racewars, string.Empty);
		this._eventName = Dot.String("name", racewars, string.Empty);
		this._ended = Dot.Bool("ended", racewars, true);
		this._eventStartTime = Dot.Integer("starts", racewars, 0);
		this._eventEndTime = Dot.Integer("ends", racewars, 0);
		this._streakMStonesInfo = Dot.Array("streak_milestones", racewars, new ArrayList());
		this._pointMStonesInfo = Dot.Array("point_milestones", racewars, new ArrayList());
		this._eliteCarMulti = Dot.Single("eliteCarMulti", racewars, 0f);
		RaceWarsManager.CompareMilestones compareMilestones = new RaceWarsManager.CompareMilestones("streak");
		this._streakMStonesInfo.Sort(compareMilestones);
		compareMilestones = new RaceWarsManager.CompareMilestones("point");
		this._pointMStonesInfo.Sort(compareMilestones);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x0002EB70 File Offset: 0x0002CD70
	private void MyRaceWarsInfo()
	{
		Hashtable hashtable = new Hashtable();
		hashtable = Dot.Object("myRacewarInfo", this._hub.LoginManager.LoginData, null);
		this.BuildMyRaceWarsInfo(hashtable);
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x0002EBA8 File Offset: 0x0002CDA8
	private void RefreshMyRaceWarsInfo()
	{
		Request request = this._hub.ApiEndPoint.Get("/racewars/myInfo");
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.BuildMyRaceWarsInfo(response.hashtable);
			}
		}));
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x0002EBF0 File Offset: 0x0002CDF0
	private void BuildMyRaceWarsInfo(Hashtable myRaceWarsInfo)
	{
		if (myRaceWarsInfo == null)
		{
			return;
		}
		int num = Dot.Integer("bestStreak", myRaceWarsInfo, 0);
		int num2 = Dot.Integer("currentStreak", myRaceWarsInfo, 0);
		int num3 = Dot.Integer("score", myRaceWarsInfo, 0);
		int num4 = Dot.Integer("rank", myRaceWarsInfo, 0);
		Hashtable hashtable = Dot.Object("nextpm", myRaceWarsInfo, new Hashtable());
		int num5 = Dot.Integer("point", hashtable, 0);
		ArrayList arrayList = Dot.Array("items", hashtable, new ArrayList());
		List<RaceWarsManager.MileStoneReward> list = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj in arrayList)
		{
			string text = Dot.String("n", obj, string.Empty);
			int num6 = Dot.Integer("q", obj, 0);
			int num7 = Dot.Integer("t", obj, 0);
			global::EB.Debug.Log(string.Concat(new object[] { "Point reward ", text, " x ", num6, "; Type = ", num7 }), new object[0]);
			list.Add(new RaceWarsManager.MileStoneReward(text, num6, num7));
		}
		Hashtable hashtable2 = Dot.Object("nextsm", myRaceWarsInfo, new Hashtable());
		int num8 = Dot.Integer("streak", hashtable2, 0);
		ArrayList arrayList2 = Dot.Array("items", hashtable2, new ArrayList());
		List<RaceWarsManager.MileStoneReward> list2 = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj2 in arrayList2)
		{
			string text2 = Dot.String("n", obj2, string.Empty);
			int num9 = Dot.Integer("q", obj2, 0);
			int num10 = Dot.Integer("t", obj2, 0);
			global::EB.Debug.Log(string.Concat(new object[] { "Streak reward ", text2, " x ", num9, "; Type = ", num10 }), new object[0]);
			list2.Add(new RaceWarsManager.MileStoneReward(text2, num9, num10));
		}
		this._raceWarsPlayerInfo = new RaceWarsManager.RaceWarsPlayerInfo(num, num2, num3, num5, num8, list, list2, num4);
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x0002EE8C File Offset: 0x0002D08C
	private void SetupPlayerAttributes()
	{
		this._playerAttributes = new Hashtable();
		this._playerAttributes["level"] = Profile.Instance.Level;
		this._playerAttributes["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		this._playerAttributes["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		this._playerAttributes["totalXp"] = Profile.Instance.XP;
		this._playerAttributes["totalCoins"] = Profile.Instance.SoftCurrency;
		this._playerAttributes["carTID"] = Profile.Instance.Recipe.TournamentID;
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x0002EF68 File Offset: 0x0002D168
	public void ReportResult(bool won)
	{
		this.SetupPlayerAttributes();
		this._reporting = true;
		this._errorReporting = false;
		this._challengeInfo.eventPointReward = ((!won) ? 0 : this._challengeInfo.eventPointReward);
		if (!this._playerAttributes.ContainsKey("recipe"))
		{
			this._playerAttributes["recipe"] = Profile.Instance.Recipe.ToHashtable();
		}
		Request request = this._hub.ApiEndPoint.Post("/racewars/report");
		request.AddData("api", RaceWarsManager.ApiVersion);
		request.AddData("id", this._eventId);
		request.AddData("win", won);
		request.AddData("player", this._playerAttributes);
		request.AddData("opponent", this.CurrentOpponent.OpponentAttributes);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				this._raceWarsPlayerInfo.eventPoints = Dot.Integer("s", hashtable, 0);
				this._raceWarsPlayerInfo.rank = Dot.Integer("r", hashtable, 0);
				this.UpdateMileStones();
				global::EB.Debug.Log("My next streak mStone is " + this._raceWarsPlayerInfo.nextStkMStone, new object[0]);
				global::EB.Debug.Log("My Streak is " + this._raceWarsPlayerInfo.currentStreak, new object[0]);
				global::EB.Debug.Log("My rank is " + this._raceWarsPlayerInfo.rank, new object[0]);
				global::EB.Debug.Log("I have " + this._raceWarsPlayerInfo.eventPoints + " points", new object[0]);
				global::EB.Debug.Log("My next point mStone is " + this._raceWarsPlayerInfo.nextPtsMStone, new object[0]);
				if (won)
				{
					this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
					global::EB.Debug.Log("Got a server response - ReportWin " + response.sucessful, new object[0]);
					if (this._raceWarsPlayerInfo.currentStreak % 3 == 0)
					{
						this.RWChallengeInfo.ResetChallenge();
					}
					else
					{
						this.RWChallengeInfo.SetRaceCompleted();
					}
				}
				else
				{
					this.RWChallengeInfo.ResetChallenge();
					this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.LOST;
					global::EB.Debug.Log("Got a server response - ReportLoss " + response.sucessful, new object[0]);
				}
				this.UpdateMileStones();
				this.Save();
			}
			else
			{
				this._errorReporting = true;
				global::EB.Debug.Log("Error No response on Reporting Race Wars result", new object[0]);
			}
			this._reporting = false;
		}));
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x0002F0A8 File Offset: 0x0002D2A8
	public void ReportTimeOut()
	{
		this.SetupPlayerAttributes();
		Request request = this._hub.ApiEndPoint.Post("/racewars/timeout");
		request.AddData("id", this._eventId);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				global::EB.Debug.Log(Dot.Integer("streak", hashtable, 0), new object[0]);
				this.UpdateMileStones();
				this.RWChallengeInfo.ResetChallenge();
				this.Save();
			}
			else
			{
				global::EB.Debug.Log("Error No response on Reporting Race Wars timeout", new object[0]);
			}
		}));
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x0002F118 File Offset: 0x0002D318
	public void ReportReset()
	{
		this.SetupPlayerAttributes();
		Request request = this._hub.ApiEndPoint.Post("/racewars/reset");
		request.AddData("id", this._eventId);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				global::EB.Debug.Log(Dot.Integer("streak", hashtable, 0), new object[0]);
				this.UpdateMileStones();
				this.RWChallengeInfo.ResetChallenge();
				this.Save();
			}
			else
			{
				global::EB.Debug.Log("Error No response on Reporting Race Wars reset", new object[0]);
			}
		}));
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000816 RID: 2070 RVA: 0x0002F188 File Offset: 0x0002D388
	public string EventID
	{
		get
		{
			return this._eventId;
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000817 RID: 2071 RVA: 0x0002F190 File Offset: 0x0002D390
	public string RaceWarsEventName
	{
		get
		{
			return this._eventName;
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000818 RID: 2072 RVA: 0x0002F198 File Offset: 0x0002D398
	public bool RaceWarsOn
	{
		get
		{
			this._ended = global::EB.Time.Now > this._eventEndTime;
			return !this._ended;
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000819 RID: 2073 RVA: 0x0002F1C8 File Offset: 0x0002D3C8
	public int RaceWarsEventStartTime
	{
		get
		{
			return this._eventStartTime;
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x0600081A RID: 2074 RVA: 0x0002F1D8 File Offset: 0x0002D3D8
	public int RaceWarsEventEndTime
	{
		get
		{
			return this._eventEndTime;
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600081B RID: 2075 RVA: 0x0002F1E8 File Offset: 0x0002D3E8
	public RaceWarsManager.RaceWarsPlayerInfo PlayerInfo
	{
		get
		{
			return this._raceWarsPlayerInfo;
		}
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public bool ShouldDisplayInfoTab()
	{
		return false;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x0002F1F4 File Offset: 0x0002D3F4
	private void UpdateMileStones()
	{
		if (!this.RaceWarsOn)
		{
			return;
		}
		this._raceWarsPlayerInfo.nextPtsMStone = this.GetNextMileStone(RaceWarsManager.REWARD_TYPE.POINT);
		this._raceWarsPlayerInfo.nextStkMStone = this.GetNextMileStone(RaceWarsManager.REWARD_TYPE.STREAK);
		this._raceWarsPlayerInfo.nextStkRewards = this.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, this.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK));
		this._raceWarsPlayerInfo.nextPtsRewards = this.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.POINT, this.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.POINT));
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0002F270 File Offset: 0x0002D470
	public int GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE rewardType)
	{
		int num = 0;
		string text = string.Empty;
		ArrayList arrayList = new ArrayList();
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
			num = this._raceWarsPlayerInfo.nextStkMStone;
			text = "streak";
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
			num = this._raceWarsPlayerInfo.nextPtsMStone;
			text = "point";
		}
		int i = 0;
		if (arrayList != null && arrayList.Count > 0)
		{
			while (i < arrayList.Count)
			{
				Hashtable hashtable = (Hashtable)arrayList[i];
				global::EB.Debug.Log("EB.Dot.Integer(key, milestone, 0)  is " + Dot.Integer(text, hashtable, 0), new object[0]);
				if (Dot.Integer(text, hashtable, 0) == num)
				{
					global::EB.Debug.Log("Found My Index", new object[0]);
					return i;
				}
				i++;
			}
			return arrayList.Count - 1;
		}
		return -1;
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0002F364 File Offset: 0x0002D564
	public int GetNextMileStone(RaceWarsManager.REWARD_TYPE rewardType)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		string text = string.Empty;
		if (rewardType != RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
			{
				text = "point";
				arrayList = this._pointMStonesInfo;
				num = this._raceWarsPlayerInfo.eventPoints;
			}
		}
		else
		{
			num = this._raceWarsPlayerInfo.currentStreak;
			arrayList = this._streakMStonesInfo;
			text = "streak";
		}
		if (arrayList != null && arrayList.Count > 0)
		{
			foreach (object obj in arrayList)
			{
				Hashtable hashtable = (Hashtable)obj;
				global::EB.Debug.Log("EB.Dot.Integer(key, milestone, 0)  is " + Dot.Integer(text, hashtable, 0), new object[0]);
				if (Dot.Integer(text, hashtable, 0) > num)
				{
					return Dot.Integer(text, hashtable, 0);
				}
			}
			return Dot.Integer(text, arrayList[arrayList.Count - 1], 0);
		}
		return -1;
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x0002F4AC File Offset: 0x0002D6AC
	public int GetMileStoneAtIndex(RaceWarsManager.REWARD_TYPE rewardType, int index)
	{
		ArrayList arrayList = new ArrayList();
		string text = string.Empty;
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
			text = "streak";
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
			text = "point";
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			return 0;
		}
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= arrayList.Count)
		{
			index = arrayList.Count - 1;
		}
		Hashtable hashtable = (Hashtable)arrayList[index];
		return Dot.Integer(text, hashtable, 0);
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0002F540 File Offset: 0x0002D740
	public List<RaceWarsManager.MileStoneReward> GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE rewardType, int index)
	{
		ArrayList arrayList = new ArrayList();
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			return null;
		}
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= arrayList.Count)
		{
			index = arrayList.Count - 1;
		}
		ArrayList arrayList2 = Dot.Array("items", arrayList[index], new ArrayList());
		if (arrayList2.Count == 0)
		{
			arrayList2 = Dot.Array("items", arrayList[0], new ArrayList());
		}
		List<RaceWarsManager.MileStoneReward> list = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj in arrayList2)
		{
			string text = Dot.String("n", obj, string.Empty);
			int num = Dot.Integer("q", obj, 0);
			int num2 = Dot.Integer("t", obj, 0);
			global::EB.Debug.Log(string.Concat(new object[]
			{
				rewardType.ToString(),
				" reward ",
				text,
				" x ",
				num,
				"; Type = ",
				num2
			}), new object[0]);
			list.Add(new RaceWarsManager.MileStoneReward(text, num, num2));
		}
		return list;
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000822 RID: 2082 RVA: 0x0002F6D8 File Offset: 0x0002D8D8
	public ArrayList StreakMilestones
	{
		get
		{
			return this._streakMStonesInfo;
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000823 RID: 2083 RVA: 0x0002F6E0 File Offset: 0x0002D8E0
	public ArrayList PointMilestones
	{
		get
		{
			return this._pointMStonesInfo;
		}
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000824 RID: 2084 RVA: 0x0002F6E8 File Offset: 0x0002D8E8
	public RaceWarsManager.ChallengeInfo RWChallengeInfo
	{
		get
		{
			return this._challengeInfo;
		}
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000825 RID: 2085 RVA: 0x0002F6F0 File Offset: 0x0002D8F0
	// (set) Token: 0x06000826 RID: 2086 RVA: 0x0002F6F8 File Offset: 0x0002D8F8
	public RaceWarsManager.RACEWARS_CHALLENGE_STATE RaceWarsChallengeState
	{
		get
		{
			return this._raceWarsChallengeState;
		}
		set
		{
			this._raceWarsChallengeState = value;
		}
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x0002F704 File Offset: 0x0002D904
	public void ResetRaceState()
	{
		this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x0002F710 File Offset: 0x0002D910
	public void ResetAll()
	{
		this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x0002F71C File Offset: 0x0002D91C
	public Coroutine FindOpponents(RaceWarsManager.ChallengeInfo challengeInfo, global::EB.Action<List<CarManager.CarRecord>> callback)
	{
		this._opponentRecords = new List<CarManager.CarRecord>();
		if (this._opponentRecords.Count >= challengeInfo.numberOfOpponents)
		{
			global::EB.Debug.Log("Found " + challengeInfo.numberOfOpponents + " records from a chached record list.", new object[0]);
			callback(this._opponentRecords);
			return null;
		}
		this._findCarsCallback = callback;
		return CarManager.Instance.FindOpponents(challengeInfo, Tuning.Instance.OnlineRaceQMileTotalMatch, new Action<RaceWarsManager.ChallengeInfo, List<CarManager.CarRecord>, List<User>>(this.OnMultipleOpponentsFromServer));
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x0002F7A8 File Offset: 0x0002D9A8
	private void OnMultipleOpponentsFromServer(RaceWarsManager.ChallengeInfo challengeInfo, List<CarManager.CarRecord> records, List<User> users)
	{
		global::EB.Debug.Log("Total qMileTime Matches found: " + records.Count, new object[0]);
		if (this._cachedFoundRecords[challengeInfo.carClass].Count > 15)
		{
			this._cachedFoundRecords[challengeInfo.carClass].Clear();
		}
		foreach (CarManager.CarRecord carRecord in records)
		{
			CarManager.CarRecord carRecord2 = new CarManager.CarRecord(carRecord);
			if (!carRecord2.recipe.ValidateRecipe())
			{
				global::EB.Debug.LogError("Invalid recipe! Creating a random one. Bad recipe is:  " + carRecord2.recipe.ToJson(), new object[0]);
				carRecord2.recipe = CarDB.GetRandomRecipeForQuarterMile(challengeInfo.carClass, (challengeInfo.minQMileTime + challengeInfo.maxQMileTime) / 2f, challengeInfo.minQMileTime, challengeInfo.maxQMileTime, true);
			}
			User user = Hub.Instance.UserManager.GetUser(carRecord2.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				global::EB.Debug.LogWarning(string.Concat(new object[]
				{
					"Matched online race qMileTimes: ",
					carRecord2.recipe.Name,
					": ",
					carRecord2.quartermile,
					" ---UserName: ",
					user.Name,
					" ---UserId: ",
					carRecord2.userId
				}), new object[0]);
				this._cachedFoundRecords[challengeInfo.carClass].Add(carRecord2);
			}
		}
		this._opponentRecords = records;
		this._findCarsCallback(this._opponentRecords);
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x0002F97C File Offset: 0x0002DB7C
	public void SetNextRacewarsTrack()
	{
		MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass);
		List<string> raceIds = RaceDB.GetRaceIds(raceClassFromCarClass, RaceDB.RACE_MODE.RACE_WARS, this.CurrentOpponent.raceType);
		Profile.Instance.CurrentRaceId = raceIds[0];
		Profile.Instance.CurrentMapId = MapManager.GetMapId(raceClassFromCarClass, RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG);
		Profile.Instance.Save();
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x0002F9E0 File Offset: 0x0002DBE0
	public IEnumerator PrepareRaceWarsChallenge(string mapId, bool findOpponents = true)
	{
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
		GameObject map = ScreenManager.Instance.FindScreen("MapUI", false);
		MapUI mapUI = null;
		MapTopBarUI mapTopBar = null;
		if (map != null)
		{
			mapUI = map.GetComponent<MapUI>();
			mapUI.IgnoreInput = true;
			mapTopBar = mapUI.GetComponentInChildren<MapTopBarUI>();
			if (mapTopBar != null)
			{
				mapTopBar.ToggleInput(false);
			}
		}
		UICameraController.Instance.ToggleEnableInput(false);
		MapIcon searchIcon = MapManager.Instance.FindChild(mapId).GetComponentInChildren<MapIcon>();
		if (searchIcon != null)
		{
			base.StartCoroutine(searchIcon.AnimateSearchingOpponents());
		}
		this._challengeInfo.carClass = MapManager.GetCarClassFromRaceClass(RaceDB.GetClass(mapId));
		bool shouldSwapCar = Profile.Instance.Recipe.CarClass != this._challengeInfo.carClass;
		if (shouldSwapCar && !this.SwapActiveRecipe())
		{
			if (searchIcon != null)
			{
				searchIcon.StopSearchingAnimation();
			}
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			yield break;
		}
		if (findOpponents)
		{
			base.StartCoroutine(this.GetOpponentsForRace(mapId));
			while (this._searchingOpponents)
			{
				yield return 0;
			}
			yield return base.StartCoroutine(this.TakeScreenshots(this._opponentRecords, shouldSwapCar, RenderQualitySettings.IsSlowDevice()));
		}
		else
		{
			yield return base.StartCoroutine(this.TakeScreenshots(null, shouldSwapCar, RenderQualitySettings.IsSlowDevice()));
		}
		if (searchIcon != null)
		{
			searchIcon.StopSearchingAnimation();
		}
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		if (this._challengeInfo.currOpponents.Count > 0)
		{
			ScreenManager.Instance.OpenScreen("RaceWarsChallengePopupUI", false);
		}
		else
		{
			ScreenManager.Instance.ShowError("ID_UI_ERROR_ONLINE_RECIPE", null);
		}
		yield break;
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x0002FA18 File Offset: 0x0002DC18
	public IEnumerator GetOpponentsForRace(string mapId)
	{
		this._searchingOpponents = true;
		this._challengeInfo.carClass = MapManager.GetCarClassFromRaceClass(RaceDB.GetClass(mapId));
		this.FindOpponents(this._challengeInfo, delegate(List<CarManager.CarRecord> records)
		{
			if (records.Count > 0 || this._retryGetOpponents > 3)
			{
				this._searchingOpponents = false;
				this._retryGetOpponents = 0;
			}
			else
			{
				this._retryGetOpponents++;
				base.StartCoroutine(this.GetOpponentsForRace(mapId));
			}
		});
		yield return null;
		yield break;
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x0002FA44 File Offset: 0x0002DC44
	public IEnumerator TakeScreenshots(List<CarManager.CarRecord> opponentsList, bool swapPlayerCar = false, bool playerCarOnly = false)
	{
		GameObject playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		GameObject playerCar = playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		GameObject screenshotcamera = GameObject.Find("UICarScreenShotCam");
		GameObject screenBG = GameObject.Find("ScreenshotBG");
		Camera cam = screenshotcamera.GetComponent<Camera>();
		Vector3 originalCamEAngles = cam.transform.eulerAngles;
		Vector3 originalCamPos = cam.transform.position;
		Vector3 CarRotationForScreenshot = new Vector3(0f, 130f, 0f);
		Vector3 camPhotoPos = new Vector3(0.45f, 1.75f, -4.75f);
		Vector3 camPhotoEAngles = new Vector3(15f, 0f, 0f);
		CarCreator carCreator = playerCar.GetComponent<CarCreator>();
		string fileName = string.Empty;
		cam.transform.position = camPhotoPos;
		cam.transform.eulerAngles = camPhotoEAngles;
		playerCarLocator.transform.localEulerAngles = CarRotationForScreenshot;
		if (screenBG != null)
		{
			ToggleScreenShotBg toggleBg = screenBG.GetComponent<ToggleScreenShotBg>();
			if (toggleBg != null)
			{
				toggleBg.ToggleBgPlane(true);
			}
			screenBG.transform.position = cam.transform.position + cam.transform.forward * 10f;
			screenBG.transform.LookAt(cam.transform.position);
		}
		if (swapPlayerCar)
		{
			global::UnityEngine.Object.Destroy(playerCar);
			string playerPrefabPath = CarDB.GetPrefabPath(Profile.Instance.Recipe.Name);
			playerCar = this.SetupCarForScreenShot(Assets.Load(playerPrefabPath), playerCarLocator);
			while (playerCar == null)
			{
				yield return 1;
			}
		}
		else
		{
			this.SetupCarForScreenShot(null, playerCar);
		}
		carCreator = playerCar.GetComponent<CarCreator>();
		GameObject model = Util.GetObjectExactMatch(playerCar, "Model");
		model.SetActive(true);
		yield return carCreator.BuildVisualUpgrade(Profile.Instance.Recipe, playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		fileName = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			Profile.Instance.ActiveCarId,
			"_",
			Profile.Instance.Recipe.GetVisualUpgradeString(),
			"_rw.jpg"
		});
		Texture2D playerShot = global::TextureUtils.TakeScreenshot(cam, 512, 256, 4, 4);
		NGUITools.Save(fileName, global::EB.TextureUtils.ToJPG(playerShot, 100f));
		model.SetActive(false);
		if (opponentsList != null && !playerCarOnly)
		{
			playerCar.SetActive(false);
			for (int i = 0; i < 1; i++)
			{
				string prefabPath = CarDB.GetPrefabPath(opponentsList[i].recipe.Name);
				GameObject tempCar = this.SetupCarForScreenShot(Assets.Load(prefabPath), playerCarLocator);
				yield return carCreator.BuildVisualUpgrade(opponentsList[i].recipe, tempCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
				fileName = string.Concat(new string[]
				{
					"CarThumb_",
					Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
					"_",
					opponentsList[i].carId,
					"_",
					opponentsList[i].recipe.GetVisualUpgradeString(),
					"_rw.jpg"
				});
				Texture2D shot = global::TextureUtils.TakeScreenshot(cam, 512, 256, 4, 4);
				NGUITools.Save(fileName, global::EB.TextureUtils.ToJPG(shot, 100f));
				global::UnityEngine.Object.Destroy(tempCar);
			}
		}
		cam.transform.position = originalCamPos;
		cam.transform.eulerAngles = originalCamEAngles;
		playerCar.SetActive(true);
		if (screenBG != null)
		{
			ToggleScreenShotBg toggleBg2 = screenBG.GetComponent<ToggleScreenShotBg>();
			if (toggleBg2 != null)
			{
				toggleBg2.ToggleBgPlane(false);
			}
		}
		yield break;
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0002FA8C File Offset: 0x0002DC8C
	private bool SwapActiveRecipe()
	{
		CarManager.CarRecord carRecord = null;
		int num = 0;
		foreach (CarManager.CarRecord carRecord2 in CarManager.Instance.OwnedCars)
		{
			if (carRecord2.recipe.CarClass == this._challengeInfo.carClass)
			{
				int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(carRecord2.recipe);
				if (pifromRecipe > num)
				{
					num = pifromRecipe;
					carRecord = carRecord2;
				}
			}
		}
		if (carRecord != null)
		{
			Profile.Instance.SetActiveRecipe(carRecord.recipe.hash, carRecord.carId);
			return true;
		}
		global::EB.Debug.LogError("No car found for challenge class", new object[0]);
		return false;
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0002FB68 File Offset: 0x0002DD68
	private GameObject SetupCarForScreenShot(global::UnityEngine.Object car, GameObject parent)
	{
		GameObject gameObject;
		if (car != null)
		{
			gameObject = new GameObject();
			gameObject = global::UnityEngine.Object.Instantiate(car, parent.transform.position, parent.transform.rotation) as GameObject;
			gameObject.transform.parent = parent.transform;
		}
		else
		{
			gameObject = parent;
		}
		Profile.Instance.PrepareCarForScreenShot(gameObject);
		GameObject[] objects = Util.GetObjects(gameObject, "Smoke");
		foreach (GameObject gameObject2 in objects)
		{
			gameObject2.SetActive(false);
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Headlight");
		if (objectExactMatch != null)
		{
			objectExactMatch.SetActive(false);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject);
		return gameObject;
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x0002FC30 File Offset: 0x0002DE30
	public bool EvaluatePinkSlipConditions()
	{
		if (UnlocksManager.Instance.IsUnlocked("a_boss_pink_slip_02"))
		{
			return false;
		}
		if (Profile.Instance.IsRaceWon("b_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("a_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.FIVE) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.FIVE)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("c_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("b_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.FOUR) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.FOUR)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("d_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("c_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.THREE) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.THREE)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("e_story_09") && !UnlocksManager.Instance.IsUnlocked("d_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.TWO) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.TWO)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x0002FDB4 File Offset: 0x0002DFB4
	private bool EvalutePinkSlipTutorialConditions()
	{
		if (UnlocksManager.Instance.IsUnlocked("tutorial_pinkslip"))
		{
			return false;
		}
		switch (Profile.Instance.Recipe.CarClass)
		{
		case CarClass.CAR_CLASS.TWO:
			if (Profile.Instance.IsRacePlayed("d_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("d_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.TWO))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.THREE:
			if (Profile.Instance.IsRacePlayed("c_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("c_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.THREE))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.FOUR:
			if (Profile.Instance.IsRacePlayed("b_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("b_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FOUR))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.FIVE:
			if (!Profile.Instance.IsRaceWon("a_story_09"))
			{
				if (Profile.Instance.IsRacePlayed("a_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("a_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FIVE))
				{
					return true;
				}
			}
			else if (Profile.Instance.IsRacePlayed("a_boss_pink_slip_02") && !Profile.Instance.IsRaceWon("a_boss_pink_slip_02") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FIVE))
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x0002FF54 File Offset: 0x0002E154
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x0002FF70 File Offset: 0x0002E170
	public IEnumerator Save(Id userId, Hashtable data)
	{
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"UserID = ",
			userId,
			" timeDisplayed = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			" class = ",
			this.RWChallengeInfo.carClass,
			" race started = ",
			this.RWChallengeInfo.raceStarted,
			" races completed = ",
			this.RWChallengeInfo.racesCompleted
		}), new object[0]);
		data["lastTutorial"] = this._RuningLastTutorial;
		data["fte"] = this._RaceWarsFTE;
		data["timeDisplayed"] = this.RWChallengeInfo.challengeDisplayedTime;
		data["class"] = (int)this.RWChallengeInfo.carClass;
		data["raceStarted"] = this.RWChallengeInfo.raceStarted;
		data["racesCompleted"] = this.RWChallengeInfo.racesCompleted;
		data["active"] = this.RWChallengeInfo.challengeActive;
		data["warning"] = this._showedDifficultyWarning;
		data["id"] = this._eventId;
		yield break;
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x0002FFA8 File Offset: 0x0002E1A8
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.RWChallengeInfo.ResetChallenge();
		this._RuningLastTutorial = Dot.Bool("lastTutorial", data, false);
		this._RaceWarsFTE = Dot.Bool("fte", data, false);
		this.RWChallengeInfo.challengeDisplayedTime = Dot.Integer("timeDisplayed", data, 0);
		this.RWChallengeInfo.carClass = (CarClass.CAR_CLASS)Dot.Integer("class", data, 0);
		this.RWChallengeInfo.raceStarted = Dot.Bool("raceStarted", data, false);
		this.RWChallengeInfo.racesCompleted = Dot.Integer("racesComplete", data, 0);
		this.RWChallengeInfo.challengeActive = Dot.Bool("active", data, false);
		this._showedDifficultyWarning = Dot.Bool("warning", data, false);
		this._eventId = Dot.String("id", data, string.Empty);
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"UserID = ",
			userId,
			" timeDisplayed = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			" class = ",
			this.RWChallengeInfo.carClass,
			" race started = ",
			this.RWChallengeInfo.raceStarted,
			" races completed = ",
			this.RWChallengeInfo.racesCompleted
		}), new object[0]);
		yield break;
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000836 RID: 2102 RVA: 0x0002FFE0 File Offset: 0x0002E1E0
	public string Key
	{
		get
		{
			return "racewars";
		}
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x0002FFE8 File Offset: 0x0002E1E8
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000838 RID: 2104 RVA: 0x0002FFFC File Offset: 0x0002E1FC
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x040007A0 RID: 1952
	private const int MAX_CACHED_RECORDS_PER_TIER = 15;

	// Token: 0x040007A1 RID: 1953
	public static int ApiVersion = 2;

	// Token: 0x040007A2 RID: 1954
	private Hub _hub = Hub.Instance;

	// Token: 0x040007A3 RID: 1955
	private RaceWarsManager.RACEWARS_CHALLENGE_STATE _raceWarsChallengeState;

	// Token: 0x040007A4 RID: 1956
	private SafeInt _eventEndTime = 0;

	// Token: 0x040007A5 RID: 1957
	private SafeInt _eventStartTime = 0;

	// Token: 0x040007A6 RID: 1958
	private SafeBool _ended = true;

	// Token: 0x040007A7 RID: 1959
	private string _eventName = string.Empty;

	// Token: 0x040007A8 RID: 1960
	private string _eventId = string.Empty;

	// Token: 0x040007A9 RID: 1961
	private SafeBool _RaceWarsFTE = false;

	// Token: 0x040007AA RID: 1962
	private SafeFloat _eliteCarMulti = 0f;

	// Token: 0x040007AB RID: 1963
	private SafeBool _showedDifficultyWarning = false;

	// Token: 0x040007AC RID: 1964
	private SafeBool _RuningLastTutorial = false;

	// Token: 0x040007AD RID: 1965
	private ArrayList _streakMStonesInfo;

	// Token: 0x040007AE RID: 1966
	private ArrayList _pointMStonesInfo;

	// Token: 0x040007AF RID: 1967
	private bool _reporting;

	// Token: 0x040007B0 RID: 1968
	private bool _errorReporting;

	// Token: 0x040007B1 RID: 1969
	private RaceWarsManager.RaceWarsPlayerInfo _raceWarsPlayerInfo;

	// Token: 0x040007B2 RID: 1970
	private Hashtable _playerAttributes;

	// Token: 0x040007B3 RID: 1971
	private RaceWarsManager.RaceWarsOpponent _raceWarsOpponent;

	// Token: 0x040007B4 RID: 1972
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x040007B5 RID: 1973
	private string _nextRace;

	// Token: 0x040007B6 RID: 1974
	private Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>> _cachedFoundRecords = new Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>>();

	// Token: 0x040007B7 RID: 1975
	private List<CarManager.CarRecord> _opponentRecords = new List<CarManager.CarRecord>();

	// Token: 0x040007B8 RID: 1976
	private global::EB.Action<List<CarManager.CarRecord>> _findCarsCallback;

	// Token: 0x040007B9 RID: 1977
	private int _retryGetOpponents;

	// Token: 0x040007BA RID: 1978
	private bool _searchingOpponents;

	// Token: 0x02000185 RID: 389
	public enum RACEWARS_CHALLENGE_STATE
	{
		// Token: 0x040007BD RID: 1981
		LOST,
		// Token: 0x040007BE RID: 1982
		WON
	}

	// Token: 0x02000186 RID: 390
	public struct RaceWarsPlayerInfo
	{
		// Token: 0x0600083D RID: 2109 RVA: 0x00030140 File Offset: 0x0002E340
		public RaceWarsPlayerInfo(int streakBest, int streak, int eventPts, int nextPtsM, int nextStkM, List<RaceWarsManager.MileStoneReward> pointRewards, List<RaceWarsManager.MileStoneReward> streakRewards, int playerRank)
		{
			this.bestStreak = streakBest;
			this.currentStreak = streak;
			this.eventPoints = eventPts;
			this.nextPtsMStone = nextPtsM;
			this.nextStkMStone = nextStkM;
			this.nextPtsRewards = pointRewards;
			this.nextStkRewards = streakRewards;
			this.rank = playerRank;
		}

		// Token: 0x040007BF RID: 1983
		public SafeInt bestStreak;

		// Token: 0x040007C0 RID: 1984
		public SafeInt currentStreak;

		// Token: 0x040007C1 RID: 1985
		public SafeInt eventPoints;

		// Token: 0x040007C2 RID: 1986
		public SafeInt nextPtsMStone;

		// Token: 0x040007C3 RID: 1987
		public SafeInt nextStkMStone;

		// Token: 0x040007C4 RID: 1988
		public List<RaceWarsManager.MileStoneReward> nextPtsRewards;

		// Token: 0x040007C5 RID: 1989
		public List<RaceWarsManager.MileStoneReward> nextStkRewards;

		// Token: 0x040007C6 RID: 1990
		public SafeInt rank;
	}

	// Token: 0x02000187 RID: 391
	public class RaceWarsOpponent
	{
		// Token: 0x0600083E RID: 2110 RVA: 0x000301A8 File Offset: 0x0002E3A8
		public RaceWarsOpponent(Hashtable attributes)
		{
			this.OpponentAttributes = attributes;
			this.carRecord = new CarManager.CarRecord(attributes);
			this.opponentName = this.carRecord.recipe.Name;
			this.opponentPI = CarStatsDisplayHelper.Instance.GetPIFromRecipe(this.carRecord.recipe);
			this.eventPointScore = Dot.Integer("targetScore", attributes, 0);
			this.doubleNOS = Dot.Bool("dblNos", attributes, false);
			this.raceType = ((!(Dot.String("type", attributes, string.Empty) == "drag")) ? RaceDB.RACE_TYPE.DRIFT_LAP : RaceDB.RACE_TYPE.DRAG);
			switch (Dot.Integer("diff", attributes, 0))
			{
			case 0:
				this.opponentDiff = UserSettings.DIFFICULTY.MEDIUM;
				break;
			case 1:
				this.opponentDiff = UserSettings.DIFFICULTY.HARD;
				break;
			case 2:
				this.opponentDiff = UserSettings.DIFFICULTY.EXPERT;
				break;
			default:
				this.opponentDiff = UserSettings.DIFFICULTY.MEDIUM;
				break;
			}
			this.adjustedPI = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(this.carRecord.recipe, this.opponentDiff);
		}

		// Token: 0x040007C7 RID: 1991
		public CarManager.CarRecord carRecord;

		// Token: 0x040007C8 RID: 1992
		public string opponentName;

		// Token: 0x040007C9 RID: 1993
		public int opponentPI;

		// Token: 0x040007CA RID: 1994
		public int adjustedPI;

		// Token: 0x040007CB RID: 1995
		public bool doubleNOS;

		// Token: 0x040007CC RID: 1996
		public RaceDB.RACE_TYPE raceType;

		// Token: 0x040007CD RID: 1997
		public UserSettings.DIFFICULTY opponentDiff;

		// Token: 0x040007CE RID: 1998
		public Hashtable OpponentAttributes;

		// Token: 0x040007CF RID: 1999
		public int eventPointScore;
	}

	// Token: 0x02000188 RID: 392
	public class CompareMilestones : IComparer
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x000302C8 File Offset: 0x0002E4C8
		public CompareMilestones(string key)
		{
			this.key = key;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000302D8 File Offset: 0x0002E4D8
		public int Compare(object x, object y)
		{
			return Dot.Integer(this.key, x, 0).CompareTo(Dot.Integer(this.key, y, 0));
		}

		// Token: 0x040007D0 RID: 2000
		private string key;
	}

	// Token: 0x02000189 RID: 393
	public enum REWARD_TYPE
	{
		// Token: 0x040007D2 RID: 2002
		STREAK,
		// Token: 0x040007D3 RID: 2003
		POINT
	}

	// Token: 0x0200018A RID: 394
	public class MileStoneReward
	{
		// Token: 0x06000841 RID: 2113 RVA: 0x00030308 File Offset: 0x0002E508
		public MileStoneReward(string rwName, int rwQuantity, int rwType)
		{
			this.name = rwName;
			this.quantity = rwQuantity;
			this.type = rwType;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x00030330 File Offset: 0x0002E530
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x00030338 File Offset: 0x0002E538
		public string name { get; private set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00030344 File Offset: 0x0002E544
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x0003034C File Offset: 0x0002E54C
		public int quantity { get; private set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00030358 File Offset: 0x0002E558
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00030360 File Offset: 0x0002E560
		public int type { get; private set; }

		// Token: 0x06000848 RID: 2120 RVA: 0x0003036C File Offset: 0x0002E56C
		public string GetString()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["name"] = this.name;
			hashtable["quantity"] = this.quantity;
			hashtable["type"] = this.type;
			return JSON.Stringify(hashtable);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x000303C4 File Offset: 0x0002E5C4
		public string GetRewardIconName()
		{
			switch (this.type)
			{
			case 0:
				return "coin_icon";
			case 1:
				return "fast_buck_big";
			case 2:
				return "ui_gacha/Gacha_Icons_Perf";
			case 3:
				return "ui_gacha/Gacha_Icons_Visual";
			case 4:
				return "Token_Icon";
			case 7:
				return "pvp_energy";
			case 8:
				return "pvp_refill";
			case 9:
			{
				string name = this.name;
				switch (name)
				{
				case "bronze":
					return "ui_gacha/free_gagha_spin_black";
				case "silver":
					return "ui_gacha/free_gagha_spin_bronze";
				case "gold":
					return "ui_gacha/free_gagha_spin_silver";
				case "platinum":
					return "ui_gacha/free_gagha_spin_gold";
				}
				return "ui_gacha/free_gagha_spin_black";
			}
			case 11:
				return "ui_gacha/Gacha_Icons_Promote_license";
			}
			return string.Empty;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x000304E8 File Offset: 0x0002E6E8
		public Vector3 GetImgScale()
		{
			switch (this.type)
			{
			case 0:
				return new Vector3(32f, 32f, 1f);
			case 1:
				return new Vector3(32f, 32f, 1f);
			case 2:
				return new Vector3(64f, 64f, 1f);
			case 3:
				return new Vector3(64f, 64f, 1f);
			case 4:
				return new Vector3(32f, 32f, 1f);
			case 7:
				return new Vector3(32f, 32f, 1f);
			case 8:
				return new Vector3(32f, 32f, 1f);
			case 9:
				return new Vector3(48f, 48f, 1f);
			case 11:
				return new Vector3(32f, 32f, 1f);
			}
			return new Vector3(32f, 32f, 1f);
		}
	}

	// Token: 0x0200018B RID: 395
	public class ChallengeInfo
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x00030608 File Offset: 0x0002E808
		public ChallengeInfo(int nOpponents, CarClass.CAR_CLASS cClass)
		{
			this.racesBeforeChallenge = 0;
			this.challengeDisplayedTime = 0;
			this.challengeActive = false;
			this.raceStarted = false;
			this.racesCompleted = 0;
			this.wasChallengeDisplayed = false;
			this.numberOfOpponents = nOpponents;
			this.currOpponents = new List<RaceWarsManager.RaceWarsOpponent>();
			this.carClass = cClass;
			this.minQMileTime = 8f;
			this.maxQMileTime = 20f;
			this.minEBrake = -1f;
			this.maxEBrake = -1f;
			this.eventPointReward = 0;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00030694 File Offset: 0x0002E894
		public void SetChallengeDisplayedTimeNow()
		{
			this.challengeDisplayedTime = global::EB.Time.Now;
			RaceWarsManager.Instance.Save();
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Displayed Time = ",
				RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime,
				"  Challenge class = ",
				RaceWarsManager.Instance.RWChallengeInfo.carClass
			}), new object[0]);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0003070C File Offset: 0x0002E90C
		public int GetChallengeTimeRemaining()
		{
			if (this.challengeDisplayedTime != 0)
			{
				int num = this.challengeDisplayedTime + Tuning.Instance.RaceWarsChallengeTime - global::EB.Time.Now;
				return (num <= 0) ? (-1) : num;
			}
			return Tuning.Instance.RaceWarsChallengeTime;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00030758 File Offset: 0x0002E958
		public void SetRaceCompleted()
		{
			global::EB.Debug.Log("RaceCompleted", new object[0]);
			this.racesBeforeChallenge = 0;
			this.raceStarted = false;
			this.racesCompleted++;
			RaceWarsManager.Instance._opponentRecords.Clear();
			RaceWarsManager.Instance._challengeInfo.currOpponents.Clear();
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000307B4 File Offset: 0x0002E9B4
		public void SetRaceStarted()
		{
			global::EB.Debug.Log("RaceStarted", new object[0]);
			this.racesBeforeChallenge = 0;
			this.challengeActive = true;
			this.raceStarted = true;
			this.wasChallengeDisplayed = false;
			RaceWarsManager.Instance.Save();
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000307F0 File Offset: 0x0002E9F0
		public void ResetChallenge()
		{
			global::EB.Debug.Log("Reset", new object[0]);
			RaceWarsManager.Instance._opponentRecords.Clear();
			RaceWarsManager.Instance._challengeInfo.currOpponents.Clear();
			this.racesBeforeChallenge = 0;
			this.challengeDisplayedTime = 0;
			this.raceStarted = false;
			this.challengeActive = false;
			this.racesCompleted = 0;
			RaceWarsTimeExpiredPopupUI._timeoutOpen = false;
			this.wasChallengeDisplayed = false;
		}

		// Token: 0x040007D8 RID: 2008
		public int racesBeforeChallenge;

		// Token: 0x040007D9 RID: 2009
		public int challengeDisplayedTime;

		// Token: 0x040007DA RID: 2010
		public bool challengeActive;

		// Token: 0x040007DB RID: 2011
		public bool raceStarted;

		// Token: 0x040007DC RID: 2012
		public int racesCompleted;

		// Token: 0x040007DD RID: 2013
		public int numberOfOpponents;

		// Token: 0x040007DE RID: 2014
		public List<RaceWarsManager.RaceWarsOpponent> currOpponents;

		// Token: 0x040007DF RID: 2015
		public CarClass.CAR_CLASS carClass;

		// Token: 0x040007E0 RID: 2016
		public float minQMileTime;

		// Token: 0x040007E1 RID: 2017
		public float maxQMileTime;

		// Token: 0x040007E2 RID: 2018
		public float minEBrake;

		// Token: 0x040007E3 RID: 2019
		public float maxEBrake;

		// Token: 0x040007E4 RID: 2020
		public int eventPointReward;

		// Token: 0x040007E5 RID: 2021
		public bool wasChallengeDisplayed;
	}
}
