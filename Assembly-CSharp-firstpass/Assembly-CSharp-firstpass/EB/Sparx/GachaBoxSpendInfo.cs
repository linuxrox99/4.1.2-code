using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200012C RID: 300
	public class GachaBoxSpendInfo
	{
		// Token: 0x0600084F RID: 2127 RVA: 0x00028C98 File Offset: 0x00026E98
		public GachaBoxSpendInfo(Hashtable data = null)
		{
			this.Cost = 0;
			this.Sale = 0;
			this.Xp = 0;
			if (data != null)
			{
				this.Cost = Dot.Integer("cost", data, 0);
				this.Sale = Dot.Integer("sale", data, 0);
				this.Xp = Dot.Integer("xp", data, 0);
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00028CFC File Offset: 0x00026EFC
		public override string ToString()
		{
			return string.Format("OnSale:{0} Cost:{1} Sale:{2} Xp:{3}", new object[] { this.IsOnSale, this.Cost, this.Sale, this.Xp });
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00028D54 File Offset: 0x00026F54
		public bool IsOnSale
		{
			get
			{
				return this.Sale > 0 && this.Sale < this.Cost;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00028D80 File Offset: 0x00026F80
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x00028D88 File Offset: 0x00026F88
		public int Cost { get; private set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00028D94 File Offset: 0x00026F94
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00028D9C File Offset: 0x00026F9C
		public int Sale { get; private set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x00028DA8 File Offset: 0x00026FA8
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x00028DB0 File Offset: 0x00026FB0
		public int Xp { get; private set; }
	}
}
