using System;

namespace EB.Sparx
{
	// Token: 0x0200019C RID: 412
	public interface Updatable
	{
		// Token: 0x06000C6A RID: 3178
		void Update();

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000C6B RID: 3179
		bool UpdateOffline { get; }
	}
}
