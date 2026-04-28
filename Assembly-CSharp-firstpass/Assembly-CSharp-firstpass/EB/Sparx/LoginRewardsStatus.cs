using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000177 RID: 375
	public class LoginRewardsStatus
	{
		// Token: 0x06000B0A RID: 2826 RVA: 0x00032B98 File Offset: 0x00030D98
		public LoginRewardsStatus(Hashtable data = null)
		{
			this.ChasePrizes = new List<RedeemerItem>();
			this.NewlyClaimed = new List<LoginRewardsTileClaim>();
			this.Claimed = new List<LoginRewardsTileClaim>();
			this.IsNew = false;
			this.IsEnabled = false;
			this.IsChasePrizeNewlyClaimed = false;
			this.IsChasePrizeClaimed = false;
			if (data != null)
			{
				this.IsEnabled = true;
				Hashtable hashtable = Dot.Object("login", data, null);
				this.Current = new LoginRewardsState(hashtable);
				this.Old = new LoginRewardsState(Dot.Object("old", data, null));
				this.Offset = new LoginRewardsState(Dot.Object("offset", data, null));
				this.Board = new LoginRewardsBoard(Dot.Object("source", data, null));
				this.IsNew = Dot.Bool("isnew", data, false);
				this.IsChasePrizeNewlyClaimed = Dot.Bool("chasenewlyclaimed", data, false);
				this.IsChasePrizeClaimed = Dot.Bool("chaseclaimed", data, false);
				ArrayList arrayList = Dot.Array("newlyclaimed", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable2 = obj as Hashtable;
						if (hashtable2 != null)
						{
							LoginRewardsTileClaim loginRewardsTileClaim = new LoginRewardsTileClaim(hashtable2);
							if (loginRewardsTileClaim.IsValid(this.Board))
							{
								this.NewlyClaimed.Add(loginRewardsTileClaim);
							}
						}
					}
				}
				ArrayList arrayList2 = Dot.Array("claimed", data, null);
				if (arrayList2 != null)
				{
					foreach (object obj2 in arrayList2)
					{
						Hashtable hashtable3 = obj2 as Hashtable;
						if (hashtable3 != null)
						{
							LoginRewardsTileClaim loginRewardsTileClaim2 = new LoginRewardsTileClaim(hashtable3);
							if (loginRewardsTileClaim2.IsValid(this.Board))
							{
								this.Claimed.Add(loginRewardsTileClaim2);
							}
						}
					}
				}
				ArrayList arrayList3 = Dot.Array("chase", data, null);
				if (arrayList3 != null)
				{
					foreach (object obj3 in arrayList3)
					{
						Hashtable hashtable4 = obj3 as Hashtable;
						if (hashtable4 != null)
						{
							this.ChasePrizes.Add(new RedeemerItem(hashtable4));
						}
					}
				}
			}
			else
			{
				this.Current = new LoginRewardsState(null);
				this.Old = new LoginRewardsState(null);
				this.Offset = new LoginRewardsState(null);
				this.Board = new LoginRewardsBoard(null);
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00032E8C File Offset: 0x0003108C
		public void SetChasePrizeClaimed()
		{
			this.IsChasePrizeNewlyClaimed = false;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00032E98 File Offset: 0x00031098
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x00032EA0 File Offset: 0x000310A0
		public LoginRewardsState Current { get; private set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00032EAC File Offset: 0x000310AC
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x00032EB4 File Offset: 0x000310B4
		public LoginRewardsState Old { get; private set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00032EC0 File Offset: 0x000310C0
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00032EC8 File Offset: 0x000310C8
		public LoginRewardsState Offset { get; private set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00032ED4 File Offset: 0x000310D4
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00032EDC File Offset: 0x000310DC
		public List<RedeemerItem> ChasePrizes { get; private set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00032EE8 File Offset: 0x000310E8
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00032EF0 File Offset: 0x000310F0
		public bool IsChasePrizeNewlyClaimed { get; private set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00032EFC File Offset: 0x000310FC
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00032F04 File Offset: 0x00031104
		public bool IsChasePrizeClaimed { get; private set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00032F10 File Offset: 0x00031110
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00032F18 File Offset: 0x00031118
		public List<LoginRewardsTileClaim> NewlyClaimed { get; private set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00032F24 File Offset: 0x00031124
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x00032F2C File Offset: 0x0003112C
		public List<LoginRewardsTileClaim> Claimed { get; private set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00032F38 File Offset: 0x00031138
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00032F40 File Offset: 0x00031140
		public LoginRewardsBoard Board { get; private set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00032F4C File Offset: 0x0003114C
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00032F54 File Offset: 0x00031154
		public bool IsNew { get; private set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00032F60 File Offset: 0x00031160
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00032F68 File Offset: 0x00031168
		public bool IsEnabled { get; private set; }
	}
}
