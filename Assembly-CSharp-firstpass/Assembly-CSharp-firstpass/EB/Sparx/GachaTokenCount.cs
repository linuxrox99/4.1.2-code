using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200012A RID: 298
	public class GachaTokenCount : Dot.IDotListItem
	{
		// Token: 0x06000840 RID: 2112 RVA: 0x00028AF4 File Offset: 0x00026CF4
		public GachaTokenCount(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Count = 0;
			if (data != null)
			{
				this.Name = Dot.String("token", data, string.Empty);
				this.Count = Dot.Integer("count", data, 0);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00028B48 File Offset: 0x00026D48
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00028B58 File Offset: 0x00026D58
		public override string ToString()
		{
			return string.Format("Name:{0} Count:{1}", this.Name, this.Count);
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00028B78 File Offset: 0x00026D78
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00028B80 File Offset: 0x00026D80
		public string Name { get; private set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x00028B8C File Offset: 0x00026D8C
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00028B94 File Offset: 0x00026D94
		public int Count { get; private set; }
	}
}
