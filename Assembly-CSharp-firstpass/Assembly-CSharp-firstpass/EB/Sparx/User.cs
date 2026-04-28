using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001BC RID: 444
	public class User
	{
		// Token: 0x06000DC0 RID: 3520 RVA: 0x0003A014 File Offset: 0x00038214
		public User(Id id)
		{
			this.Id = id;
			this.Name = string.Empty;
			this.Email = string.Empty;
			this.GameCenterId = string.Empty;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0003A050 File Offset: 0x00038250
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x0003A058 File Offset: 0x00038258
		public Id Id { get; private set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0003A064 File Offset: 0x00038264
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x0003A06C File Offset: 0x0003826C
		public string Name { get; private set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0003A078 File Offset: 0x00038278
		public bool HasName
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0003A088 File Offset: 0x00038288
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0003A090 File Offset: 0x00038290
		public string Email { get; private set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0003A09C File Offset: 0x0003829C
		public bool HasEmail
		{
			get
			{
				return !string.IsNullOrEmpty(this.Email);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0003A0AC File Offset: 0x000382AC
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x0003A0B4 File Offset: 0x000382B4
		public string FacebookId { get; private set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0003A0C0 File Offset: 0x000382C0
		public bool HasFacebookId
		{
			get
			{
				return !string.IsNullOrEmpty(this.FacebookId);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0003A0D0 File Offset: 0x000382D0
		public bool IsGuest
		{
			get
			{
				return !this.HasEmail;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003A0DC File Offset: 0x000382DC
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x0003A0E4 File Offset: 0x000382E4
		public string GameCenterId { get; private set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0003A0F0 File Offset: 0x000382F0
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x0003A0F8 File Offset: 0x000382F8
		public int CohortDate { get; set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0003A104 File Offset: 0x00038304
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0003A10C File Offset: 0x0003830C
		public int RevenueDate { get; set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0003A118 File Offset: 0x00038318
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x0003A120 File Offset: 0x00038320
		public int Revenue { get; set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0003A12C File Offset: 0x0003832C
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x0003A134 File Offset: 0x00038334
		public string Naid { get; set; }

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0003A140 File Offset: 0x00038340
		public void Update(object data)
		{
			this.Name = Dot.String("name", data, this.Name);
			this.Email = Dot.String("email", data, this.Email);
			this.GameCenterId = Dot.String("gcid", data, this.GameCenterId);
			this.FacebookId = Dot.String("fbid", data, this.FacebookId);
			this.CohortDate = Dot.Integer("cohort", data, this.CohortDate);
			this.Revenue = Dot.Integer("revenue", data, this.Revenue);
			this.RevenueDate = Dot.Integer("time_revenue", data, this.RevenueDate);
			this.Naid = Dot.String("naid", data, this.Naid);
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0003A208 File Offset: 0x00038408
		private Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.Id;
			hashtable["name"] = this.Name;
			return hashtable;
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0003A240 File Offset: 0x00038440
		public void Load(string key)
		{
			this.Update(SecurePrefs.GetJSON(key));
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0003A250 File Offset: 0x00038450
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.ToHashtable());
		}
	}
}
