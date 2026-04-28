using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001BD RID: 445
public class LoadingTipDB
{
	// Token: 0x06000AAA RID: 2730 RVA: 0x000425D8 File Offset: 0x000407D8
	public static void Initialize()
	{
		if (LoadingTipDB._initialized)
		{
			return;
		}
		LoadingTipDB._tipIdList.Clear();
		LoadingTipDB.LoadTips();
		LoadingTipDB._initialized = true;
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x00042608 File Offset: 0x00040808
	private static void LoadTips()
	{
		for (int i = 0; i < LoadingTipDB.MAX_TIPS; i++)
		{
			string text = LoadingTipDB.GENERIC_TIP_PREFIX + string.Format("{0:00}", i);
			if (Localizer.HasString(text))
			{
				LoadingTipDB._tipIdList.Add(text);
			}
		}
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0004265C File Offset: 0x0004085C
	public static string GetRandomTipStringID()
	{
		return LoadingTipDB._tipIdList[global::UnityEngine.Random.Range(0, LoadingTipDB._tipIdList.Count)];
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x00042678 File Offset: 0x00040878
	public static string GetRandomLocalizedTip()
	{
		return (LoadingTipDB._tipIdList.Count <= 0) ? string.Empty : Localizer.GetString(LoadingTipDB._tipIdList[global::UnityEngine.Random.Range(0, LoadingTipDB._tipIdList.Count)]);
	}

	// Token: 0x04000A93 RID: 2707
	private static readonly string GENERIC_TIP_PREFIX = "ID_UI_TIP_";

	// Token: 0x04000A94 RID: 2708
	private static readonly string GENERIC_TIP_PREFIX_FB = "ID_UI_TIP_FB";

	// Token: 0x04000A95 RID: 2709
	private static readonly int MAX_TIPS = 45;

	// Token: 0x04000A96 RID: 2710
	private static List<string> _tipIdList = new List<string>();

	// Token: 0x04000A97 RID: 2711
	private static bool _initialized;
}
