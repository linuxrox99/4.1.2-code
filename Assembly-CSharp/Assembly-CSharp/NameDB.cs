using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001D5 RID: 469
public class NameDB
{
	// Token: 0x06000B72 RID: 2930 RVA: 0x00046508 File Offset: 0x00044708
	public static void Initialize()
	{
		if (NameDB._initialized)
		{
			return;
		}
		NameDB._nameIdList.Clear();
		NameDB.LoadNames();
		NameDB._initialized = true;
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x00046538 File Offset: 0x00044738
	private static void LoadNames()
	{
		for (int i = 0; i < NameDB.MAX_TOTAL_NAMES; i++)
		{
			string text = NameDB.GENERIC_NAME_PREFIX + string.Format("{0:000}", i);
			if (Localizer.HasString(text))
			{
				NameDB._nameIdList.Add(text);
			}
		}
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0004658C File Offset: 0x0004478C
	public static string GetRandomNameStringID()
	{
		return NameDB._nameIdList[global::UnityEngine.Random.Range(0, NameDB._nameIdList.Count)];
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x000465A8 File Offset: 0x000447A8
	public static string GetRandomLocalizedName()
	{
		return Localizer.GetString(NameDB._nameIdList[global::UnityEngine.Random.Range(0, NameDB._nameIdList.Count)]);
	}

	// Token: 0x04000B06 RID: 2822
	private static readonly string GENERIC_NAME_PREFIX = "ID_UI_NAME_GENERIC_";

	// Token: 0x04000B07 RID: 2823
	private static readonly int MAX_TOTAL_NAMES = 1000;

	// Token: 0x04000B08 RID: 2824
	private static List<string> _nameIdList = new List<string>();

	// Token: 0x04000B09 RID: 2825
	private static bool _initialized;
}
