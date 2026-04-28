using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000088 RID: 136
	public static class SafeAction
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x00016FF0 File Offset: 0x000151F0
		public static Action Wrap(MonoBehaviour b, Action cb)
		{
			return delegate
			{
				if (b != null)
				{
					cb();
				}
			};
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00017020 File Offset: 0x00015220
		public static Action<T> Wrap<T>(MonoBehaviour b, Action<T> cb)
		{
			return delegate(T obj)
			{
				if (b != null)
				{
					cb(obj);
				}
			};
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00017050 File Offset: 0x00015250
		public static Action<T, U> Wrap<T, U>(MonoBehaviour b, Action<T, U> cb)
		{
			return delegate(T obj1, U obj2)
			{
				if (b != null)
				{
					cb(obj1, obj2);
				}
			};
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00017080 File Offset: 0x00015280
		public static Action<T, U, V> Wrap<T, U, V>(MonoBehaviour b, Action<T, U, V> cb)
		{
			return delegate(T obj1, U obj2, V obj3)
			{
				if (b != null)
				{
					cb(obj1, obj2, obj3);
				}
			};
		}
	}
}
