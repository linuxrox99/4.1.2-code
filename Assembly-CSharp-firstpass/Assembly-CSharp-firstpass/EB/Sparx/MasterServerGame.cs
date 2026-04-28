using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001B2 RID: 434
	public class MasterServerGame
	{
		// Token: 0x06000D4F RID: 3407 RVA: 0x000395C8 File Offset: 0x000377C8
		public MasterServerGame(object data)
		{
			this.Id = Dot.Long("id", data, 0L);
			this.PlayerCount = Dot.Integer("player_count", data, 0);
			this.MaxPlayers = Dot.Integer("max_players", data, 0);
			this.Attributes = Dot.Object("attributes", data, new Hashtable());
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00039628 File Offset: 0x00037828
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x00039630 File Offset: 0x00037830
		public long Id { get; private set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0003963C File Offset: 0x0003783C
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x00039644 File Offset: 0x00037844
		public int PlayerCount { get; private set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00039650 File Offset: 0x00037850
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x00039658 File Offset: 0x00037858
		public int MaxPlayers { get; private set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00039664 File Offset: 0x00037864
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0003966C File Offset: 0x0003786C
		public Hashtable Attributes { get; private set; }

		// Token: 0x06000D58 RID: 3416 RVA: 0x00039678 File Offset: 0x00037878
		public override string ToString()
		{
			return Debug.Format("[MasterServerGame: Id={0}, PlayerCount={1}, MaxPlayers={2}, Attributes={3}]", new object[] { this.Id, this.PlayerCount, this.MaxPlayers, this.Attributes });
		}
	}
}
