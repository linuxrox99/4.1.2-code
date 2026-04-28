using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x0200004F RID: 79
	public static class BugReport
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600032E RID: 814 RVA: 0x000105F0 File Offset: 0x0000E7F0
		// (remove) Token: 0x0600032F RID: 815 RVA: 0x00010608 File Offset: 0x0000E808
		public static event Action OnBugReport;

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00010620 File Offset: 0x0000E820
		public static bool DidCrash
		{
			get
			{
				return BugReport._sent;
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00010628 File Offset: 0x0000E828
		public static void Init(string url)
		{
			BugReport._url = url.Replace("https://", "http://");
			Application.RegisterLogCallback(new Application.LogCallback(BugReport.LogCallback));
			BugReport.AddData("os", SystemInfo.operatingSystem);
			BugReport.AddData("sl", SystemInfo.graphicsShaderLevel);
			BugReport.AddData("graphics", SystemInfo.graphicsDeviceName);
			BugReport.AddData("unity", Application.unityVersion);
			BugReport.AddData("version", Version.GetVersion());
			BugReport.AddData("changelist", Version.GetChangeList());
			BugReport.AddData("locale", Version.GetLocale());
			BugReport.AddData("device", SystemInfo.deviceModel);
			BugReport.AddData("processor", SystemInfo.processorType);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000106EC File Offset: 0x0000E8EC
		public static void AddData(string key, object value)
		{
			BugReport._data[key] = value;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000106FC File Offset: 0x0000E8FC
		private static IEnumerator SendBugReport()
		{
			yield return 1;
			Debug.Log("Sending Bug Report: " + BugReport._url);
			Debug.Dump(BugReport._data);
			yield return new WaitForEndOfFrame();
			BugReport.TakeScreenShot();
			try
			{
				if (BugReport.OnBugReport != null)
				{
					BugReport.OnBugReport();
				}
			}
			catch
			{
			}
			if (Application.isEditor)
			{
				yield break;
			}
			string json = JSON.Stringify(BugReport._data);
			byte[] bytes = Encoding.GetBytes(json);
			Hashtable headers = new Hashtable();
			headers["Content-Type"] = "application/json";
			Debug.Log("Sending...");
			WWW www = new WWW(BugReport._url, bytes, headers);
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				Debug.LogError("Error sending bug report: " + www.error);
			}
			yield break;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00010710 File Offset: 0x0000E910
		private static void TakeScreenShot()
		{
			try
			{
				if (Camera.main != null)
				{
					Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, false);
					texture2D.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
					texture2D.Apply();
					float num = 360f / (float)Screen.width;
					JPGEncoder jpgencoder = new JPGEncoder(texture2D, 25f, num);
					byte[] bytes = jpgencoder.GetBytes();
					global::UnityEngine.Object.Destroy(texture2D);
					BugReport.AddData("screen", Encoding.ToBase64String(bytes));
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Failed to create screenshot " + ex);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000107D8 File Offset: 0x0000E9D8
		private static void LogCallback(string condition, string stackTrace, LogType type)
		{
			if (BugReport._sent)
			{
				return;
			}
			if (type == LogType.Exception)
			{
				BugReport._sent = true;
				BugReport.AddData("type", "exception");
				BugReport.AddData("condition", condition);
				BugReport.AddData("stack", stackTrace);
				Coroutines.Run(BugReport.SendBugReport());
			}
		}

		// Token: 0x040001DC RID: 476
		private static string _url;

		// Token: 0x040001DD RID: 477
		private static Hashtable _data = new Hashtable();

		// Token: 0x040001DE RID: 478
		private static bool _sent;
	}
}
