using System;

namespace EB.Sparx
{
	// Token: 0x020001B9 RID: 441
	public class Key
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x00039BFC File Offset: 0x00037DFC
		public Key(string secret)
		{
			this.Value = Crypto.CreateKey(secret);
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00039C10 File Offset: 0x00037E10
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00039C18 File Offset: 0x00037E18
		public byte[] Value { get; private set; }
	}
}
