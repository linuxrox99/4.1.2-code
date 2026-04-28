using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook
{
	// Token: 0x020001D6 RID: 470
	internal class IOSFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x06000E93 RID: 3731 RVA: 0x0003C3C0 File Offset: 0x0003A5C0
		private void iosInit(bool cookie, bool logging, bool status, bool frictionlessRequests, string urlSuffix)
		{
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0003C3C4 File Offset: 0x0003A5C4
		private void iosLogin(string scope)
		{
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0003C3C8 File Offset: 0x0003A5C8
		private void iosLogout()
		{
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x0003C3CC File Offset: 0x0003A5CC
		private void iosSetShareDialogMode(int mode)
		{
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0003C3D0 File Offset: 0x0003A5D0
		private void iosFeedRequest(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource, string actionName, string actionLink, string reference)
		{
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0003C3D4 File Offset: 0x0003A5D4
		private void iosAppRequest(int requestId, string message, string actionType, string objectId, string[] to = null, int toLength = 0, string filters = "", string[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "")
		{
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0003C3D8 File Offset: 0x0003A5D8
		private void iosFBSettingsPublishInstall(int requestId, string appId)
		{
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0003C3DC File Offset: 0x0003A5DC
		private void iosFBAppEventsLogEvent(string logEvent, double valueToSum, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x0003C3E0 File Offset: 0x0003A5E0
		private void iosFBAppEventsLogPurchase(double logPurchase, string currency, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0003C3E4 File Offset: 0x0003A5E4
		private void iosFBAppEventsSetLimitEventUsage(bool limitEventUsage)
		{
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0003C3E8 File Offset: 0x0003A5E8
		private void iosGetDeepLink()
		{
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x0003C3EC File Offset: 0x0003A5EC
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x0003C3F4 File Offset: 0x0003A5F4
		public override int DialogMode
		{
			get
			{
				return this.dialogMode;
			}
			set
			{
				this.dialogMode = value;
				this.iosSetShareDialogMode(this.dialogMode);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0003C40C File Offset: 0x0003A60C
		// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x0003C414 File Offset: 0x0003A614
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.iosFBAppEventsSetLimitEventUsage(value);
			}
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0003C424 File Offset: 0x0003A624
		protected override void OnAwake()
		{
			this.accessToken = "NOT_USED_ON_IOS_FACEBOOK";
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0003C434 File Offset: 0x0003A634
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			this.iosInit(cookie, logging, status, frictionlessRequests, FBSettings.IosURLSuffix);
			this.externalInitDelegate = onInitComplete;
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0003C450 File Offset: 0x0003A650
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			base.AddAuthDelegate(callback);
			this.iosLogin(scope);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0003C460 File Offset: 0x0003A660
		public override void Logout()
		{
			this.iosLogout();
			this.isLoggedIn = false;
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0003C470 File Offset: 0x0003A670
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
			this.iosAppRequest(Convert.ToInt32(base.AddFacebookDelegate(callback)), message, (actionType == null) ? null : actionType.ToString(), objectId, to, (to == null) ? 0 : to.Length, filters, excludeIds, (excludeIds == null) ? 0 : excludeIds.Length, maxRecipients != null, (maxRecipients == null) ? 0 : maxRecipients.Value, data, title);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0003C550 File Offset: 0x0003A750
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			this.iosFeedRequest(Convert.ToInt32(base.AddFacebookDelegate(callback)), toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0003C584 File Offset: 0x0003A784
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook Pay Dialog on iOS");
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x0003C590 File Offset: 0x0003A790
		public override void GetDeepLink(FacebookDelegate callback)
		{
			if (callback == null)
			{
				return;
			}
			this.deepLinkDelegate = callback;
			this.iosGetDeepLink();
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0003C5A8 File Offset: 0x0003A7A8
		public void OnGetDeepLinkComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (this.deepLinkDelegate == null)
			{
				return;
			}
			object empty = string.Empty;
			dictionary.TryGetValue("deep_link", out empty);
			this.deepLinkDelegate(new FBResult(empty.ToString(), null));
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			IOSFacebook.NativeDict nativeDict = this.MarshallDict(parameters);
			if (valueToSum != null)
			{
				this.iosFBAppEventsLogEvent(logEvent, (double)valueToSum.Value, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
			}
			else
			{
				this.iosFBAppEventsLogEvent(logEvent, 0.0, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0003C664 File Offset: 0x0003A864
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			IOSFacebook.NativeDict nativeDict = this.MarshallDict(parameters);
			if (string.IsNullOrEmpty(currency))
			{
				currency = "USD";
			}
			this.iosFBAppEventsLogPurchase((double)logPurchase, currency, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x0003C6A8 File Offset: 0x0003A8A8
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
			this.iosFBSettingsPublishInstall(Convert.ToInt32(base.AddFacebookDelegate(callback)), appId);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0003C6C0 File Offset: 0x0003A8C0
		private IOSFacebook.NativeDict MarshallDict(Dictionary<string, object> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.keys = new string[dict.Count];
				nativeDict.vals = new string[dict.Count];
				nativeDict.numEntries = 0;
				foreach (KeyValuePair<string, object> keyValuePair in dict)
				{
					nativeDict.keys[nativeDict.numEntries] = keyValuePair.Key;
					nativeDict.vals[nativeDict.numEntries] = keyValuePair.Value.ToString();
					nativeDict.numEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0003C798 File Offset: 0x0003A998
		private IOSFacebook.NativeDict MarshallDict(Dictionary<string, string> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.keys = new string[dict.Count];
				nativeDict.vals = new string[dict.Count];
				nativeDict.numEntries = 0;
				foreach (KeyValuePair<string, string> keyValuePair in dict)
				{
					nativeDict.keys[nativeDict.numEntries] = keyValuePair.Key;
					nativeDict.vals[nativeDict.numEntries] = keyValuePair.Value;
					nativeDict.numEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x0003C86C File Offset: 0x0003AA6C
		private void OnInitComplete(string msg)
		{
			if (!string.IsNullOrEmpty(msg))
			{
				this.OnLogin(msg);
			}
			this.externalInitDelegate();
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0003C88C File Offset: 0x0003AA8C
		public void OnLogin(string msg)
		{
			if (string.IsNullOrEmpty(msg))
			{
				base.OnAuthResponse(new FBResult("{\"cancelled\":true}", null));
				return;
			}
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(msg);
			if (dictionary.ContainsKey("user_id"))
			{
				this.isLoggedIn = true;
			}
			this.ParseLoginDict(dictionary);
			base.OnAuthResponse(new FBResult(msg, null));
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0003C8F0 File Offset: 0x0003AAF0
		public void ParseLoginDict(Dictionary<string, object> parameters)
		{
			if (parameters.ContainsKey("user_id"))
			{
				this.userId = (string)parameters["user_id"];
			}
			if (parameters.ContainsKey("access_token"))
			{
				this.accessToken = (string)parameters["access_token"];
			}
			if (parameters.ContainsKey("expiration_timestamp"))
			{
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)parameters["expiration_timestamp"]));
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0003C97C File Offset: 0x0003AB7C
		public void OnAccessTokenRefresh(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			this.ParseLoginDict(dictionary);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0003C99C File Offset: 0x0003AB9C
		private DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0003C9C4 File Offset: 0x0003ABC4
		public void OnLogout(string msg)
		{
			this.isLoggedIn = false;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0003C9D0 File Offset: 0x0003ABD0
		public void OnRequestComplete(string msg)
		{
			int num = msg.IndexOf(":");
			if (num <= 0)
			{
				FbDebug.Error("Malformed callback from ios.  I expected the form id:message but couldn't find either the ':' character or the id.");
				FbDebug.Error("Here's the message that errored: " + msg);
				return;
			}
			string text = msg.Substring(0, num);
			string text2 = msg.Substring(num + 1);
			FbDebug.Info("id:" + text + " msg:" + text2);
			base.OnFacebookResponse(text, new FBResult(text2, null));
		}

		// Token: 0x040007F5 RID: 2037
		private const string CancelledResponse = "{\"cancelled\":true}";

		// Token: 0x040007F6 RID: 2038
		private int dialogMode = 1;

		// Token: 0x040007F7 RID: 2039
		private InitDelegate externalInitDelegate;

		// Token: 0x040007F8 RID: 2040
		private FacebookDelegate deepLinkDelegate;

		// Token: 0x020001D7 RID: 471
		private class NativeDict
		{
			// Token: 0x06000EB7 RID: 3767 RVA: 0x0003CA44 File Offset: 0x0003AC44
			public NativeDict()
			{
				this.numEntries = 0;
				this.keys = null;
				this.vals = null;
			}

			// Token: 0x040007F9 RID: 2041
			public int numEntries;

			// Token: 0x040007FA RID: 2042
			public string[] keys;

			// Token: 0x040007FB RID: 2043
			public string[] vals;
		}

		// Token: 0x020001D8 RID: 472
		public enum FBInsightsFlushBehavior
		{
			// Token: 0x040007FD RID: 2045
			FBInsightsFlushBehaviorAuto,
			// Token: 0x040007FE RID: 2046
			FBInsightsFlushBehaviorExplicitOnly
		}
	}
}
