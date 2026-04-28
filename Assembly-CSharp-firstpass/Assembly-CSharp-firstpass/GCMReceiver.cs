using System;
using EB;
using UnityEngine;

// Token: 0x020001DC RID: 476
public class GCMReceiver : MonoBehaviour
{
	// Token: 0x06000ECD RID: 3789 RVA: 0x0003CEC0 File Offset: 0x0003B0C0
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.transform.gameObject);
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x0003CED4 File Offset: 0x0003B0D4
	private void OnError(string errorId)
	{
		global::EB.Debug.Log("Error: " + errorId, new object[0]);
		if (GCMReceiver._onError != null)
		{
			GCMReceiver._onError(errorId);
		}
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x0003CF04 File Offset: 0x0003B104
	private void OnMessage(string message)
	{
		global::EB.Debug.Log("Message: " + message, new object[0]);
		OtherLevelsSDK.PushPhashForTracking(message);
		OtherLevelsSDK.TrackLastPhashOpen();
		if (GCMReceiver._onMessage != null)
		{
			GCMReceiver._onMessage(message);
		}
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x0003CF48 File Offset: 0x0003B148
	private void OnRegistered(string registrationId)
	{
		global::EB.Debug.Log("Registered: " + registrationId, new object[0]);
		OtherLevelsSDK.androidToken = registrationId;
		if (GCMReceiver._onRegistered != null)
		{
			GCMReceiver._onRegistered(registrationId);
		}
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x0003CF7C File Offset: 0x0003B17C
	private void OnUnregistered(string registrationId)
	{
		global::EB.Debug.Log("Unregistered: " + registrationId, new object[0]);
		if (GCMReceiver._onUnregistered != null)
		{
			GCMReceiver._onUnregistered(registrationId);
		}
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x0003CFAC File Offset: 0x0003B1AC
	private void OnDeleteMessages(string total)
	{
		global::EB.Debug.Log("DeleteMessages: " + total, new object[0]);
		if (GCMReceiver._onDeleteMessages != null)
		{
			int num = Convert.ToInt32(total);
			GCMReceiver._onDeleteMessages(num);
		}
	}

	// Token: 0x04000804 RID: 2052
	public static global::System.Action<string> _onError;

	// Token: 0x04000805 RID: 2053
	public static global::System.Action<string> _onMessage;

	// Token: 0x04000806 RID: 2054
	public static global::System.Action<string> _onRegistered;

	// Token: 0x04000807 RID: 2055
	public static global::System.Action<string> _onUnregistered;

	// Token: 0x04000808 RID: 2056
	public static global::System.Action<int> _onDeleteMessages;
}
