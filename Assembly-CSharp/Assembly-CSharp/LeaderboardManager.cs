using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200023B RID: 571
public class LeaderboardManager : MonoBehaviour
{
	// Token: 0x1700027A RID: 634
	// (get) Token: 0x06000F15 RID: 3861 RVA: 0x000599F0 File Offset: 0x00057BF0
	// (set) Token: 0x06000F16 RID: 3862 RVA: 0x000599F8 File Offset: 0x00057BF8
	public static global::LeaderboardManager Instance { get; private set; }

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00059A00 File Offset: 0x00057C00
	// (set) Token: 0x06000F18 RID: 3864 RVA: 0x00059A08 File Offset: 0x00057C08
	public Dictionary<string, global::LeaderboardManager.Leaderboard> Leaderboards { get; private set; }

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00059A14 File Offset: 0x00057C14
	// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00059A1C File Offset: 0x00057C1C
	public string Name { get; private set; }

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00059A28 File Offset: 0x00057C28
	// (set) Token: 0x06000F1C RID: 3868 RVA: 0x00059A30 File Offset: 0x00057C30
	public int ExpireTime { get; private set; }

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00059A3C File Offset: 0x00057C3C
	// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00059A44 File Offset: 0x00057C44
	public List<global::LeaderboardManager.PrizeListItem> TournamentPrizeList { get; private set; }

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06000F1F RID: 3871 RVA: 0x00059A50 File Offset: 0x00057C50
	// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00059A58 File Offset: 0x00057C58
	public List<global::LeaderboardManager.LeaderboardPlayer> GlobalRankList { get; private set; }

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00059A64 File Offset: 0x00057C64
	// (set) Token: 0x06000F22 RID: 3874 RVA: 0x00059A6C File Offset: 0x00057C6C
	public List<global::LeaderboardManager.TournamentPrizeClaimItem> PrizeClaimList { get; private set; }

