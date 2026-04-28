using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001FC RID: 508
public class ObjectivesManager : MonoBehaviour
{
	// Token: 0x06000C94 RID: 3220 RVA: 0x0004BC60 File Offset: 0x00049E60
	public ObjectivesManager()
	{
		this.Objectives = new List<global::ObjectivesManager.ObjectiveData>();
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0004BC8C File Offset: 0x00049E8C
	// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0004BC94 File Offset: 0x00049E94
	public static global::ObjectivesManager Instance { get; private set; }

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0004BC9C File Offset: 0x00049E9C
	// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0004BCA4 File Offset: 0x00049EA4
	public List<global::ObjectivesManager.ObjectiveData> Objectives { get; private set; }

	// Token: 0x06000C99 RID: 3225 RVA: 0x0004BCB0 File Offset: 0x00049EB0
	public void LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType type, bool checkManufacturer = true, CarDB.Recipe playerCurrentRecipe = null)
	{
		if (this.Objectives != null)
		{
			global::ObjectivesManager.ObjectiveData objectiveData;
			foreach (global::ObjectivesManager.ObjectiveData objectiveData2 in this.Objectives)
			{
				objectiveData = objectiveData2;
				if (objectiveData.RequirementType == type && !objectiveData.Objective.IsComplete)
				{
					CarDB.Recipe recipe = ((playerCurrentRecipe != null) ? playerCurrentRecipe : Profile.Instance.Recipe);
					string manufacturer = objectiveData.Manufacturer;
					string text = CarDB.GetCarMetaData(recipe.hash).logoSpriteName.ToLower();
					if (text.ToLower().Contains("srt"))
					{
						text = "dodge";
					}
					if (!checkManufacturer || !(manufacturer != string.Empty) || text.Contains(manufacturer.ToLower()))
					{
						ObjectiveReport objectiveReport = this._reportList.Find((ObjectiveReport report) => report.Id == objectiveData.Objective.Id);
						if (objectiveReport != null)
						{
							objectiveReport.IncrementCount();
						}
						else
						{
							ObjectiveReport objectiveReport2 = new ObjectiveReport(objectiveData.Category.ToString().ToLower(), objectiveData.Objective.Id, 1);
							this._reportList.Add(objectiveReport2);
						}
					}
				}
			}
		}
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0004BE40 File Offset: 0x0004A040
	public List<global::ObjectivesManager.ObjectiveData> GetObjectiveProgress()
	{
		List<global::ObjectivesManager.ObjectiveData> list = new List<global::ObjectivesManager.ObjectiveData>();
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this._shouldDisplayDict.Values)
		{
			if (!objectiveData.Objective.IsComplete)
			{
				list.Add(objectiveData);
			}
		}
		this._shouldDisplayDict.Clear();
		return list;
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0004BED0 File Offset: 0x0004A0D0
	public void Report()
	{
		if (this._reportList.Count > 0)
		{
			ObjectiveReport report;
			foreach (ObjectiveReport objectiveReport in this._reportList)
			{
				report = objectiveReport;
				global::ObjectivesManager.ObjectiveData objectiveData = this.Objectives.Find((global::ObjectivesManager.ObjectiveData objective) => objective.Objective.Id == report.Id);
				objectiveData.Objective.IncrementProgress(1);
				this._shouldDisplayDict[objectiveData.Objective.Id] = objectiveData;
			}
			Hub.Instance.ObjectivesManager.Report(this._reportList, new global::EB.Action<List<ObjectiveItem>>(this.OnObjectivesLoaded));
			this._reportList.Clear();
		}
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0004BFB4 File Offset: 0x0004A1B4
	public void ResyncObjectives(global::EB.Action<List<global::ObjectivesManager.ObjectiveData>> cb)
	{
		Hub.Instance.ObjectivesManager.Sync(delegate(List<ObjectiveItem> objectives)
		{
			this.OnObjectivesLoaded(objectives);
			foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
			{
				if (objectiveData.Objective.IsComplete)
				{
					objectiveData.Rewarded = true;
				}
			}
			if (cb != null)
			{
				cb(this.Objectives);
			}
		});
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0004BFF0 File Offset: 0x0004A1F0
	public int NewObjectiveCount()
	{
		int num = 0;
		if (this.Objectives != null)
		{
			foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
			{
				if (objectiveData.Objective.IsNew)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x0004C074 File Offset: 0x0004A274
	public int GetCompletedCount()
	{
		int num = 0;
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
		{
			if (objectiveData.Objective.IsComplete)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x0004C0EC File Offset: 0x0004A2EC
	public bool AnyObjectiveComplete(bool checkRewarded)
	{
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
		{
			if (objectiveData.Objective.IsComplete && ((checkRewarded && !objectiveData.Rewarded) || !checkRewarded))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x0004C17C File Offset: 0x0004A37C
	public bool AllObjectivesComplete()
	{
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
		{
			if (!objectiveData.Objective.IsComplete)
			{
				return false;
			}
		}
		return this.Objectives.Count > 0;
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0004C20C File Offset: 0x0004A40C
	// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x0004C214 File Offset: 0x0004A414
	public bool ShouldShowObjectiveScreen { get; private set; }

	// Token: 0x06000CA3 RID: 3235 RVA: 0x0004C220 File Offset: 0x0004A420
	public void ShowingObjectivesScreen()
	{
		this.ShouldShowObjectiveScreen = false;
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0004C22C File Offset: 0x0004A42C
	public void ResetObjectives()
	{
		Hub.Instance.ObjectivesManager.ResetObjectives();
		this.ResyncObjectives(null);
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x0004C244 File Offset: 0x0004A444
	private void OnObjectivesLoaded(List<ObjectiveItem> objectives)
	{
		this.Objectives.Clear();
		foreach (ObjectiveItem objectiveItem in objectives)
		{
			if (objectiveItem.IsValid)
			{
				this.Objectives.Add(new global::ObjectivesManager.ObjectiveData(objectiveItem));
			}
		}
		this.Objectives.Sort(delegate(global::ObjectivesManager.ObjectiveData x, global::ObjectivesManager.ObjectiveData y)
		{
			if (x.Category < y.Category)
			{
				return -1;
			}
			if (x.Category > y.Category)
			{
				return 1;
			}
			return 0;
		});
		this.ShouldShowObjectiveScreen = true;
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x0004C2F4 File Offset: 0x0004A4F4
	private void Awake()
	{
		global::ObjectivesManager.Instance = this;
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x0004C2FC File Offset: 0x0004A4FC
	public void Initialize()
	{
		this.OnObjectivesLoaded(Hub.Instance.ObjectivesManager.Objectives);
		Hub.Instance.ObjectivesManager.OnFetchedObjectivesComplete += this.OnObjectivesLoaded;
	}

	// Token: 0x04000BB6 RID: 2998
	public const int MAX_DAILY_GOALS = 3;

	// Token: 0x04000BB7 RID: 2999
	private List<ObjectiveReport> _reportList = new List<ObjectiveReport>();

	// Token: 0x04000BB8 RID: 3000
	private Dictionary<string, global::ObjectivesManager.ObjectiveData> _shouldDisplayDict = new Dictionary<string, global::ObjectivesManager.ObjectiveData>();

	// Token: 0x020001FD RID: 509
	public class ObjectiveData
	{
		// Token: 0x06000CA9 RID: 3241 RVA: 0x0004C370 File Offset: 0x0004A570
		public ObjectiveData(ObjectiveItem item)
		{
			this.LastProgressShown = 0;
			this.Objective = item;
			this.Category = this.GetCategoryFromString(item.Category);
			this.Rewarded = item.Rewarded;
			this.RequirementType = this.GetTypeFromString(item.ObjectiveType);
			this.Manufacturer = string.Empty;
			if (item.Data != null)
			{
				foreach (object obj in item.Data)
				{
					Hashtable hashtable = (Hashtable)obj;
					this.Manufacturer = Dot.String("manufacture", hashtable, string.Empty);
					if (this.Manufacturer.ToLower().Equals("chevy"))
					{
						this.Manufacturer = "chevrolet";
					}
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0004C470 File Offset: 0x0004A670
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x0004C478 File Offset: 0x0004A678
		public int LastProgressShown { get; private set; }

		// Token: 0x06000CAC RID: 3244 RVA: 0x0004C484 File Offset: 0x0004A684
		public void UpdateLastProgressShown()
		{
			this.LastProgressShown = this.Objective.Current;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0004C498 File Offset: 0x0004A698
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0004C4A0 File Offset: 0x0004A6A0
		public ObjectiveItem Objective { get; private set; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0004C4AC File Offset: 0x0004A6AC
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x0004C4B4 File Offset: 0x0004A6B4
		public global::ObjectivesManager.ObjectiveCategory Category { get; private set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0004C4C0 File Offset: 0x0004A6C0
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0004C4C8 File Offset: 0x0004A6C8
		public bool Rewarded { get; set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0004C4D4 File Offset: 0x0004A6D4
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x0004C4DC File Offset: 0x0004A6DC
		public global::ObjectivesManager.ObjectiveRequirementType RequirementType { get; private set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0004C4E8 File Offset: 0x0004A6E8
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x0004C4F0 File Offset: 0x0004A6F0
		public string Manufacturer { get; private set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0004C4FC File Offset: 0x0004A6FC
		public RedeemerItem Reward
		{
			get
			{
				RedeemerItem redeemerItem;
				if (this.Objective.Rewards.Length > 0)
				{
					redeemerItem = this.Objective.Rewards[0];
				}
				else
				{
					redeemerItem = new RedeemerItem(null);
				}
				return redeemerItem;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0004C53C File Offset: 0x0004A73C
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x0004C5C0 File Offset: 0x0004A7C0
		public string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Objective.Name))
				{
					return this.Objective.Name;
				}
				switch (this.RequirementType)
				{
				case global::ObjectivesManager.ObjectiveRequirementType.RACE_WON:
					return "ID_UI_DAILY_GOALS_WINS_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT:
					return "ID_UI_DAILY_GOALS_SHIFTS_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT:
					return "ID_UI_DAILY_GOALS_DRIFTS_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH:
					return "ID_UI_DAILY_GOALS_LAUNCH_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE:
					return "ID_UI_DAILY_GOALS_PU_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE:
					return "ID_UI_DAILY_GOALS_VU_TITLE";
				default:
					return string.Empty;
				}
			}
			private set
			{
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0004C5C4 File Offset: 0x0004A7C4
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0004C740 File Offset: 0x0004A940
		public string Description
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Objective.Description))
				{
					return this.Objective.Description;
				}
				switch (this.RequirementType)
				{
				case global::ObjectivesManager.ObjectiveRequirementType.RACE_WON:
					return (!(this.Manufacturer == string.Empty)) ? Localizer.Format("ID_UI_DAILY_GOALS_MANU_WINS", new object[]
					{
						this.Objective.Target,
						this.Manufacturer
					}) : Localizer.Format("ID_UI_DAILY_GOALS_WINS", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT:
					return Localizer.Format("ID_UI_DAILY_GOALS_SHIFTS", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT:
					return Localizer.Format("ID_UI_DAILY_GOALS_DRIFTS", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH:
					return Localizer.Format("ID_UI_DAILY_GOALS_LAUNCH", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE:
					return Localizer.Format("ID_UI_DAILY_GOALS_PU", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE:
					return Localizer.Format("ID_UI_DAILY_GOALS_VU", new object[] { this.Objective.Target });
				default:
					return string.Empty;
				}
			}
			private set
			{
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0004C744 File Offset: 0x0004A944
		public string RewardTexture
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetTextureName(this.Reward, false);
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0004C768 File Offset: 0x0004A968
		public Color RewardColor
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetQuantityTextColour(this.Reward);
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0004C780 File Offset: 0x0004A980
		private global::ObjectivesManager.ObjectiveRequirementType GetTypeFromString(string type)
		{
			switch (type)
			{
			case "rw":
				return global::ObjectivesManager.ObjectiveRequirementType.RACE_WON;
			case "ps":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT;
			case "pd":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT;
			case "pl":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH;
			case "pu":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE;
			case "vu":
				return global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE;
			}
			global::EB.Debug.LogError("No objective type defined for string " + type, new object[0]);
			return global::ObjectivesManager.ObjectiveRequirementType.RACE_WON;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0004C84C File Offset: 0x0004AA4C
		private global::ObjectivesManager.ObjectiveCategory GetCategoryFromString(string cat)
		{
			switch (cat)
			{
			case "car":
				return global::ObjectivesManager.ObjectiveCategory.CAR;
			case "mid":
				return global::ObjectivesManager.ObjectiveCategory.MID;
			case "long":
				return global::ObjectivesManager.ObjectiveCategory.LONG;
			}
			global::EB.Debug.LogError("Unknown objective category {0}", new object[] { cat });
			return global::ObjectivesManager.ObjectiveCategory.CAR;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0004C8E0 File Offset: 0x0004AAE0
		public string GetManufacturerLogoName()
		{
			if (this.Manufacturer != string.Empty)
			{
				string text = this.Manufacturer.ToLower();
				string text2 = text;
				switch (text2)
				{
				case "acura":
					return "CarBrand_Acura";
				case "bmw":
					return "CarBrand_BMW";
				case "dodge":
					return "CarBrand_Dodge";
				case "srt":
					return "CarBrand_SRT";
				case "ford":
					return "CarBrand_Ford";
				case "honda":
					return "CarBrand_Honda";
				case "pontiac":
					return "CarBrand_Pontiac";
				case "chevrolet":
					return "CarBrand_Chevrolet";
				}
			}
			return string.Empty;
		}
	}

	// Token: 0x020001FE RID: 510
	public enum ObjectiveCategory
	{
		// Token: 0x04000BC7 RID: 3015
		CAR,
		// Token: 0x04000BC8 RID: 3016
		MID,
		// Token: 0x04000BC9 RID: 3017
		LONG
	}

	// Token: 0x020001FF RID: 511
	public enum ObjectiveRequirementType
	{
		// Token: 0x04000BCB RID: 3019
		RACE_WON,
		// Token: 0x04000BCC RID: 3020
		PERFECT_SHIFT,
		// Token: 0x04000BCD RID: 3021
		PERFECT_DRIFT,
		// Token: 0x04000BCE RID: 3022
		PERFECT_LAUNCH,
		// Token: 0x04000BCF RID: 3023
		PERFORMANCE_UPGRADE,
		// Token: 0x04000BD0 RID: 3024
		VISUAL_UPGRADE,
		// Token: 0x04000BD1 RID: 3025
		NUM
	}
}
