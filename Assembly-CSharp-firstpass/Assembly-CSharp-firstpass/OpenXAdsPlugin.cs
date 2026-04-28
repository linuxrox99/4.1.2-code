using System;
using EB;
using UnityEngine;

// Token: 0x020002C1 RID: 705
public class OpenXAdsPlugin : MonoBehaviour
{
	// Token: 0x0600151F RID: 5407 RVA: 0x00063620 File Offset: 0x00061820
	// Note: this type is marked as 'beforefieldinit'.
	static OpenXAdsPlugin()
	{
		OpenXAdsPlugin.AdLoaded = delegate
		{
		};
		OpenXAdsPlugin.AdFailedToLoad = delegate
		{
		};
		OpenXAdsPlugin.AdLeavingApplication = delegate
		{
		};
		OpenXAdsPlugin.AdEnteringFullscreen = delegate
		{
		};
		OpenXAdsPlugin.AdEnteredFullscreen = delegate
		{
		};
		OpenXAdsPlugin.AdLeftFullscreen = delegate
		{
		};
	}

	// Token: 0x14000028 RID: 40
	// (add) Token: 0x06001520 RID: 5408 RVA: 0x000636FC File Offset: 0x000618FC
	// (remove) Token: 0x06001521 RID: 5409 RVA: 0x00063714 File Offset: 0x00061914
	public static event global::System.Action AdLoaded;

	// Token: 0x14000029 RID: 41
	// (add) Token: 0x06001522 RID: 5410 RVA: 0x0006372C File Offset: 0x0006192C
	// (remove) Token: 0x06001523 RID: 5411 RVA: 0x00063744 File Offset: 0x00061944
	public static event global::System.Action AdFailedToLoad;

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x06001524 RID: 5412 RVA: 0x0006375C File Offset: 0x0006195C
	// (remove) Token: 0x06001525 RID: 5413 RVA: 0x00063774 File Offset: 0x00061974
	public static event global::System.Action AdLeavingApplication;

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x06001526 RID: 5414 RVA: 0x0006378C File Offset: 0x0006198C
	// (remove) Token: 0x06001527 RID: 5415 RVA: 0x000637A4 File Offset: 0x000619A4
	public static event global::System.Action AdEnteringFullscreen;

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x06001528 RID: 5416 RVA: 0x000637BC File Offset: 0x000619BC
	// (remove) Token: 0x06001529 RID: 5417 RVA: 0x000637D4 File Offset: 0x000619D4
	public static event global::System.Action AdEnteredFullscreen;

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x0600152A RID: 5418 RVA: 0x000637EC File Offset: 0x000619EC
	// (remove) Token: 0x0600152B RID: 5419 RVA: 0x00063804 File Offset: 0x00061A04
	public static event global::System.Action AdLeftFullscreen;

	// Token: 0x0600152C RID: 5420 RVA: 0x0006381C File Offset: 0x00061A1C
	private void Awake()
	{
		base.gameObject.name = base.GetType().ToString();
		OpenXAdsPlugin.SetCallbackHandlerName(base.gameObject.name);
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x00063858 File Offset: 0x00061A58
	public static void CreateBanner(string domain, string adUnit, OpenXAdsPlugin.BannerPosition position, float interval = -1f, bool autorefresh = true)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.CreateBanner(domain, adUnit, (uint)position, interval, autorefresh);
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x00063870 File Offset: 0x00061A70
	public static void ShowBanner()
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.ShowBanner();
		}
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x00063884 File Offset: 0x00061A84
	public static void HideBanner()
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.HideBanner();
		}
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x00063898 File Offset: 0x00061A98
	public static void CreateInterstitial(string domain, string adUnit)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.CreateInterstitial(domain, adUnit);
		}
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x000638AC File Offset: 0x00061AAC
	public static void ShowInterstitial()
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.ShowInterstitial();
		}
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x000638C0 File Offset: 0x00061AC0
	public static void SetCallbackHandlerName(string name)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.SetCallbackHandlerName(name);
		}
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x000638D4 File Offset: 0x00061AD4
	public static void AddInterstitialCustomParameter(string key, string value)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.AddInterstitialCustomParameter(key, value);
		}
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x000638E8 File Offset: 0x00061AE8
	public static void AddBannerCustomParameter(string key, string value)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.AddBannerCustomParameter(key, value);
		}
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x000638FC File Offset: 0x00061AFC
	public void AdDidLoad(string message)
	{
		global::EB.Debug.Log("AdDidLoad", new object[0]);
		OpenXAdsPlugin.AdLoaded();
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x00063918 File Offset: 0x00061B18
	public void AdDidFailToLoad(string message)
	{
		global::EB.Debug.Log("AdDidFailToLoad", new object[0]);
		OpenXAdsPlugin.AdFailedToLoad();
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x00063934 File Offset: 0x00061B34
	public void AdWillLeaveApplication(string message)
	{
		global::EB.Debug.Log("AdWillLeaveApplication", new object[0]);
		OpenXAdsPlugin.AdLeavingApplication();
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x00063950 File Offset: 0x00061B50
	public void AdWillEnterFullscreen(string message)
	{
		global::EB.Debug.Log("AdWillEnterFullscreen", new object[0]);
		OpenXAdsPlugin.AdEnteringFullscreen();
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0006396C File Offset: 0x00061B6C
	public void AdDidEnterFullscreen(string message)
	{
		global::EB.Debug.Log("AdDidEnterFullscreen", new object[0]);
		OpenXAdsPlugin.AdEnteredFullscreen();
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00063988 File Offset: 0x00061B88
	public void AdDidLeaveFullscreen(string message)
	{
		global::EB.Debug.Log("AdDidLeaveFullscreen", new object[0]);
		OpenXAdsPlugin.AdLeftFullscreen();
	}

	// Token: 0x020002C2 RID: 706
	public enum BannerPosition
	{
		// Token: 0x04000D36 RID: 3382
		Top,
		// Token: 0x04000D37 RID: 3383
		Bottom
	}
}
