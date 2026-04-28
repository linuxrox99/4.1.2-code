using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000176 RID: 374
	public class LoginRewardsState
	{
		// Token: 0x06000B05 RID: 2821 RVA: 0x00032B24 File Offset: 0x00030D24
		public LoginRewardsState(Hashtable data = null)
		{
			this.Consecutive = 0;
			this.Nonconsecutive = 0;
			if (data != null)
			{
				this.Consecutive = Dot.Integer("consecutive", data, 0);
				this.Nonconsecutive = Dot.Integer("nonconsecutive", data, 0);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00032B70 File Offset: 0x00030D70
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00032B78 File Offset: 0x00030D78
		public int Consecutive { get; private set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00032B84 File Offset: 0x00030D84
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00032B8C File Offset: 0x00030D8C
		public int Nonconsecutive { get; private set; }
	}
}
