using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001A0 RID: 416
	public class PayoutSale
	{
		// Token: 0x06000C74 RID: 3188 RVA: 0x000366C0 File Offset: 0x000348C0
		public PayoutSale(Hashtable data)
		{
			this.Title = string.Empty;
			this.Description = string.Empty;
			this.Chevron = string.Empty;
			this.Image = string.Empty;
			this.Flash = string.Empty;
			this.Colour = Color.white;
			this.Notification = string.Empty;
			this.EndTime = 0;
			if (data != null)
			{
				this.Title = Dot.String("title", data, string.Empty);
				this.Description = Dot.String("desc", data, string.Empty);
				this.Chevron = Dot.String("chevron", data, string.Empty);
				this.Image = Dot.String("image", data, string.Empty);
				this.Flash = Dot.String("flash", data, string.Empty);
				this.Colour = Dot.Colour("colour", data, Color.white);
				this.Notification = Dot.String("notification", data, string.Empty);
				this.Banner = new PayoutSale.PayoutBanner(Dot.Object("banner", data, null));
				this.EndTime = Dot.Integer("endtime", data, 0);
			}
			else
			{
				this.Banner = new PayoutSale.PayoutBanner(null);
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00036804 File Offset: 0x00034A04
		public override string ToString()
		{
			return string.Format("{0}:{1} Chevron:{7} Image:{2} Flash:{3} Colour:{4} Notification:{5} Banner:{6}", new object[] { this.Title, this.Description, this.Image, this.Flash, this.Colour, this.Notification, this.Banner, this.Chevron });
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00036870 File Offset: 0x00034A70
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00036878 File Offset: 0x00034A78
		public string Title { get; private set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00036884 File Offset: 0x00034A84
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x0003688C File Offset: 0x00034A8C
		public string Description { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x00036898 File Offset: 0x00034A98
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x000368A0 File Offset: 0x00034AA0
		public string Chevron { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x000368AC File Offset: 0x00034AAC
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x000368B4 File Offset: 0x00034AB4
		public string Image { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x000368C0 File Offset: 0x00034AC0
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x000368C8 File Offset: 0x00034AC8
		public string Flash { get; private set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x000368D4 File Offset: 0x00034AD4
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x000368DC File Offset: 0x00034ADC
		public Color Colour { get; private set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x000368E8 File Offset: 0x00034AE8
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x000368F0 File Offset: 0x00034AF0
		public string Notification { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x000368FC File Offset: 0x00034AFC
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00036904 File Offset: 0x00034B04
		public PayoutSale.PayoutBanner Banner { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00036910 File Offset: 0x00034B10
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x00036918 File Offset: 0x00034B18
		public int EndTime { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00036924 File Offset: 0x00034B24
		public int SecondsRemaining
		{
			get
			{
				int num = -1;
				if (this.EndTime > 0)
				{
					num = this.EndTime - Time.Now;
				}
				return num;
			}
		}

		// Token: 0x020001A1 RID: 417
		public class PayoutBanner
		{
			// Token: 0x06000C89 RID: 3209 RVA: 0x00036950 File Offset: 0x00034B50
			public PayoutBanner(Hashtable data)
			{
				this.Title = string.Empty;
				this.SubTitle = string.Empty;
				this.Chevron = string.Empty;
				this.Image = string.Empty;
				if (data != null)
				{
					this.Title = Dot.String("title", data, string.Empty);
					this.SubTitle = Dot.String("subtitle", data, string.Empty);
					this.Chevron = Dot.String("chevron", data, string.Empty);
					this.Image = Dot.String("image", data, string.Empty);
				}
			}

			// Token: 0x06000C8A RID: 3210 RVA: 0x000369F0 File Offset: 0x00034BF0
			public override string ToString()
			{
				return string.Format("{0}:{1} Image:{2} Chevron:{3}", new object[] { this.Title, this.SubTitle, this.Image, this.Chevron });
			}

			// Token: 0x170001CB RID: 459
			// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00036A34 File Offset: 0x00034C34
			// (set) Token: 0x06000C8C RID: 3212 RVA: 0x00036A3C File Offset: 0x00034C3C
			public string Title { get; private set; }

			// Token: 0x170001CC RID: 460
			// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00036A48 File Offset: 0x00034C48
			// (set) Token: 0x06000C8E RID: 3214 RVA: 0x00036A50 File Offset: 0x00034C50
			public string SubTitle { get; private set; }

			// Token: 0x170001CD RID: 461
			// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00036A5C File Offset: 0x00034C5C
			// (set) Token: 0x06000C90 RID: 3216 RVA: 0x00036A64 File Offset: 0x00034C64
			public string Chevron { get; private set; }

			// Token: 0x170001CE RID: 462
			// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00036A70 File Offset: 0x00034C70
			// (set) Token: 0x06000C92 RID: 3218 RVA: 0x00036A78 File Offset: 0x00034C78
			public string Image { get; private set; }
		}
	}
}
