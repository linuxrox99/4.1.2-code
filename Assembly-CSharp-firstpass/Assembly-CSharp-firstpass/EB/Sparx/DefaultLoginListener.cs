using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000149 RID: 329
	public class DefaultLoginListener : LoginListener
	{
		// Token: 0x0600099B RID: 2459 RVA: 0x0002D980 File Offset: 0x0002BB80
		public void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error)
		{
			if ((flags & LoginScreenFlags.NameSelect) != LoginScreenFlags.None)
			{
				Hub.Instance.LoginManager.SelectName("newb" + Hub.Instance.LoginManager.LocalUserId, delegate(string err)
				{
				});
			}
			else
			{
				Hub.Instance.LoginManager.LoginGuest();
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002D9F0 File Offset: 0x0002BBF0
		public void CloseLoginScreen()
		{
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002D9F4 File Offset: 0x0002BBF4
		public void EnableInput(bool enabled)
		{
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0002D9F8 File Offset: 0x0002BBF8
		public void OnLoggedIn()
		{
			Util.BroadcastMessage("OnLoggedIn");
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0002DA04 File Offset: 0x0002BC04
		public void OnLoginFailed(string error, bool silent, bool fatal)
		{
			Util.BroadcastMessage("OnLoginFailed", error);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0002DA14 File Offset: 0x0002BC14
		public void OnDisconnected(string error)
		{
			Util.BroadcastMessage("OnDisconnected", error);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0002DA24 File Offset: 0x0002BC24
		public void OnOfflineDataLoaded()
		{
			Util.BroadcastMessage("OnOfflineDataLoaded");
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0002DA30 File Offset: 0x0002BC30
		public void OnNewVersionRequired(string storeUrl)
		{
			Util.BroadcastMessage("OnNewVersionRequired", storeUrl);
		}
	}
}
