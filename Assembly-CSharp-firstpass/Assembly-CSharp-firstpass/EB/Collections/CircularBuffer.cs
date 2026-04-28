using System;
using System.Collections;

namespace EB.Collections
{
	// Token: 0x02000055 RID: 85
	public class CircularBuffer : IEnumerable
	{
		// Token: 0x0600034C RID: 844 RVA: 0x00010BDC File Offset: 0x0000EDDC
		public CircularBuffer(int size)
		{
			this._buffer = new object[size];
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00010BF0 File Offset: 0x0000EDF0
		public void Clear()
		{
			this._head = (this._tail = 0);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00010C10 File Offset: 0x0000EE10
		public int Count
		{
			get
			{
				return (this._tail + this._buffer.Length - this._head) % this._buffer.Length;
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00010C34 File Offset: 0x0000EE34
		public object[] ToArray()
		{
			object[] array = new object[this.Count];
			for (int i = 0; i < array.Length; i++)
			{
				int num = (this._head + i) % this._buffer.Length;
				array[i] = this._buffer[num];
			}
			return array;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010C80 File Offset: 0x0000EE80
		public void Push(object obj)
		{
			this._buffer[this._tail] = obj;
			this._tail = (this._tail + 1) % this._buffer.Length;
			if (this._tail == this._head)
			{
				this._head = (this._head + 1) % this._buffer.Length;
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00010CDC File Offset: 0x0000EEDC
		public IEnumerator GetEnumerator()
		{
			for (int i = this._head; i != this._tail; i = (i + 1) % this._buffer.Length)
			{
				yield return this._buffer[i];
			}
			yield break;
		}

		// Token: 0x040001E4 RID: 484
		private object[] _buffer;

		// Token: 0x040001E5 RID: 485
		private int _head;

		// Token: 0x040001E6 RID: 486
		private int _tail;
	}
}
