using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200012B RID: 299
	public class GachaPickResult
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x00028BA0 File Offset: 0x00026DA0
		public GachaPickResult(Hashtable data = null)
		{
			this.SoftCurrentToPay = 0;
			this.XpToGive = 0;
			this.Items = null;
			if (data != null)
			{
				this.SoftCurrentToPay = Dot.Integer("softToPay", data, 0);
				this.XpToGive = Dot.Integer("xpToGive", data, 0);
				this.Items = Dot.List<RedeemerItem>("items", data, null);
			}
			if (this.Items == null)
			{
				this.Items = new List<RedeemerItem>();
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00028C1C File Offset: 0x00026E1C
		public override string ToString()
		{
			return string.Format("SoftCurrentToPay:{0} XpToGive:{1} Items #:{2}", this.SoftCurrentToPay, this.XpToGive, this.Items.Count);
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00028C5C File Offset: 0x00026E5C
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00028C64 File Offset: 0x00026E64
		public int SoftCurrentToPay { get; private set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00028C70 File Offset: 0x00026E70
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x00028C78 File Offset: 0x00026E78
		public int XpToGive { get; private set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x00028C84 File Offset: 0x00026E84
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x00028C8C File Offset: 0x00026E8C
		public List<RedeemerItem> Items { get; private set; }
	}
}
