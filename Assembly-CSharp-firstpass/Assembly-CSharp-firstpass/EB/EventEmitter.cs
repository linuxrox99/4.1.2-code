using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000068 RID: 104
	public class EventEmitter : IDisposable
	{
		// Token: 0x060003BD RID: 957 RVA: 0x00012264 File Offset: 0x00010464
		public virtual void Dispose()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x000122B4 File Offset: 0x000104B4
		private EventEmitter.Handle Add(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					this._events[name] = arrayList;
				}
				arrayList.Add(cb);
			}
			return new EventEmitter.Handle
			{
				C = cb,
				P = this,
				N = name
			};
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001234C File Offset: 0x0001054C
		private void Call(string name, params object[] pars)
		{
			ArrayList tmp = this._tmp;
			lock (tmp)
			{
				this._tmp.Clear();
				Hashtable events = this._events;
				lock (events)
				{
					ArrayList arrayList = (ArrayList)this._events[name];
					if (arrayList != null)
					{
						foreach (object obj in arrayList)
						{
							this._tmp.Add(obj);
						}
					}
					else
					{
						Debug.Log("EE: no handlers for " + name, new object[0]);
					}
				}
				foreach (object obj2 in this._tmp)
				{
					Delegate @delegate = (Delegate)obj2;
					@delegate.DynamicInvoke(pars);
				}
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000124C8 File Offset: 0x000106C8
		public void Clear()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00012518 File Offset: 0x00010718
		public void RemoveAll(string name)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					arrayList.Clear();
				}
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00012578 File Offset: 0x00010778
		public void Remove(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					if (!arrayList.Contains(cb))
					{
						Debug.LogError("Warning callback not found for name: " + name, new object[0]);
					}
					arrayList.Remove(cb);
				}
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x000125FC File Offset: 0x000107FC
		public void Remove(EventEmitter.Handle handle)
		{
			this.Remove(handle.N, handle.C);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00012614 File Offset: 0x00010814
		public EventEmitter.Handle On(string name, Action callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00012620 File Offset: 0x00010820
		public EventEmitter.Handle On<Arg1>(string name, Action<Arg1> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001262C File Offset: 0x0001082C
		public EventEmitter.Handle On<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00012638 File Offset: 0x00010838
		public EventEmitter.Handle On<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00012644 File Offset: 0x00010844
		public EventEmitter.Handle Once(string name, Action callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action(delegate
			{
				h.Clear();
				callback();
			}));
			return h;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001268C File Offset: 0x0001088C
		public EventEmitter.Handle Once<Arg1>(string name, Action<Arg1> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1>(delegate(Arg1 arg1)
			{
				h.Clear();
				callback(arg1);
			}));
			return h;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000126D4 File Offset: 0x000108D4
		public EventEmitter.Handle Once<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2>(delegate(Arg1 arg1, Arg2 arg2)
			{
				h.Clear();
				callback(arg1, arg2);
			}));
			return h;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001271C File Offset: 0x0001091C
		public EventEmitter.Handle Once<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2, Arg3>(delegate(Arg1 arg1, Arg2 arg2, Arg3 arg3)
			{
				h.Clear();
				callback(arg1, arg2, arg3);
			}));
			return h;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00012764 File Offset: 0x00010964
		public void Emit(string name)
		{
			this.Call(name, new object[0]);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00012774 File Offset: 0x00010974
		public void Emit<Arg1>(string name, Arg1 arg1)
		{
			this.Call(name, new object[] { arg1 });
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001278C File Offset: 0x0001098C
		public void Emit<Arg1, Arg2>(string name, Arg1 arg1, Arg2 arg2)
		{
			this.Call(name, new object[] { arg1, arg2 });
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000127B0 File Offset: 0x000109B0
		public void Emit<Arg1, Arg2, Arg3>(string name, Arg1 arg1, Arg2 arg2, Arg3 arg3)
		{
			this.Call(name, new object[] { arg1, arg2, arg3 });
		}

		// Token: 0x04000200 RID: 512
		private Hashtable _events = new Hashtable();

		// Token: 0x04000201 RID: 513
		private ArrayList _tmp = new ArrayList(16);

		// Token: 0x02000069 RID: 105
		public struct Handle
		{
			// Token: 0x060003D0 RID: 976 RVA: 0x000127DC File Offset: 0x000109DC
			public void Clear()
			{
				if (this.P != null)
				{
					this.P.Remove(this.N, this.C);
					this.P = null;
				}
			}

			// Token: 0x04000202 RID: 514
			public Delegate C;

			// Token: 0x04000203 RID: 515
			public EventEmitter P;

			// Token: 0x04000204 RID: 516
			public string N;
		}
	}
}
