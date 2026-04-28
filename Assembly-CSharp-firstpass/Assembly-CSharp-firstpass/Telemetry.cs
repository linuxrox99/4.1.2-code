using System;
using System.Collections;
using EB.Sparx;

// Token: 0x02000199 RID: 409
public static class Telemetry
{
	// Token: 0x170001BE RID: 446
	// (set) Token: 0x06000C52 RID: 3154 RVA: 0x00035F74 File Offset: 0x00034174
	public static int UserLevel
	{
		set
		{
			TelemetryManager.UserLevel = value;
		}
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x00035F7C File Offset: 0x0003417C
	public static void Event(string name, int value = 1, object eventData = null)
	{
		if (eventData != null)
		{
			Hashtable hashtable = eventData as Hashtable;
			if (hashtable != null)
			{
				string memberType = Telemetry.GetMemberType();
				if (!string.IsNullOrEmpty(memberType))
				{
					hashtable["memberType"] = memberType;
				}
			}
		}
		TelemetryManager.Event(name, value, eventData);
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x00035FC4 File Offset: 0x000341C4
	public static void Flush()
	{
		if (Hub.Instance != null)
		{
			Hub.Instance.TelemetryManager.Flush();
		}
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x00035FE8 File Offset: 0x000341E8
	private static string GetMemberType()
	{
		string text = null;
		if (TelemetryManager.getPremiumAccountType != null)
		{
			text = TelemetryManager.getPremiumAccountType();
		}
		return text;
	}
}
