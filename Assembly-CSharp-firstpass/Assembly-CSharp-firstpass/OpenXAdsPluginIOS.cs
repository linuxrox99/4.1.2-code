using System;
using System.Runtime.InteropServices;

// Token: 0x020002C3 RID: 707
public class OpenXAdsPluginIOS
{
	// Token: 0x06001542 RID: 5442
	[DllImport("__Internal")]
	private static extern void OXMCreateBanner(string domain, string adUnit, uint location);

	// Token: 0x06001543 RID: 5443
	[DllImport("__Internal")]
	private static extern void OXMCreateBannerAdvanced(string domain, string adUnit, uint location, float interval, bool toRefresh);

	// Token: 0x06001544 RID: 5444
	[DllImport("__Internal")]
	private static extern void OXMShowBanner();

	// Token: 0x06001545 RID: 5445
	[DllImport("__Internal")]
	private static extern void OXMHideBanner();

	// Token: 0x06001546 RID: 5446
	[DllImport("__Internal")]
	private static extern void OXMCreateInterstitial(string domain, string adUnit);

	// Token: 0x06001547 RID: 5447
	[DllImport("__Internal")]
	private static extern void OXMShowInterstitial();

	// Token: 0x06001548 RID: 5448
	[DllImport("__Internal")]
	private static extern void OXMSetCallbackHandlerName(string name);

	// Token: 0x06001549 RID: 5449
	[DllImport("__Internal")]
	private static extern void OXMAddInterstitialCustomParameter(string key, string value);

	// Token: 0x0600154A RID: 5450
	[DllImport("__Internal")]
	private static extern void OXMAddBannerCustomParameter(string key, string value);

	// Token: 0x0600154B RID: 5451 RVA: 0x000639C4 File Offset: 0x00061BC4
	public static void CreateBanner(string domain, string adUnit, uint location, float interval = -1f, bool autoRefresh = true)
	{
		OpenXAdsPluginIOS.OXMCreateBannerAdvanced(domain, adUnit, location, interval, autoRefresh);
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x000639D4 File Offset: 0x00061BD4
	public static void ShowBanner()
	{
		OpenXAdsPluginIOS.OXMShowBanner();
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x000639DC File Offset: 0x00061BDC
	public static void HideBanner()
	{
		OpenXAdsPluginIOS.OXMHideBanner();
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x000639E4 File Offset: 0x00061BE4
	public static void SetCallbackHandlerName(string name)
	{
		OpenXAdsPluginIOS.OXMSetCallbackHandlerName(name);
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x000639EC File Offset: 0x00061BEC
	public static void CreateInterstitial(string domain, string adUnit)
	{
		OpenXAdsPluginIOS.OXMCreateInterstitial(domain, adUnit);
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x000639F8 File Offset: 0x00061BF8
	public static void ShowInterstitial()
	{
		OpenXAdsPluginIOS.OXMShowInterstitial();
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x00063A00 File Offset: 0x00061C00
	public static void AddInterstitialCustomParameter(string key, string value)
	{
		OpenXAdsPluginIOS.OXMAddInterstitialCustomParameter(key, value);
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x00063A0C File Offset: 0x00061C0C
	public static void AddBannerCustomParameter(string key, string value)
	{
		OpenXAdsPluginIOS.OXMAddBannerCustomParameter(key, value);
	}
}
