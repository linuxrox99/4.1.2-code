using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000057 RID: 87
	public class Coroutines
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00010D50 File Offset: 0x0000EF50
		public static Coroutine Run(IEnumerator function)
		{
			if (Coroutines._this == null)
			{
				GameObject gameObject = new GameObject("COROUTINES");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				Coroutines._this = gameObject.AddComponent<CoreCoroutines>();
			}
			return Coroutines._this.StartCoroutine(function);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00010D9C File Offset: 0x0000EF9C
		public static object SetUpdate(Action cb)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetUpdate(intervalHandle, cb));
			return intervalHandle;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00010DC0 File Offset: 0x0000EFC0
		public static void ClearUpdate(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00010DE0 File Offset: 0x0000EFE0
		public static object SetInterval(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetInterval(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00010E04 File Offset: 0x0000F004
		public static void ClearInterval(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00010E24 File Offset: 0x0000F024
		private static IEnumerator _SetUpdate(Coroutines.IntervalHandle handle, Action cb)
		{
			while (handle.Running)
			{
				cb();
				yield return 1;
			}
			yield break;
			yield break;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00010E54 File Offset: 0x0000F054
		private static IEnumerator _SetInterval(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			for (;;)
			{
				float end = Time.realtimeSinceStartup + seconds;
				while (Time.realtimeSinceStartup < end)
				{
					yield return 1;
				}
				if (!handle.Running)
				{
					break;
				}
				cb();
			}
			yield break;
			yield break;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00010E94 File Offset: 0x0000F094
		public static object SetTimeout(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			intervalHandle.Couroutine = Coroutines.Run(Coroutines._SetTimeout(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00010EBC File Offset: 0x0000F0BC
		public static void ClearTimeout(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00010EDC File Offset: 0x0000F0DC
		private static IEnumerator _SetTimeout(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			yield return new WaitForSeconds(seconds);
			if (handle.Running)
			{
				cb();
			}
			yield break;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00010F1C File Offset: 0x0000F11C
		public static Coroutine NextFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._NextFrame(cb));
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00010F2C File Offset: 0x0000F12C
		private static IEnumerator _NextFrame(Action cb)
		{
			yield return 1;
			cb();
			yield break;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00010F50 File Offset: 0x0000F150
		public static Coroutine EndOfFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._EndOfFrame(cb));
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00010F60 File Offset: 0x0000F160
		private static IEnumerator _EndOfFrame(Action cb)
		{
			yield return new WaitForEndOfFrame();
			cb();
			yield break;
		}

		// Token: 0x040001E7 RID: 487
		private static CoreCoroutines _this;

		// Token: 0x02000058 RID: 88
		private class IntervalHandle
		{
			// Token: 0x040001E8 RID: 488
			public bool Running = true;

			// Token: 0x040001E9 RID: 489
			public Coroutine Couroutine;
		}
	}
}
