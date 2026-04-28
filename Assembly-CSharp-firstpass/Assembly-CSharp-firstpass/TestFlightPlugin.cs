using System;
using EB;
using EB.TestFlight;
using UnityEngine;

// Token: 0x020001C2 RID: 450
public class TestFlightPlugin : MonoBehaviour
{
	// Token: 0x06000DFB RID: 3579 RVA: 0x0003A6B0 File Offset: 0x000388B0
	private void Start()
	{
		if (!string.IsNullOrEmpty(this.ApiToken) && global::EB.Version.GetVersion() != "1.0.0")
		{
			Plugin.SetUDID();
			Plugin.TakeOff(this.ApiToken);
			Application.RegisterLogCallbackThreaded(new Application.LogCallback(this.Logger));
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0003A710 File Offset: 0x00038910
	private void Logger(string stack, string message, LogType type)
	{
		switch (type)
		{
		case LogType.Error:
			Plugin.Log("E: " + message + "\n" + stack);
			break;
		case LogType.Assert:
			Plugin.Log("A: " + message + "\n" + stack);
			break;
		case LogType.Warning:
			Plugin.Log("W: " + message + "\n" + stack);
			break;
		case LogType.Log:
			Plugin.Log("I: " + message + "\n" + stack);
			break;
		case LogType.Exception:
			Plugin.Log("EX: " + message + "\n" + stack);
			break;
		}
	}

	// Token: 0x040007C7 RID: 1991
	public string ApiToken = string.Empty;
}
