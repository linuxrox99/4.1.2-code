using System;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000143 RID: 323
	public interface FacebookSDK
	{
		// Token: 0x0600095E RID: 2398
		void Init(string appId, Action callback);

		// Token: 0x0600095F RID: 2399
		void Authorize(bool silent, string[] scope, Action<string, string> callback);

		// Token: 0x06000960 RID: 2400
		void Logout();

		// Token: 0x06000961 RID: 2401
		void Invite(string message);

		// Token: 0x06000962 RID: 2402
		void Request(string to, string message, string dataStr, Action<string, object> callback);

		// Token: 0x06000963 RID: 2403
		void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL);

		// Token: 0x06000964 RID: 2404
		void Buy(string itemId);

		// Token: 0x06000965 RID: 2405
		void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback);

		// Token: 0x06000966 RID: 2406
		bool IsLoggedIn();

		// Token: 0x06000967 RID: 2407
		void CheckPermissions(string[] scope, Action<bool> callback);
	}
}
