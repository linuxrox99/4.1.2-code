using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000181 RID: 385
public class OnlineRaceManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x1700010C RID: 268
	// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0002D758 File Offset: 0x0002B958
	// (set) Token: 0x060007D2 RID: 2002 RVA: 0x0002D760 File Offset: 0x0002B960
	public static OnlineRaceManager Instance { get; private set; }

	// Token: 0x060007D3 RID: 2003 RVA: 0x0002D768 File Offset: 0x0002B968
	public void Awake()
	{
		OnlineRaceManager.Instance = this;
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x0002D770 File Offset: 0x0002B970
	public void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			this._cachedFoundRecords[car_CLASS] = new List<CarManager.CarRecord>();
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0002D804 File Offset: 0x0002BA04
	// (set) Token: 0x060007D6 RID: 2006 RVA: 0x0002D814 File Offset: 0x0002BA14
	public int OnlineExpiryTime
	{
		get
		{
			return this._onlineExpiryTime;
		}
		set
		{
			this._onlineExpiryTime = value;
			this.Save();
		}
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x0002D82C File Offset: 0x0002BA2C
	public void SetWhileAwayRewardScreenDisplayed()
	{
		this._displayedWhileAwayRewardScreen = true;
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x0002D838 File Offset: 0x0002BA38
	public bool ShouldDisplayWhileAwayRewardScreen()
	{
		return !this._displayedWhileAwayRewardScreen && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.TotalAwayTimeSinceLastLogout > Tuning.Instance.OnlineRaceMinAwayTime && !Tuning.Instance.RaceWarsToggle;
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0002D888 File Offset: 0x0002BA88
	// (set) Token: 0x060007DA RID: 2010 RVA: 0x0002D898 File Offset: 0x0002BA98
	public OnlineRaceManager.RACE_STATE RaceState
	{
		get
		{
			return (OnlineRaceManager.RACE_STATE)this._raceState;
		}
		set
		{
			this._raceState = (int)value;
			this.Save();
		}
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x0002D8B0 File Offset: 0x0002BAB0
	public float GetMultiplierForStreak(int streak)
	{
		return Mathf.Min(Tuning.Instance.OnlineRaceMultiplierMax, (float)streak * Tuning.Instance.OnlineRaceMultiplierIncPerWin);
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060007DC RID: 2012 RVA: 0x0002D8D0 File Offset: 0x0002BAD0
	public float Multiplier
	{
		get
		{
			return this.GetMultiplierForStreak(this.GetOnlineRaceTotalStreak());
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060007DD RID: 2013 RVA: 0x0002D8E0 File Offset: 0x0002BAE0
	public bool IsMultiplierMax
	{
		get
		{
			return this.Multiplier >= Tuning.Instance.OnlineRaceMultiplierMax;
		}
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x0002D8F8 File Offset: 0x0002BAF8
	public void ResetTimer()
	{
		this._onlineExpiryTime = global::EB.Time.Now + Tuning.Instance.OnlineRaceTotalTime;
		this.Save();
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x0002D928 File Offset: 0x0002BB28
	public void ResetStreaks()
	{
		this._onlineStreaks.Clear();
		this.Save();
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x0002D93C File Offset: 0x0002BB3C
	public void ResetRaceState()
	{
		this.RaceState = OnlineRaceManager.RACE_STATE.WON;
		this.Save();
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x0002D94C File Offset: 0x0002BB4C
	public void ResetAll()
	{
		this._onlineExpiryTime = global::EB.Time.Now + Tuning.Instance.OnlineRaceTotalTime;
		this._onlineStreaks.Clear();
		this.RaceState = OnlineRaceManager.RACE_STATE.WON;
		this.Save();
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x0002D990 File Offset: 0x0002BB90
	public List<OnlineRaceManager.AwayRaceResult> CalculateAwayWinLoss(int timeSinceLastActivity)
	{
		if (timeSinceLastActivity > Tuning.Instance.OnlineRaceMaxAwayTime)
		{
			timeSinceLastActivity = Tuning.Instance.OnlineRaceMaxAwayTime;
		}
		List<OnlineRaceManager.AwayRaceResult> list = new List<OnlineRaceManager.AwayRaceResult>();
		foreach (CarManager.CarRecord carRecord in CarManager.Instance.OwnedCars)
		{
			Tuning.OnlineRaceAiQuarterMileTime onlineRaceAiQuarterMileTime = Tuning.Instance.OnlineRaceQuarterMileTimePerTier[(int)carRecord.recipe.CarClass];
			OnlineRaceManager.AwayRaceResult awayRaceResult = new OnlineRaceManager.AwayRaceResult();
			awayRaceResult.CarRecord = carRecord;
			int num = (int)((float)(timeSinceLastActivity / Tuning.Instance.OnlineRaceAvgAwayRaces) * (0.8f + (float)global::UnityEngine.Random.Range(0, 5) / 10f));
			float num2 = (onlineRaceAiQuarterMileTime.Max - carRecord.recipe.quartermile) * 100f / (onlineRaceAiQuarterMileTime.Max - onlineRaceAiQuarterMileTime.Min);
			for (int i = 0; i < num; i++)
			{
				if ((float)global::UnityEngine.Random.Range(0, 106) > num2)
				{
					awayRaceResult.Losses++;
				}
				else
				{
					awayRaceResult.Wins++;
				}
			}
			float num3 = 1f;
			if (carRecord.recipe.CarClass < (CarClass.CAR_CLASS)Tuning.Instance.OnlineRaceRewardMultPerTier.Length)
			{
				num3 = Tuning.Instance.OnlineRaceRewardMultPerTier[(int)carRecord.recipe.CarClass];
			}
			awayRaceResult.RewardedRespect = Mathf.RoundToInt(((float)(awayRaceResult.Wins * Tuning.Instance.OnlineRaceWinRespectReward) * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWhileAwayWin, Profile.Instance.RespectPoints) + (float)(awayRaceResult.Losses * Tuning.Instance.OnlineRaceLoseRespectReward) * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWhileAwayLoss, Profile.Instance.RespectPoints)) * num3);
			awayRaceResult.RewardedCurrency = Mathf.RoundToInt((float)(awayRaceResult.Wins * Tuning.Instance.OnlineRaceWinCurrencyReward + awayRaceResult.Losses * Tuning.Instance.OnlineRaceLoseCurrencyReward) * num3);
			list.Add(awayRaceResult);
		}
		return list;
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x0002DBC0 File Offset: 0x0002BDC0
	public float GetCurOnlineRaceAiQuarterMileTime(CarClass.CAR_CLASS carClass)
	{
		if (carClass >= (CarClass.CAR_CLASS)Tuning.Instance.OnlineRaceQuarterMileTimePerTier.Length)
		{
			global::EB.Debug.LogError("Asking for tier " + carClass + " --Not enough values set for OnlineRaceQuarterMileTimePerTier in tuning", new object[0]);
			return 0f;
		}
		Tuning.OnlineRaceAiQuarterMileTime onlineRaceAiQuarterMileTime = Tuning.Instance.OnlineRaceQuarterMileTimePerTier[(int)carClass];
		return onlineRaceAiQuarterMileTime.Max - (onlineRaceAiQuarterMileTime.Max - onlineRaceAiQuarterMileTime.Min) / (float)Tuning.Instance.OnlineRaceTierStreakCap * (float)this.GetCappedOnlineRaceStreak(MapManager.GetRaceClassFromCarClass(carClass));
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x0002DC40 File Offset: 0x0002BE40
	public UserSettings.DIFFICULTY GetCurOnlineRaceAiDifficulty(MapManager.Class raceClass)
	{
		int cappedOnlineRaceStreak = this.GetCappedOnlineRaceStreak(raceClass);
		float num = global::UnityEngine.Random.Range(0f, 1f);
		global::EB.Debug.LogWarning(string.Concat(new object[] { "streak is ", cappedOnlineRaceStreak, ", rand is ", num }), new object[0]);
		switch (cappedOnlineRaceStreak)
		{
		case 0:
			return UserSettings.DIFFICULTY.MEDIUM;
		case 1:
			return (num >= 0.9f) ? UserSettings.DIFFICULTY.HARD : UserSettings.DIFFICULTY.MEDIUM;
		case 2:
			return (num >= 0.7f) ? UserSettings.DIFFICULTY.HARD : UserSettings.DIFFICULTY.MEDIUM;
		case 3:
			return (num >= 0.4f) ? UserSettings.DIFFICULTY.HARD : UserSettings.DIFFICULTY.MEDIUM;
		case 4:
			return UserSettings.DIFFICULTY.HARD;
		case 5:
			return (num >= 0.8f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 6:
			return (num >= 0.6f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 7:
			return (num >= 0.4f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 8:
			return (num >= 0.2f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 9:
			return UserSettings.DIFFICULTY.EXPERT;
		default:
			return UserSettings.DIFFICULTY.EXPERT;
		}
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x0002DD60 File Offset: 0x0002BF60
	public int GetOnlineRaceTotalStreak()
	{
		int num = 0;
		foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
		{
			MapManager.Class @class = (MapManager.Class)((int)obj);
			num += this.GetOnlineRaceStreak(@class);
		}
		return num;
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x0002DDE0 File Offset: 0x0002BFE0
	public int GetOnlineRaceStreak(MapManager.Class tier)
	{
		if (this._onlineStreaks.Contains((int)tier))
		{
			return Convert.ToInt32(this._onlineStreaks[(int)tier]);
		}
		return 0;
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x0002DE1C File Offset: 0x0002C01C
	public int GetCappedOnlineRaceStreak(MapManager.Class tier)
	{
		int num = this.GetOnlineRaceStreak(tier);
		if (num > Tuning.Instance.OnlineRaceTierStreakCap)
		{
			num = Tuning.Instance.OnlineRaceTierStreakCap;
		}
		return num;
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x0002DE50 File Offset: 0x0002C050
	public void AddOnlineRaceStreak(MapManager.Class tier)
	{
		if (this._onlineStreaks.Contains((int)tier))
		{
			this._onlineStreaks[(int)tier] = this.GetOnlineRaceStreak(tier) + 1;
		}
		else
		{
			this._onlineStreaks[(int)tier] = 1;
		}
		float num = (float)this.GetOnlineRaceTotalStreak();
		if (num > StatManager.Instance.GetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK))
		{
			StatManager.Instance.SetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK, num);
		}
		this.Save();
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x0002DEDC File Offset: 0x0002C0DC
	public void DebugPrintAwayRaceResults(int timeSinceLastLogin)
	{
		List<OnlineRaceManager.AwayRaceResult> list = this.CalculateAwayWinLoss(timeSinceLastLogin);
		foreach (OnlineRaceManager.AwayRaceResult awayRaceResult in list)
		{
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Away Race Results - ",
				awayRaceResult.CarRecord.recipe.Name,
				" - Wins: ",
				awayRaceResult.Wins,
				" - Losses: ",
				awayRaceResult.Losses
			}), new object[0]);
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x0002DF9C File Offset: 0x0002C19C
	private void ResetOnlineRaceData()
	{
		this._onlineExpiryTime = 0;
		this._raceState = 0;
		this._displayedWhileAwayRewardScreen = false;
		this._onlineStreaks.Clear();
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0002DFD4 File Offset: 0x0002C1D4
	public Coroutine FindCar(CarClass.CAR_CLASS carClass, global::EB.Action<CarManager.CarRecord> callback)
	{
		float curOnlineRaceAiQuarterMileTime = this.GetCurOnlineRaceAiQuarterMileTime(carClass);
		float num = curOnlineRaceAiQuarterMileTime - Tuning.Instance.OnlineRaceQMileRangeVariance;
		float num2 = curOnlineRaceAiQuarterMileTime + Tuning.Instance.OnlineRaceQMileRangeVariance;
		return this.FindCar(num, num2, carClass, callback);
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x0002E010 File Offset: 0x0002C210
	public Coroutine FindCar(float minQMileTime, float maxQMileTime, CarClass.CAR_CLASS carClass, global::EB.Action<CarManager.CarRecord> callback)
	{
		CarManager.CarRecord carRecord = this.FindAndRemoveRecord(minQMileTime, maxQMileTime, carClass);
		if (carRecord != null)
		{
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Found a record from cached record list. Matched online race qMileTimes: ",
				carRecord.recipe.Name,
				": ",
				carRecord.quartermile
			}), new object[0]);
			callback(carRecord);
			return null;
		}
		this._findCarCallback = callback;
		global::EB.Debug.Log(string.Concat(new object[] { "OnlineRaceManager - Looking for qMileTime from ", minQMileTime, " to ", maxQMileTime }), new object[0]);
		return CarManager.Instance.FindCars(minQMileTime, maxQMileTime, carClass, Tuning.Instance.OnlineRaceQMileTotalMatch, new Action<CarClass.CAR_CLASS, float, float, List<CarManager.CarRecord>, List<User>>(this.OnCarsFromServer));
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x0002E0DC File Offset: 0x0002C2DC
	private void OnCarsFromServer(CarClass.CAR_CLASS carClass, float minQMile, float maxQMile, List<CarManager.CarRecord> records, List<User> users)
	{
		global::EB.Debug.Log("Total qMileTime Matches found: " + records.Count, new object[0]);
		if (this._cachedFoundRecords[carClass].Count > 15)
		{
			this._cachedFoundRecords[carClass].Clear();
		}
		foreach (CarManager.CarRecord carRecord in records)
		{
			CarManager.CarRecord carRecord2 = new CarManager.CarRecord(carRecord);
			if (!carRecord2.recipe.ValidateRecipe())
			{
				global::EB.Debug.LogWarning("Invalid recipe! Creating a random one. Bad recipe is:  " + carRecord2.recipe.ToJson(), new object[0]);
				carRecord2.recipe = CarDB.GetRandomRecipeForQuarterMile(carClass, (minQMile + maxQMile) / 2f, minQMile, maxQMile, true);
				global::EB.Debug.LogWarning("Replacement recipe is: " + carRecord2.recipe.ToJson(), new object[0]);
			}
			User user = Hub.Instance.UserManager.GetUser(carRecord2.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Matched online race qMileTimes: ",
					carRecord2.recipe.Name,
					": ",
					carRecord2.quartermile,
					" ---UserName: ",
					user.Name,
					" ---UserId: ",
					carRecord2.userId,
					" ---Recipe: ",
					carRecord2.recipe.ToJson()
				}), new object[0]);
				this._cachedFoundRecords[carClass].Add(carRecord2);
			}
		}
		CarManager.CarRecord carRecord3 = this.FindAndRemoveRecord(minQMile, maxQMile, carClass);
		if (carRecord3 != null)
		{
			global::EB.Debug.LogWarning(string.Concat(new object[]
			{
				"foundRecord: userId = ",
				carRecord3.userId,
				", carId = ",
				carRecord3.carId,
				", qm = ",
				carRecord3.quartermile,
				", recipe = ",
				carRecord3.recipe.ToJson()
			}), new object[0]);
		}
		else
		{
			global::EB.Debug.LogWarning("No record found!", new object[0]);
		}
		if (carRecord3 == null)
		{
			if (Mathf.Abs(maxQMile - minQMile) < (float)Tuning.Instance.OnlineRaceFindCarsRetry * Tuning.Instance.OnlineRaceQMileRangeVariance)
			{
				float num = maxQMile + Tuning.Instance.OnlineRaceQMileRangeVariance;
				global::EB.Debug.LogWarning(string.Concat(new object[] { "Unable to find entry, expanding search range to ", minQMile, " to ", num }), new object[0]);
				this.FindCar(minQMile, num, carClass, this._findCarCallback);
			}
			else
			{
				global::EB.Debug.LogWarning(string.Concat(new object[] { "Could not find a record matching quarterMile time range: ", minQMile, " to ", maxQMile, " for car tier: ", carClass }), new object[0]);
				this._findCarCallback(carRecord3);
			}
		}
		else
		{
			if (carRecord3.recipe.quartermile <= 0f)
			{
				global::EB.Debug.LogWarning("Found Record has bad quartermile time - recalculating!", new object[0]);
				float num2 = 0f;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(carRecord3.recipe._engineUpgradeList);
				float num3 = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(carRecord3.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num2);
				carRecord3.recipe.quartermile = num3;
				carRecord3.eBrakeMultiplier = num2;
			}
			this._findCarCallback(carRecord3);
		}
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0002E4A4 File Offset: 0x0002C6A4
	private CarManager.CarRecord FindAndRemoveRecord(float qMileTime, CarClass.CAR_CLASS carClass)
	{
		float num = qMileTime - Tuning.Instance.OnlineRaceQMileRangeVariance;
		float num2 = qMileTime + Tuning.Instance.OnlineRaceQMileRangeVariance;
		return this.FindAndRemoveRecord(num, num2, carClass);
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0002E4D4 File Offset: 0x0002C6D4
	private CarManager.CarRecord FindAndRemoveRecord(float minQMileTime, float maxQMileTime, CarClass.CAR_CLASS carClass)
	{
		if (this._cachedFoundRecords[carClass].Count == 0)
		{
			return null;
		}
		CarManager.CarRecord carRecord = null;
		int num = -1;
		for (int i = 0; i < this._cachedFoundRecords[carClass].Count; i++)
		{
			CarManager.CarRecord carRecord2 = this._cachedFoundRecords[carClass][i];
			if (carRecord2.quartermile >= minQMileTime && carRecord2.quartermile <= maxQMileTime)
			{
				carRecord = carRecord2;
				num = i;
				break;
			}
		}
		if (carRecord != null)
		{
			this._cachedFoundRecords[carClass].RemoveAt(num);
		}
		return carRecord;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x0002E56C File Offset: 0x0002C76C
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x0002E588 File Offset: 0x0002C788
	public IEnumerator Save(Id userId, Hashtable data)
	{
		Serialization.Serialize("expiry", this._onlineExpiryTime, data);
		Serialization.Serialize("race_state", this._raceState, data);
		data["streaks"] = this._onlineStreaks;
		yield break;
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x0002E5B4 File Offset: 0x0002C7B4
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.ResetOnlineRaceData();
		int value = 0;
		if (Serialization.Deserialize<int>("expiry", data, ref value))
		{
			this._onlineExpiryTime = value;
		}
		if (Serialization.Deserialize<int>("race_state", data, ref value))
		{
			this._raceState = value;
		}
		Hashtable tmp = Dot.Object("streaks", data, new Hashtable());
		foreach (object obj in tmp)
		{
			DictionaryEntry pair = (DictionaryEntry)obj;
			int hashKey = 0;
			int hashValue = 0;
			if (int.TryParse(pair.Key.ToString(), out hashKey) && int.TryParse(pair.Value.ToString(), out hashValue))
			{
				this._onlineStreaks[hashKey] = hashValue;
			}
			else
			{
				global::EB.Debug.LogError("Problem reading online race streak save data", new object[0]);
			}
		}
		yield break;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x0002E5E0 File Offset: 0x0002C7E0
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0002E5F4 File Offset: 0x0002C7F4
	public string Key
	{
		get
		{
			return "onlineRaces";
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0002E5FC File Offset: 0x0002C7FC
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000790 RID: 1936
	private const int MAX_CACHED_RECORDS_PER_TIER = 15;

	// Token: 0x04000791 RID: 1937
	private Hashtable _onlineStreaks = new Hashtable();

	// Token: 0x04000792 RID: 1938
	private SafeInt _onlineExpiryTime = 0;

	// Token: 0x04000793 RID: 1939
	private SafeInt _raceState = 0;

	// Token: 0x04000794 RID: 1940
	private bool _displayedWhileAwayRewardScreen;

	// Token: 0x04000795 RID: 1941
	private Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>> _cachedFoundRecords = new Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>>();

	// Token: 0x04000796 RID: 1942
	private global::EB.Action<CarManager.CarRecord> _findCarCallback;

	// Token: 0x02000182 RID: 386
	public enum RACE_STATE
	{
		// Token: 0x04000799 RID: 1945
		LOST,
		// Token: 0x0400079A RID: 1946
		WON
	}

	// Token: 0x02000183 RID: 387
	public class AwayRaceResult
	{
		// Token: 0x0400079B RID: 1947
		public CarManager.CarRecord CarRecord;

		// Token: 0x0400079C RID: 1948
		public int Wins;

		// Token: 0x0400079D RID: 1949
		public int Losses;

		// Token: 0x0400079E RID: 1950
		public int RewardedCurrency;

		// Token: 0x0400079F RID: 1951
		public int RewardedRespect;
	}
}
