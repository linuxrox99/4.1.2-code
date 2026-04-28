using System;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000147 RID: 327
	public class FacebookSDK_UnityPlugin : FacebookSDK
	{
		// Token: 0x06000989 RID: 2441 RVA: 0x0002D6FC File Offset: 0x0002B8FC
		public void Init(string appId, Action callback)
		{
			if (!this._init)
			{
				this.initCallback = callback;
				FB.Init(new InitDelegate(this.OnInit), appId, FBSettings.Cookie, FBSettings.Logging, FBSettings.Status, FBSettings.Xfbml, FBSettings.FrictionlessRequests, new HideUnityDelegate(this.OnHideUnity), null);
			}
			else
			{
				this.OnInit();
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0002D760 File Offset: 0x0002B960
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			if (!this._authenticating)
			{
				string text = string.Join(",", scope);
				Debug.LogWarning("FB scope is " + text, new object[0]);
				this.authCallback = callback;
				this._authenticating = true;
				FB.Login(text, new FacebookDelegate(this.AuthCallback));
			}
			else
			{
				Debug.LogWarning("FB authorize already in progress, ignoring this one!!!", new object[0]);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0002D7D0 File Offset: 0x0002B9D0
		public void Logout()
		{
			if (FB.IsLoggedIn)
			{
				FB.Logout();
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002D7E4 File Offset: 0x0002B9E4
		public void Invite(string message)
		{
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0002D7E8 File Offset: 0x0002B9E8
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002D7EC File Offset: 0x0002B9EC
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
			FB.Feed(string.Empty, LinkURL, title, subTitle, desc, ImageURL, string.Empty, string.Empty, string.Empty, string.Empty, null, null);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002D820 File Offset: 0x0002BA20
		public void Buy(string itemId)
		{
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0002D824 File Offset: 0x0002BA24
		public void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback)
		{
			FB.API(endpoint, method, delegate(FBResult result)
			{
				callback(result);
			}, formData);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0002D854 File Offset: 0x0002BA54
		private void OnInit()
		{
			Debug.Log("FB initialized", new object[0]);
			this._init = true;
			this.initCallback();
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0002D884 File Offset: 0x0002BA84
		private void OnHideUnity(bool isGameShown)
		{
			Debug.Log("OnHideUnity: " + isGameShown, new object[0]);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002D8A4 File Offset: 0x0002BAA4
		private void AuthCallback(FBResult result)
		{
			this._authenticating = false;
			Debug.LogWarning("authcallback! result.error = " + result.Error + ", accesstoken = " + FB.AccessToken, new object[0]);
			if (this.authCallback != null)
			{
				this.authCallback(result.Error, FB.AccessToken);
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002D900 File Offset: 0x0002BB00
		public bool IsLoggedIn()
		{
			return FB.IsLoggedIn;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0002D908 File Offset: 0x0002BB08
		public void CheckPermissions(string[] scope, Action<bool> callback)
		{
			FB.API("/me/permissions", HttpMethod.GET, delegate(FBResult response)
			{
				Debug.LogWarning("permissions response - error is " + response.Error + ", text is " + response.Text, new object[0]);
				if (string.IsNullOrEmpty(response.Error))
				{
					bool flag = true;
					foreach (string text in scope)
					{
						string text2 = "\"" + text + "\":1";
						bool flag2 = response.Text.Contains(text2);
						Debug.LogWarning(string.Concat(new object[] { "permission ", text, " = ", flag2 }), new object[0]);
						flag = flag && flag2;
					}
					if (callback != null)
					{
						callback(flag);
					}
				}
				else if (callback != null)
				{
					callback(false);
				}
			}, null);
		}

		// Token: 0x040005D1 RID: 1489
		private Action<string, string> authCallback;

		// Token: 0x040005D2 RID: 1490
		private Action initCallback;

		// Token: 0x040005D3 RID: 1491
		private bool _init;

		// Token: 0x040005D4 RID: 1492
		private bool _authenticating;
	}
}
