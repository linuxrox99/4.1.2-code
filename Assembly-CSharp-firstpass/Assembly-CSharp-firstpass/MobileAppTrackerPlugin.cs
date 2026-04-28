using System;
using EB;
using UnityEngine;

// Token: 0x02000217 RID: 535
public class MobileAppTrackerPlugin : MonoBehaviour
{
	// Token: 0x060010B2 RID: 4274 RVA: 0x000459E4 File Offset: 0x00043BE4
	private void Start()
	{
		if (!MobileAppTrackerPlugin._initialized && !string.IsNullOrEmpty(this.AdvertiserId) && !string.IsNullOrEmpty(this.AppKey))
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				global::EB.Debug.LogError("No com.unity3d.player.UnityPlayer", new object[0]);
				return;
			}
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static == null)
			{
				global::EB.Debug.LogError("No playerActivityContext", new object[0]);
				return;
			}
			MobileAppTrackerPlugin._mobileAppTracker = new AndroidJavaObject("com.mobileapptracker.MobileAppTracker", new object[]
			{
				@static,
				this.AdvertiserId.Trim(),
				this.AppKey.Trim()
			});
			if (MobileAppTrackerPlugin._mobileAppTracker == null)
			{
				global::EB.Debug.LogError("Couldn't create MobileAppTrackerPlugin", new object[0]);
				return;
			}
			MobileAppTrackerPlugin._mobileAppTracker.Call("setDebugMode", new object[] { true });
			MobileAppTrackerPlugin._mobileAppTracker.Call<int>("trackInstall", new object[0]);
			MobileAppTrackerPlugin._initialized = true;
			global::EB.Debug.LogError("MobileAppTrackerPlugin initialized", new object[0]);
		}
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x00045AFC File Offset: 0x00043CFC
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x00045B0C File Offset: 0x00043D0C
	public static void Track(string action)
	{
		if (MobileAppTrackerPlugin._initialized)
		{
			MobileAppTrackerPlugin._mobileAppTracker.Call("trackAction", new object[] { action });
		}
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x00045B34 File Offset: 0x00043D34
	public static void SetUserId(string uid)
	{
		if (MobileAppTrackerPlugin._initialized)
		{
			MobileAppTrackerPlugin._mobileAppTracker.Call("setUserId", new object[] { uid });
		}
	}

	// Token: 0x040008CF RID: 2255
	public string AdvertiserId = string.Empty;

	// Token: 0x040008D0 RID: 2256
	public string AppKey = string.Empty;

	// Token: 0x040008D1 RID: 2257
	public string BundleId = string.Empty;

	// Token: 0x040008D2 RID: 2258
	private static bool _initialized;

	// Token: 0x040008D3 RID: 2259
	private static AndroidJavaObject _mobileAppTracker;
}
