using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook
{
	// Token: 0x020001C6 RID: 454
	internal class EditorFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0003B3A4 File Offset: 0x000395A4
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x0003B3A8 File Offset: 0x000395A8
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

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0003B3AC File Offset: 0x000395AC
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x0003B3B4 File Offset: 0x000395B4
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0003B3C0 File Offset: 0x000395C0
		protected override void OnAwake()
		{
			base.StartCoroutine(FB.RemoteFacebookLoader.LoadFacebookClass("CanvasFacebook", new FB.RemoteFacebookLoader.LoadedDllCallback(this.OnDllLoaded)));
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0003B3E0 File Offset: 0x000395E0
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			base.StartCoroutine(this.OnInit(onInitComplete, appId, cookie, logging, status, xfbml, channelUrl, authResponse, frictionlessRequests, hideUnityDelegate));
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0003B40C File Offset: 0x0003960C
		private IEnumerator OnInit(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			while (this.fb == null)
			{
				yield return null;
			}
			this.fb.Init(onInitComplete, appId, cookie, logging, status, xfbml, channelUrl, authResponse, frictionlessRequests, hideUnityDelegate);
			if (onInitComplete != null)
			{
				onInitComplete();
			}
			yield break;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0003B4C4 File Offset: 0x000396C4
		private void OnDllLoaded(IFacebook fb)
		{
			this.fb = (AbstractFacebook)fb;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0003B4D4 File Offset: 0x000396D4
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			base.AddAuthDelegate(callback);
			FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0003B4E4 File Offset: 0x000396E4
		public override void Logout()
		{
			this.isLoggedIn = false;
			this.userId = string.Empty;
			this.accessToken = string.Empty;
			this.fb.UserId = string.Empty;
			this.fb.AccessToken = string.Empty;
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0003B524 File Offset: 0x00039724
		public override void AppRequest(string message, OGActionType actionType, string objectId, string[] to = null, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
		{
			this.fb.AppRequest(message, actionType, objectId, to, filters, excludeIds, maxRecipients, data, title, callback);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0003B550 File Offset: 0x00039750
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			this.fb.FeedRequest(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference, properties, callback);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0003B580 File Offset: 0x00039780
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			FbDebug.Info("Pay method only works with Facebook Canvas.  Does nothing in the Unity Editor, iOS or Android");
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0003B58C File Offset: 0x0003978C
		public override void GetAuthResponse(FacebookDelegate callback = null)
		{
			this.fb.GetAuthResponse(callback);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0003B59C File Offset: 0x0003979C
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0003B5A0 File Offset: 0x000397A0
		public override void GetDeepLink(FacebookDelegate callback)
		{
			FbDebug.Info("No Deep Linking in the Editor");
			if (callback != null)
			{
				callback(new FBResult("<platform dependent>", null));
			}
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0003B5C4 File Offset: 0x000397C4
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FbDebug.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0003B5D0 File Offset: 0x000397D0
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			FbDebug.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0003B5DC File Offset: 0x000397DC
		public void MockLoginCallback(FBResult result)
		{
			global::UnityEngine.Object.Destroy(FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew));
			if (result.Error != null)
			{
				this.BadAccessToken(result.Error);
				return;
			}
			try
			{
				List<object> list = (List<object>)Json.Deserialize(result.Text);
				List<string> list2 = new List<string>();
				foreach (object obj in list)
				{
					if (obj is Dictionary<string, object>)
					{
						Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
						if (dictionary.ContainsKey("body"))
						{
							list2.Add((string)dictionary["body"]);
						}
					}
				}
				Dictionary<string, object> dictionary2 = (Dictionary<string, object>)Json.Deserialize(list2[0]);
				Dictionary<string, object> dictionary3 = (Dictionary<string, object>)Json.Deserialize(list2[1]);
				if (FB.AppId != (string)dictionary3["id"])
				{
					this.BadAccessToken("Access token is not for current app id: " + FB.AppId);
				}
				else
				{
					this.userId = (string)dictionary2["id"];
					this.fb.UserId = this.userId;
					this.fb.AccessToken = this.accessToken;
					this.isLoggedIn = true;
					base.OnAuthResponse(new FBResult(string.Empty, null));
				}
			}
			catch (Exception ex)
			{
				this.BadAccessToken("Could not get data from access token: " + ex.Message);
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0003B7A4 File Offset: 0x000399A4
		public void MockCancelledLoginCallback()
		{
			base.OnAuthResponse(new FBResult(string.Empty, null));
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0003B7B8 File Offset: 0x000399B8
		private void BadAccessToken(string error)
		{
			FbDebug.Error(error);
			this.userId = string.Empty;
			this.fb.UserId = string.Empty;
			this.accessToken = string.Empty;
			this.fb.AccessToken = string.Empty;
			FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew);
		}

		// Token: 0x040007CF RID: 1999
		private AbstractFacebook fb;

		// Token: 0x040007D0 RID: 2000
		private FacebookDelegate loginCallback;
	}
}
