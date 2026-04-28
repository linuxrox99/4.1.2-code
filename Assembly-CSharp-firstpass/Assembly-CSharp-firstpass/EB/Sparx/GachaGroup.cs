using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200012F RID: 303
	public class GachaGroup : Dot.IDotListItem
	{
		// Token: 0x0600089B RID: 2203 RVA: 0x00029C7C File Offset: 0x00027E7C
		public GachaGroup(Hashtable data = null)
		{
			this.Name = string.Empty;
			Hashtable hashtable = null;
			if (data != null)
			{
				this.Name = Dot.String("group", data, string.Empty);
				hashtable = Dot.Object("set", data, null);
			}
			this.Set = new GachaSet(hashtable);
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00029CD4 File Offset: 0x00027ED4
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && this.Set.IsValid;
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00029D04 File Offset: 0x00027F04
		public override string ToString()
		{
			return string.Format("Name:{0}\nSet:{1}", this.Name, this.Set);
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00029D1C File Offset: 0x00027F1C
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00029D24 File Offset: 0x00027F24
		public string Name { get; private set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00029D30 File Offset: 0x00027F30
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00029D38 File Offset: 0x00027F38
		public GachaSet Set { get; private set; }
	}
}
