using System;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class OXAndroid : MonoBehaviour
{
	// Token: 0x060014D7 RID: 5335 RVA: 0x00062E0C File Offset: 0x0006100C
	// Note: this type is marked as 'beforefieldinit'.
	static OXAndroid()
	{
		OXAndroid.onBannerAdDidLoad = delegate
		{
		};
		OXAndroid.onBannerAdFailedToLoad = delegate
		{
		};
		OXAndroid.onBannerActionWillBegin = delegate
		{
		};
		OXAndroid.onBannerActionDidBegin = delegate
		{
		};
		OXAndroid.onBannerActionDidFinish = delegate
		{
		};
		OXAndroid.onBannerActionDenied = delegate
		{
		};
		OXAndroid.onBannerAdClose = delegate
		{
		};
		OXAndroid.onInterstitialAdDidLoad = delegate
		{
		};
		OXAndroid.onInterstitialAdFailedToLoad = delegate
		{
		};
		OXAndroid.onInterstitialActionWillBegin = delegate
		{
		};
		OXAndroid.onInterstitialActionDidBegin = delegate
		{
		};
		OXAndroid.onInterstitialActionDidFinish = delegate
		{
		};
		OXAndroid.onInterstitialActionDenied = delegate
		{
		};
		OXAndroid.onInterstitialAdClose = delegate
		{
		};
	}

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x060014D8 RID: 5336 RVA: 0x0006301C File Offset: 0x0006121C
	// (remove) Token: 0x060014D9 RID: 5337 RVA: 0x00063034 File Offset: 0x00061234
	public static event Action onBannerAdDidLoad;

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x060014DA RID: 5338 RVA: 0x0006304C File Offset: 0x0006124C
	// (remove) Token: 0x060014DB RID: 5339 RVA: 0x00063064 File Offset: 0x00061264
	public static event Action onBannerAdFailedToLoad;

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x060014DC RID: 5340 RVA: 0x0006307C File Offset: 0x0006127C
	// (remove) Token: 0x060014DD RID: 5341 RVA: 0x00063094 File Offset: 0x00061294
	public static event Action onBannerActionWillBegin;

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x060014DE RID: 5342 RVA: 0x000630AC File Offset: 0x000612AC
	// (remove) Token: 0x060014DF RID: 5343 RVA: 0x000630C4 File Offset: 0x000612C4
	public static event Action onBannerActionDidBegin;

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x060014E0 RID: 5344 RVA: 0x000630DC File Offset: 0x000612DC
	// (remove) Token: 0x060014E1 RID: 5345 RVA: 0x000630F4 File Offset: 0x000612F4
	public static event Action onBannerActionDidFinish;

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x060014E2 RID: 5346 RVA: 0x0006310C File Offset: 0x0006130C
	// (remove) Token: 0x060014E3 RID: 5347 RVA: 0x00063124 File Offset: 0x00061324
	public static event Action onBannerActionDenied;

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x060014E4 RID: 5348 RVA: 0x0006313C File Offset: 0x0006133C
	// (remove) Token: 0x060014E5 RID: 5349 RVA: 0x00063154 File Offset: 0x00061354
	public static event Action onBannerAdClose;

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x060014E6 RID: 5350 RVA: 0x0006316C File Offset: 0x0006136C
	// (remove) Token: 0x060014E7 RID: 5351 RVA: 0x00063184 File Offset: 0x00061384
	public static event Action onInterstitialAdDidLoad;

	// Token: 0x14000022 RID: 34
	// (add) Token: 0x060014E8 RID: 5352 RVA: 0x0006319C File Offset: 0x0006139C
	// (remove) Token: 0x060014E9 RID: 5353 RVA: 0x000631B4 File Offset: 0x000613B4
	public static event Action onInterstitialAdFailedToLoad;

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x060014EA RID: 5354 RVA: 0x000631CC File Offset: 0x000613CC
	// (remove) Token: 0x060014EB RID: 5355 RVA: 0x000631E4 File Offset: 0x000613E4
	public static event Action onInterstitialActionWillBegin;

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x060014EC RID: 5356 RVA: 0x000631FC File Offset: 0x000613FC
	// (remove) Token: 0x060014ED RID: 5357 RVA: 0x00063214 File Offset: 0x00061414
	public static event Action onInterstitialActionDidBegin;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x060014EE RID: 5358 RVA: 0x0006322C File Offset: 0x0006142C
	// (remove) Token: 0x060014EF RID: 5359 RVA: 0x00063244 File Offset: 0x00061444
	public static event Action onInterstitialActionDidFinish;

	// Token: 0x14000026 RID: 38
	// (add) Token: 0x060014F0 RID: 5360 RVA: 0x0006325C File Offset: 0x0006145C
	// (remove) Token: 0x060014F1 RID: 5361 RVA: 0x00063274 File Offset: 0x00061474
	public static event Action onInterstitialActionDenied;

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x060014F2 RID: 5362 RVA: 0x0006328C File Offset: 0x0006148C
	// (remove) Token: 0x060014F3 RID: 5363 RVA: 0x000632A4 File Offset: 0x000614A4
	public static event Action onInterstitialAdClose;

	// Token: 0x060014F4 RID: 5364 RVA: 0x000632BC File Offset: 0x000614BC
	private void Awake()
	{
		base.gameObject.name = base.GetType().ToString();
		OXAndroid.SetCallbackHandlerName(base.gameObject.name);
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x000632F8 File Offset: 0x000614F8
	private static AndroidJavaObject getPlugin()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		if (OXAndroid._plugin == null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.openx.unityplugin.OXUnityPlugin"))
			{
				OXAndroid._plugin = androidJavaClass.CallStatic<AndroidJavaObject>("instance", new object[0]);
			}
		}
		return OXAndroid._plugin;
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x00063374 File Offset: 0x00061574
	public static void createInterstitial(string domain, string auid, float dimAmount, ClosePosition closePosition)
	{
		OXAndroid.getPlugin().Call("createInterstitial", new object[]
		{
			domain,
			auid,
			dimAmount,
			(int)closePosition
		});
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x000633A8 File Offset: 0x000615A8
	public static void loadInterstitial()
	{
		OXAndroid.getPlugin().Call("loadInterstitial", new object[0]);
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x000633C0 File Offset: 0x000615C0
	public static void showInterstitial()
	{
		OXAndroid.getPlugin().Call("showInterstitial", new object[0]);
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x000633D8 File Offset: 0x000615D8
	public static void setAdCallParams(int userAge, string dma, OXEthnicity userEthnicity, OXGender userGender, int userAnnualIncome, OXMaritalStatus maritalStatus, string appStoreMarketURL)
	{
		OXAndroid.getPlugin().Call("setAdCallParams", new object[]
		{
			userAge,
			dma,
			(int)userEthnicity,
			(int)userGender,
			userAnnualIncome,
			(int)maritalStatus,
			appStoreMarketURL
		});
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x00063434 File Offset: 0x00061634
	public static void setCustomParameter(string key, string value)
	{
		OXAndroid.getPlugin().Call("setCustomParameter", new object[] { key, value });
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x00063454 File Offset: 0x00061654
	public static void createBanner(ADPlacememnt placement, string domain, string puid, string luid, int adChangeInterval)
	{
		OXAndroid.getPlugin().Call("createBanner", new object[]
		{
			(int)placement,
			domain,
			puid,
			luid,
			adChangeInterval
		});
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x00063498 File Offset: 0x00061698
	public static void loadBanner()
	{
		OXAndroid.getPlugin().Call("loadBanner", new object[0]);
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x000634B0 File Offset: 0x000616B0
	public static void showBanner()
	{
		OXAndroid.getPlugin().Call("showBanner", new object[0]);
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x000634C8 File Offset: 0x000616C8
	public static void hideBanner()
	{
		OXAndroid.getPlugin().Call("hideBanner", new object[0]);
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x000634E0 File Offset: 0x000616E0
	public static void log(string msg)
	{
		OXAndroid.getPlugin().CallStatic("logUnityMessage", new object[] { msg });
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x000634FC File Offset: 0x000616FC
	private static void SetCallbackHandlerName(string name)
	{
		OXAndroid.getPlugin().CallStatic("SetCallbackHandlerName", new object[] { name });
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x00063518 File Offset: 0x00061718
	public static void setDisabledSupportFlags(int flags)
	{
		OXAndroid.getPlugin().CallStatic("setDisabledSupportFlags", new object[] { flags });
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x00063538 File Offset: 0x00061738
	public void bannerAdDidLoad(string message)
	{
		OXAndroid.onBannerAdDidLoad();
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x00063544 File Offset: 0x00061744
	public void bannerAdFailedToLoad(string message)
	{
		OXAndroid.onBannerAdFailedToLoad();
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x00063550 File Offset: 0x00061750
	public void bannerActionWillBegin(string message)
	{
		OXAndroid.onBannerActionWillBegin();
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x0006355C File Offset: 0x0006175C
	public void bannerActionDidBegin(string message)
	{
		OXAndroid.onBannerActionDidBegin();
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x00063568 File Offset: 0x00061768
	public void bannerActionDidFinish(string message)
	{
		OXAndroid.onBannerActionDidFinish();
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x00063574 File Offset: 0x00061774
	public void bannerActionDenied(string message)
	{
		OXAndroid.onBannerActionDenied();
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x00063580 File Offset: 0x00061780
	public void bannerAdClose(string message)
	{
		OXAndroid.onBannerAdClose();
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0006358C File Offset: 0x0006178C
	public void interstitialAdDidLoad(string message)
	{
		OXAndroid.onInterstitialAdDidLoad();
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x00063598 File Offset: 0x00061798
	public void interstitialAdFailedToLoad(string message)
	{
		OXAndroid.onInterstitialAdFailedToLoad();
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x000635A4 File Offset: 0x000617A4
	public void interstitialActionWillBegin(string message)
	{
		OXAndroid.onInterstitialActionWillBegin();
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x000635B0 File Offset: 0x000617B0
	public void interstitialActionDidBegin(string message)
	{
		OXAndroid.onInterstitialActionDidBegin();
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x000635BC File Offset: 0x000617BC
	public void interstitialActionDidFinish(string message)
	{
		OXAndroid.onInterstitialActionDidFinish();
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x000635C8 File Offset: 0x000617C8
	public void interstitialActionDenied(string message)
	{
		OXAndroid.onInterstitialActionDenied();
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x000635D4 File Offset: 0x000617D4
	public void interstitialAdClose(string message)
	{
		OXAndroid.onInterstitialAdClose();
	}

	// Token: 0x04000CF2 RID: 3314
	public static int SMS = 1;

	// Token: 0x04000CF3 RID: 3315
	public static int TEL = 2;

	// Token: 0x04000CF4 RID: 3316
	public static int EMAIL = 4;

	// Token: 0x04000CF5 RID: 3317
	public static int CALENDAR = 8;

	// Token: 0x04000CF6 RID: 3318
	public static int STORE_PICTURE = 16;

	// Token: 0x04000CF7 RID: 3319
	public static int INLINE_VIDEO = 32;

	// Token: 0x04000CF8 RID: 3320
	private static AndroidJavaObject _plugin;
}
