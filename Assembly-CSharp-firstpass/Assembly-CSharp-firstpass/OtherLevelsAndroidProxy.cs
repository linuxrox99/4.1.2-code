using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C5 RID: 709
public class OtherLevelsAndroidProxy : MonoBehaviour
{
	// Token: 0x06001567 RID: 5479 RVA: 0x00063DF0 File Offset: 0x00061FF0
	private void Awake()
	{
		if (Device.MobilePlatform == "amazonapp")
		{
			global::EB.Debug.Log("Amazon device - disabling otherlevels", new object[0]);
			global::UnityEngine.Object.DestroyImmediate(this);
			return;
		}
		if (Array.Exists<global::UnityEngine.Object>(global::UnityEngine.Object.FindObjectsOfType(typeof(OtherLevelsAndroidProxy)), (global::UnityEngine.Object obj) => obj != this))
		{
			global::UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		OtherLevelsSDK.appKey = this.appKey;
		global::EB.Debug.Log("Proxy:Create", new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerCreate", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x00063ED0 File Offset: 0x000620D0
	private void OnApplicationFocus(bool focus)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (!focus)
		{
			global::EB.Debug.Log("Proxy:Stop", new object[0]);
			androidJavaObject.Call("registerStop", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
			this.lostFocus = true;
		}
		else
		{
			if (this.lostFocus)
			{
				global::EB.Debug.Log("Proxy:Restart", new object[0]);
				androidJavaObject.Call("registerRestart", new object[]
				{
					OtherLevelsSDK.appKey,
					@static
				});
				this.lostFocus = false;
			}
			global::EB.Debug.Log("Proxy:Start", new object[0]);
			androidJavaObject.Call("registerStart", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
			if (this.firstStart)
			{
				global::EB.Debug.Log("Proxy:Resume", new object[0]);
				androidJavaObject.Call("registerResume", new object[]
				{
					OtherLevelsSDK.appKey,
					@static
				});
				this.firstStart = false;
				if (this.push_enabled)
				{
					GCM.Initialize();
					GCM.Register(OtherLevelsAndroidProxy.SENDER_IDS);
				}
			}
		}
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x00064018 File Offset: 0x00062218
	private void OnApplicationPause(bool paused)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (paused)
		{
			global::EB.Debug.Log("Proxy:Pause", new object[0]);
			androidJavaObject.Call("registerPause", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		else
		{
			global::EB.Debug.Log("Proxy:Resume", new object[0]);
			androidJavaObject.Call("registerResume", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		this.isPaused = paused;
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x000640C8 File Offset: 0x000622C8
	private void OnApplicationQuit()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (!this.isPaused)
		{
			global::EB.Debug.Log("Proxy:Pause", new object[0]);
			androidJavaObject.Call("registerPause", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		global::EB.Debug.Log("Proxy:Stop", new object[0]);
		androidJavaObject.Call("registerStop", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
		global::EB.Debug.Log("Proxy:Destroy", new object[0]);
		androidJavaObject.Call("registerDestroy", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
	}

	// Token: 0x04000D3D RID: 3389
	public string appKey = "APP_KEY";

	// Token: 0x04000D3E RID: 3390
	public bool push_enabled;

	// Token: 0x04000D3F RID: 3391
	private bool lostFocus;

	// Token: 0x04000D40 RID: 3392
	private bool isPaused;

	// Token: 0x04000D41 RID: 3393
	private bool firstStart = true;

	// Token: 0x04000D42 RID: 3394
	public static string[] SENDER_IDS = new string[] { "657280365397" };
}
