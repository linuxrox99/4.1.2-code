using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB
{
	// Token: 0x02000044 RID: 68
	public static class ArrayUtils
	{
		// Token: 0x06000275 RID: 629 RVA: 0x0000D710 File Offset: 0x0000B910
		public static string Join(object list, char separator)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			IEnumerator enumerator = AOT.GetEnumerator(list);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (obj != null)
					{
						if (flag)
						{
							stringBuilder.Append(separator);
						}
						stringBuilder.Append(obj.ToString());
						flag = true;
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000D774 File Offset: 0x0000B974
		public static List<T> Map<O, T>(List<O> list, Function<T, O> pred) where T : class
		{
			List<T> list2 = new List<T>(list.Count);
			foreach (O o in list)
			{
				T t = pred(o);
				if (t != null)
				{
					list2.Add(t);
				}
			}
			return list2;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		public static List<T> ToList<T>(object array)
		{
			List<T> list = new List<T>();
			IEnumerator enumerator = AOT.GetEnumerator(array);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					list.Add((T)((object)obj));
				}
			}
			return list;
		}
	}
}
