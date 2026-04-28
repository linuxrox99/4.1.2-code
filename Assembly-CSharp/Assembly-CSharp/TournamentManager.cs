using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001E1 RID: 481
public class TournamentManager : SubSystem, IRaceReporingClient
{
	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0004744C File Offset: 0x0004564C
	// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00047454 File Offset: 0x00045654
	public static TournamentManager Instance { get; private set; }

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00047468 File Offset: 0x00045668
	// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x0004745C File Offset: 0x0004565C
	public TournamentManager.TournamentInfo Latest { get; private set; }

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0004747C File Offset: 0x0004567C
	// (set) Token: 0x06000BCB RID: 3019 RVA: 0x00047470 File Offset: 0x00045670
	public int PrizeCount { get; private set; }

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00047490 File Offset: 0x00045690
	// (set) Token: 0x06000BCD RID: 3021 RVA: 0x00047484 File Offset: 0x00045684
	public int MessageCount { get; private set; }

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x000474A4 File Offset: 0x000456A4
	// (set) Token: 0x06000BCF RID: 3023 RVA: 0x00047498 File Offset: 0x00045698
	public TournamentManager.RestXp RestXpInfo { get; private set; }

	// Token: 0x06000BD1 RID: 3025 RVA: 0x000474AC File Offset: 0x000456AC
	public override void Initialize(Config config)
	{
		TournamentManager.Instance = this;
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x000474B4 File Offset: 0x000456B4
	public override void Connect()
	{
		if (base.Hub.LoginManager.LoginData != null)
		{
			this.OnFetch(string.Empty, Dot.Object("tournaments", base.Hub.LoginManager.LoginData, null));
		}
		else
		{
			this.Fetch();
		}
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x00047510 File Offset: 0x00045710
	public override void Disconnect(bool isLogout)
	{
		this.Latest = null;
		this.RestXpInfo = new TournamentManager.RestXp(null);
		this.lastFetch = 0;
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x0004752C File Offset: 0x0004572C
	private void OnFetch(string err, object data)
	{
		this.Latest = null;
		if (data != null)
		{
			this.Latest = new TournamentManager.TournamentInfo(data);
			global::EB.Debug.Log("There is a latest tournament: " + this.Latest.name, new object[0]);
			this.PrizeCount = Dot.Integer("prizes", data, this.PrizeCount);
			this.MessageCount = Dot.Integer("messages", data, this.MessageCount);
			this.RestXpInfo = new TournamentManager.RestXp(Dot.Object("restXp", data, null));
		}
		else
		{
			this.RestXpInfo = new TournamentManager.RestXp(null);
		}
		this.lastFetch = global::EB.Time.Now;
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x000475D4 File Offset: 0x000457D4
	public void Fetch()
	{
		this.Fetch(false, null);
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x000475E0 File Offset: 0x000457E0
	public void Fetch(bool force, global::EB.Action cb)
	{
		if (!force && global::EB.Time.Now - this.lastFetch < 900)
		{
			if (cb != null)
			{
				cb();
			}
			return;
		}
		Request request = base.Hub.ApiEndPoint.Get("/tournaments/latest");
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnFetch(string.Empty, res.result);
			}
			if (cb != null)
			{
				cb();
			}
		});
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x00047668 File Offset: 0x00045868
	private void OnFetchPrizes(string err, object data)
	{
		if (data != null)
		{
			this.PrizeCount = Dot.Integer("prizes", data, this.PrizeCount);
		}
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x00047688 File Offset: 0x00045888
	public void FetchPrizes(bool force = false, global::EB.Action cb = null)
	{
		Request request = base.Hub.ApiEndPoint.Get("/tournaments/prizecount");
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnFetchPrizes(string.Empty, res.result);
			}
			if (cb != null)
			{
				cb();
			}
		});
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x000476E0 File Offset: 0x000458E0
	public int GetLastFetchTime()
	{
		return this.lastFetch;
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000BDA RID: 3034 RVA: 0x000476E8 File Offset: 0x000458E8
	public string DataLookup
	{
		get
		{
			return "tournament";
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000476F0 File Offset: 0x000458F0
	public bool IsReportingComplete
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x000476F4 File Offset: 0x000458F4
	public void OnReportingData(string error, Hashtable data)
	{
		if (data != null)
		{
			Hashtable hashtable = Dot.Object("restXp", data, null);
			this.RestXpInfo = new TournamentManager.RestXp(hashtable);
		}
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x00047720 File Offset: 0x00045920
	public override void Async(string message, object payload)
	{
		base.Async(message, payload);
		string text = message.ToLower();
		switch (text)
		{
		case "addsoft":
		{
			int num2 = Dot.Integer("value", payload, 0);
			Profile.Instance.AddSoftCurrency(num2);
			break;
		}
		case "addxp":
		{
			int num3 = Dot.Integer("value", payload, 0);
			Profile.Instance.AddXP(num3);
			break;
		}
		case "fetch":
		{
			int num4 = Dot.Integer("value", payload, 0);
			Coroutines.SetTimeout(new global::EB.Action(this.Fetch), num4);
			break;
		}
		case "prizecount":
			this.PrizeCount = Dot.Integer("value", payload, this.PrizeCount);
			break;
		case "messagecount":
			this.MessageCount = Dot.Integer("value", payload, this.MessageCount);
			break;
		case "xpscore":
		{
			int num5 = Dot.Integer("value", payload, 0);
			ScreenManager.Instance.BroadcastMessage("OnTournamentXPScore", num5, SendMessageOptions.DontRequireReceiver);
			break;
		}
		}
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x000478A4 File Offset: 0x00045AA4
	public void Report(Hashtable scores, Hashtable actionAttributes, Hashtable playerAttributes)
	{
		playerAttributes["level"] = Profile.Instance.Level;
		playerAttributes["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		playerAttributes["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		playerAttributes["totalXp"] = Profile.Instance.XP;
		playerAttributes["totalCoins"] = Profile.Instance.SoftCurrency;
		if (!playerAttributes.ContainsKey("recipe"))
		{
			playerAttributes["recipe"] = Profile.Instance.Recipe.ToHashtable();
		}
		Request request = base.Hub.ApiEndPoint.Post("/tournaments/report");
		request.AddData("api", this.TournamentAPIVersion);
		request.AddData("scores", scores);
		request.AddData("attributes", actionAttributes);
		request.AddData("player", playerAttributes);
		request.AddData("nonce", Nonce.Generate());
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			Hashtable hashtable = res.hashtable;
			if (hashtable != null)
			{
				ArrayList arrayList = Dot.Array("reports", hashtable, new ArrayList());
				if (arrayList != null && arrayList.Count > 0)
				{
					Hashtable hashtable2 = arrayList[0] as Hashtable;
					string text = Dot.String("type", hashtable2, string.Empty);
					if (text.ToLower().Equals("xp"))
					{
						int num = Dot.Integer("score", hashtable2, 0);
						ScreenManager.Instance.BroadcastMessage("OnTournamentXPScore", num, SendMessageOptions.DontRequireReceiver);
					}
				}
				Hashtable hashtable3 = Dot.Object("restXp", hashtable, null);
				this.RestXpInfo = new TournamentManager.RestXp(hashtable3);
			}
		});
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x000479E4 File Offset: 0x00045BE4
	public void ReportXPFromSpend(int xp, int spentAmount, bool spentHard, string spentOn)
	{
		if (spentOn == "debug")
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		hashtable["xp"] = xp;
		hashtable["coins"] = 0;
		hashtable2["purchase"] = true;
		hashtable2["amount"] = spentAmount;
		hashtable2["hard"] = spentHard;
		hashtable2["bought"] = spentOn;
		this.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x00047A80 File Offset: 0x00045C80
	public bool ShowTestTrack()
	{
		return this.Latest != null && this.Latest.IsActive() && this.Latest.isTestTrackEvent;
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x00047AB8 File Offset: 0x00045CB8
	public bool IsEventTestTrack(string eventId)
	{
		return this.Latest.id == eventId && this.Latest.isTestTrackEvent;
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x00047AEC File Offset: 0x00045CEC
	public int GetEPForTestTrack(MapManager.Class tier, int raceIndex)
	{
		raceIndex = Mathf.Max(0, raceIndex);
		raceIndex = Mathf.Min(Tuning.Instance.EventPointsPerTrack.Length - 1, raceIndex);
		int num = Tuning.Instance.EventPointsPerTrack[raceIndex];
		float num2 = Tuning.Instance.EventPointsMultipliers[tier - MapManager.Class.ONE];
		return Mathf.RoundToInt((float)num * num2);
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x00047B40 File Offset: 0x00045D40
	public int GetTestEventTotalEP()
	{
		return (this.Latest == null) ? 0 : this.Latest.score;
	}

	// Token: 0x04000B46 RID: 2886
	public const int TEST_TRACK_RACES_TOTAL = 6;

	// Token: 0x04000B47 RID: 2887
	private const int kFetchSeconds = 900;

	// Token: 0x04000B48 RID: 2888
	private readonly int TournamentAPIVersion = 2;

	// Token: 0x04000B49 RID: 2889
	private int lastFetch;

	// Token: 0x020001E2 RID: 482
	public class RestXp
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00047C10 File Offset: 0x00045E10
		public RestXp(Hashtable data = null)
		{
			this.Current = 0;
			this.Enabled = false;
			if (data != null)
			{
				this.Current = Dot.Integer("current", data, -1);
				if (this.Current == -1)
				{
					this.Current = Dot.Integer("c", data, -1);
				}
				this.Enabled = Dot.Bool("enabled", data, false);
				if (!this.Enabled)
				{
					this.Enabled = Dot.Bool("e", data, false);
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x00047C98 File Offset: 0x00045E98
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x00047CA0 File Offset: 0x00045EA0
		public int Current { get; private set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00047CAC File Offset: 0x00045EAC
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x00047CB4 File Offset: 0x00045EB4
		public bool Enabled { get; private set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00047CC0 File Offset: 0x00045EC0
		public bool Active
		{
			get
			{
				return this.Current >= 0 && this.Enabled;
			}
		}
	}

	// Token: 0x020001E3 RID: 483
	public class TournamentInfo
	{
		// Token: 0x06000BEB RID: 3051 RVA: 0x00047CDC File Offset: 0x00045EDC
		public TournamentInfo(object data)
		{
			this.id = Dot.String("id", data, string.Empty);
			this.name = Dot.String("name", data, string.Empty);
			this.message = Dot.String("message", data, string.Empty);
			this.starts = Dot.Integer("starts", data, 0);
			this.ends = Dot.Integer("ends", data, 0);
			this.rank = Dot.Integer("rank", data, -1);
			this.ended = Dot.Bool("ended", data, false);
			this.score = Dot.Integer("score", data, 0);
			this.isTestTrackEvent = Dot.Bool("isTestTrackEvent", data, false);
			ArrayList arrayList = Dot.Array("racemodes", data, new ArrayList());
			foreach (object obj in arrayList)
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						RaceDB.RACE_MODE race_MODE = (RaceDB.RACE_MODE)((int)Enum.Parse(typeof(RaceDB.RACE_MODE), text, true));
						this.raceModes.Add(race_MODE);
					}
					catch
					{
					}
				}
			}
			ArrayList arrayList2 = Dot.Array("racetypes", data, new ArrayList());
			foreach (object obj2 in arrayList2)
			{
				string text2 = obj2 as string;
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						RaceDB.RACE_TYPE race_TYPE = (RaceDB.RACE_TYPE)((int)Enum.Parse(typeof(RaceDB.RACE_TYPE), text2, true));
						this.raceTypes.Add(race_TYPE);
					}
					catch
					{
					}
				}
			}
			int num = Dot.Integer("min", data, 0);
			int num2 = Dot.Integer("max", data, 0);
			if (this.ended && num != 0 && num2 != 0)
			{
				this.prize = this.rank >= num && this.rank <= num2;
			}
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00047F90 File Offset: 0x00046190
		public bool IsRaceModeIncluded(RaceDB.RACE_MODE mode)
		{
			return this.raceModes.Contains(mode);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00047FA0 File Offset: 0x000461A0
		public bool IsRaceTypeIncluded(RaceDB.RACE_TYPE type)
		{
			return this.raceTypes.Contains(type);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00047FB0 File Offset: 0x000461B0
		public bool IsRaceIncluded(RaceDB.RACE_MODE mode, RaceDB.RACE_TYPE type)
		{
			return this.IsRaceModeIncluded(mode) && this.IsRaceTypeIncluded(type);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00047FC8 File Offset: 0x000461C8
		public bool IsActive()
		{
			return this.ends > global::EB.Time.Now;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00047FD8 File Offset: 0x000461D8
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x00047FE8 File Offset: 0x000461E8
		public TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS SeenStatus
		{
			get
			{
				return (TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS)SecurePrefs.GetInt(this.id, 0);
			}
			set
			{
				SecurePrefs.SetInt(this.id, (int)value);
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00047FF8 File Offset: 0x000461F8
		public ArrayList GetPointMilestones()
		{
			if (RaceWarsManager.Instance.RaceWarsOn)
			{
				return RaceWarsManager.Instance.PointMilestones;
			}
			return null;
		}

		// Token: 0x04000B52 RID: 2898
		public string id;

		// Token: 0x04000B53 RID: 2899
		public string name;

		// Token: 0x04000B54 RID: 2900
		public string description;

		// Token: 0x04000B55 RID: 2901
		public string message;

		// Token: 0x04000B56 RID: 2902
		public string mainTexture;

		// Token: 0x04000B57 RID: 2903
		public int starts;

		// Token: 0x04000B58 RID: 2904
		public int ends;

		// Token: 0x04000B59 RID: 2905
		public int rank;

		// Token: 0x04000B5A RID: 2906
		public int score;

		// Token: 0x04000B5B RID: 2907
		public bool ended;

		// Token: 0x04000B5C RID: 2908
		public bool isTestTrackEvent;

		// Token: 0x04000B5D RID: 2909
		public bool prize;

		// Token: 0x04000B5E RID: 2910
		private List<RaceDB.RACE_TYPE> raceTypes = new List<RaceDB.RACE_TYPE>();

		// Token: 0x04000B5F RID: 2911
		private List<RaceDB.RACE_MODE> raceModes = new List<RaceDB.RACE_MODE>();

		// Token: 0x020001E4 RID: 484
		public enum TOURNAMENT_SEEN_STATUS
		{
			// Token: 0x04000B61 RID: 2913
			NOT_SEEN,
			// Token: 0x04000B62 RID: 2914
			SEEN_NEW_TOURNAMENT,
			// Token: 0x04000B63 RID: 2915
			SEEN_RESULTS
		}
	}
}
