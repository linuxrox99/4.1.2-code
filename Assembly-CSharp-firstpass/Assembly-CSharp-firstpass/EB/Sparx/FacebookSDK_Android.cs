using System;
using System.Collections;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000144 RID: 324
	public class FacebookSDK_Android : FacebookSDK
	{
		// Token: 0x06000968 RID: 2408 RVA: 0x0002CEA8 File Offset: 0x0002B0A8
		public FacebookSDK_Android()
		{
			Debug.Log("!*!*!*Facebook ctr", new object[0]);
			GameObject gameObject = new GameObject(this.kMessageHandlerName, new Type[] { typeof(SparxFacebookSDK_Android) });
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this.Callbacks = gameObject.GetComponent<SparxFacebookSDK_Android>();
			if (this.Callbacks != null)
			{
				Debug.Log("!*!*!*Facebook ctr: Success", new object[0]);
			}
			else
			{
				Debug.LogError("!*!*!*Facebook ctr: Failed - Couldn't construct callback object", new object[0]);
			}
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002CF54 File Offset: 0x0002B154
		public void Init(string appId, Action callback)
		{
			Debug.Log("!*!*!*Facebook Init: appId = " + appId, new object[0]);
			if (!string.IsNullOrEmpty(appId))
			{
				if (string.IsNullOrEmpty(this.AppId))
				{
					this.AppId = appId;
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					if (androidJavaClass != null)
					{
						this.CurrentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
						if (this.CurrentActivity != null)
						{
							bool flag = this.CurrentActivity.Call<bool>("FacebookInit", new object[] { this.AppId });
							if (flag)
							{
								Debug.Log("!*!*!*Facebook Init: Success", new object[0]);
							}
							else
							{
								Debug.LogError("!*!*!*Facebook Init: Failed - FacebookInit returned false. Check FacebookIAP stream for more info", new object[0]);
							}
						}
						else
						{
							Debug.LogError("!*!*!*Facebook Init: Failed - Could not get the currentActivity", new object[0]);
						}
					}
					else
					{
						Debug.LogError("!*!*!*Facebook Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
					}
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Init: Failed - Duplicate initialization", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Init: Failed - appId is empty or null", new object[0]);
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002D068 File Offset: 0x0002B268
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			string text = string.Join(",", scope);
			Debug.Log("!*!*!*Facebook Authorize: silent = " + silent.ToString() + " scope = " + text, new object[0]);
			if (this.CurrentActivity != null)
			{
				this.Callbacks.Emitter.Once<object>("authorize", delegate(object result)
				{
					string text2 = Dot.String("err", result, null);
					string text3 = Dot.String("access_token", result, null);
					this._accessToken = text3;
					callback(text2, text3);
				});
				bool flag = !silent;
				bool flag2 = this.CurrentActivity.Call<bool>("FacebookLogin", new object[] { text, flag, this.kMessageHandlerName, "OnAuthorize", "OnAuthorizeFailed" });
				if (flag2)
				{
					Debug.Log("!*!*!*Facebook Authorize: Pending - Login request is pending completion. Waiting for Callback", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Authorize: Failed - FacebookLogin returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Authorize: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002D168 File Offset: 0x0002B368
		public bool IsLoggedIn()
		{
			return !string.IsNullOrEmpty(this._accessToken);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002D178 File Offset: 0x0002B378
		public void Logout()
		{
			Debug.Log("!*!*!*Facebook Logout", new object[0]);
			if (this.CurrentActivity != null)
			{
				bool flag = this.CurrentActivity.Call<bool>("FacebookLogout", new object[0]);
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Logout: Success", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Logout: Failed - FacebookLogout returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Logout: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0002D1F8 File Offset: 0x0002B3F8
		public void Invite(string message)
		{
			Debug.Log("!*!*!*Facebook Invite: message = " + message, new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["message"] = message;
				hashtable["data"] = JSON.Stringify(new Hashtable { { "type", "invite" } });
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"apprequests",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnInviteSuccess",
					"OnInviteFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Invite: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Invite: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Invite: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002D2E0 File Offset: 0x0002B4E0
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
			Debug.Log(string.Concat(new string[] { "!*!*!*Facebook Request: to = ", to, " message = ", message, " dataStr = ", dataStr }), new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["method"] = "apprequests";
				hashtable["message"] = message;
				hashtable["to"] = to;
				hashtable["data"] = dataStr;
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"apprequests",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnRequestSuccess",
					"OnRequestFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Request: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Request: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Request: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002D3F0 File Offset: 0x0002B5F0
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
			Debug.Log(string.Concat(new string[] { "!*!*!*Facebook StreamPost: title = ", title, " subTitle = ", subTitle, " desc = ", desc, " ImageURL = ", ImageURL, " LinkURL = ", LinkURL }), new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["method"] = "feed";
				hashtable["name"] = title;
				hashtable["link"] = LinkURL;
				hashtable["caption"] = subTitle;
				hashtable["picture"] = ImageURL;
				hashtable["description"] = desc;
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"feed",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnStreamPostSuccess",
					"OnStreamPostFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook StreamPost: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook StreamPost: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook StreamPost: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002D534 File Offset: 0x0002B734
		public void Buy(string itemId)
		{
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002D538 File Offset: 0x0002B738
		public void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback)
		{
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002D53C File Offset: 0x0002B73C
		public void CheckPermissions(string[] scope, Action<bool> callback)
		{
		}

		// Token: 0x040005CB RID: 1483
		private readonly string kMessageHandlerName = "FacebookSDK_Android_Callbacks";

		// Token: 0x040005CC RID: 1484
		private SparxFacebookSDK_Android Callbacks;

		// Token: 0x040005CD RID: 1485
		private string AppId = string.Empty;

		// Token: 0x040005CE RID: 1486
		private AndroidJavaObject CurrentActivity;

		// Token: 0x040005CF RID: 1487
		private string _accessToken = string.Empty;
	}
}
