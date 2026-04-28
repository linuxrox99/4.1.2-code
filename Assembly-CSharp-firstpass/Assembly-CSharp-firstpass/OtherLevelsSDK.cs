using System;
using System.IO;
using UnityEngine;

// Token: 0x020002C7 RID: 711
public static class OtherLevelsSDK
{
	// Token: 0x06001577 RID: 5495 RVA: 0x000644BC File Offset: 0x000626BC
	public static void LinkDeviceWithTrackingId(string trackingId)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("linkTrackingId", new object[]
		{
			OtherLevelsSDK.appKey,
			trackingId,
			@static
		});
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x00064520 File Offset: 0x00062720
	public static void UnlinkDeviceWithTrackingId(string trackingId)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("unLinkTrackingId", new object[]
		{
			OtherLevelsSDK.appKey,
			trackingId,
			@static
		});
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x00064584 File Offset: 0x00062784
	public static void PushPhashForTracking(string phash)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("pushPhashForTracking", new object[] { phash });
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x000645C4 File Offset: 0x000627C4
	public static void TrackLastPhashOpen()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("trackLastPhashOpen", new object[0]);
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x00064600 File Offset: 0x00062800
	public static void RegisterEvent(string eventType, string eventLabel)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerAppEvent", new object[]
		{
			OtherLevelsSDK.appKey,
			eventType,
			eventLabel,
			@static
		});
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00064668 File Offset: 0x00062868
	public static void ClearLocalNotificationsPending()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("clearAllPendingNotification", new object[] { @static });
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x000646C0 File Offset: 0x000628C0
	public static void ScheduleLocalNotification(string notification, string campaign, double secondsFromNow)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
		int num = androidJavaObject.Call<int>("getIdentifier", new object[]
		{
			"app_icon",
			"drawable",
			@static.Call<string>("getPackageName", new object[0])
		});
		AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.content.Intent", new object[]
		{
			@static,
			@static.Call<AndroidJavaObject>("getClass", new object[0])
		});
		new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		long num2 = (long)((int)(secondsFromNow * 1000.0));
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject3 = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject3.Call("scheduleLocalNotification", new object[] { notification, campaign, num2, androidJavaObject2, @static, num });
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x000647CC File Offset: 0x000629CC
	public static void RegisterDevice(string deviceToken, string puid, string channel, string auth)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerUserAndDeviceToken", new object[] { puid, auth, channel, deviceToken });
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x00064818 File Offset: 0x00062A18
	public static void RegisterDeviceEx(string deviceToken, string puid, string channel, string auth, string tags)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerUserAndDeviceToken", new object[] { puid, auth, channel, deviceToken, tags });
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x00064868 File Offset: 0x00062A68
	public static void UnregisterDevice(string deviceToken, string puid, string channel, string auth)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("unregisterUser", new object[] { puid, auth, channel, deviceToken });
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x000648B4 File Offset: 0x00062AB4
	public static void writeStringToFile(string str, string filename)
	{
		string text = OtherLevelsSDK.pathForDocumentsFile(filename);
		FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine(str);
		streamWriter.Close();
		fileStream.Close();
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x000648EC File Offset: 0x00062AEC
	public static string readStringFromFile(string filename)
	{
		string text = OtherLevelsSDK.pathForDocumentsFile(filename);
		if (File.Exists(text))
		{
			FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream);
			string text2 = streamReader.ReadLine();
			streamReader.Close();
			fileStream.Close();
			return text2;
		}
		return null;
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00064934 File Offset: 0x00062B34
	public static string pathForDocumentsFile(string filename)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			string text = Application.dataPath.Substring(0, Application.dataPath.Length - 5);
			text = text.Substring(0, text.LastIndexOf('/'));
			return Path.Combine(Path.Combine(text, "Documents"), filename);
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			string text2 = Application.persistentDataPath;
			text2 = text2.Substring(0, text2.LastIndexOf('/'));
			return Path.Combine(text2, filename);
		}
		string text3 = Application.dataPath;
		text3 = text3.Substring(0, text3.LastIndexOf('/'));
		return Path.Combine(text3, filename);
	}

	// Token: 0x04000D4C RID: 3404
	public static string appKey = "DefaultAppKey";

	// Token: 0x04000D4D RID: 3405
	public static string androidToken = string.Empty;
}
