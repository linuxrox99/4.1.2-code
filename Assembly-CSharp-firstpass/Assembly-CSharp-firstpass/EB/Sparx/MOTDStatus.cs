using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200017B RID: 379
	public class MOTDStatus
	{
		// Token: 0x06000B45 RID: 2885 RVA: 0x00033674 File Offset: 0x00031874
		public MOTDStatus(Hashtable data = null)
		{
			this.NumMOTDs = 0;
			this.Url = string.Empty;
			this.Templates = new List<MOTDTemplate>();
			if (data != null)
			{
				this.NumMOTDs = Dot.Integer("count", data, 0);
				this.Url = Dot.String("url", data, string.Empty);
				ArrayList arrayList = Dot.Array("templates", data, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					if (hashtable != null)
					{
						this.Templates.Add(new MOTDTemplate(hashtable));
					}
				}
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00033750 File Offset: 0x00031950
		public override string ToString()
		{
			return string.Format("Active:{0} Url:{1} Templates:{2}", this.Active, this.Url, this.Templates.Count);
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x00033788 File Offset: 0x00031988
		public bool Active
		{
			get
			{
				return !string.IsNullOrEmpty(this.Url);
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x000337A8 File Offset: 0x000319A8
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x000337B0 File Offset: 0x000319B0
		public int NumMOTDs { get; private set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x000337BC File Offset: 0x000319BC
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x000337C4 File Offset: 0x000319C4
		public string Url { get; private set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x000337D0 File Offset: 0x000319D0
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x000337D8 File Offset: 0x000319D8
		public List<MOTDTemplate> Templates { get; private set; }
	}
}
