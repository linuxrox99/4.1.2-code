using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x02000207 RID: 519
public class RewardCache
{
	// Token: 0x06000D81 RID: 3457 RVA: 0x0004FD14 File Offset: 0x0004DF14
	public RewardCache(Profile prof)
	{
		this._profile = prof;
		this._rewards = new List<RewardCache.RewardItem>();
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0004FD30 File Offset: 0x0004DF30
	public void AddRewardItem(string key, RewardCache.RewardType type, int quantity)
	{
		RewardCache.RewardItem rewardItem = new RewardCache.RewardItem(key, type, quantity);
		this._rewards.Add(rewardItem);
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0004FD54 File Offset: 0x0004DF54
	public void RemoveRewards(string key)
	{
		int i = 0;
		while (i < this._rewards.Count)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			if (rewardItem._key.Equals(key))
			{
				this._rewards.Remove(rewardItem);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0004FDB0 File Offset: 0x0004DFB0
	public void GrantReward(RewardCache.RewardItem reward)
	{
		switch (reward._type)
		{
		case RewardCache.RewardType.SoftCurrency:
			this._profile.AddSoftCurrency(reward._quantity);
			break;
		case RewardCache.RewardType.Xp:
			this._profile.AddXP(reward._quantity);
			break;
		case RewardCache.RewardType.HardCurrency:
			if (reward._quantity > 0)
			{
				Hub.Instance.WalletManager.Credit(reward._quantity, "heistHardCur");
			}
			break;
		case RewardCache.RewardType.Respect:
			this._profile.AddRespectPoints(reward._quantity);
			break;
		default:
			Debug.LogError("Not implemented", new object[0]);
			break;
		}
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0004FE64 File Offset: 0x0004E064
	public void GrantRewards(string key)
	{
		int i = 0;
		while (i < this._rewards.Count)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			if (rewardItem._key.Equals(key))
			{
				this.GrantReward(rewardItem);
				this._rewards.Remove(rewardItem);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0004FEC4 File Offset: 0x0004E0C4
	public void GrantAllRewards()
	{
		foreach (RewardCache.RewardItem rewardItem in this._rewards)
		{
			this.GrantReward(rewardItem);
		}
		this._rewards.Clear();
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0004FF38 File Offset: 0x0004E138
	public void Save(ref Hashtable data)
	{
		data["rewardcachesize"] = this._rewards.Count;
		for (int i = 0; i < this._rewards.Count; i++)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			data["rewardcache" + i.ToString()] = rewardItem.ToHashtable();
		}
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0004FFA8 File Offset: 0x0004E1A8
	public void Load(ref Hashtable data)
	{
		this._rewards.Clear();
		int num = Dot.Integer("rewardcachesize", data, 0);
		for (int i = 0; i < num; i++)
		{
			this._rewards.Add(new RewardCache.RewardItem(Dot.Object("rewardcache" + i.ToString(), data, new Hashtable())));
		}
	}

	// Token: 0x04000C15 RID: 3093
	private Profile _profile;

	// Token: 0x04000C16 RID: 3094
	private List<RewardCache.RewardItem> _rewards;

	// Token: 0x02000208 RID: 520
	public enum RewardType
	{
		// Token: 0x04000C18 RID: 3096
		SoftCurrency,
		// Token: 0x04000C19 RID: 3097
		Xp,
		// Token: 0x04000C1A RID: 3098
		HardCurrency,
		// Token: 0x04000C1B RID: 3099
		Respect
	}

	// Token: 0x02000209 RID: 521
	public class RewardItem
	{
		// Token: 0x06000D89 RID: 3465 RVA: 0x00050010 File Offset: 0x0004E210
		public RewardItem(string key, RewardCache.RewardType type, int quantity)
		{
			this._key = key;
			this._type = type;
			this._quantity = quantity;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00050030 File Offset: 0x0004E230
		public RewardItem(Hashtable obj)
		{
			this._key = Dot.String("key", obj, string.Empty);
			this._type = (RewardCache.RewardType)Dot.Integer("type", obj, 0);
			this._quantity = Dot.Integer("num", obj, 0);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00050080 File Offset: 0x0004E280
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["key"] = this._key;
			hashtable["type"] = this._type;
			hashtable["num"] = this._quantity;
			return hashtable;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000500D4 File Offset: 0x0004E2D4
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x04000C1C RID: 3100
		public string _key;

		// Token: 0x04000C1D RID: 3101
		public RewardCache.RewardType _type;

		// Token: 0x04000C1E RID: 3102
		public int _quantity;
	}
}
