using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000180 RID: 384
public class DailyRaceManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000105 RID: 261
	// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0002D0D0 File Offset: 0x0002B2D0
	// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
	public static DailyRaceManager Instance { get; private set; }

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0002D0E0 File Offset: 0x0002B2E0
	// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0002D0F0 File Offset: 0x0002B2F0
	public int DailyRacesStartTime
	{
		get
		{
			return this._dailyRacesStartTime;
		}
		set
		{
			this._dailyRacesStartTime = value;
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0002D100 File Offset: 0x0002B300
	public int ConsecutiveDays
	{
		get
		{
			return this._consecutiveDays;
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0002D110 File Offset: 0x0002B310
	public int TotalRacesWonToday
	{
		get
		{
			return this._racesWonToday;
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0002D120 File Offset: 0x0002B320
	public int TotalConsecutiveJackpotWon
	{
		get
		{
			return this._totalConsecutiveJackpotWon;
		}
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0002D130 File Offset: 0x0002B330
	private void Awake()
	{
		DailyRaceManager.Instance = this;
		this._racesDone = new List<string>();
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x0002D144 File Offset: 0x0002B344
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x0002D158 File Offset: 0x0002B358
	public void CheckRaces()
	{
		int num = global::EB.Time.Now / DailyRaceManager.DailyRacesPeriod;
		if (num != this._lastDay)
		{
			if (num - this._lastWonJackpotDay > 1)
			{
				this._lastWonJackpotDay = num;
				this._totalConsecutiveJackpotWon = 0;
			}
			this._lastDay = num;
			this.ResetRaces();
		}
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x0002D1C8 File Offset: 0x0002B3C8
	public void ResetRaces()
	{
		this._racesDone.Clear();
		this._racesWonToday = 0;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x0002D208 File Offset: 0x0002B408
	public void RaceComplete(string raceId, bool raceWon)
	{
		if (!this._racesDone.Contains(raceId))
		{
			if (this._racesWonToday == 0)
			{
				this._dailyRacesStartTime = global::EB.Time.Now;
			}
			if (raceWon)
			{
				this._racesWonToday = SafeInt.op_Increment(this._racesWonToday);
			}
			this._racesDone.Add(raceId);
			if (this.TodaysRacesComplete())
			{
				if (this.JackpotWon())
				{
					if (this._lastDay - this._lastWonJackpotDay <= 1)
					{
						this._totalConsecutiveJackpotWon = SafeInt.op_Increment(this._totalConsecutiveJackpotWon);
					}
					else
					{
						this._totalConsecutiveJackpotWon = 0;
					}
					this._lastWonJackpotDay = this._lastDay;
				}
				AchievementManager.AddDailyRaceWon();
			}
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
		}
		else
		{
			global::EB.Debug.LogError("User shouldn't be able to play the same daily race on the same day. Duplicate daily raceID: " + raceId, new object[0]);
		}
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x0002D304 File Offset: 0x0002B504
	public string GetNextDailyRace()
	{
		int count = this._racesDone.Count;
		if (count >= 3)
		{
			return string.Empty;
		}
		MapManager.Class highestUnlockedClass = Profile.Instance.GetHighestUnlockedClass();
		string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
		string text = classPrefix + "_daily_race_0" + (count + 1).ToString();
		global::EB.Debug.Log("next daily race is " + text, new object[0]);
		return text;
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x0002D36C File Offset: 0x0002B56C
	public int GetNextDailyRaceIndex()
	{
		return this._racesDone.Count;
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x0002D37C File Offset: 0x0002B57C
	public bool ShowDailyRaceIcon(string mapID)
	{
		if (!this.TodaysRacesComplete() && Profile.Instance.LastCompletedTutorialId >= 17)
		{
			MapManager.Class highestUnlockedClass = Profile.Instance.GetHighestUnlockedClass();
			string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
			return mapID.StartsWith(classPrefix);
		}
		return false;
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0002D3C0 File Offset: 0x0002B5C0
	public bool JackpotWon()
	{
		return this._racesWonToday >= 3;
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0002D3D4 File Offset: 0x0002B5D4
	public bool TodaysRacesComplete()
	{
		return this._racesDone.Count >= 3;
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0002D3E8 File Offset: 0x0002B5E8
	public int GetJackpotSize(bool postResults)
	{
		if (RaceManager.Instance.RaceData != null)
		{
			MapManager.Class raceClass = RaceManager.Instance.RaceData.raceClass;
			int num = raceClass - MapManager.Class.ONE;
			if (num >= 0 && num < Tuning.Instance.DailyRewards.Length)
			{
				Tuning.DailyRewardInfo dailyRewardInfo = Tuning.Instance.DailyRewards[num];
				if (dailyRewardInfo.Reward.Length > 0)
				{
					int num2 = ((!postResults) ? this._consecutiveDays : (this._consecutiveDays - 1));
					num2 = Mathf.Clamp(num2, 0, dailyRewardInfo.Reward.Length - 1);
					return dailyRewardInfo.Reward[num2];
				}
			}
		}
		return 0;
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x0002D490 File Offset: 0x0002B690
	public int GetNextJackpotSize(bool postResults)
	{
		if (RaceManager.Instance.RaceData != null)
		{
			MapManager.Class raceClass = RaceManager.Instance.RaceData.raceClass;
			int num = raceClass - MapManager.Class.ONE;
			if (num >= 0 && num < Tuning.Instance.DailyRewards.Length)
			{
				Tuning.DailyRewardInfo dailyRewardInfo = Tuning.Instance.DailyRewards[num];
				if (dailyRewardInfo.Reward.Length > 0)
				{
					int num2 = ((!postResults) ? this._consecutiveDays : (this._consecutiveDays - 1));
					int num3 = Mathf.Clamp(num2 + 1, 0, dailyRewardInfo.Reward.Length - 1);
					return dailyRewardInfo.Reward[num3];
				}
			}
		}
		return 0;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x0002D53C File Offset: 0x0002B73C
	public void CheckConsecutiveDaysProgress()
	{
		int num = 2 * DailyRaceManager.DailyRacesPeriod - (global::EB.Time.Now - this.DailyRacesStartTime);
		if (num <= 0)
		{
			this.ResetConsecutiveDaysProgress();
		}
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0002D56C File Offset: 0x0002B76C
	public void IncrementConsecutiveDays()
	{
		this._consecutiveDays += 1;
		this._dailyRacesStartTime = global::EB.Time.Now;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x0002D5BC File Offset: 0x0002B7BC
	public void ResetConsecutiveDaysProgress()
	{
		this._consecutiveDays = 0;
		this._dailyRacesStartTime = global::EB.Time.Now;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x0002D600 File Offset: 0x0002B800
	public void DebugSetConsecutiveDays(int days)
	{
		this._consecutiveDays = days;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x0002D634 File Offset: 0x0002B834
	public void DebugSetDailyRacesPeriod(int seconds)
	{
		DailyRaceManager.DailyRacesPeriod = seconds;
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0002D63C File Offset: 0x0002B83C
	private void DefaultData()
	{
		this._lastDay = 0;
		this._lastWonJackpotDay = 0;
		this._totalConsecutiveJackpotWon = 0;
		this._dailyRacesStartTime = 0;
		this._consecutiveDays = 0;
		this._racesWonToday = 0;
		this._racesDone.Clear();
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x0002D69C File Offset: 0x0002B89C
	public IEnumerator Save(Id userId, Hashtable data)
	{
		global::EB.Debug.Log(">>>>> Saving DailyRace data.", new object[0]);
		data["races"] = this._racesDone.ToArray();
		data["lastDay"] = this._lastDay;
		data["racesWonToday"] = this._racesWonToday;
		data["consecDays"] = this._consecutiveDays;
		data["lastWonJackpotDay"] = this._lastWonJackpotDay;
		data["totalConsecJackpotWon"] = this._totalConsecutiveJackpotWon;
		data["startTime"] = this._dailyRacesStartTime;
		yield break;
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0002D6C8 File Offset: 0x0002B8C8
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.DefaultData();
		ArrayList tmpArray = Dot.Array("races", data, new ArrayList());
		foreach (object item in tmpArray)
		{
			this._racesDone.Add(item.ToString());
		}
		this._lastDay = Dot.Integer("lastDay", data, 0);
		this._racesWonToday = Dot.Integer("racesWonToday", data, 0);
		this._consecutiveDays = Dot.Integer("consecDays", data, 0);
		this._lastWonJackpotDay = Dot.Integer("lastWonJackpotDay", data, 0);
		this._totalConsecutiveJackpotWon = Dot.Integer("totalConsecJackpotWon", data, 0);
		this._dailyRacesStartTime = Dot.Integer("startTime", data, 0);
		this.CheckRaces();
		this.CheckConsecutiveDaysProgress();
		yield break;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x0002D6F4 File Offset: 0x0002B8F4
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060007CE RID: 1998 RVA: 0x0002D708 File Offset: 0x0002B908
	public string Key
	{
		get
		{
			return "dailyraces";
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x060007CF RID: 1999 RVA: 0x0002D710 File Offset: 0x0002B910
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000786 RID: 1926
	private const int NUM_DAILY_RACES = 3;

	// Token: 0x04000787 RID: 1927
	private SafeInt _lastDay = 0;

	// Token: 0x04000788 RID: 1928
	private SafeInt _lastWonJackpotDay = 0;

	// Token: 0x04000789 RID: 1929
	private SafeInt _totalConsecutiveJackpotWon = 0;

	// Token: 0x0400078A RID: 1930
	private SafeInt _dailyRacesStartTime = 0;

	// Token: 0x0400078B RID: 1931
	private SafeInt _consecutiveDays = 0;

	// Token: 0x0400078C RID: 1932
	private SafeInt _racesWonToday = 0;

	// Token: 0x0400078D RID: 1933
	private List<string> _racesDone;

	// Token: 0x0400078E RID: 1934
	public static int DailyRacesPeriod = 86400;
}
