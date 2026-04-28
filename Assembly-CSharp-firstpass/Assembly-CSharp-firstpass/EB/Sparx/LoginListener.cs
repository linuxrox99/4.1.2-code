using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000150 RID: 336
	public interface LoginListener
	{
		// Token: 0x060009C0 RID: 2496
		void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error);

		// Token: 0x060009C1 RID: 2497
		void CloseLoginScreen();

		// Token: 0x060009C2 RID: 2498
		void EnableInput(bool enabled);

		// Token: 0x060009C3 RID: 2499
		void OnLoggedIn();

		// Token: 0x060009C4 RID: 2500
		void OnLoginFailed(string error, bool silent, bool fatal);

		// Token: 0x060009C5 RID: 2501
		void OnDisconnected(string error);

		// Token: 0x060009C6 RID: 2502
		void OnOfflineDataLoaded();

		// Token: 0x060009C7 RID: 2503
		void OnNewVersionRequired(string storeUrl);
	}
}
