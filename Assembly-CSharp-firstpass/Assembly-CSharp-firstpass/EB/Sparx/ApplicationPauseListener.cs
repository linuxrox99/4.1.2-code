using System;

namespace EB.Sparx
{
	// Token: 0x0200014C RID: 332
	public interface ApplicationPauseListener
	{
		// Token: 0x060009B1 RID: 2481
		void OnWaitingForPing();

		// Token: 0x060009B2 RID: 2482
		void OnPingReceived();
	}
}
