using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000053 RID: 83
	public class Stack<T> : List<T>
	{
		// Token: 0x06000348 RID: 840 RVA: 0x00010B7C File Offset: 0x0000ED7C
		public void Push(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00010B88 File Offset: 0x0000ED88
		public T Peek()
		{
			return this[this.Count - 1];
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00010B98 File Offset: 0x0000ED98
		public T Pop()
		{
			T t = this[this.Count - 1];
			this.RemoveAt(this.Count - 1);
			return t;
		}
	}
}
