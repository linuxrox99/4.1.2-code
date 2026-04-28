using System;
using System.Collections.Generic;
using System.Threading;

namespace EB
{
	// Token: 0x02000094 RID: 148
	public class ThreadPool
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x000186F8 File Offset: 0x000168F8
		public ThreadPool(int maxThreads)
		{
			this._maxThreads = maxThreads;
			this._queue = new Queue<ThreadPool.AsyncTask>(16);
			this._event = new AutoResetEvent(false);
			this.Start();
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00018734 File Offset: 0x00016934
		public ThreadPool.AsyncTask Queue(Action<object> action, object state)
		{
			ThreadPool.AsyncTask asyncTask = new ThreadPool.AsyncTask();
			asyncTask.action = action;
			asyncTask.state = state;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				this._queue.Enqueue(asyncTask);
			}
			this.Wakeup();
			return asyncTask;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000187A0 File Offset: 0x000169A0
		public void Wait()
		{
			while (this.JoinForOne())
			{
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000187B4 File Offset: 0x000169B4
		private bool JoinForOne()
		{
			ThreadPool.AsyncTask asyncTask = null;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				if (this._queue.Count > 0)
				{
					asyncTask = this._queue.Dequeue();
				}
			}
			if (asyncTask == null)
			{
				return false;
			}
			try
			{
				asyncTask.action(asyncTask.state);
			}
			catch (Exception ex)
			{
				asyncTask.exception = ex;
			}
			asyncTask.done = true;
			return true;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00018860 File Offset: 0x00016A60
		private void _Thread()
		{
			try
			{
				Thread.CurrentThread.Name = "threadpool";
			}
			catch
			{
			}
			while (this._running)
			{
				if (!this.JoinForOne())
				{
					this._event.WaitOne();
				}
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000188CC File Offset: 0x00016ACC
		private void Start()
		{
			if (!this._running)
			{
				this._running = true;
				for (int i = 0; i < this._maxThreads; i++)
				{
					Thread thread = new Thread(new ThreadStart(this._Thread), 262144);
					thread.Start();
				}
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00018920 File Offset: 0x00016B20
		private void Wakeup()
		{
			try
			{
				this._event.Set();
			}
			catch
			{
			}
		}

		// Token: 0x040002BA RID: 698
		private readonly int _maxThreads;

		// Token: 0x040002BB RID: 699
		private Queue<ThreadPool.AsyncTask> _queue;

		// Token: 0x040002BC RID: 700
		private AutoResetEvent _event;

		// Token: 0x040002BD RID: 701
		private bool _running;

		// Token: 0x02000095 RID: 149
		public class AsyncTask
		{
			// Token: 0x040002BE RID: 702
			public Exception exception;

			// Token: 0x040002BF RID: 703
			public bool done;

			// Token: 0x040002C0 RID: 704
			public Action<object> action;

			// Token: 0x040002C1 RID: 705
			public object state;
		}
	}
}
