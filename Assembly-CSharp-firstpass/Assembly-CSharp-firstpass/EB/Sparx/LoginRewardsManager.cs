using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000178 RID: 376
	public class LoginRewardsManager : SubSystem, Updatable
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00032F88 File Offset: 0x00031188
		public LoginRewardsStatus Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00032F90 File Offset: 0x00031190
		public List<LoginRewardsTile> Tiles
		{
			get
			{
				List<LoginRewardsTile> list;
				if (this._status != null && this._status.Board != null)
				{
					list = this._status.Board.Tiles;
				}
				else
				{
					list = new List<LoginRewardsTile>();
				}
				return list;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00032FD8 File Offset: 0x000311D8
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00032FE0 File Offset: 0x000311E0
		public bool HasDisconnected { get; set; }

		// Token: 0x06000B27 RID: 2855 RVA: 0x00032FEC File Offset: 0x000311EC
		public List<LoginRewardsTile> GetTilesForRow(int row)
		{
			List<LoginRewardsTile> list = new List<LoginRewardsTile>();
			if (this._status != null && this._status.Board != null)
			{
				foreach (LoginRewardsTile loginRewardsTile in this._status.Board.Tiles)
				{
					if (loginRewardsTile.X == row)
					{
						list.Add(loginRewardsTile);
					}
				}
			}
			list.Sort((LoginRewardsTile lhs, LoginRewardsTile rhs) => lhs.Y - rhs.Y);
			return list;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x000330B0 File Offset: 0x000312B0
		public bool IsTileClaimed(int x, int y, out bool isNewlyClaimed)
		{
			bool flag = false;
			isNewlyClaimed = false;
			if (this._status != null)
			{
				foreach (LoginRewardsTileClaim loginRewardsTileClaim in this._status.Claimed)
				{
					if (loginRewardsTileClaim.X == x && loginRewardsTileClaim.Y == y)
					{
						flag = true;
						foreach (LoginRewardsTileClaim loginRewardsTileClaim2 in this._status.NewlyClaimed)
						{
							if (loginRewardsTileClaim2.X == x && loginRewardsTileClaim2.Y == y)
							{
								isNewlyClaimed = true;
								break;
							}
						}
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x000331BC File Offset: 0x000313BC
		public void ClaimPrizes()
		{
			if (this._status != null)
			{
				this._status.NewlyClaimed.Clear();
				this._status.SetChasePrizeClaimed();
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000331F0 File Offset: 0x000313F0
		public void PickReward(int x, int y, Action<string, LoginRewardsTileClaim> onComplete)
		{
			this._api.ClaimReward(x, y, delegate(string error, Hashtable data)
			{
				if (data != null)
				{
					LoginRewardsTileClaim loginRewardsTileClaim = new LoginRewardsTileClaim(Dot.Object("tile", data, null));
					onComplete(null, loginRewardsTileClaim);
				}
				else
				{
					Debug.LogError("Server responded with error to LoginRewards ClaimReward: '{0}'", new object[] { error });
					onComplete(error, null);
				}
			});
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00033224 File Offset: 0x00031424
		private void OnFetch(string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				this._status = new LoginRewardsStatus(data);
			}
			else
			{
				Debug.LogError("Error Fetching Login Rewards: {0}", new object[] { err });
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00033264 File Offset: 0x00031464
		public override void Initialize(Config config)
		{
			this._api = new LoginRewardsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0003327C File Offset: 0x0003147C
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00033280 File Offset: 0x00031480
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("loginrewards", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x000332C0 File Offset: 0x000314C0
		public void Update()
		{
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000332C4 File Offset: 0x000314C4
		public override void Disconnect(bool isLogout)
		{
			if (!isLogout)
			{
				this.HasDisconnected = true;
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000332D4 File Offset: 0x000314D4
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginRewardsManager.<>f__switch$map8 == null)
				{
					LoginRewardsManager.<>f__switch$map8 = new Dictionary<string, int>(2)
					{
						{ "admin-update", 0 },
						{ "sync", 1 }
					};
				}
				int num;
				if (LoginRewardsManager.<>f__switch$map8.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this._api.FetchLoginRewardsStatus(new Action<string, Hashtable>(this.OnFetch));
						}
					}
					else
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable == null)
						{
							hashtable = JSON.Parse(payload as string) as Hashtable;
						}
						if (hashtable != null)
						{
							this.OnFetch(null, hashtable);
						}
					}
				}
			}
		}

		// Token: 0x0400068F RID: 1679
		private LoginRewardsAPI _api;

		// Token: 0x04000690 RID: 1680
		private LoginRewardsStatus _status = new LoginRewardsStatus(null);
	}
}
