using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000052 RID: 82
	public class Queue<T> : List<T>
	{
		// Token: 0x06000342 RID: 834 RVA: 0x00010B28 File Offset: 0x0000ED28
		public Queue()
		{
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00010B30 File Offset: 0x0000ED30
		public Queue(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00010B3C File Offset: 0x0000ED3C
		public void Enqueue(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00010B48 File Offset: 0x0000ED48
		public T Peek()
		{
			return this[0];
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00010B54 File Offset: 0x0000ED54
		public T Dequeue()
		{
			T t = this[0];
			this.RemoveAt(0);
			return t;
		}
	}
}
