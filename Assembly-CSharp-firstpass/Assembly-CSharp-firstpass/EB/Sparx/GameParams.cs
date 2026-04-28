using System;

namespace EB.Sparx
{
	// Token: 0x020001A5 RID: 421
	public class GameParams
	{
		// Token: 0x06000CD1 RID: 3281 RVA: 0x00037F10 File Offset: 0x00036110
		public GameParams(object obj)
		{
			this.ConnId = (uint)Dot.Long("connId", obj, 0L);
			this.GameId = Dot.Long("gameId", obj, 0L);
			this.Url = Dot.String("url", obj, string.Empty);
		}

		// Token: 0x04000738 RID: 1848
		public uint ConnId;

		// Token: 0x04000739 RID: 1849
		public long GameId;

		// Token: 0x0400073A RID: 1850
		public string Url;

		// Token: 0x0400073B RID: 1851
		public GameListener Listener;
	}
}
