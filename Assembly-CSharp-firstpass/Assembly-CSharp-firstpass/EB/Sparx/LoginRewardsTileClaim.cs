using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000174 RID: 372
	public class LoginRewardsTileClaim
	{
		// Token: 0x06000AF7 RID: 2807 RVA: 0x00032884 File Offset: 0x00030A84
		public LoginRewardsTileClaim(Hashtable data = null)
		{
			this.X = 0;
			this.Y = 0;
			this.Prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.X = Dot.Integer("x", data, 0);
				this.Y = Dot.Integer("y", data, 0);
				ArrayList arrayList = Dot.Array("prizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							this.Prizes.Add(new RedeemerItem(hashtable));
						}
					}
				}
			}
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00032960 File Offset: 0x00030B60
		public bool IsValid(LoginRewardsBoard board)
		{
			return this.X >= 0 && this.X < board.MaxRows && this.Y >= 0 && this.Y < board.MaxColumns;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000329A8 File Offset: 0x00030BA8
		public override string ToString()
		{
			return string.Format("({0},{1})", this.X, this.Y);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x000329D8 File Offset: 0x00030BD8
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x000329E0 File Offset: 0x00030BE0
		public int X { get; private set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x000329EC File Offset: 0x00030BEC
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x000329F4 File Offset: 0x00030BF4
		public int Y { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00032A00 File Offset: 0x00030C00
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00032A08 File Offset: 0x00030C08
		public List<RedeemerItem> Prizes { get; private set; }
	}
}
