using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000051 RID: 81
	public class Canvas
	{
		// Token: 0x06000341 RID: 833 RVA: 0x00010AFC File Offset: 0x0000ECFC
		public static void OpenURL(string url)
		{
			if (!string.IsNullOrEmpty(url))
			{
				Application.OpenURL(url);
				Debug.Log("EB.Canvas > OpenURL: " + url, new object[0]);
			}
		}
	}
}
