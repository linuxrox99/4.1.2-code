using System;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000146 RID: 326
	public class FacebookSDK_Null : FacebookSDK
	{
		// Token: 0x0600097E RID: 2430 RVA: 0x0002D6C8 File Offset: 0x0002B8C8
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0002D6D0 File Offset: 0x0002B8D0
		public void Logout()
		{
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0002D6D4 File Offset: 0x0002B8D4
		public void Init(string appId, Action callback)
		{
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0002D6D8 File Offset: 0x0002B8D8
		public void Invite(string message)
		{
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0002D6DC File Offset: 0x0002B8DC
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0002D6E0 File Offset: 0x0002B8E0
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0002D6E4 File Offset: 0x0002B8E4
		public void Buy(string itemId)
		{
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0002D6E8 File Offset: 0x0002B8E8
		public void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback)
		{
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0002D6EC File Offset: 0x0002B8EC
		public bool IsLoggedIn()
		{
			return false;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0002D6F0 File Offset: 0x0002B8F0
		public void CheckPermissions(string[] scope, Action<bool> callback)
		{
		}
	}
}
