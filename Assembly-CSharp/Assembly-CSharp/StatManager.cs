using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200020A RID: 522
public class StatManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000500F8 File Offset: 0x0004E2F8
	// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00050100 File Offset: 0x0004E300
	public static StatManager Instance { get; private set; }

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00050108 File Offset: 0x0004E308
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._saveRequired;
		}
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x00050110 File Offset: 0x0004E310
	public void Awake()
	{
		StatManager.Instance = this;
		foreach (object obj in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
		{
			StatManager.STAT_TYPE stat_TYPE = (StatManager.STAT_TYPE)((int)obj);
			this._stats.Add(stat_TYPE, 0f);
		}
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x00050198 File Offset: 0x0004E398
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x000501AC File Offset: 0x0004E3AC
	public float GetStat(StatManager.STAT_TYPE statType)
	{
		float num = 0f;
		this._stats.TryGetValue(statType, out num);
		return num;
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x000501D0 File Offset: 0x0004E3D0
	public void IncrementStat(StatManager.STAT_TYPE statType)
	{
		this.IncrementStatByValue(statType, 1f);
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x000501E0 File Offset: 0x0004E3E0
	public void IncrementStatByValue(StatManager.STAT_TYPE statType, float val)
	{
		this.SetStat(statType, this.GetStat(statType) + val);
		this.UpdateStatAchievementProgress(statType);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x000501FC File Offset: 0x0004E3FC
	private void UpdateStatAchievementProgress(StatManager.STAT_TYPE statType)
	{
		float stat = this.GetStat(statType);
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x00050214 File Offset: 0x0004E414
	public void SetStat(StatManager.STAT_TYPE statType, float val)
	{
		this._stats[statType] = val;
		this.SaveStats();
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0005022C File Offset: 0x0004E42C
	public void ResetAllStats()
	{
		foreach (KeyValuePair<StatManager.STAT_TYPE, float> keyValuePair in this._stats)
		{
			this.ResetStat(keyValuePair.Key, true);
		}
		this.SaveStats();
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x000502A0 File Offset: 0x0004E4A0
	public void SaveStats()
	{
		this._saving = true;
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x000502AC File Offset: 0x0004E4AC
	private void LateUpdate()
	{
		if (this._saving)
		{
			this._saving = false;
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
		}
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x000502E8 File Offset: 0x0004E4E8
	public void ResetStat(StatManager.STAT_TYPE statType, bool save = true)
	{
		this._stats[statType] = 0f;
		if (save)
		{
			this.SaveStats();
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00050308 File Offset: 0x0004E508
	public bool OnlyLoadLocal
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x0005030C File Offset: 0x0004E50C
	public IEnumerator Save(Id userId, Hashtable data)
	{
		foreach (KeyValuePair<StatManager.STAT_TYPE, float> pair in this._stats)
		{
			data[pair.Key.ToString()] = this._stats[pair.Key];
		}
		yield break;
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x00050338 File Offset: 0x0004E538
	public IEnumerator Load(Id userId, Hashtable data)
	{
		foreach (object obj in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
		{
			StatManager.STAT_TYPE statType = (StatManager.STAT_TYPE)((int)obj);
			this._stats[statType] = 0f;
		}
		foreach (object key in data.Keys)
		{
			float val;
			if (!string.IsNullOrEmpty(key.ToString()) && float.TryParse(data[key].ToString(), out val))
			{
				foreach (object obj2 in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
				{
					StatManager.STAT_TYPE statType2 = (StatManager.STAT_TYPE)((int)obj2);
					if (key.ToString() == statType2.ToString())
					{
						this._stats[statType2] = val;
					}
				}
			}
		}
		this.SetStat(StatManager.STAT_TYPE.LOSS_STREAK, 0f);
		this.SetStat(StatManager.STAT_TYPE.WIN_STREAK, 0f);
		yield break;
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x00050364 File Offset: 0x0004E564
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00050378 File Offset: 0x0004E578
	public string Key
	{
		get
		{
			return "stats";
		}
	}

	// Token: 0x04000C1F RID: 3103
	private Dictionary<StatManager.STAT_TYPE, float> _stats = new Dictionary<StatManager.STAT_TYPE, float>();

	// Token: 0x04000C20 RID: 3104
	private bool _saving;

	// Token: 0x04000C21 RID: 3105
	private bool _saveRequired;

	// Token: 0x0200020B RID: 523
	public enum STAT_TYPE
	{
		// Token: 0x04000C24 RID: 3108
		WINS,
		// Token: 0x04000C25 RID: 3109
		LOSSES,
		// Token: 0x04000C26 RID: 3110
		GAMES_PLAYED,
		// Token: 0x04000C27 RID: 3111
		UNIQUE_GAMES_PLAYED,
		// Token: 0x04000C28 RID: 3112
		UNIQUE_WINS,
		// Token: 0x04000C29 RID: 3113
		UNIQUE_LOSSES,
		// Token: 0x04000C2A RID: 3114
		TOTAL_DISTANCE_DRIVEN,
		// Token: 0x04000C2B RID: 3115
		WIN_STREAK,
		// Token: 0x04000C2C RID: 3116
		LOSS_STREAK,
		// Token: 0x04000C2D RID: 3117
		ONLINE_RACE_BEST_STREAK,
		// Token: 0x04000C2E RID: 3118
		LB_DRAG_CHALLENGE_1,
		// Token: 0x04000C2F RID: 3119
		LB_DRAG_CHALLENGE_2,
		// Token: 0x04000C30 RID: 3120
		LB_DRAG_CHALLENGE_3,
		// Token: 0x04000C31 RID: 3121
		LB_DRAG_CHALLENGE_4,
		// Token: 0x04000C32 RID: 3122
		LB_DRAG_CHALLENGE_5,
		// Token: 0x04000C33 RID: 3123
		LB_DRAG_CHALLENGE_6,
		// Token: 0x04000C34 RID: 3124
		LB_DRIFT_CHALLENGE_1_5,
		// Token: 0x04000C35 RID: 3125
		LB_DRIFT_CHALLENGE_2_5,
		// Token: 0x04000C36 RID: 3126
		LB_DRIFT_CHALLENGE_3_5,
		// Token: 0x04000C37 RID: 3127
		LB_DRIFT_CHALLENGE_4_5,
		// Token: 0x04000C38 RID: 3128
		LB_DRIFT_CHALLENGE_5_5,
		// Token: 0x04000C39 RID: 3129
		PREMIUM_ACCOUNT_PURCHASE,
		// Token: 0x04000C3A RID: 3130
		PREMIUM_ACCOUNT_OFFER_PURCHASE,
		// Token: 0x04000C3B RID: 3131
		GAMES_PLAYED_CLASS_ONE,
		// Token: 0x04000C3C RID: 3132
		GAMES_PLAYED_CLASS_TWO,
		// Token: 0x04000C3D RID: 3133
		GAMES_PLAYED_CLASS_THREE,
		// Token: 0x04000C3E RID: 3134
		GAMES_PLAYED_CLASS_FOUR,
		// Token: 0x04000C3F RID: 3135
		GAMES_PLAYED_CLASS_FIVE,
		// Token: 0x04000C40 RID: 3136
		GAMES_PLAYED_CLASS_SIX,
		// Token: 0x04000C41 RID: 3137
		GAMES_PLAYED_CLASS_ONE_RW,
		// Token: 0x04000C42 RID: 3138
		GAMES_PLAYED_CLASS_TWO_RW,
		// Token: 0x04000C43 RID: 3139
		GAMES_PLAYED_CLASS_THREE_RW,
		// Token: 0x04000C44 RID: 3140
		GAMES_PLAYED_CLASS_FOUR_RW,
		// Token: 0x04000C45 RID: 3141
		GAMES_PLAYED_CLASS_FIVE_RW,
		// Token: 0x04000C46 RID: 3142
		GAMES_PLAYED_CLASS_SIX_RW
	}
}