	// Token: 0x06000F23 RID: 3875 RVA: 0x00059A78 File Offset: 0x00057C78
	public ArrayList GetMilestones()
	{
		return TournamentManager.Instance.Latest.GetPointMilestones();
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x00059A8C File Offset: 0x00057C8C
	public global::LeaderboardManager.Leaderboard GetLeaderboardByID(string id)
	{
		if (this.Leaderboards.ContainsKey(id))
		{
			return this.Leaderboards[id];
		}
		return null;
	}

	// Token: 0x06000F25 RID: 3877 RVA: 0x00059AB8 File Offset: 0x00057CB8
	public List<string> GetAllLeaderboardIds()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, global::LeaderboardManager.Leaderboard> keyValuePair in this.Leaderboards)
		{
			list.Add(keyValuePair.Key);
		}
		return list;
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x00059B2C File Offset: 0x00057D2C
	public List<global::LeaderboardManager.LeaderboardItem> GetTournamentPrizeList(string leaderboardID)
	{
		List<global::LeaderboardManager.LeaderboardItem> list = new List<global::LeaderboardManager.LeaderboardItem>();
		foreach (global::LeaderboardManager.LeaderboardItem leaderboardItem in this.TournamentPrizeList)
		{
			if (leaderboardItem.LeaderboardID == leaderboardID)
			{
				list.Add(leaderboardItem);
			}
		}
		return list;
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x00059BAC File Offset: 0x00057DAC
	public List<global::LeaderboardManager.LeaderboardItem> GetGlobalRankList(string leaderboardID)
	{
		List<global::LeaderboardManager.LeaderboardItem> list = new List<global::LeaderboardManager.LeaderboardItem>();
		foreach (global::LeaderboardManager.LeaderboardItem leaderboardItem in this.GlobalRankList)
		{
			if (leaderboardItem.LeaderboardID == leaderboardID)
			{
				list.Add(leaderboardItem);
			}
		}
		return list;
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00059C2C File Offset: 0x00057E2C
	public List<global::LeaderboardManager.LeaderboardItem> GetPrizeClaimList()
	{
		List<global::LeaderboardManager.LeaderboardItem> list = new List<global::LeaderboardManager.LeaderboardItem>();
		foreach (global::LeaderboardManager.TournamentPrizeClaimItem tournamentPrizeClaimItem in this.PrizeClaimList)
		{
			list.Add(tournamentPrizeClaimItem);
		}
		return list;
	}

	// Token: 0x06000F29 RID: 3881 RVA: 0x00059C9C File Offset: 0x00057E9C
	public global::LeaderboardManager.PrizeListItem GetPrizeByRank(int rank)
	{
		foreach (global::LeaderboardManager.PrizeListItem prizeListItem in this.TournamentPrizeList)
		{
			if (prizeListItem.LowRank >= rank && prizeListItem.HighRank <= rank)
			{
				return prizeListItem;
			}
		}
		return null;
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x00059D20 File Offset: 0x00057F20
	public void LoadLeaderboardData(global::EB.Action<bool, bool> cb)
	{
		Hub.Instance.EventsManager.Refresh(SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			Hub.Instance.PrizesManager.Refresh(SafeAction.Wrap<bool>(this, delegate(bool prizeResult)
			{
				this.SetupLeaderboards();
				if (cb != null)
				{
					cb(result, prizeResult);
				}
			}));
		}));
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x00059D64 File Offset: 0x00057F64
	public void SetupLeaderboardData()
	{
		this.SetupLeaderboards();
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x00059D6C File Offset: 0x00057F6C
	public int GetPrizeCount(bool checkClaimed)
	{
		int num = 0;
		foreach (global::LeaderboardManager.TournamentPrizeClaimItem tournamentPrizeClaimItem in this.PrizeClaimList)
		{
			if (((tournamentPrizeClaimItem.ExpireTime > 0 && tournamentPrizeClaimItem.ExpireTime - global::EB.Time.Now > 0) || tournamentPrizeClaimItem.ExpireTime == -1) && ((checkClaimed && tournamentPrizeClaimItem.Claimed <= 0) || !checkClaimed))
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x00059E14 File Offset: 0x00058014
	public void RemovePrizeAt(int Index)
	{
		if (this.PrizeClaimList.Count - 1 >= Index)
		{
			this.PrizeClaimList.RemoveAt(Index);
		}
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x00059E40 File Offset: 0x00058040
	public void ClearPrizeList()
	{
		this.PrizeClaimList.Clear();
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x00059E50 File Offset: 0x00058050
	public void SyncInventory()
	{
		Hub.Instance.InventoryManager.Sync();
		CarManager.Instance.RefreshCars();
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x00059E78 File Offset: 0x00058078
	public bool AllEventsOver()
	{
		bool flag = true;
		foreach (KeyValuePair<string, global::LeaderboardManager.Leaderboard> keyValuePair in this.Leaderboards)
		{
			if (!keyValuePair.Value.IsOver())
			{
				flag = false;
			}
		}
		return flag;
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00059EF0 File Offset: 0x000580F0
	private void SetupLeaderboards()
	{
		this.Leaderboards.Clear();
		this.TournamentPrizeList.Clear();
		this.GlobalRankList.Clear();
		this.PrizeClaimList.Clear();
		List<EventsEvent> allEvents = Hub.Instance.EventsManager.GetAllEvents();
		foreach (EventsEvent eventsEvent in allEvents)
		{
			global::LeaderboardManager.Leaderboard leaderboard = new global::LeaderboardManager.Leaderboard(eventsEvent);
			this.Leaderboards.Add(leaderboard.LeaderboardID, leaderboard);
		}
		foreach (PrizeBox prizeBox in Hub.Instance.PrizesManager.Prizes)
		{
			foreach (RedeemerItem redeemerItem in prizeBox.Items)
			{
				if (!string.IsNullOrEmpty(redeemerItem.Type) && !(redeemerItem.Type == "unknown"))
				{
					global::LeaderboardManager.LeaderboardItem leaderboardItem = new global::LeaderboardManager.TournamentPrizeClaimItem(redeemerItem, prizeBox.Expiry, prizeBox, prizeBox.Reason, prizeBox.From);
					this.PrizeClaimList.Add(leaderboardItem as global::LeaderboardManager.TournamentPrizeClaimItem);
				}
			}
		}
		if (this.Leaderboards.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, global::LeaderboardManager.Leaderboard> keyValuePair in this.Leaderboards)
		{
			if (keyValuePair.Value.CurrentPlayerData == null)
			{
				keyValuePair.Value.CurrentPlayerData = new global::LeaderboardManager.LeaderboardPlayer(0, string.Empty, Hub.Instance.LoginManager.LocalUserId.Value.ToString(), Hub.Instance.LoginManager.LocalUser.FacebookId, 0, global::LeaderboardManager.LeaderboardItemType.PLAYER, keyValuePair.Key);
				keyValuePair.Value.AddItem(keyValuePair.Value.CurrentPlayerData);
			}
			foreach (EventsEvent.RankedRangesInfo.RankedRange rankedRange in keyValuePair.Value.LeaderboardEvent.RankedRanges.RankedRanges)
			{
				global::LeaderboardManager.LeaderboardItem leaderboardItem = new global::LeaderboardManager.PrizeListItem(rankedRange.Min, rankedRange.Max, rankedRange.Prizes, rankedRange.Min, keyValuePair.Key);
				this.TournamentPrizeList.Add(leaderboardItem as global::LeaderboardManager.PrizeListItem);
			}
			foreach (EventsEvent.CompetitorRank competitorRank in keyValuePair.Value.LeaderboardEvent.TopContenders)
			{
				global::LeaderboardManager.LeaderboardItemType leaderboardItemType = ((!competitorRank.IsLocalPlayer) ? global::LeaderboardManager.LeaderboardItemType.GLOBAL_RANK : global::LeaderboardManager.LeaderboardItemType.PLAYER);
				global::LeaderboardManager.LeaderboardItem leaderboardItem = new global::LeaderboardManager.LeaderboardPlayer(competitorRank.Score, competitorRank.Name, competitorRank.UserID.ToString(), competitorRank.FacebookID, competitorRank.Rank, leaderboardItemType, keyValuePair.Key);
				this.GlobalRankList.Add(leaderboardItem as global::LeaderboardManager.LeaderboardPlayer);
			}
		}
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x0005A2D8 File Offset: 0x000584D8
	private void Awake()
	{
		global::LeaderboardManager.Instance = this;
		this.Leaderboards = new Dictionary<string, global::LeaderboardManager.Leaderboard>();
		this.TournamentPrizeList = new List<global::LeaderboardManager.PrizeListItem>();
		this.GlobalRankList = new List<global::LeaderboardManager.LeaderboardPlayer>();
		this.PrizeClaimList = new List<global::LeaderboardManager.TournamentPrizeClaimItem>();
	}

	// Token: 0x04000E0A RID: 3594
	public const string TRIALS_TYPE = "fast_trials";

	// Token: 0x04000E0B RID: 3595
	private string _selectedIndex;

	// Token: 0x0200023C RID: 572
	public enum LeaderboardItemType
	{
		// Token: 0x04000E14 RID: 3604
		PLAYER,
		// Token: 0x04000E15 RID: 3605
		FRIEND,
		// Token: 0x04000E16 RID: 3606
		COMPLETE_MILESTONE,
		// Token: 0x04000E17 RID: 3607
		MILESTONE,
		// Token: 0x04000E18 RID: 3608
		PRIZE_LIST,
		// Token: 0x04000E19 RID: 3609
		GLOBAL_RANK,
		// Token: 0x04000E1A RID: 3610
		PRIZE_CLAIM
	}

	// Token: 0x0200023D RID: 573
	public class Leaderboard
	{
		// Token: 0x06000F33 RID: 3891 RVA: 0x0005A318 File Offset: 0x00058518
		public Leaderboard(EventsEvent lbEvent)
		{
			this.CurrentPlayerScore = 0;
			this.LeaderboardEvent = lbEvent;
			this.SetupPlayers();
			this.SetupMilestones();
			if (this.LeaderboardList != null && this.LeaderboardList.Count > 0)
			{
				this.SortLeaderboardByScore();
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0005A368 File Offset: 0x00058568
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x0005A370 File Offset: 0x00058570
		public List<global::LeaderboardManager.LeaderboardItem> LeaderboardList { get; private set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0005A37C File Offset: 0x0005857C
		public string LeaderboardID
		{
			get
			{
				return this.LeaderboardEvent.Id;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x0005A38C File Offset: 0x0005858C
		public string Type
		{
			get
			{
				return this.LeaderboardEvent.Type;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0005A39C File Offset: 0x0005859C
		public EventsEvent.EventState State
		{
			get
			{
				return this.LeaderboardEvent.State;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x0005A3AC File Offset: 0x000585AC
		public string Banner
		{
			get
			{
				return this.LeaderboardEvent.Description.Banner;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x0005A3C0 File Offset: 0x000585C0
		public int Start
		{
			get
			{
				return this.LeaderboardEvent.Start;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x0005A3D0 File Offset: 0x000585D0
		public int End
		{
			get
			{
				return this.LeaderboardEvent.End;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x0005A3E0 File Offset: 0x000585E0
		public EventsEvent.Messaging DescriptionData
		{
			get
			{
				return this.LeaderboardEvent.Description;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x0005A3F0 File Offset: 0x000585F0
		public int PlayerCount
		{
			get
			{
				return this.LeaderboardEvent.LocalContenders.Count;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x0005A404 File Offset: 0x00058604
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x0005A40C File Offset: 0x0005860C
		public global::LeaderboardManager.LeaderboardItem CurrentPlayerData { get; set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x0005A418 File Offset: 0x00058618
		// (set) Token: 0x06000F41 RID: 3905 RVA: 0x0005A420 File Offset: 0x00058620
		public EventsEvent LeaderboardEvent { get; private set; }

		// Token: 0x06000F42 RID: 3906 RVA: 0x0005A42C File Offset: 0x0005862C
		private void SetupPlayers()
		{
			if (this.LeaderboardEvent == null)
			{
				global::EB.Debug.LogError("Leaderboard even not defined in setup players", new object[0]);
				return;
			}
			for (int i = 0; i < this.LeaderboardEvent.LocalContenders.Count; i++)
			{
				EventsEvent.CompetitorRank competitorRank = this.LeaderboardEvent.LocalContenders[i];
				global::LeaderboardManager.LeaderboardItemType leaderboardItemType = ((!competitorRank.IsLocalPlayer) ? global::LeaderboardManager.LeaderboardItemType.FRIEND : global::LeaderboardManager.LeaderboardItemType.PLAYER);
				global::LeaderboardManager.LeaderboardPlayer leaderboardPlayer = new global::LeaderboardManager.LeaderboardPlayer(competitorRank.Score, competitorRank.Name, competitorRank.UserID.ToString(), competitorRank.FacebookID, competitorRank.Rank, leaderboardItemType, this.LeaderboardID);
				if (competitorRank.IsLocalPlayer)
				{
					this.CurrentPlayerData = leaderboardPlayer;
					this.CurrentPlayerScore = leaderboardPlayer.Score;
				}
				this.AddItem(leaderboardPlayer);
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0005A4F0 File Offset: 0x000586F0
		private void SetupMilestones()
		{
			if (this.LeaderboardEvent == null)
			{
				global::EB.Debug.LogError("Leaderboard even not defined in setup milestones", new object[0]);
				return;
			}
			for (int i = 0; i < this.LeaderboardEvent.Milestones.Milestones.Count; i++)
			{
				EventsEvent.MilestoneInfo.Milestone milestone = this.LeaderboardEvent.Milestones.Milestones[i];
				RedeemerItem redeemerItem = ((milestone.Prizes.Count <= 0) ? null : milestone.Prizes[0]);
				global::LeaderboardManager.LeaderboardItemType leaderboardItemType = ((milestone.Points > this.CurrentPlayerScore) ? global::LeaderboardManager.LeaderboardItemType.MILESTONE : global::LeaderboardManager.LeaderboardItemType.COMPLETE_MILESTONE);
				global::LeaderboardManager.LeaderboardMilestone leaderboardMilestone = new global::LeaderboardManager.LeaderboardMilestone(milestone.Points, redeemerItem, int.MaxValue, leaderboardItemType, this.LeaderboardID);
				this.AddItem(leaderboardMilestone);
			}
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0005A5B8 File Offset: 0x000587B8
		public void AddItem(global::LeaderboardManager.LeaderboardItem item)
		{
			if (this.LeaderboardList == null)
			{
				this.LeaderboardList = new List<global::LeaderboardManager.LeaderboardItem>();
			}
			if (item != null)
			{
				this.LeaderboardList.Add(item);
			}
			this._sorted = false;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0005A5F4 File Offset: 0x000587F4
		public bool IsOver()
		{
			return this.End - global::EB.Time.Now <= 0;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0005A608 File Offset: 0x00058808
		public bool IsTestTrack()
		{
			return this.Type == "fast_trials";
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0005A61C File Offset: 0x0005881C
		public void SortLeaderboardByRank()
		{
			if (!this._sorted)
			{
				this.LeaderboardList.Sort(delegate(global::LeaderboardManager.LeaderboardItem x, global::LeaderboardManager.LeaderboardItem y)
				{
					if (x.Rank < y.Rank)
					{
						return -1;
					}
					if (x.Rank > y.Rank)
					{
						return 1;
					}
					return 0;
				});
			}
			this._sorted = true;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0005A664 File Offset: 0x00058864
		public void SortLeaderboardByScore()
		{
			if (!this._sorted)
			{
				this.LeaderboardList.Sort(delegate(global::LeaderboardManager.LeaderboardItem x, global::LeaderboardManager.LeaderboardItem y)
				{
					if (x.Score > y.Score)
					{
						return -1;
					}
					if (x.Score < y.Score)
					{
						return 1;
					}
					if (x.Rank < y.Rank)
					{
						return -1;
					}
					if (x.Rank > y.Rank)
					{
						return 1;
					}
					return 0;
				});
			}
			this._sorted = true;
		}

		// Token: 0x04000E1B RID: 3611
		public int CurrentPlayerScore;

		// Token: 0x04000E1C RID: 3612
		private bool _sorted;
	}

	// Token: 0x0200023E RID: 574
	public class LeaderboardItem
	{
		// Token: 0x06000F4B RID: 3915 RVA: 0x0005A73C File Offset: 0x0005893C
		public LeaderboardItem(int rank, global::LeaderboardManager.LeaderboardItemType type, string leaderboardID)
		{
			this.Rank = rank;
			this.Type = type;
			this.LeaderboardID = leaderboardID;
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0005A770 File Offset: 0x00058970
		// (set) Token: 0x06000F4D RID: 3917 RVA: 0x0005A778 File Offset: 0x00058978
		public global::LeaderboardManager.LeaderboardItemType Type { get; private set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x0005A784 File Offset: 0x00058984
		// (set) Token: 0x06000F4F RID: 3919 RVA: 0x0005A78C File Offset: 0x0005898C
		public int Rank { get; private set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x0005A798 File Offset: 0x00058998
		// (set) Token: 0x06000F51 RID: 3921 RVA: 0x0005A7A0 File Offset: 0x000589A0
		public string LeaderboardID { get; private set; }

		// Token: 0x04000E22 RID: 3618
		public int Score;

		// Token: 0x04000E23 RID: 3619
		public float GridHeight = 49f;
	}

	// Token: 0x0200023F RID: 575
	public class LeaderboardPlayer : global::LeaderboardManager.LeaderboardItem
	{
		// Token: 0x06000F52 RID: 3922 RVA: 0x0005A7AC File Offset: 0x000589AC
		public LeaderboardPlayer(int score, string name, string playerID, string fbuid, int position, global::LeaderboardManager.LeaderboardItemType type, string lbid)
			: base(position, type, lbid)
		{
			this.PlayerName = name;
			this.PlayerID = playerID;
			this.Score = score;
			this.PlayerFBUID = fbuid;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0005A7E4 File Offset: 0x000589E4
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x0005A7EC File Offset: 0x000589EC
		public string PlayerName { get; private set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x0005A7F8 File Offset: 0x000589F8
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0005A800 File Offset: 0x00058A00
		public string PlayerID { get; private set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0005A80C File Offset: 0x00058A0C
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x0005A814 File Offset: 0x00058A14
		public string PlayerFBUID { get; private set; }
	}

	// Token: 0x02000240 RID: 576
	public class LeaderboardMilestone : global::LeaderboardManager.LeaderboardItem
	{
		// Token: 0x06000F59 RID: 3929 RVA: 0x0005A820 File Offset: 0x00058A20
		public LeaderboardMilestone(int score, RedeemerItem redeemer, int rank, global::LeaderboardManager.LeaderboardItemType type, string lbid)
			: base(rank, type, lbid)
		{
			this.Reward = redeemer;
			this.Score = score;
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x0005A83C File Offset: 0x00058A3C
		// (set) Token: 0x06000F5B RID: 3931 RVA: 0x0005A844 File Offset: 0x00058A44
		public RedeemerItem Reward { get; private set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x0005A850 File Offset: 0x00058A50
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x0005A85C File Offset: 0x00058A5C
		public bool IsMilestoneComplete
		{
			get
			{
				return base.Type == global::LeaderboardManager.LeaderboardItemType.COMPLETE_MILESTONE;
			}
			private set
			{
			}
		}
	}

	// Token: 0x02000241 RID: 577
	public class PrizeListItem : global::LeaderboardManager.LeaderboardItem
	{
		// Token: 0x06000F5E RID: 3934 RVA: 0x0005A860 File Offset: 0x00058A60
		public PrizeListItem(int topPlace, int bottomPlace, List<RedeemerItem> prizes, int rank, string lbid)
			: base(rank, global::LeaderboardManager.LeaderboardItemType.PRIZE_LIST, lbid)
		{
			this.PlaceRange = new int[2];
			this.PlaceRange[0] = topPlace;
			this.PlaceRange[1] = bottomPlace;
			this.Prizes = prizes;
			this.GridHeight = 52f;
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0005A8A8 File Offset: 0x00058AA8
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0005A8B0 File Offset: 0x00058AB0
		public int[] PlaceRange { get; private set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0005A8BC File Offset: 0x00058ABC
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0005A8C4 File Offset: 0x00058AC4
		public List<RedeemerItem> Prizes { get; private set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0005A8D0 File Offset: 0x00058AD0
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0005A8E8 File Offset: 0x00058AE8
		public int LowRank
		{
			get
			{
				return Mathf.Min(this.PlaceRange[0], this.PlaceRange[1]);
			}
			private set
			{
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0005A8EC File Offset: 0x00058AEC
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0005A904 File Offset: 0x00058B04
		public int HighRank
		{
			get
			{
				return Mathf.Max(this.PlaceRange[0], this.PlaceRange[1]);
			}
			private set
			{
			}
		}
	}

	// Token: 0x02000242 RID: 578
	public class TournamentPrizeClaimItem : global::LeaderboardManager.LeaderboardItem
	{
		// Token: 0x06000F67 RID: 3943 RVA: 0x0005A908 File Offset: 0x00058B08
		public TournamentPrizeClaimItem(RedeemerItem prize, int expireTime, PrizeBox prizeBox, string rank, string tournamentName)
			: base(expireTime, global::LeaderboardManager.LeaderboardItemType.PRIZE_CLAIM, string.Empty)
		{
			this.Prize = prize;
			this.ExpireTime = expireTime;
			this.TournamentRankString = rank;
			this.TournamentName = tournamentName;
			this.Claimed = prizeBox.Claimed;
			this.PrizeBox = prizeBox;
			this.GridHeight = 103f;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x0005A960 File Offset: 0x00058B60
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x0005A968 File Offset: 0x00058B68
		public RedeemerItem Prize { get; private set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x0005A974 File Offset: 0x00058B74
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x0005A97C File Offset: 0x00058B7C
		public int ExpireTime { get; private set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x0005A988 File Offset: 0x00058B88
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x0005A990 File Offset: 0x00058B90
		public string TournamentRankString { get; private set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0005A99C File Offset: 0x00058B9C
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x0005A9A4 File Offset: 0x00058BA4
		public string TournamentName { get; private set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0005A9B0 File Offset: 0x00058BB0
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x0005A9B8 File Offset: 0x00058BB8
		public int Claimed { get; private set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0005A9C4 File Offset: 0x00058BC4
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x0005A9CC File Offset: 0x00058BCC
		public PrizeBox PrizeBox { get; private set; }

		// Token: 0x06000F74 RID: 3956 RVA: 0x0005A9D8 File Offset: 0x00058BD8
		public void ClaimPrize(global::EB.Action<bool> cb)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			Hub.Instance.PrizesManager.ClaimPrize(this.PrizeBox, delegate(bool result)
			{
				ScreenManager.Instance.HideBlockingOperationUI();
				if (result)
				{
					global::LeaderboardManager.Instance.SyncInventory();
				}
				if (cb != null)
				{
					cb(result);
				}
			});
		}
	}
}
