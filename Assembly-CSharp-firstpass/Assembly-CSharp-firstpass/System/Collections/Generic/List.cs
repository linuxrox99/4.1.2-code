using System;
using UnityEngine;

namespace System.Collections.Generic
{
	// Token: 0x02000056 RID: 86
	public static class List
	{
		// Token: 0x06000352 RID: 850 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		public static void Shuffle<T>(this IList<T> list)
		{
			int i = list.Count;
			while (i > 1)
			{
				i--;
				int num = global::UnityEngine.Random.Range(0, i);
				T t = list[num];
				list[num] = list[i];
				list[i] = t;
			}
		}
	}
}
