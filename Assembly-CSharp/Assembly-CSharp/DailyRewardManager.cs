using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D6 RID: 470
public class DailyRewardManager : MonoBehaviour
{
	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06000B77 RID: 2935 RVA: 0x000465EC File Offset: 0x000447EC
	// (set) Token: 0x06000B78 RID: 2936 RVA: 0x000465F4 File Offset: 0x000447F4
	public static DailyRewardManager Instance { get; private set; }

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000B79 RID: 2937 RVA: 0x000465FC File Offset: 0x000447FC
	// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00046604 File Offset: 0x00044804
	public int ChasePrizePosition { get; private set; }

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00046610 File Offset: 0x00044810
	// (set) Token: 0x06000B7C RID: 2940 RVA: 0x00046618 File Offset: 0x00044818
	public string ChasePrizeName { get; private set; }

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00046624 File Offset: 0x00044824
	// (set) Token: 0x06000B7E RID: 2942 RVA: 0x0004662C File Offset: 0x0004482C
	public int CurrentPosition { get; private set; }

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00046638 File Offset: 0x00044838
	// (set) Token: 0x06000B80 RID: 2944 RVA: 0x00046640 File Offset: 0x00044840
	public int LoginCount { get; private set; }

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0004664C File Offset: 0x0004484C
	// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00046654 File Offset: 0x00044854
	public int LoginOffset { get; private set; }

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00046660 File Offset: 0x00044860
	// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00046668 File Offset: 0x00044868
	public int TotalRewardes { get; private set; }

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00046674 File Offset: 0x00044874
	// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0004667C File Offset: 0x0004487C
	public bool IsCollectable { get; private set; }

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00046688 File Offset: 0x00044888
	// (set) Token: 0x06000B88 RID: 2952 RVA: 0x000466BC File Offset: 0x000448BC
	public bool UserHasSeenRewards
	{
		get
		{
			return this._userIdsSeenRewards.Contains(Hub.Instance.LoginManager.LocalUserId.Value.ToString());
		}
		set
		{
			if (value && !this.UserHasSeenRewards)
			{
				this._userIdsSeenRewards.Add(Hub.Instance.LoginManager.LocalUserId.Value.ToString());
			}
			else if (!value && this.UserHasSeenRewards)
			{
				this._userIdsSeenRewards.Remove(Hub.Instance.LoginManager.LocalUserId.Value.ToString());
			}
		}
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x00046740 File Offset: 0x00044940
	private void SetupRewardData()
	{
		this._rewards.Clear();
		LoginRewardsManager loginRewardsManager = Hub.Instance.LoginRewardsManager;
		LoginRewardsStatus status = loginRewardsManager.Status;
		this.LoginCount = status.Current.Nonconsecutive;
		this.LoginOffset = status.Offset.Nonconsecutive;
		this.CurrentPosition = 0;
		List<LoginRewardsTile> tilesForRow = loginRewardsManager.GetTilesForRow(0);
		DailyRewardManager.RewardState rewardState = DailyRewardManager.RewardState.COLLECTED;
		int num = 0;
		this.IsCollectable = false;
		foreach (LoginRewardsTile loginRewardsTile in tilesForRow)
		{
			RedeemerItem redeemerItem = ((loginRewardsTile.Prizes.Count <= 0) ? null : loginRewardsTile.Prizes[0]);
			if (redeemerItem != null)
			{
				DailyRewardManager.RewardState rewardState2 = DailyRewardManager.RewardState.LOCKED;
				bool flag = false;
				bool flag2 = loginRewardsManager.IsTileClaimed(0, loginRewardsTile.Y, out flag);
				if (flag)
				{
					rewardState2 = DailyRewardManager.RewardState.COLLECTABLE;
					this.IsCollectable = true;
					this.UserHasSeenRewards = false;
					this.CurrentPosition = num;
				}
				else if (flag2)
				{
					rewardState2 = DailyRewardManager.RewardState.COLLECTED;
				}
				if (rewardState2 == DailyRewardManager.RewardState.LOCKED && rewardState == DailyRewardManager.RewardState.COLLECTED)
				{
					rewardState2 = DailyRewardManager.RewardState.NEXT;
					this.CurrentPosition = num;
				}
				rewardState = rewardState2;
				DailyRewardManager.LoginReward loginReward = new DailyRewardManager.LoginReward(redeemerItem, loginRewardsTile.Y + 1, rewardState2);
				this._rewards.Add(loginReward);
			}
			num++;
		}
		if (loginRewardsManager.Status.ChasePrizes.Count > 0)
		{
			RedeemerItem redeemerItem2 = loginRewardsManager.Status.ChasePrizes[0];
			this.ChasePrizePosition = loginRewardsManager.Status.Board.MaxColumns + 1;
			this.ChasePrizeName = redeemerItem2.Data;
			DailyRewardManager.RewardState rewardState3 = DailyRewardManager.RewardState.LOCKED;
			bool isChasePrizeNewlyClaimed = loginRewardsManager.Status.IsChasePrizeNewlyClaimed;
			bool isChasePrizeClaimed = loginRewardsManager.Status.IsChasePrizeClaimed;
			if (isChasePrizeNewlyClaimed)
			{
				rewardState3 = DailyRewardManager.RewardState.COLLECTABLE;
				this.IsCollectable = true;
			}
			else if (isChasePrizeClaimed)
			{
				rewardState3 = DailyRewardManager.RewardState.COLLECTED;
			}
			DailyRewardManager.LoginReward loginReward2 = new DailyRewardManager.LoginReward(redeemerItem2, this.ChasePrizePosition, rewardState3);
			this._rewards.Add(loginReward2);
		}
		if (tilesForRow.Count > 0)
		{
			bool flag3 = false;
			if (loginRewardsManager.IsTileClaimed(0, tilesForRow[tilesForRow.Count - 1].Y, out flag3) && this.CurrentPosition == 0)
			{
				this.CurrentPosition = this._rewards.Count - 1;
			}
		}
		this.TotalRewardes = this._rewards.Count;
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x000469C0 File Offset: 0x00044BC0
	public void OnCloseUI(DailyRewardUI.REWARDS_CLOSE_ACTION action)
	{
		Hub.Instance.LoginRewardsManager.ClaimPrizes();
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x000469D4 File Offset: 0x00044BD4
	public List<DailyRewardManager.LoginReward> GetRewards()
	{
		this.SetupRewardData();
		return this._rewards;
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x000469E4 File Offset: 0x00044BE4
	public int GetNextRewardDay()
	{
		DailyRewardManager.LoginReward loginReward = null;
		foreach (DailyRewardManager.LoginReward loginReward2 in this._rewards)
		{
			if (loginReward2.Day > this.LoginCount - this.LoginOffset)
			{
				loginReward = loginReward2;
				break;
			}
		}
		if (loginReward != null)
		{
			return loginReward.Day - (this.LoginCount - this.LoginOffset);
		}
		return 0;
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00046A80 File Offset: 0x00044C80
	private void Awake()
	{
		DailyRewardManager.Instance = this;
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x00046A88 File Offset: 0x00044C88
	private void Update()
	{
		if (Hub.Instance.LoginRewardsManager.HasDisconnected && Hub.Instance.LoginRewardsManager.State == SubSystemState.Connected)
		{
			Hub.Instance.LoginRewardsManager.HasDisconnected = false;
			Hub.Instance.LoginRewardsManager.Async("sync", null);
			this.SetupRewardData();
		}
	}

	// Token: 0x04000B0A RID: 2826
	private List<DailyRewardManager.LoginReward> _rewards = new List<DailyRewardManager.LoginReward>();

	// Token: 0x04000B0B RID: 2827
	private List<string> _userIdsSeenRewards = new List<string>();

	// Token: 0x020001D7 RID: 471
	public class LoginReward
	{
		// Token: 0x06000B8F RID: 2959 RVA: 0x00046AEC File Offset: 0x00044CEC
		public LoginReward(RedeemerItem item, int day, DailyRewardManager.RewardState state)
		{
			this.RewardItem = item;
			this.Day = day;
			this.State = state;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00046B14 File Offset: 0x00044D14
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x00046B1C File Offset: 0x00044D1C
		public RedeemerItem RewardItem { get; private set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00046B28 File Offset: 0x00044D28
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00046B30 File Offset: 0x00044D30
		public int Day { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00046B3C File Offset: 0x00044D3C
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x00046B44 File Offset: 0x00044D44
		public DailyRewardManager.RewardState State { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00046B50 File Offset: 0x00044D50
		public string RewardTextureName
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetTextureName(this.RewardItem, false);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00046B78 File Offset: 0x00044D78
		public string RewardName
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetLabel(this.RewardItem);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00046B9C File Offset: 0x00044D9C
		public string RewardDescription
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetDescription(this.RewardItem);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00046BC0 File Offset: 0x00044DC0
		public Color RewardQuantityColour
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetQuantityTextColour(this.RewardItem);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00046BE4 File Offset: 0x00044DE4
		public Color RewardBackgroundColour
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetBackgroundColour(this.RewardItem);
			}
		}
	}

	// Token: 0x020001D8 RID: 472
	public enum RewardState
	{
		// Token: 0x04000B18 RID: 2840
		COLLECTED,
		// Token: 0x04000B19 RID: 2841
		COLLECTABLE,
		// Token: 0x04000B1A RID: 2842
		LOCKED,
		// Token: 0x04000B1B RID: 2843
		NEXT
	}
}
