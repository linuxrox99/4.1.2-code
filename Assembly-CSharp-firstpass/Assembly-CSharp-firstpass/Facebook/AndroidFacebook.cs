using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook
{
	// Token: 0x020001C3 RID: 451
	internal sealed class AndroidFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0003A7D0 File Offset: 0x000389D0
		public string KeyHash
		{
			get
			{
				return this.keyHash;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0003A7D8 File Offset: 0x000389D8
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0003A7DC File Offset: 0x000389DC
		public override int DialogMode
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0003A7E0 File Offset: 0x000389E0
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0003A7E8 File Offset: 0x000389E8
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.CallFB("SetLimitEventUsage", value.ToString());
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0003A804 File Offset: 0x00038A04
		private AndroidJavaClass FB
		{
			get
			{
				if (this.fbJava == null)
				{
					this.fbJava = new AndroidJavaClass("com.facebook.unity.FB");
					if (this.fbJava == null)
					{
						throw new MissingReferenceException(string.Format("AndroidFacebook failed to load {0} class", "com.facebook.unity.FB"));
					}
				}
				return this.fbJava;
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0003A854 File Offset: 0x00038A54
		private void CallFB(string method, string args)
		{
			this.FB.CallStatic(method, new object[] { args });
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0003A86C File Offset: 0x00038A6C
		protected override void OnAwake()
		{
			this.keyHash = string.Empty;
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0003A87C File Offset: 0x00038A7C
		private bool IsErrorResponse(string response)
		{
			return false;
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0003A880 File Offset: 0x00038A80
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentException("appId cannot be null or empty!");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("appId", appId);
			if (cookie)
			{
				dictionary.Add("cookie", true);
			}
			if (!logging)
			{
				dictionary.Add("logging", false);
			}
			if (!status)
			{
				dictionary.Add("status", false);
			}
			if (xfbml)
			{
				dictionary.Add("xfbml", true);
			}
			if (!string.IsNullOrEmpty(channelUrl))
			{
				dictionary.Add("channelUrl", channelUrl);
			}
			if (!string.IsNullOrEmpty(authResponse))
			{
				dictionary.Add("authResponse", authResponse);
			}
			if (frictionlessRequests)
			{
				dictionary.Add("frictionlessRequests", true);
			}
			string text = Json.Serialize(dictionary);
			this.onInitComplete = onInitComplete;
			this.CallFB("Init", text.ToString());
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0003A980 File Offset: 0x00038B80
		public void OnInitComplete(string message)
		{
			this.OnLoginComplete(message);
			if (this.onInitComplete != null)
			{
				this.onInitComplete();
			}
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0003A9A0 File Offset: 0x00038BA0
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			string text = Json.Serialize(new Dictionary<string, object> { { "scope", scope } });
			base.AddAuthDelegate(callback);
			this.CallFB("Login", text);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0003A9DC File Offset: 0x00038BDC
		public void OnLoginComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("user_id"))
			{
				this.isLoggedIn = true;
				this.userId = (string)dictionary["user_id"];
				this.accessToken = (string)dictionary["access_token"];
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)dictionary["expiration_timestamp"]));
			}
			if (dictionary.ContainsKey("key_hash"))
			{
				this.keyHash = (string)dictionary["key_hash"];
			}
			base.OnAuthResponse(new FBResult(message, null));
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0003AA8C File Offset: 0x00038C8C
		public void OnAccessTokenRefresh(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("access_token"))
			{
				this.accessToken = (string)dictionary["access_token"];
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)dictionary["expiration_timestamp"]));
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0003AAEC File Offset: 0x00038CEC
		public override void Logout()
		{
			this.CallFB("Logout", string.Empty);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0003AB00 File Offset: 0x00038D00
		public void OnLogoutComplete(string message)
		{
			this.isLoggedIn = false;
			this.userId = string.Empty;
			this.accessToken = string.Empty;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0003AB20 File Offset: 0x00038D20
		public override void AppRequest(string message, OGActionType actionType, string objectId, string[] to = null, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
		{
			if (string.IsNullOrEmpty(message))
			{
				throw new ArgumentNullException("message", "message cannot be null or empty!");
			}
			if (actionType != null && string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("objectId", "You cannot provide an actionType without an objectId");
			}
			if (actionType == null && !string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("actionType", "You cannot provide an objectId without an actionType");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["message"] = message;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			if (actionType != null && !string.IsNullOrEmpty(objectId))
			{
				dictionary["action_type"] = actionType.ToString();
				dictionary["object_id"] = objectId;
			}
			if (to != null)
			{
				dictionary["to"] = string.Join(",", to);
			}
			if (!string.IsNullOrEmpty(filters))
			{
				dictionary["filters"] = filters;
			}
			if (maxRecipients != null)
			{
				dictionary["max_recipients"] = maxRecipients.Value;
			}
			if (!string.IsNullOrEmpty(data))
			{
				dictionary["data"] = data;
			}
			if (!string.IsNullOrEmpty(title))
			{
				dictionary["title"] = title;
			}
			this.CallFB("AppRequest", Json.Serialize(dictionary));
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0003AC84 File Offset: 0x00038E84
		public void OnAppRequestsComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string text = (string)dictionary["callback_id"];
				dictionary.Remove("callback_id");
				if (dictionary.Count > 0)
				{
					List<string> list = new List<string>(dictionary.Count - 1);
					foreach (string text2 in dictionary.Keys)
					{
						if (!text2.StartsWith("to"))
						{
							dictionary2[text2] = dictionary[text2];
						}
						else
						{
							list.Add((string)dictionary[text2]);
						}
					}
					dictionary2.Add("to", list);
					dictionary.Clear();
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), null));
				}
				else
				{
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), "Malformed request response.  Please file a bug with facebook here: https://developers.facebook.com/bugs/create"));
				}
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0003ADBC File Offset: 0x00038FBC
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			if (!string.IsNullOrEmpty(toId))
			{
				dictionary.Add("to", toId);
			}
			if (!string.IsNullOrEmpty(link))
			{
				dictionary.Add("link", link);
			}
			if (!string.IsNullOrEmpty(linkName))
			{
				dictionary.Add("name", linkName);
			}
			if (!string.IsNullOrEmpty(linkCaption))
			{
				dictionary.Add("caption", linkCaption);
			}
			if (!string.IsNullOrEmpty(linkDescription))
			{
				dictionary.Add("description", linkDescription);
			}
			if (!string.IsNullOrEmpty(picture))
			{
				dictionary.Add("picture", picture);
			}
			if (!string.IsNullOrEmpty(mediaSource))
			{
				dictionary.Add("source", mediaSource);
			}
			if (!string.IsNullOrEmpty(actionName) && !string.IsNullOrEmpty(actionLink))
			{
				dictionary.Add("actions", new Dictionary<string, object>[]
				{
					new Dictionary<string, object>
					{
						{ "name", actionName },
						{ "link", actionLink }
					}
				});
			}
			if (!string.IsNullOrEmpty(reference))
			{
				dictionary.Add("ref", reference);
			}
			if (properties != null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				foreach (KeyValuePair<string, string[]> keyValuePair in properties)
				{
					if (keyValuePair.Value.Length >= 1)
					{
						if (keyValuePair.Value.Length == 1)
						{
							dictionary2.Add(keyValuePair.Key, keyValuePair.Value[0]);
						}
						else
						{
							Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
							dictionary3.Add("text", keyValuePair.Value[0]);
							dictionary3.Add("href", keyValuePair.Value[1]);
							dictionary2.Add(keyValuePair.Key, dictionary3);
						}
					}
				}
				dictionary.Add("properties", dictionary2);
			}
			this.CallFB("FeedRequest", Json.Serialize(dictionary));
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0003AFF0 File Offset: 0x000391F0
		public void OnFeedRequestComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string text = (string)dictionary["callback_id"];
				dictionary.Remove("callback_id");
				if (dictionary.Count > 0)
				{
					foreach (string text2 in dictionary.Keys)
					{
						dictionary2[text2] = dictionary[text2];
					}
					dictionary.Clear();
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), null));
				}
				else
				{
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), "Malformed request response.  Please file a bug with facebook here: https://developers.facebook.com/bugs/create"));
				}
			}
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0003B0E0 File Offset: 0x000392E0
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook Pay Dialog on Android");
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0003B0EC File Offset: 0x000392EC
		public override void GetDeepLink(FacebookDelegate callback)
		{
			if (callback != null)
			{
				this.deepLinkDelegate = callback;
				this.CallFB("GetDeepLink", string.Empty);
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0003B10C File Offset: 0x0003930C
		public void OnGetDeepLinkComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (this.deepLinkDelegate != null)
			{
				object empty = string.Empty;
				dictionary.TryGetValue("deep_link", out empty);
				this.deepLinkDelegate(new FBResult(empty.ToString(), null));
			}
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0003B15C File Offset: 0x0003935C
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["logEvent"] = logEvent;
			if (valueToSum != null)
			{
				dictionary["valueToSum"] = valueToSum.Value;
			}
			if (parameters != null)
			{
				dictionary["parameters"] = this.ToStringDict(parameters);
			}
			this.CallFB("AppEvents", Json.Serialize(dictionary));
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0003B1C8 File Offset: 0x000393C8
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["logPurchase"] = logPurchase;
			dictionary["currency"] = (string.IsNullOrEmpty(currency) ? "USD" : currency);
			if (parameters != null)
			{
				dictionary["parameters"] = this.ToStringDict(parameters);
			}
			this.CallFB("AppEvents", Json.Serialize(dictionary));
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0003B238 File Offset: 0x00039438
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
			dictionary["app_id"] = appId;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			this.CallFB("PublishInstall", Json.Serialize(dictionary));
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0003B284 File Offset: 0x00039484
		public void OnPublishInstallComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				base.OnFacebookResponse((string)dictionary["callback_id"], new FBResult(string.Empty, null));
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0003B2D0 File Offset: 0x000394D0
		private Dictionary<string, string> ToStringDict(Dictionary<string, object> dict)
		{
			if (dict == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, object> keyValuePair in dict)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value.ToString();
			}
			return dictionary;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0003B354 File Offset: 0x00039554
		private DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x040007C8 RID: 1992
		public const int BrowserDialogMode = 0;

		// Token: 0x040007C9 RID: 1993
		private const string AndroidJavaFacebookClass = "com.facebook.unity.FB";

		// Token: 0x040007CA RID: 1994
		private const string CallbackIdKey = "callback_id";

		// Token: 0x040007CB RID: 1995
		private string keyHash;

		// Token: 0x040007CC RID: 1996
		private FacebookDelegate deepLinkDelegate;

		// Token: 0x040007CD RID: 1997
		private AndroidJavaClass fbJava;

		// Token: 0x040007CE RID: 1998
		private InitDelegate onInitComplete;
	}
}
