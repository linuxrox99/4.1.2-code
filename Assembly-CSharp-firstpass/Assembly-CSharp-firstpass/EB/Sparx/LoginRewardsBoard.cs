using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000175 RID: 373
	public class LoginRewardsBoard
	{
		// Token: 0x06000B00 RID: 2816 RVA: 0x00032A14 File Offset: 0x00030C14
		public LoginRewardsBoard(Hashtable data = null)
		{
			this.MaxRows = 0;
			this.MaxColumns = 0;
			this.Tiles = new List<LoginRewardsTile>();
			if (data != null)
			{
				this.MaxRows = Dot.Integer("rows", data, 0);
				this.MaxColumns = Dot.Integer("columns", data, 0);
				Hashtable hashtable = Dot.Object("items", data, null);
				if (hashtable != null)
				{
					for (int i = 0; i < this.MaxRows; i++)
					{
						Hashtable hashtable2 = Dot.Object(i.ToString(), hashtable, null);
						if (hashtable2 != null)
						{
							for (int j = 0; j < this.MaxColumns; j++)
							{
								Hashtable hashtable3 = Dot.Object(j.ToString(), hashtable2, null);
								if (hashtable3 != null)
								{
									LoginRewardsTile loginRewardsTile = new LoginRewardsTile(i, j, hashtable3);
									if (loginRewardsTile.IsValid)
									{
										this.Tiles.Add(loginRewardsTile);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00032AFC File Offset: 0x00030CFC
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00032B04 File Offset: 0x00030D04
		public int MaxRows { get; private set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x00032B10 File Offset: 0x00030D10
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x00032B18 File Offset: 0x00030D18
		public int MaxColumns { get; private set; }

		// Token: 0x0400067F RID: 1663
		public List<LoginRewardsTile> Tiles;
	}
}
