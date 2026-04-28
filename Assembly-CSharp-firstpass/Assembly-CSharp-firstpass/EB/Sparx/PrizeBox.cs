using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000139 RID: 313
	public class PrizeBox : Dot.IDotListItem
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x0002B524 File Offset: 0x00029724
		public PrizeBox(Hashtable data = null)
		{
			this.Id = string.Empty;
			this.Items = null;
			this.Received = -1;
			this.Expiry = -1;
			this.Claimed = -1;
			this.From = string.Empty;
			this.Reason = string.Empty;
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.Items = Dot.List<RedeemerItem>("items", data, null);
				this.Received = Dot.Integer("ts", data, -1);
				this.Expiry = Dot.Integer("expiry", data, -1);
				this.Claimed = Dot.Integer("claimed", data, -1);
				this.From = Dot.String("from", data, string.Empty);
				this.Reason = Dot.String("reason", data, string.Empty);
			}
			if (this.Items == null)
			{
				this.Items = new List<RedeemerItem>();
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0002B61C File Offset: 0x0002981C
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id) && this.Items.Count > 0;
			}
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0002B64C File Offset: 0x0002984C
		public override string ToString()
		{
			List<string> list = new List<string>();
			foreach (RedeemerItem redeemerItem in this.Items)
			{
				list.Add(redeemerItem.ToString());
			}
			return string.Format("Id:{0} Received:{1} Expiry:{2} Items:{3}", new object[]
			{
				this.Id,
				this.Received,
				this.Expiry,
				string.Join("\n", list.ToArray())
			});
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0002B708 File Offset: 0x00029908
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x0002B710 File Offset: 0x00029910
		public string Id { get; private set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x0002B71C File Offset: 0x0002991C
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x0002B724 File Offset: 0x00029924
		public List<RedeemerItem> Items { get; private set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0002B730 File Offset: 0x00029930
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0002B738 File Offset: 0x00029938
		public int Received { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0002B744 File Offset: 0x00029944
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x0002B74C File Offset: 0x0002994C
		public int Expiry { get; private set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0002B758 File Offset: 0x00029958
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0002B760 File Offset: 0x00029960
		public int Claimed { get; private set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x0002B76C File Offset: 0x0002996C
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x0002B774 File Offset: 0x00029974
		public string From { get; private set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0002B780 File Offset: 0x00029980
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x0002B788 File Offset: 0x00029988
		public string Reason { get; private set; }
	}
}
