using System;
using UnityEngine;

// Token: 0x020001DB RID: 475
public class GCM
{
	// Token: 0x06000EBC RID: 3772 RVA: 0x0003CA80 File Offset: 0x0003AC80
	public static void Initialize()
	{
		if (Application.platform == RuntimePlatform.Android && GCM._receiver == null)
		{
			GCM._receiver = new GameObject("GCMReceiver");
			GCM._receiver.AddComponent("GCMReceiver");
		}
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x0003CAC0 File Offset: 0x0003ACC0
	public static void ShowToast(string message)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.Util"))
			{
				androidJavaClass.CallStatic("showToast", new object[] { message });
			}
		}
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0003CB28 File Offset: 0x0003AD28
	public static void Register(params string[] senderIds)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				string text = string.Join(",", senderIds);
				androidJavaClass.CallStatic("register", new object[] { text });
			}
		}
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x0003CB9C File Offset: 0x0003AD9C
	public static void Unregister()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("unregister", new object[0]);
			}
		}
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0003CC00 File Offset: 0x0003AE00
	public static bool IsRegistered()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<bool>("isRegistered", new object[0]);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0003CC6C File Offset: 0x0003AE6C
	public static string GetRegistrationId()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<string>("getRegistrationId", new object[0]);
			}
		}
		return null;
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0003CCD8 File Offset: 0x0003AED8
	public static void SetRegisteredOnServer(bool isRegistered)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("setRegisteredOnServer", new object[] { isRegistered });
			}
		}
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0003CD44 File Offset: 0x0003AF44
	public static bool IsRegisteredOnServer()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<bool>("isRegisteredOnServer", new object[0]);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0003CDB0 File Offset: 0x0003AFB0
	public static void SetRegisterOnServerLifespan(long lifespan)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("setRegisterOnServerLifespan", new object[] { lifespan });
			}
		}
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x0003CE1C File Offset: 0x0003B01C
	public static long GetRegisterOnServerLifespan()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<long>("getRegisterOnServerLifespan", new object[0]);
			}
		}
		return 0L;
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x0003CE8C File Offset: 0x0003B08C
	public static void SetErrorCallback(Action<string> onError)
	{
		GCMReceiver._onError = onError;
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0003CE94 File Offset: 0x0003B094
	public static void SetMessageCallback(Action<string> onMessage)
	{
		GCMReceiver._onMessage = onMessage;
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0003CE9C File Offset: 0x0003B09C
	public static void SetRegisteredCallback(Action<string> onRegistered)
	{
		GCMReceiver._onRegistered = onRegistered;
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0003CEA4 File Offset: 0x0003B0A4
	public static void SetUnregisteredCallback(Action<string> onUnregistered)
	{
		GCMReceiver._onUnregistered = onUnregistered;
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0003CEAC File Offset: 0x0003B0AC
	public static void SetDeleteMessagesCallback(Action<int> onDeleteMessages)
	{
		GCMReceiver._onDeleteMessages = onDeleteMessages;
	}

	// Token: 0x04000802 RID: 2050
	private const string CLASS_NAME = "com.otherlevels.androidportal.UnityGCMRegister";

	// Token: 0x04000803 RID: 2051
	private static GameObject _receiver;
}
