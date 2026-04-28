using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001B0 RID: 432
	public class Player
	{
		// Token: 0x06000D2D RID: 3373 RVA: 0x00039210 File Offset: 0x00037410
		public Player(Id uid, uint connId)
		{
			this.UserId = uid;
			this.PlayerId = connId;
			this.Attributes = new Hashtable();
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0003923C File Offset: 0x0003743C
		public Player(object obj)
		{
			this.Attributes = new Hashtable();
			this.UserId = new Id(Dot.Find("uid", obj));
			this.PlayerId = Dot.UInteger("id", obj, this.PlayerId);
			this.Update(obj);
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00039290 File Offset: 0x00037490
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x00039298 File Offset: 0x00037498
		public Id UserId { get; private set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x000392A4 File Offset: 0x000374A4
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x000392AC File Offset: 0x000374AC
		public uint PlayerId { get; private set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x000392B8 File Offset: 0x000374B8
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x000392C0 File Offset: 0x000374C0
		public Hashtable Attributes { get; private set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x000392CC File Offset: 0x000374CC
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x000392D4 File Offset: 0x000374D4
		public int Index { get; set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x000392E0 File Offset: 0x000374E0
		public bool IsHost
		{
			get
			{
				return this.Index == 0;
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x000392EC File Offset: 0x000374EC
		public void Update(object obj)
		{
			this.Attributes = Dot.Object("attributes", obj, this.Attributes);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00039308 File Offset: 0x00037508
		public override string ToString()
		{
			return Debug.Format("[Player: Id={0}, ConnId={1}, Index={2}, Attributes={3}]", new object[] { this.UserId, this.PlayerId, this.Index, this.Attributes });
		}
	}
}
