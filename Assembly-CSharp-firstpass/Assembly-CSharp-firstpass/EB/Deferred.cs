using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000063 RID: 99
	public class Deferred : IDisposable
	{
		// Token: 0x0600039B RID: 923 RVA: 0x000116A4 File Offset: 0x0000F8A4
		public Deferred(int capacity)
		{
			this._list = new ArrayList(capacity);
			this._copy = new ArrayList(capacity);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000116C4 File Offset: 0x0000F8C4
		public void Defer(Delegate callback, params object[] args)
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Add(new Deferred.Info
				{
					Callback = callback,
					Args = args
				});
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00011730 File Offset: 0x0000F930
		public void Dispose()
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Clear();
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00011780 File Offset: 0x0000F980
		public void Dispatch()
		{
			ArrayList list = this._list;
			lock (list)
			{
				if (this._list.Count == 0)
				{
					return;
				}
				this._copy.Clear();
				foreach (object obj in this._list)
				{
					this._copy.Add(obj);
				}
				this._list.Clear();
			}
			foreach (object obj2 in this._copy)
			{
				Deferred.Info info = (Deferred.Info)obj2;
				info.Callback.DynamicInvoke(info.Args);
			}
			this._copy.Clear();
		}

		// Token: 0x040001FB RID: 507
		private ArrayList _list;

		// Token: 0x040001FC RID: 508
		private ArrayList _copy;

		// Token: 0x02000064 RID: 100
		private struct Info
		{
			// Token: 0x040001FD RID: 509
			public Delegate Callback;

			// Token: 0x040001FE RID: 510
			public object[] Args;
		}
	}
}
