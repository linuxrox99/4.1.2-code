using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200017D RID: 381
	public abstract class Manager : IDisposable
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0003395C File Offset: 0x00031B5C
		protected Hub Hub
		{
			get
			{
				return Hub.Instance;
			}
		}

		// Token: 0x06000B5C RID: 2908
		public abstract void Initialize(Config config);

		// Token: 0x06000B5D RID: 2909 RVA: 0x00033964 File Offset: 0x00031B64
		protected Coroutine StartCoroutine(IEnumerator fn)
		{
			return this.Hub.StartCoroutine(fn);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00033974 File Offset: 0x00031B74
		public virtual void OnLoggedIn()
		{
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00033978 File Offset: 0x00031B78
		public virtual void OnEnteredBackground()
		{
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0003397C File Offset: 0x00031B7C
		public virtual void OnEnteredForeground()
		{
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00033980 File Offset: 0x00031B80
		public virtual void Async(string message, object payload)
		{
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00033984 File Offset: 0x00031B84
		public virtual void Dispose()
		{
		}
	}
}
