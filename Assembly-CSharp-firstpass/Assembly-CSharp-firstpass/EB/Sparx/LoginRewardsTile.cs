using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000172 RID: 370
	public class LoginRewardsTile
	{
		// Token: 0x06000AE9 RID: 2793 RVA: 0x00032674 File Offset: 0x00030874
		public LoginRewardsTile(int x, int y, Hashtable data = null)
		{
			this.X = x;
			this.Y = y;
			this.Type = LoginRewardsTile.TileType.Empty;
			this.Data = string.Empty;
			this.Prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.Type = Dot.Enum<LoginRewardsTile.TileType>("type", data, LoginRewardsTile.TileType.Empty);
				this.Data = Dot.String("data", data, string.Empty);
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

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00032768 File Offset: 0x00030968
		public bool IsValid
		{
			get
			{
				return this.Type != LoginRewardsTile.TileType.Empty;
			}
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00032778 File Offset: 0x00030978
		public override string ToString()
		{
			string text = "({0},{1}) : {2} -> {3}";
			object[] array = new object[4];
			array[0] = this.X;
			array[1] = this.Y;
			array[2] = this.Type;
			int num = 3;
			object obj;
			if (this.Prizes.Count > 0)
			{
				obj = string.Join(",", this.Prizes.ConvertAll<string>((RedeemerItem p) => p.ToString()).ToArray());
			}
			else
			{
				obj = this.Data;
			}
			array[num] = obj;
			return string.Format(text, array);
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x00032818 File Offset: 0x00030A18
		// (set) Token: 0x06000AED RID: 2797 RVA: 0x00032820 File Offset: 0x00030A20
		public int X { get; private set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x0003282C File Offset: 0x00030A2C
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00032834 File Offset: 0x00030A34
		public int Y { get; private set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00032840 File Offset: 0x00030A40
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00032848 File Offset: 0x00030A48
		public LoginRewardsTile.TileType Type { get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00032854 File Offset: 0x00030A54
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x0003285C File Offset: 0x00030A5C
		public string Data { get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00032868 File Offset: 0x00030A68
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00032870 File Offset: 0x00030A70
		public List<RedeemerItem> Prizes { get; private set; }

		// Token: 0x02000173 RID: 371
		public enum TileType
		{
			// Token: 0x04000678 RID: 1656
			Empty,
			// Token: 0x04000679 RID: 1657
			Prize,
			// Token: 0x0400067A RID: 1658
			Mystery,
			// Token: 0x0400067B RID: 1659
			Advance
		}
	}
}
