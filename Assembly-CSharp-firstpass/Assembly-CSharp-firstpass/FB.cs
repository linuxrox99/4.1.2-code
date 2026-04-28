using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Facebook;
using UnityEngine;

// Token: 0x020001C9 RID: 457
public sealed class FB : ScriptableObject
{
	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0003BAEC File Offset: 0x00039CEC
	private static IFacebook FacebookImpl
	{
		get
		{
			if (FB.facebook == null)
			{
				throw new NullReferenceException("Facebook object is not yet loaded.  Did you call FB.Init()?");
			}
			return FB.facebook;
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0003BB08 File Offset: 0x00039D08
	public static string AppId
	{
		get
		{
			return FB.appId;
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06000E3F RID: 3647 RVA: 0x0003BB10 File Offset: 0x00039D10
	public static string UserId
	{
		get
		{
			return (FB.facebook == null) ? string.Empty : FB.facebook.UserId;
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0003BB30 File Offset: 0x00039D30
	public static string AccessToken
	{
		get
		{
			return (FB.facebook == null) ? string.Empty : FB.facebook.AccessToken;
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0003BB50 File Offset: 0x00039D50
	public static DateTime AccessTokenExpiresAt
	{
		get
		{
			return (FB.facebook == null) ? DateTime.MinValue : FB.facebook.AccessTokenExpiresAt;
		}
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0003BB70 File Offset: 0x00039D70
	public static bool IsLoggedIn
	{
		get
		{
			return FB.facebook != null && FB.facebook.IsLoggedIn;
		}
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0003BB8C File Offset: 0x00039D8C
	public static void Init(InitDelegate onInitComplete, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
		FB.Init(onInitComplete, FBSettings.AppId, FBSettings.Cookie, FBSettings.Logging, FBSettings.Status, FBSettings.Xfbml, FBSettings.FrictionlessRequests, onHideUnity, authResponse);
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0003BBC0 File Offset: 0x00039DC0
	public static void Init(InitDelegate onInitComplete, string appId, bool cookie = true, bool logging = true, bool status = true, bool xfbml = false, bool frictionlessRequests = true, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
		FB.appId = appId;
		FB.cookie = cookie;
		FB.logging = logging;
		FB.status = status;
		FB.xfbml = xfbml;
		FB.frictionlessRequests = frictionlessRequests;
		FB.authResponse = authResponse;
		FB.OnInitComplete = onInitComplete;
		FB.OnHideUnity = onHideUnity;
		if (!FB.isInitCalled)
		{
			FBBuildVersionAttribute versionAttributeOfType = FBBuildVersionAttribute.GetVersionAttributeOfType(typeof(IFacebook));
			if (versionAttributeOfType == null)
			{
				FbDebug.Warn("Cannot find Facebook SDK Version");
			}
			else
			{
				FbDebug.Info(string.Format("Using SDK {0}, Build {1}", versionAttributeOfType.SdkVersion, versionAttributeOfType.BuildVersion));
			}
			FBComponentFactory.GetComponent<AndroidFacebookLoader>(IfNotExist.AddNew);
			FB.isInitCalled = true;
			return;
		}
		FbDebug.Warn("FB.Init() has already been called.  You only need to call this once and only once.");
		if (FB.FacebookImpl != null)
		{
			FB.OnDllLoaded();
		}
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0003BC7C File Offset: 0x00039E7C
	private static void OnDllLoaded()
	{
		FBBuildVersionAttribute versionAttributeOfType = FBBuildVersionAttribute.GetVersionAttributeOfType(FB.FacebookImpl.GetType());
		if (versionAttributeOfType != null)
		{
			FbDebug.Log(string.Format("Finished loading Facebook dll. Version {0} Build {1}", versionAttributeOfType.SdkVersion, versionAttributeOfType.BuildVersion));
		}
		FB.FacebookImpl.Init(FB.OnInitComplete, FB.appId, FB.cookie, FB.logging, FB.status, FB.xfbml, FBSettings.ChannelUrl, FB.authResponse, FB.frictionlessRequests, FB.OnHideUnity);
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0003BCF8 File Offset: 0x00039EF8
	public static void Login(string scope = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.Login(scope, callback);
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0003BD08 File Offset: 0x00039F08
	public static void Logout()
	{
		FB.FacebookImpl.Logout();
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0003BD14 File Offset: 0x00039F14
	public static void AppRequest(string message, OGActionType actionType, string objectId, string[] to, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, actionType, objectId, to, null, null, null, data, title, callback);
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0003BD40 File Offset: 0x00039F40
	public static void AppRequest(string message, OGActionType actionType, string objectId, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, actionType, objectId, null, filters, excludeIds, maxRecipients, data, title, callback);
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0003BD68 File Offset: 0x00039F68
	public static void AppRequest(string message, string[] to = null, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, null, null, to, filters, excludeIds, maxRecipients, data, title, callback);
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x0003BD90 File Offset: 0x00039F90
	public static void Feed(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
	{
		FB.FacebookImpl.FeedRequest(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference, properties, callback);
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0003BDBC File Offset: 0x00039FBC
	public static void API(string query, HttpMethod method, FacebookDelegate callback = null, Dictionary<string, string> formData = null)
	{
		FB.FacebookImpl.API(query, method, formData, callback);
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x0003BDCC File Offset: 0x00039FCC
	public static void API(string query, HttpMethod method, FacebookDelegate callback, WWWForm formData)
	{
		FB.FacebookImpl.API(query, method, formData, callback);
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0003BDDC File Offset: 0x00039FDC
	public static void PublishInstall(FacebookDelegate callback = null)
	{
		FB.FacebookImpl.PublishInstall(FB.AppId, callback);
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0003BDF0 File Offset: 0x00039FF0
	public static void GetDeepLink(FacebookDelegate callback)
	{
		FB.FacebookImpl.GetDeepLink(callback);
	}

	// Token: 0x040007D7 RID: 2007
	public static InitDelegate OnInitComplete;

	// Token: 0x040007D8 RID: 2008
	public static HideUnityDelegate OnHideUnity;

	// Token: 0x040007D9 RID: 2009
	private static IFacebook facebook;

	// Token: 0x040007DA RID: 2010
	private static string authResponse;

	// Token: 0x040007DB RID: 2011
	private static bool isInitCalled;

	// Token: 0x040007DC RID: 2012
	private static string appId;

	// Token: 0x040007DD RID: 2013
	private static bool cookie;

	// Token: 0x040007DE RID: 2014
	private static bool logging;

	// Token: 0x040007DF RID: 2015
	private static bool status;

	// Token: 0x040007E0 RID: 2016
	private static bool xfbml;

	// Token: 0x040007E1 RID: 2017
	private static bool frictionlessRequests;

	// Token: 0x020001CA RID: 458
	public sealed class AppEvents
	{
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0003BE08 File Offset: 0x0003A008
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0003BE24 File Offset: 0x0003A024
		public static bool LimitEventUsage
		{
			get
			{
				return FB.facebook != null && FB.facebook.LimitEventUsage;
			}
			set
			{
				FB.facebook.LimitEventUsage = value;
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0003BE34 File Offset: 0x0003A034
		public static void LogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogEvent(logEvent, valueToSum, parameters);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0003BE44 File Offset: 0x0003A044
		public static void LogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogPurchase(logPurchase, currency, parameters);
		}
	}

	// Token: 0x020001CB RID: 459
	public sealed class Canvas
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x0003BE5C File Offset: 0x0003A05C
		public static void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			FB.FacebookImpl.Pay(product, action, quantity, quantityMin, quantityMax, requestId, pricepointId, testCurrency, callback);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0003BE84 File Offset: 0x0003A084
		public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate = 0, params FBScreen.Layout[] layoutParams)
		{
			FBScreen.SetResolution(width, height, fullscreen, preferredRefreshRate, layoutParams);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0003BE94 File Offset: 0x0003A094
		public static void SetAspectRatio(int width, int height, params FBScreen.Layout[] layoutParams)
		{
			FBScreen.SetAspectRatio(width, height, layoutParams);
		}
	}

	// Token: 0x020001CC RID: 460
	public sealed class Android
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0003BEA8 File Offset: 0x0003A0A8
		public static string KeyHash
		{
			get
			{
				AndroidFacebook androidFacebook = FB.facebook as AndroidFacebook;
				return (!(androidFacebook != null)) ? string.Empty : androidFacebook.KeyHash;
			}
		}
	}

	// Token: 0x020001CD RID: 461
	public abstract class RemoteFacebookLoader : MonoBehaviour
	{
		// Token: 0x06000E5D RID: 3677 RVA: 0x0003BEE8 File Offset: 0x0003A0E8
		public static IEnumerator LoadFacebookClass(string className, FB.RemoteFacebookLoader.LoadedDllCallback callback)
		{
			string url = string.Format(IntegratedPluginCanvasLocation.DllUrl, className);
			WWW www = new WWW(url);
			FbDebug.Log("loading dll: " + url);
			yield return www;
			if (www.error != null)
			{
				FbDebug.Error(www.error);
				if (FB.RemoteFacebookLoader.retryLoadCount < 3)
				{
					FB.RemoteFacebookLoader.retryLoadCount++;
				}
				www.Dispose();
				yield break;
			}
			Assembly assembly = Security.LoadAndVerifyAssembly(www.bytes);
			if (assembly == null)
			{
				FbDebug.Error("Could not securely load assembly from " + url);
				www.Dispose();
				yield break;
			}
			Type facebookClass = assembly.GetType("Facebook." + className);
			if (facebookClass == null)
			{
				FbDebug.Error(className + " not found in assembly!");
				www.Dispose();
				yield break;
			}
			IFacebook fb = typeof(FBComponentFactory).GetMethod("GetComponent").MakeGenericMethod(new Type[] { facebookClass }).Invoke(null, new object[] { IfNotExist.AddNew }) as IFacebook;
			if (fb == null)
			{
				FbDebug.Error(className + " couldn't be created.");
				www.Dispose();
				yield break;
			}
			callback(fb);
			www.Dispose();
			yield break;
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000E5E RID: 3678
		protected abstract string className { get; }

		// Token: 0x06000E5F RID: 3679 RVA: 0x0003BF18 File Offset: 0x0003A118
		private IEnumerator Start()
		{
			IEnumerator loader = FB.RemoteFacebookLoader.LoadFacebookClass(this.className, new FB.RemoteFacebookLoader.LoadedDllCallback(this.OnDllLoaded));
			while (loader.MoveNext())
			{
				object obj = loader.Current;
				yield return obj;
			}
			global::UnityEngine.Object.Destroy(this);
			yield break;
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0003BF34 File Offset: 0x0003A134
		private void OnDllLoaded(IFacebook fb)
		{
			FB.facebook = fb;
			FB.OnDllLoaded();
		}

		// Token: 0x040007E2 RID: 2018
		private const string facebookNamespace = "Facebook.";

		// Token: 0x040007E3 RID: 2019
		private const int maxRetryLoadCount = 3;

		// Token: 0x040007E4 RID: 2020
		private static int retryLoadCount;

		// Token: 0x02000338 RID: 824
		// (Invoke) Token: 0x060017F6 RID: 6134
		public delegate void LoadedDllCallback(IFacebook fb);
	}

	// Token: 0x020001CE RID: 462
	public abstract class CompiledFacebookLoader : MonoBehaviour
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000E62 RID: 3682
		protected abstract IFacebook fb { get; }

		// Token: 0x06000E63 RID: 3683 RVA: 0x0003BF4C File Offset: 0x0003A14C
		private void Start()
		{
			FB.facebook = this.fb;
			FB.OnDllLoaded();
			global::UnityEngine.Object.Destroy(this);
		}
	}
}
