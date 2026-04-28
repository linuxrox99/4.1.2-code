using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000223 RID: 547
public class RenderQualitySettings : MonoBehaviour
{
	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00053CEC File Offset: 0x00051EEC
	public static RenderQualitySettings Instance
	{
		get
		{
			if (RenderQualitySettings._this == null)
			{
				GameObject gameObject = new GameObject("RenderQualitySettings");
				gameObject.AddComponent<RenderQualitySettings>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return RenderQualitySettings._this;
		}
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x00053D28 File Offset: 0x00051F28
	public static bool IsSlowDevice()
	{
		return RenderQualitySettings.s_isSlowDevice;
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x00053D30 File Offset: 0x00051F30
	public RenderQualitySettings.EBG_ANDROID QualitySetting()
	{
		return this.m_qualitySetting;
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x00053D38 File Offset: 0x00051F38
	public bool IsInitialized()
	{
		return this.m_isInitialized;
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x00053D40 File Offset: 0x00051F40
	private void Awake()
	{
		if (RenderQualitySettings._this != null)
		{
			global::EB.Debug.LogError("More than one RenderQualitySettings", new object[0]);
		}
		RenderQualitySettings._this = this;
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x00053D74 File Offset: 0x00051F74
	private void LateUpdate()
	{
		if (!this.m_isInitialized)
		{
			this.m_environmentSetting = RenderQualitySettings.EBG_ENV.GARAGE;
			this.SetupEnvironment(false);
		}
		if (this.m_ShaderGlobal != null)
		{
		}
		PlanarReflectionManager.Instance.Render(this.m_environmentSetting);
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x00053DBC File Offset: 0x00051FBC
	private IEnumerator Start()
	{
		this.SetupEnvironment(false);
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield break;
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x00053DD8 File Offset: 0x00051FD8
	private void LoadDeviceRenderSettings(bool forceReload)
	{
		if (this.m_RenderSettings != null && !forceReload)
		{
			return;
		}
		this.m_qualitySetting = RenderQualitySettings.EBG_ANDROID.max1x;
		if (this.PlatformOverride != RenderQualitySettings.EBG_PLATFORM_OVERRIDE.NoOverride)
		{
			this.m_qualitySetting = (RenderQualitySettings.EBG_ANDROID)this.PlatformOverride;
		}
		else
		{
			TextAsset textAsset = Assets.Load("DeviceMappingAndroid", typeof(TextAsset)) as TextAsset;
			Hashtable hashtable = (Hashtable)JSON.Parse(textAsset.text);
			hashtable = Dot.Object("device_mapping", Hub.Instance.LoginManager.LoginData, hashtable);
			string text = SystemInfo.deviceModel.ToLower();
			string text2 = SystemInfo.graphicsDeviceName.ToLower();
			string text3 = Dot.String("device." + text + ".gpu." + text2, hashtable, "MISSING");
			if (text3 == "MISSING")
			{
				text3 = Dot.String("device." + text + ".qs", hashtable, "MISSING");
				if (text3 == "MISSING")
				{
					text3 = Dot.String("gpu." + text2 + ".qs", hashtable, "MISSING");
					if (text3 == "MISSING")
					{
						text3 = RenderQualitySettings.EBG_ANDROID.base1x.ToString();
						global::EB.Debug.Log("No device or GPU mapping, using Base1x", new object[0]);
					}
					else
					{
						global::EB.Debug.Log("Found GPU mapping " + text3, new object[0]);
					}
				}
				else
				{
					global::EB.Debug.Log("Found device mapping " + text3, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.Log("Found device and gpu mapping " + text3, new object[0]);
			}
			try
			{
				this.m_qualitySetting = (RenderQualitySettings.EBG_ANDROID)((int)Enum.Parse(typeof(RenderQualitySettings.EBG_ANDROID), text3));
			}
			catch (Exception ex)
			{
				this.m_qualitySetting = RenderQualitySettings.EBG_ANDROID.base1x;
			}
		}
		TextAsset textAsset2 = Assets.Load("RenderSettingsAndroid", typeof(TextAsset)) as TextAsset;
		Hashtable hashtable2 = (Hashtable)JSON.Parse(textAsset2.text);
		this.m_RenderSettings = Dot.Object(this.m_qualitySetting.ToString(), hashtable2, null);
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x0005401C File Offset: 0x0005221C
	private void SetupEnvironment(bool forceReload = false)
	{
		this.LoadDeviceRenderSettings(forceReload);
		if (this.m_RenderSettings != null)
		{
			string text = "High";
			this.m_QualitySettingsName = Dot.String("qs", this.m_RenderSettings, text);
			this.m_LOD = SnowManager.Instance.RemapLOD((RenderQualitySettings.EBG_LOD)Dot.Integer("lod." + this.m_environmentSetting.ToString(), this.m_RenderSettings, 500));
			ArrayList arrayList = Dot.Array("hide." + this.m_environmentSetting.ToString(), this.m_RenderSettings, null);
			RenderQualitySettings.m_lastPlatformHiddenLayerMask = RenderQualitySettings.m_platformHiddenLayerMask;
			RenderQualitySettings.m_platformHiddenLayerMask = 0;
			foreach (object obj in arrayList)
			{
				string text2 = (string)obj;
				RenderQualitySettings.m_platformHiddenLayerMask |= 1 << LayerMask.NameToLayer(text2);
			}
			ArrayList arrayList2 = Dot.Array("reflect." + this.m_environmentSetting.ToString(), this.m_RenderSettings, null);
			RenderQualitySettings.m_platformReflectionLayerMask = 0;
			foreach (object obj2 in arrayList2)
			{
				string text3 = (string)obj2;
				RenderQualitySettings.m_platformReflectionLayerMask |= 1 << LayerMask.NameToLayer(text3);
			}
			this.m_platformReflectionQuality = (PlanarReflectionManager.REFLECTION_QUALITY)Dot.Integer("reflectionq", this.m_RenderSettings, 0);
			RenderQualitySettings.s_isSlowDevice = Dot.Bool("slow", this.m_RenderSettings, false);
			this.m_MSAA = (RenderQualitySettings.EBG_MSAA)Dot.Integer("msaa", this.m_RenderSettings, 0);
		}
		else
		{
			global::EB.Debug.Log(this.m_qualitySetting + " could not be found in render settings", new object[0]);
			this.m_QualitySettingsName = "Low";
			this.m_LOD = SnowManager.Instance.RemapLOD(RenderQualitySettings.EBG_LOD._100);
			QualitySettings.antiAliasing = 1;
			RenderQualitySettings.m_platformHiddenLayerMask = 0;
			foreach (string text4 in "blur,road_decal,props,fx,light_blooms,crowd".Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
			{
				RenderQualitySettings.m_platformHiddenLayerMask |= 1 << LayerMask.NameToLayer(text4);
			}
			RenderQualitySettings.s_isSlowDevice = true;
			RenderQualitySettings.m_platformReflectionLayerMask = 0;
		}
		if (this.SetQualitySetting())
		{
			Shader.globalMaximumLOD = (int)this.m_LOD;
		}
		else
		{
			global::EB.Debug.LogError("Unknow Quality Settings " + this.m_QualitySettingsName, new object[0]);
			this.SetDefaultQualitySettings();
		}
		if (RenderQualitySettings.m_platformReflectionLayerMask != 0)
		{
			PlanarReflectionManager.Instance.Init(this.m_platformReflectionQuality);
		}
		PlanarReflectionManager.Instance.SetLayerMask(RenderQualitySettings.m_platformReflectionLayerMask);
		this.SetCullingMasks();
		this.SetupShaderGlobals();
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x00054378 File Offset: 0x00052578
	private void SetDefaultQualitySettings()
	{
		this.m_QualitySettingsName = "High";
		if (!this.SetQualitySetting())
		{
			global::EB.Debug.LogError("Unknow High Quality Settings!", new object[0]);
		}
		Shader.globalMaximumLOD = (int)SnowManager.Instance.RemapLOD(RenderQualitySettings.EBG_LOD._500);
		QualitySettings.antiAliasing = 1;
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x000543C8 File Offset: 0x000525C8
	private bool SetQualitySetting()
	{
		string[] names = QualitySettings.names;
		for (int i = 0; i < names.Length; i++)
		{
			if (this.m_QualitySettingsName.Equals(names[i]))
			{
				QualitySettings.SetQualityLevel(i, true);
				QualitySettings.antiAliasing = (int)this.m_MSAA;
				this.m_isInitialized = true;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x00054420 File Offset: 0x00052620
	private void SetCullingMasks()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null && gameObject.camera != null)
		{
			gameObject.camera.cullingMask |= RenderQualitySettings.m_lastPlatformHiddenLayerMask;
			gameObject.camera.cullingMask &= ~RenderQualitySettings.m_platformHiddenLayerMask;
			SnowManager.Instance.SetDCCamera(gameObject);
		}
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0005449C File Offset: 0x0005269C
	private void SetupShaderGlobals()
	{
		Shader.EnableKeyword((!this.m_packUVs) ? "DONT_PACK_UVS" : "PACK_UVS");
		Shader.DisableKeyword((!this.m_packUVs) ? "PACK_UVS" : "DONT_PACK_UVS");
		string text = this.m_environmentSetting.ToString().ToLower();
		if (this.last_env_name != text)
		{
			if (this.m_ShaderGlobal != null)
			{
				this.m_ShaderGlobal.WillUnload();
				Assets.Unload(this.m_ShaderGlobal);
			}
			this.m_ShaderGlobal = Assets.Load<ShaderGlobals>("RenderSettings/" + text + ((!SnowManager.Instance.IsSnowing()) ? "_render_settings" : "_snow_render_settings"));
			if (this.m_ShaderGlobal != null)
			{
				this.m_ShaderGlobal.DidLoad();
			}
			else
			{
				global::EB.Debug.LogError("Couldn't load any render settings", new object[0]);
			}
			this.last_env_name = text;
		}
		if (this.m_ShaderGlobal != null)
		{
			this.m_ShaderGlobal.Apply();
		}
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x000545C0 File Offset: 0x000527C0
	public void LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV env, bool forceReload = false)
	{
		this.m_environmentSetting = env;
		this.SetupEnvironment(forceReload);
		SnowManager.Instance.SwitchEnvironment();
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x000545DC File Offset: 0x000527DC
	public void ReloadEnvironmentSettings()
	{
		this.LoadEnvironmentSettings(this.m_environmentSetting, true);
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x000545EC File Offset: 0x000527EC
	public RenderQualitySettings.EBG_ENV CurrentEnvironment()
	{
		return this.m_environmentSetting;
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x000545F4 File Offset: 0x000527F4
	public RenderQualitySettings.EBG_LOD CurrentLOD()
	{
		return this.m_LOD;
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x000545FC File Offset: 0x000527FC
	public bool PackUVs()
	{
		return this.m_packUVs;
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x00054604 File Offset: 0x00052804
	public void SetPackUVs(bool packUVs)
	{
		this.m_packUVs = packUVs;
		this.SetupShaderGlobals();
	}

	// Token: 0x04000D06 RID: 3334
	public RenderQualitySettings.EBG_PLATFORM_OVERRIDE PlatformOverride = RenderQualitySettings.EBG_PLATFORM_OVERRIDE.NoOverride;

	// Token: 0x04000D07 RID: 3335
	private static RenderQualitySettings _this;

	// Token: 0x04000D08 RID: 3336
	private static bool s_isSlowDevice = false;

	// Token: 0x04000D09 RID: 3337
	public static LayerMask m_platformHiddenLayerMask = 0;

	// Token: 0x04000D0A RID: 3338
	private static LayerMask m_lastPlatformHiddenLayerMask = 0;

	// Token: 0x04000D0B RID: 3339
	private static LayerMask m_platformReflectionLayerMask = 0;

	// Token: 0x04000D0C RID: 3340
	private PlanarReflectionManager.REFLECTION_QUALITY m_platformReflectionQuality;

	// Token: 0x04000D0D RID: 3341
	private RenderQualitySettings.EBG_LOD m_LOD;

	// Token: 0x04000D0E RID: 3342
	private RenderQualitySettings.EBG_ENV m_environmentSetting;

	// Token: 0x04000D0F RID: 3343
	private RenderQualitySettings.EBG_MSAA m_MSAA = RenderQualitySettings.EBG_MSAA.x1;

	// Token: 0x04000D10 RID: 3344
	private bool m_packUVs;

	// Token: 0x04000D11 RID: 3345
	private string m_QualitySettingsName;

	// Token: 0x04000D12 RID: 3346
	private ShaderGlobals m_ShaderGlobal;

	// Token: 0x04000D13 RID: 3347
	private Hashtable m_RenderSettings;

	// Token: 0x04000D14 RID: 3348
	private bool m_isInitialized;

	// Token: 0x04000D15 RID: 3349
	public bool m_showOnStart;

	// Token: 0x04000D16 RID: 3350
	private static string m_platformInfoDEBUG;

	// Token: 0x04000D17 RID: 3351
	private RenderQualitySettings.EBG_ANDROID m_qualitySetting;

	// Token: 0x04000D18 RID: 3352
	private string last_env_name = string.Empty;

	// Token: 0x02000224 RID: 548
	public enum EBG_IOS
	{
		// Token: 0x04000D1A RID: 3354
		Unknown,
		// Token: 0x04000D1B RID: 3355
		iPodTouch1Gen = 4,
		// Token: 0x04000D1C RID: 3356
		iPodTouch2Gen,
		// Token: 0x04000D1D RID: 3357
		iPodTouch3Gen,
		// Token: 0x04000D1E RID: 3358
		iPodTouch4Gen = 9,
		// Token: 0x04000D1F RID: 3359
		iPodTouch5Gen = 14,
		// Token: 0x04000D20 RID: 3360
		iPad1Gen = 7,
		// Token: 0x04000D21 RID: 3361
		iPad2Gen = 10,
		// Token: 0x04000D22 RID: 3362
		iPad3Gen = 12,
		// Token: 0x04000D23 RID: 3363
		iPad4Gen = 16,
		// Token: 0x04000D24 RID: 3364
		iPadAir = 19,
		// Token: 0x04000D25 RID: 3365
		iPadMini1Gen = 15,
		// Token: 0x04000D26 RID: 3366
		iPadMini2Gen = 20,
		// Token: 0x04000D27 RID: 3367
		iPhone = 1,
		// Token: 0x04000D28 RID: 3368
		iPhone3G,
		// Token: 0x04000D29 RID: 3369
		iPhone3GS,
		// Token: 0x04000D2A RID: 3370
		iPhone4 = 8,
		// Token: 0x04000D2B RID: 3371
		iPhone4S = 11,
		// Token: 0x04000D2C RID: 3372
		iPhone5 = 13,
		// Token: 0x04000D2D RID: 3373
		iPhone5C = 17,
		// Token: 0x04000D2E RID: 3374
		iPhone5S,
		// Token: 0x04000D2F RID: 3375
		iPhoneUnknown = 10001,
		// Token: 0x04000D30 RID: 3376
		iPadUnknown,
		// Token: 0x04000D31 RID: 3377
		iPodTouchUnknown
	}

	// Token: 0x02000225 RID: 549
	public enum EBG_ANDROID
	{
		// Token: 0x04000D33 RID: 3379
		base1x = 10004,
		// Token: 0x04000D34 RID: 3380
		base2x,
		// Token: 0x04000D35 RID: 3381
		low1x,
		// Token: 0x04000D36 RID: 3382
		low2x,
		// Token: 0x04000D37 RID: 3383
		low4x,
		// Token: 0x04000D38 RID: 3384
		med1x,
		// Token: 0x04000D39 RID: 3385
		med2x,
		// Token: 0x04000D3A RID: 3386
		med4x,
		// Token: 0x04000D3B RID: 3387
		medhigh1x,
		// Token: 0x04000D3C RID: 3388
		medhigh2x,
		// Token: 0x04000D3D RID: 3389
		medhigh4x,
		// Token: 0x04000D3E RID: 3390
		high1x,
		// Token: 0x04000D3F RID: 3391
		high2x,
		// Token: 0x04000D40 RID: 3392
		high4x,
		// Token: 0x04000D41 RID: 3393
		higher1x,
		// Token: 0x04000D42 RID: 3394
		higher2x,
		// Token: 0x04000D43 RID: 3395
		higher4x,
		// Token: 0x04000D44 RID: 3396
		max1x,
		// Token: 0x04000D45 RID: 3397
		max2x,
		// Token: 0x04000D46 RID: 3398
		max4x
	}

	// Token: 0x02000226 RID: 550
	public enum EBG_WEB
	{
		// Token: 0x04000D48 RID: 3400
		WebLow = 10024,
		// Token: 0x04000D49 RID: 3401
		WebHigh
	}

	// Token: 0x02000227 RID: 551
	public enum EBG_PLATFORM_OVERRIDE
	{
		// Token: 0x04000D4B RID: 3403
		base1x = 10004,
		// Token: 0x04000D4C RID: 3404
		base2x,
		// Token: 0x04000D4D RID: 3405
		low1x,
		// Token: 0x04000D4E RID: 3406
		low2x,
		// Token: 0x04000D4F RID: 3407
		low4x,
		// Token: 0x04000D50 RID: 3408
		med1x,
		// Token: 0x04000D51 RID: 3409
		med2x,
		// Token: 0x04000D52 RID: 3410
		med4x,
		// Token: 0x04000D53 RID: 3411
		medhigh1x,
		// Token: 0x04000D54 RID: 3412
		medhigh2x,
		// Token: 0x04000D55 RID: 3413
		medhigh4x,
		// Token: 0x04000D56 RID: 3414
		high1x,
		// Token: 0x04000D57 RID: 3415
		high2x,
		// Token: 0x04000D58 RID: 3416
		high4x,
		// Token: 0x04000D59 RID: 3417
		higher1x,
		// Token: 0x04000D5A RID: 3418
		higher2x,
		// Token: 0x04000D5B RID: 3419
		higher4x,
		// Token: 0x04000D5C RID: 3420
		max1x,
		// Token: 0x04000D5D RID: 3421
		max2x,
		// Token: 0x04000D5E RID: 3422
		max4x,
		// Token: 0x04000D5F RID: 3423
		NoOverride
	}

	// Token: 0x02000228 RID: 552
	public enum EBG_ENV
	{
		// Token: 0x04000D61 RID: 3425
		GARAGE,
		// Token: 0x04000D62 RID: 3426
		CITY,
		// Token: 0x04000D63 RID: 3427
		TUNNEL,
		// Token: 0x04000D64 RID: 3428
		WAREHOUSE,
		// Token: 0x04000D65 RID: 3429
		RUNWAY,
		// Token: 0x04000D66 RID: 3430
		COUNT
	}

	// Token: 0x02000229 RID: 553
	public enum EBG_LOD
	{
		// Token: 0x04000D68 RID: 3432
		_100 = 100,
		// Token: 0x04000D69 RID: 3433
		_200 = 200,
		// Token: 0x04000D6A RID: 3434
		_300 = 300,
		// Token: 0x04000D6B RID: 3435
		_400 = 400,
		// Token: 0x04000D6C RID: 3436
		_500 = 500,
		// Token: 0x04000D6D RID: 3437
		_600 = 600,
		// Token: 0x04000D6E RID: 3438
		_700 = 700
	}

	// Token: 0x0200022A RID: 554
	public enum EBG_MSAA
	{
		// Token: 0x04000D70 RID: 3440
		x1 = 1,
		// Token: 0x04000D71 RID: 3441
		x2,
		// Token: 0x04000D72 RID: 3442
		x4 = 4
	}
}
