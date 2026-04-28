using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000210 RID: 528
public class RaceDB
{
	// Token: 0x06000DD0 RID: 3536 RVA: 0x000512B0 File Offset: 0x0004F4B0
	public static string SanitizeRaceId(string raceId)
	{
		char[] array = new char[] { '\r', '\n' };
		if (!string.IsNullOrEmpty(raceId))
		{
			return raceId.TrimEnd(array);
		}
		return string.Empty;
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x000512E8 File Offset: 0x0004F4E8
	public static RaceDB.RaceData GetRaceDBbyHash(int hash)
	{
		RaceDB.RaceData raceData = null;
		if (RaceDB._RaceDataDicByHash.TryGetValue(hash, out raceData))
		{
			return raceData;
		}
		return null;
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x0005130C File Offset: 0x0004F50C
	public static RaceDB.RaceData GetRaceDB(string raceId)
	{
		int num = Hash.StringHash(RaceDB.SanitizeRaceId(raceId).Trim());
		return RaceDB.GetRaceDBbyHash(num);
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x00051330 File Offset: 0x0004F530
	public static void Initialize(string fileName)
	{
		Memory.Unlock(RaceDB._RaceDataDicByHash);
		if (RaceDB._isInitialized)
		{
			return;
		}
		TextAsset textAsset = Assets.Load<TextAsset>(fileName);
		if (textAsset == null)
		{
			global::EB.Debug.LogError("File Not Found " + RaceDB._filename, new object[0]);
		}
		else
		{
			RaceDB.LoadRaceData(textAsset);
		}
		if (RaceDB._isInitialized)
		{
			RaceDB._filename = fileName;
		}
		Memory.Lock(RaceDB._RaceDataDicByHash, true);
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x000513A8 File Offset: 0x0004F5A8
	public static void LoadRaceData(TextAsset textAsset)
	{
		bool flag = false;
		string[] array = textAsset.text.Split(new char[] { '\n' });
		for (int i = 1; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[] { ',' });
			if (array2.Length != 1)
			{
				if (array2.Length != 31)
				{
					global::EB.Debug.LogError(string.Concat(new object[] { " RaceDB file wrong number of colums :", array2.Length, " instead of:", 31 }), new object[0]);
				}
				try
				{
					RaceDB.RaceData raceData = new RaceDB.RaceData();
					raceData.raceID = RaceDB.SanitizeRaceId(array2[0]);
					raceData.SetRaceType(array2[1]);
					raceData.sceneName = array2[2];
					raceData.trackCode = array2[3];
					raceData.title = array2[4];
					raceData.description = array2[5];
					raceData.raceIcon = array2[6];
					raceData.popupStartRace = array2[23];
					raceData.popupEndRace = array2[24];
					raceData.SetDifficulty(array2[25]);
					raceData.rewardAiCar = !array2[26].Equals(string.Empty) && Convert.ToBoolean(Convert.ToInt32(array2[26]));
					raceData.SetAiVehicle(array2[20]);
					raceData.aiName = array2[18];
					raceData.SetPlayerVehicle(array2[27]);
					raceData.playerVisual = array2[29];
					if (!float.TryParse(array2[28], out raceData.playerTargetTime))
					{
						raceData.playerTargetTime = 0f;
					}
					if (!int.TryParse(array2[7], out raceData.hardReward))
					{
						raceData.hardReward = 0;
					}
					if (!int.TryParse(array2[9], out raceData.softReward))
					{
						raceData.softReward = 0;
					}
					if (!int.TryParse(array2[11], out raceData.xpReward))
					{
						raceData.xpReward = 0;
					}
					if (!int.TryParse(array2[8], out raceData.hardReward2))
					{
						raceData.hardReward2 = 0;
					}
					if (!int.TryParse(array2[10], out raceData.softReward2))
					{
						raceData.softReward2 = 0;
					}
					if (!int.TryParse(array2[12], out raceData.xpReward2))
					{
						raceData.xpReward2 = 0;
					}
					if (!int.TryParse(array2[13], out raceData.respectReward))
					{
						raceData.respectReward = 0;
					}
					if (!int.TryParse(array2[14], out raceData.respectPenalty))
					{
						raceData.respectPenalty = 0;
					}
					if (!int.TryParse(array2[30], out raceData.requiredPI))
					{
						raceData.requiredPI = 0;
					}
					raceData.heistReward = array2[15];
					raceData.heistHardCurrencyReward = array2[16];
					raceData.heistRewardTexture = array2[17];
					if (!float.TryParse(array2[19], out raceData.aiTargetTime))
					{
						raceData.aiTargetTime = 0f;
					}
					raceData.aiVisual = array2[21];
					raceData.raceClass = RaceDB.GetClass(raceData.raceID);
					raceData.raceMode = RaceDB.GetRaceMode(raceData.raceID);
					string[] array3 = array2[22].Split(new char[] { '&' });
					if (array3.Length == 0)
					{
						raceData.heistGateTimes = new float[1];
					}
					else
					{
						raceData.heistGateTimes = new float[array3.Length];
						for (int j = 0; j < array3.Length; j++)
						{
							if (!float.TryParse(array3[j], out raceData.heistGateTimes[j]))
							{
								raceData.heistGateTimes[j] = 0f;
							}
						}
					}
					if (!RaceDB._RaceDataDicByHash.ContainsKey(raceData.Hash))
					{
						RaceDB._RaceDataDicByHash[raceData.Hash] = raceData;
						RaceDB._RaceIDList.Add(raceData.raceID);
					}
					else
					{
						global::EB.Debug.LogError("Duplicated Race ID on CSV file! Fix it!", new object[0]);
					}
				}
				catch (Exception ex)
				{
					global::EB.Debug.Log(string.Concat(new object[]
					{
						"Failed to parse RaceDB line:",
						i,
						"   ",
						ex.ToString()
					}), new object[0]);
					flag = true;
				}
			}
		}
		foreach (string text in RaceDB._RaceIDList)
		{
			string text2 = RaceDB.GetRaceDB(text).raceClass + "_" + RaceDB.GetRaceDB(text).raceMode;
			if (RaceDB.GetRaceIds(RaceDB.GetRaceDB(text).raceClass, RaceDB.GetRaceDB(text).raceMode) == null)
			{
				RaceDB._raceIdsByClassAndMode[text2] = new List<string>();
			}
			RaceDB._raceIdsByClassAndMode[text2].Add(text);
			text2 = RaceDB.GetRaceDB(text).raceClass + "_" + RaceDB.GetRaceDB(text).RaceType;
			if (RaceDB.GetRaceIds(RaceDB.GetRaceDB(text).raceClass, RaceDB.GetRaceDB(text).RaceType) == null)
			{
				RaceDB._raceIdsByClassAndType[text2] = new List<string>();
			}
			RaceDB._raceIdsByClassAndType[text2].Add(text);
		}
		RaceDB._isInitialized = !flag;
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x00051928 File Offset: 0x0004FB28
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_TYPE raceType)
	{
		List<string> list = null;
		if (RaceDB._raceIdsByClassAndType.TryGetValue(raceClass + "_" + raceType, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x00051964 File Offset: 0x0004FB64
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode)
	{
		List<string> list = null;
		if (RaceDB._raceIdsByClassAndMode.TryGetValue(raceClass + "_" + raceMode, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x000519A0 File Offset: 0x0004FBA0
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode, RaceDB.RACE_TYPE raceType)
	{
		List<string> raceIds = RaceDB.GetRaceIds(raceClass, raceMode);
		if (raceIds == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string text in raceIds)
		{
			if (RaceDB.GetRaceDB(text).RaceType == raceType)
			{
				list.Add(text);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x00051A38 File Offset: 0x0004FC38
	public static List<string> GetRaceIds(RaceDB.RACE_MODE raceMode)
	{
		List<string> list = new List<string>();
		foreach (string text in RaceDB._RaceIDList)
		{
			if (RaceDB.GetRaceDB(text).raceMode == raceMode)
			{
				list.Add(text);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x00051AC4 File Offset: 0x0004FCC4
	public static List<string> GetAllRaceIds()
	{
		return RaceDB._RaceIDList;
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x00051ACC File Offset: 0x0004FCCC
	public static bool IsPIRequirementMet(RaceDB.RaceData selectedRace)
	{
		if (!TutorialManager.Instance.IsTutorialCompleted() || selectedRace.raceID.Contains("racewars"))
		{
			return true;
		}
		int requiredPI = selectedRace.GetRequiredPI();
		int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		return selectedRace.raceMode != RaceDB.RACE_MODE.STORY || (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && pifromRecipe >= requiredPI);
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x00051B40 File Offset: 0x0004FD40
	public static bool IsSuspensionRequirementMet(RaceDB.RaceData selectedRace)
	{
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			return true;
		}
		int requiredSuspensionLevel = selectedRace.GetRequiredSuspensionLevel();
		int upgrade = Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION);
		return selectedRace.raceMode != RaceDB.RACE_MODE.STORY || (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && upgrade >= requiredSuspensionLevel);
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x00051B9C File Offset: 0x0004FD9C
	public static void LoadTuningData()
	{
		Memory.Unlock(RaceDB._RaceDataDicByHash);
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (string text in RaceDB._RaceIDList)
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text);
			tuningManager.Apply(raceDB, "race." + StringUtil.SafeKey(text));
		}
		Memory.Lock(RaceDB._RaceDataDicByHash, true);
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x00051C38 File Offset: 0x0004FE38
	public static string GetAllRaceInfoDebugString()
	{
		string text = string.Empty;
		foreach (string text2 in RaceDB._RaceIDList)
		{
			text = text + RaceDB.GetRaceInfoDebugString(text2) + "\n";
		}
		return text;
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x00051CB0 File Offset: 0x0004FEB0
	public static string GetRaceInfoDebugString(string raceId)
	{
		int num = Hash.StringHash(raceId);
		string text = string.Empty;
		foreach (float num2 in RaceDB._RaceDataDicByHash[num].heistGateTimes)
		{
			text = text + num2 + " ";
		}
		return string.Concat(new object[]
		{
			" \n Race ID:\t\t\t\t",
			raceId,
			" \n Race Type:\t\t\t",
			RaceDB._RaceDataDicByHash[num].RaceType.ToString(),
			" \n Scene Name:\t\t",
			RaceDB._RaceDataDicByHash[num].sceneName,
			" \n Track Code:\t\t\t",
			RaceDB._RaceDataDicByHash[num].trackCode,
			" \n description:\t\t\t",
			RaceDB._RaceDataDicByHash[num].title,
			" \n hard Reward:\t\t",
			RaceDB._RaceDataDicByHash[num].hardReward,
			" \n soft Reward:\t\t\t",
			RaceDB._RaceDataDicByHash[num].softReward,
			" \n Ai Name:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].aiName,
			" \n Ai Target Time:\t\t",
			RaceDB._RaceDataDicByHash[num].aiTargetTime,
			" \n Ai Vehicle:\t\t\t",
			RaceDB._RaceDataDicByHash[num].AiCarPrefabName,
			" \n Ai Visual:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].aiVisual,
			" \n Heist Gate Times:\t\t",
			text,
			" \n Reward AI Car:\t\t",
			RaceDB._RaceDataDicByHash[num].rewardAiCar
		});
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x00051E88 File Offset: 0x00050088
	public static void BuildServerRaceDB()
	{
		if (!Directory.Exists("../../../../work/sparx-fast/config/parts"))
		{
			Directory.CreateDirectory("../../../../work/sparx-fast/config/parts");
		}
		string fullPath = Path.GetFullPath(Path.Combine("../../../../work/sparx-fast/config/parts", "races.json"));
		List<Hashtable> list = new List<Hashtable>();
		foreach (KeyValuePair<int, RaceDB.RaceData> keyValuePair in RaceDB._RaceDataDicByHash)
		{
			list.Add(new Hashtable { 
			{
				"id",
				keyValuePair.Value.raceID
			} });
		}
		File.WriteAllText(fullPath, JSON.Stringify(new Hashtable { { "races", list } }));
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x00051F68 File Offset: 0x00050168
	public static RaceDB.RACE_MODE GetRaceMode(string raceId)
	{
		if (raceId.Contains("_daily_"))
		{
			return RaceDB.RACE_MODE.DAILY;
		}
		if (raceId.Contains("_ladder_") || raceId.Contains("ladder"))
		{
			return RaceDB.RACE_MODE.LADDER;
		}
		if (raceId.Contains("_challenge_") || raceId.Contains("challenge"))
		{
			return RaceDB.RACE_MODE.CHALLENGE;
		}
		if (raceId.Contains("_story_"))
		{
			return RaceDB.RACE_MODE.STORY;
		}
		if (raceId.Contains("_boss_pink_slip"))
		{
			return RaceDB.RACE_MODE.BOSS_PINK_SLIP;
		}
		if (raceId.Contains("_online_"))
		{
			return RaceDB.RACE_MODE.ONLINE;
		}
		if (raceId.Contains("_trial_"))
		{
			return RaceDB.RACE_MODE.TEST_TRACK;
		}
		if (raceId.Contains("_racewars_") && !raceId.Contains("_trial_"))
		{
			return RaceDB.RACE_MODE.RACE_WARS;
		}
		if (raceId.Contains("_underground_"))
		{
			return RaceDB.RACE_MODE.UNDERGROUND;
		}
		return RaceDB.RACE_MODE.MISC;
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x0005204C File Offset: 0x0005024C
	public static MapManager.Class GetClass(string raceId)
	{
		return MapManager.GetClass(raceId);
	}

	// Token: 0x04000C5B RID: 3163
	public static List<string> _RaceIDList = new List<string>();

	// Token: 0x04000C5C RID: 3164
	private static Dictionary<int, RaceDB.RaceData> _RaceDataDicByHash = new Dictionary<int, RaceDB.RaceData>();

	// Token: 0x04000C5D RID: 3165
	private static Dictionary<string, List<string>> _raceIdsByClassAndMode = new Dictionary<string, List<string>>();

	// Token: 0x04000C5E RID: 3166
	private static Dictionary<string, List<string>> _raceIdsByClassAndType = new Dictionary<string, List<string>>();

	// Token: 0x04000C5F RID: 3167
	public static bool _isInitialized;

	// Token: 0x04000C60 RID: 3168
	public static string _filename;

	// Token: 0x02000211 RID: 529
	public enum RACE_TYPE
	{
		// Token: 0x04000C62 RID: 3170
		DRAG,
		// Token: 0x04000C63 RID: 3171
		DRIFT,
		// Token: 0x04000C64 RID: 3172
		HEIST,
		// Token: 0x04000C65 RID: 3173
		WAREHOUSE,
		// Token: 0x04000C66 RID: 3174
		LAP,
		// Token: 0x04000C67 RID: 3175
		SPEED_TRAP,
		// Token: 0x04000C68 RID: 3176
		DRIFT_LAP
	}

	// Token: 0x02000212 RID: 530
	public enum RACE_MODE
	{
		// Token: 0x04000C6A RID: 3178
		LADDER,
		// Token: 0x04000C6B RID: 3179
		DAILY,
		// Token: 0x04000C6C RID: 3180
		CHALLENGE,
		// Token: 0x04000C6D RID: 3181
		STORY,
		// Token: 0x04000C6E RID: 3182
		BOSS_PINK_SLIP,
		// Token: 0x04000C6F RID: 3183
		MISC,
		// Token: 0x04000C70 RID: 3184
		ONLINE,
		// Token: 0x04000C71 RID: 3185
		RACE_WARS,
		// Token: 0x04000C72 RID: 3186
		TEST_TRACK,
		// Token: 0x04000C73 RID: 3187
		UNDERGROUND
	}

	// Token: 0x02000213 RID: 531
	public enum CAR_TYPE
	{
		// Token: 0x04000C75 RID: 3189
		NONE,
		// Token: 0x04000C76 RID: 3190
		SPECIFIED,
		// Token: 0x04000C77 RID: 3191
		RANDOM_MATCHING_CLASS,
		// Token: 0x04000C78 RID: 3192
		RANDOM_MATCHING_PLAYER_CLASS,
		// Token: 0x04000C79 RID: 3193
		RANDOM,
		// Token: 0x04000C7A RID: 3194
		PINK_SLIP_MATCHED,
		// Token: 0x04000C7B RID: 3195
		MANAGER
	}

	// Token: 0x02000214 RID: 532
	public enum RaceField
	{
		// Token: 0x04000C7D RID: 3197
		raceID,
		// Token: 0x04000C7E RID: 3198
		type,
		// Token: 0x04000C7F RID: 3199
		SceneName,
		// Token: 0x04000C80 RID: 3200
		trackCode,
		// Token: 0x04000C81 RID: 3201
		title,
		// Token: 0x04000C82 RID: 3202
		description,
		// Token: 0x04000C83 RID: 3203
		raceIcon,
		// Token: 0x04000C84 RID: 3204
		hardReward,
		// Token: 0x04000C85 RID: 3205
		hardReward2,
		// Token: 0x04000C86 RID: 3206
		softReward,
		// Token: 0x04000C87 RID: 3207
		softReward2,
		// Token: 0x04000C88 RID: 3208
		xpReward,
		// Token: 0x04000C89 RID: 3209
		xpReward2,
		// Token: 0x04000C8A RID: 3210
		respectReward,
		// Token: 0x04000C8B RID: 3211
		respectPenalty,
		// Token: 0x04000C8C RID: 3212
		heistReward,
		// Token: 0x04000C8D RID: 3213
		heistHardCurrencyReward,
		// Token: 0x04000C8E RID: 3214
		heistRewardTexture,
		// Token: 0x04000C8F RID: 3215
		aiName,
		// Token: 0x04000C90 RID: 3216
		aiTargetTime,
		// Token: 0x04000C91 RID: 3217
		aiVehicle,
		// Token: 0x04000C92 RID: 3218
		aiVisual,
		// Token: 0x04000C93 RID: 3219
		heistGateTimes,
		// Token: 0x04000C94 RID: 3220
		popupStartRace,
		// Token: 0x04000C95 RID: 3221
		popupEndRace,
		// Token: 0x04000C96 RID: 3222
		difficulty,
		// Token: 0x04000C97 RID: 3223
		rewardAiCar,
		// Token: 0x04000C98 RID: 3224
		playerVehicle,
		// Token: 0x04000C99 RID: 3225
		playerTargetTime,
		// Token: 0x04000C9A RID: 3226
		playerVisual,
		// Token: 0x04000C9B RID: 3227
		requiredPI,
		// Token: 0x04000C9C RID: 3228
		K_LENGTH
	}

	// Token: 0x02000215 RID: 533
	public enum POPUP_FIELDS
	{
		// Token: 0x04000C9E RID: 3230
		TAG,
		// Token: 0x04000C9F RID: 3231
		SIZE,
		// Token: 0x04000CA0 RID: 3232
		NAME,
		// Token: 0x04000CA1 RID: 3233
		MESSAGE,
		// Token: 0x04000CA2 RID: 3234
		COUNT
	}

	// Token: 0x02000216 RID: 534
	public enum STORY_POPUP_TYPES
	{
		// Token: 0x04000CA4 RID: 3236
		SA,
		// Token: 0x04000CA5 RID: 3237
		SUF,
		// Token: 0x04000CA6 RID: 3238
		WSA,
		// Token: 0x04000CA7 RID: 3239
		WSO,
		// Token: 0x04000CA8 RID: 3240
		LSA,
		// Token: 0x04000CA9 RID: 3241
		LSO,
		// Token: 0x04000CAA RID: 3242
		LSG
	}

	// Token: 0x02000217 RID: 535
	[global::EB.Serializable(Tag = "racedata")]
	public class RaceData
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0005205C File Offset: 0x0005025C
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(RaceDB.SanitizeRaceId(this.raceID).Trim());
				}
				return this._hash;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00052098 File Offset: 0x00050298
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x000520A0 File Offset: 0x000502A0
		public RaceDB.RACE_TYPE RaceType
		{
			get
			{
				return this._raceType;
			}
			set
			{
				this._raceType = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x000520AC File Offset: 0x000502AC
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x000520B4 File Offset: 0x000502B4
		public UserSettings.DIFFICULTY LaunchDifficulty
		{
			get
			{
				return this._launchDifficulty;
			}
			set
			{
				this._launchDifficulty = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x000520C0 File Offset: 0x000502C0
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x000520C8 File Offset: 0x000502C8
		public UserSettings.DIFFICULTY ShiftDifficulty
		{
			get
			{
				return this._shiftDifficulty;
			}
			set
			{
				this._shiftDifficulty = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x000520D4 File Offset: 0x000502D4
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000520DC File Offset: 0x000502DC
		public UserSettings.DIFFICULTY DriftDifficulty
		{
			get
			{
				return this._driftDifficulty;
			}
			set
			{
				this._driftDifficulty = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x000520E8 File Offset: 0x000502E8
		public CarClass.CAR_CLASS AiCarClass
		{
			get
			{
				return this._aiCarClass;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x000520F0 File Offset: 0x000502F0
		public RaceDB.CAR_TYPE AiCarType
		{
			get
			{
				return (this._overriddenAICarType == RaceDB.CAR_TYPE.NONE) ? this._aiCarType : this._overriddenAICarType;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00052110 File Offset: 0x00050310
		public RaceDB.CAR_TYPE PlayerCarType
		{
			get
			{
				return this._playerCarType;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00052118 File Offset: 0x00050318
		public CarClass.CAR_CLASS PlayerCarClass
		{
			get
			{
				return this._playerCarClass;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00052120 File Offset: 0x00050320
		public string AiCarPrefabName
		{
			get
			{
				return this._aiCarPrefabName;
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00052128 File Offset: 0x00050328
		public void SetRaceType(string raceType)
		{
			if (raceType.Equals("drag"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRAG;
			}
			else if (raceType.Equals("drift"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRIFT;
			}
			else if (raceType.Equals("heist"))
			{
				this.RaceType = RaceDB.RACE_TYPE.HEIST;
			}
			else if (raceType.Equals("warehouse"))
			{
				this.RaceType = RaceDB.RACE_TYPE.WAREHOUSE;
			}
			else if (raceType.Equals("lap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.LAP;
			}
			else if (raceType.Equals("drift_lap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRIFT_LAP;
			}
			else if (raceType.Equals("speed_trap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.SPEED_TRAP;
			}
			else
			{
				global::EB.Debug.LogError("Wrong race type string stored in RaceDB. race type string: " + raceType, new object[0]);
			}
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00052210 File Offset: 0x00050410
		public void SetDifficulty(string difficulty)
		{
			string[] array = difficulty.Split(new char[] { '&' });
			if (array.Length != 1 && array.Length != 3)
			{
				global::EB.Debug.LogError("Wrong number of difficulty levels found. Total found: " + array.Length, new object[0]);
				return;
			}
			this.LaunchDifficulty = this.GetDifficultyEnum(array[0]);
			this.ShiftDifficulty = ((array.Length <= 1) ? this.GetDifficultyEnum(array[0]) : this.GetDifficultyEnum(array[1]));
			this.DriftDifficulty = ((array.Length <= 2) ? this.GetDifficultyEnum(array[0]) : this.GetDifficultyEnum(array[2]));
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x000522BC File Offset: 0x000504BC
		private UserSettings.DIFFICULTY GetDifficultyEnum(string difficulty)
		{
			if (difficulty.Equals("novice"))
			{
				return UserSettings.DIFFICULTY.NOVICE;
			}
			if (difficulty.Equals("easy"))
			{
				return UserSettings.DIFFICULTY.EASY;
			}
			if (difficulty.Equals("medium"))
			{
				return UserSettings.DIFFICULTY.MEDIUM;
			}
			if (difficulty.Equals("hard"))
			{
				return UserSettings.DIFFICULTY.HARD;
			}
			if (difficulty.Equals("expert"))
			{
				return UserSettings.DIFFICULTY.EXPERT;
			}
			global::EB.Debug.LogError("Wrong difficulty string stored in RaceDB. Difficulty string: " + difficulty, new object[0]);
			return UserSettings.DIFFICULTY.MEDIUM;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0005233C File Offset: 0x0005053C
		public int GetRequiredPI()
		{
			return this.requiredPI;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00052344 File Offset: 0x00050544
		public int GetRequiredSuspensionLevel()
		{
			string text;
			switch (RaceDB.GetClass(this.raceID))
			{
			case MapManager.Class.ONE:
				text = Tuning.Instance.RequiredStorySuspensionClass1;
				break;
			case MapManager.Class.TWO:
				text = Tuning.Instance.RequiredStorySuspensionClass2;
				break;
			case MapManager.Class.THREE:
				text = Tuning.Instance.RequiredStorySuspensionClass3;
				break;
			case MapManager.Class.FOUR:
				text = Tuning.Instance.RequiredStorySuspensionClass4;
				break;
			case MapManager.Class.FIVE:
				text = Tuning.Instance.RequiredStorySuspensionClass5;
				break;
			default:
				global::EB.Debug.LogError("Could not get suspension requirement for race ID {0}", new object[] { this.raceID });
				text = Tuning.Instance.RequiredStorySuspensionClass1;
				break;
			}
			string[] array = text.Split(new char[] { ',' });
			int num = MapManager.Instance.GetRaceIndex(this.raceID);
			num = Mathf.Max(0, num);
			int num2 = -1;
			if (this.raceMode == RaceDB.RACE_MODE.STORY && array.Length > 0)
			{
				if (array.Length > num && array[num] != string.Empty)
				{
					num2 = Convert.ToInt32(array[num]);
				}
				else
				{
					num2 = Convert.ToInt32(array[array.Length - 1]);
				}
			}
			return num2;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00052478 File Offset: 0x00050678
		public void SetAiVehicle(string aiVehicleName)
		{
			if (aiVehicleName.ToLower().StartsWith("class_"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS;
				this._aiCarClass = (CarClass.CAR_CLASS)((int)Enum.Parse(typeof(CarClass.CAR_CLASS), aiVehicleName.Remove(0, "class_".Length)));
			}
			else if (aiVehicleName.ToLower().Contains("match_player_class"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS;
			}
			else if (aiVehicleName.ToLower().Contains("random"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM;
			}
			else
			{
				this._aiCarType = RaceDB.CAR_TYPE.SPECIFIED;
				this._aiCarPrefabName = CarDB.AddCarNamePrefix(aiVehicleName);
			}
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00052528 File Offset: 0x00050728
		public void OverrideAICarType(RaceDB.CAR_TYPE newType)
		{
			this._overriddenAICarType = newType;
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x00052534 File Offset: 0x00050734
		public void SetPlayerVehicle(string playerVehicleName)
		{
			if (playerVehicleName == null || playerVehicleName.Equals(string.Empty))
			{
				this.playerCarPrefabName = string.Empty;
				this._playerCarType = RaceDB.CAR_TYPE.NONE;
			}
			else if (playerVehicleName.ToLower().StartsWith("class_"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS;
				this._playerCarClass = (CarClass.CAR_CLASS)((int)Enum.Parse(typeof(CarClass.CAR_CLASS), playerVehicleName.Remove(0, "class_".Length)));
			}
			else if (playerVehicleName.ToLower().Contains("random"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.RANDOM;
			}
			else if (playerVehicleName.ToLower().Contains("manager"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.MANAGER;
			}
			else
			{
				this.playerCarPrefabName = CarDB.AddCarNamePrefix(playerVehicleName);
				this._playerCarType = RaceDB.CAR_TYPE.SPECIFIED;
			}
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00052610 File Offset: 0x00050810
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00052618 File Offset: 0x00050818
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000CAB RID: 3243
		[NoSerialize]
		public string raceID;

		// Token: 0x04000CAC RID: 3244
		[NoSerialize]
		public string sceneName;

		// Token: 0x04000CAD RID: 3245
		[NoSerialize]
		public string trackCode;

		// Token: 0x04000CAE RID: 3246
		[NoSerialize]
		public string title;

		// Token: 0x04000CAF RID: 3247
		[NoSerialize]
		public string description;

		// Token: 0x04000CB0 RID: 3248
		[NoSerialize]
		public string raceIcon;

		// Token: 0x04000CB1 RID: 3249
		[global::EB.Serializable(Tag = "hr")]
		public int hardReward;

		// Token: 0x04000CB2 RID: 3250
		[global::EB.Serializable(Tag = "hr2")]
		public int hardReward2;

		// Token: 0x04000CB3 RID: 3251
		[global::EB.Serializable(Tag = "sr")]
		public int softReward;

		// Token: 0x04000CB4 RID: 3252
		[global::EB.Serializable(Tag = "sr2")]
		public int softReward2;

		// Token: 0x04000CB5 RID: 3253
		[global::EB.Serializable(Tag = "xp")]
		public int xpReward;

		// Token: 0x04000CB6 RID: 3254
		[global::EB.Serializable(Tag = "xp2")]
		public int xpReward2;

		// Token: 0x04000CB7 RID: 3255
		[global::EB.Serializable(Tag = "rp")]
		public int respectReward;

		// Token: 0x04000CB8 RID: 3256
		[global::EB.Serializable(Tag = "rpen")]
		public int respectPenalty;

		// Token: 0x04000CB9 RID: 3257
		[NoSerialize]
		public string heistReward;

		// Token: 0x04000CBA RID: 3258
		[NoSerialize]
		public string heistHardCurrencyReward;

		// Token: 0x04000CBB RID: 3259
		[NoSerialize]
		public string heistRewardTexture;

		// Token: 0x04000CBC RID: 3260
		[NoSerialize]
		public string aiName;

		// Token: 0x04000CBD RID: 3261
		[global::EB.Serializable(Tag = "ait")]
		public float aiTargetTime;

		// Token: 0x04000CBE RID: 3262
		[NoSerialize]
		public string aiVisual;

		// Token: 0x04000CBF RID: 3263
		[global::EB.Serializable(Tag = "hgt")]
		public float[] heistGateTimes;

		// Token: 0x04000CC0 RID: 3264
		[NoSerialize]
		public string popupStartRace;

		// Token: 0x04000CC1 RID: 3265
		[NoSerialize]
		public string popupEndRace;

		// Token: 0x04000CC2 RID: 3266
		[NoSerialize]
		public bool rewardAiCar;

		// Token: 0x04000CC3 RID: 3267
		[NoSerialize]
		public string playerCarPrefabName;

		// Token: 0x04000CC4 RID: 3268
		[NoSerialize]
		public string playerVisual;

		// Token: 0x04000CC5 RID: 3269
		[global::EB.Serializable(Tag = "rpi")]
		public int requiredPI;

		// Token: 0x04000CC6 RID: 3270
		[global::EB.Serializable(Tag = "ptt")]
		public float playerTargetTime;

		// Token: 0x04000CC7 RID: 3271
		[NoSerialize]
		public RaceDB.RACE_MODE raceMode;

		// Token: 0x04000CC8 RID: 3272
		[NoSerialize]
		public MapManager.Class raceClass;

		// Token: 0x04000CC9 RID: 3273
		private RaceDB.RACE_TYPE _raceType;

		// Token: 0x04000CCA RID: 3274
		private bool _carClassSpecified;

		// Token: 0x04000CCB RID: 3275
		private CarClass.CAR_CLASS _aiCarClass;

		// Token: 0x04000CCC RID: 3276
		private RaceDB.CAR_TYPE _aiCarType;

		// Token: 0x04000CCD RID: 3277
		private string _aiCarPrefabName;

		// Token: 0x04000CCE RID: 3278
		private RaceDB.CAR_TYPE _overriddenAICarType;

		// Token: 0x04000CCF RID: 3279
		private RaceDB.CAR_TYPE _playerCarType;

		// Token: 0x04000CD0 RID: 3280
		private CarClass.CAR_CLASS _playerCarClass;

		// Token: 0x04000CD1 RID: 3281
		private UserSettings.DIFFICULTY _launchDifficulty;

		// Token: 0x04000CD2 RID: 3282
		private UserSettings.DIFFICULTY _shiftDifficulty;

		// Token: 0x04000CD3 RID: 3283
		private UserSettings.DIFFICULTY _driftDifficulty;

		// Token: 0x04000CD4 RID: 3284
		private int _hash;
	}
}
