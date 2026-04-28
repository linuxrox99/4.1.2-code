using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001B4 RID: 436
	public abstract class EndPoint : IDisposable
	{
		// Token: 0x06000D59 RID: 3417 RVA: 0x000396C8 File Offset: 0x000378C8
		public EndPoint(string url, EndPointOptions options)
		{
			this.Url = url;
			this.Options = options;
			if (Hub.Instance != null)
			{
				Hub.Instance.OnUpdate += this.Update;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x00039710 File Offset: 0x00037910
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x00039718 File Offset: 0x00037918
		public EndPointOptions Options { get; private set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00039724 File Offset: 0x00037924
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0003972C File Offset: 0x0003792C
		public string Url { get; private set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00039738 File Offset: 0x00037938
		protected bool HasInternetConnectivity
		{
			get
			{
				return Application.internetReachability != NetworkReachability.NotReachable;
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00039748 File Offset: 0x00037948
		public virtual void StartKeepAlive()
		{
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0003974C File Offset: 0x0003794C
		public virtual void StopKeepAlive()
		{
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00039750 File Offset: 0x00037950
		public virtual void Dispose()
		{
			try
			{
				if (Hub.Instance != null)
				{
					Hub.Instance.OnUpdate -= this.Update;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x000397AC File Offset: 0x000379AC
		public virtual void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x000397B4 File Offset: 0x000379B4
		public virtual Request Get(string path)
		{
			return new Request(this.Url + path, false);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x000397C8 File Offset: 0x000379C8
		public virtual Request Post(string path)
		{
			return new Request(this.Url + path, true);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x000397DC File Offset: 0x000379DC
		public virtual void AddData(string key, string value)
		{
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x000397E0 File Offset: 0x000379E0
		public virtual string GetData(string key)
		{
			return string.Empty;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000397E8 File Offset: 0x000379E8
		public virtual void Update()
		{
		}

		// Token: 0x06000D68 RID: 3432
		public abstract int Service(Request request, Action<Response> callback);

		// Token: 0x06000D69 RID: 3433
		public abstract bool IsDone(int requestId);

		// Token: 0x06000D6A RID: 3434 RVA: 0x000397EC File Offset: 0x000379EC
		public Coroutine ServiceCoroutine(Request request, Action<Response> callback)
		{
			int num = this.Service(request, callback);
			return this.Wait(num);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0003980C File Offset: 0x00037A0C
		public Coroutine Wait(int requestId)
		{
			return Coroutines.Run(this._Wait(requestId));
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0003981C File Offset: 0x00037A1C
		private IEnumerator _Wait(int requestId)
		{
			while (!this.IsDone(requestId))
			{
				yield return 1;
			}
			yield break;
		}
	}
}
