using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000272 RID: 626
public class BetterList<T>
{
	// Token: 0x0600125C RID: 4700 RVA: 0x00050658 File Offset: 0x0004E858
	public IEnumerator<T> GetEnumerator()
	{
		if (this.buffer != null)
		{
			for (int i = 0; i < this.size; i++)
			{
				yield return this.buffer[i];
			}
		}
		yield break;
	}

	// Token: 0x170002F8 RID: 760
	public T this[int i]
	{
		get
		{
			return this.buffer[i];
		}
		set
		{
			this.buffer[i] = value;
		}
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x00050694 File Offset: 0x0004E894
	private void AllocateMore()
	{
		T[] array = ((this.buffer == null) ? new T[32] : new T[Mathf.Max(this.buffer.Length << 1, 32)]);
		if (this.buffer != null && this.size > 0)
		{
			this.buffer.CopyTo(array, 0);
		}
		this.buffer = array;
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x000506FC File Offset: 0x0004E8FC
	private void Trim()
	{
		if (this.size > 0)
		{
			if (this.size < this.buffer.Length)
			{
				T[] array = new T[this.size];
				for (int i = 0; i < this.size; i++)
				{
					array[i] = this.buffer[i];
				}
				this.buffer = array;
			}
		}
		else
		{
			this.buffer = null;
		}
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x00050774 File Offset: 0x0004E974
	public void Clear()
	{
		this.size = 0;
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x00050780 File Offset: 0x0004E980
	public void Add(T item)
	{
		if (this.buffer == null || this.size == this.buffer.Length)
		{
			this.AllocateMore();
		}
		this.buffer[this.size++] = item;
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x000507D0 File Offset: 0x0004E9D0
	public void Copy(BetterList<T> list)
	{
		this.Copy(list.buffer, list.size);
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x000507E4 File Offset: 0x0004E9E4
	public void Copy(T[] items, int count)
	{
		if (items == null)
		{
			return;
		}
		if (this.buffer == null || this.buffer.Length < this.size + count)
		{
			int num = Mathf.NextPowerOfTwo(this.size + count);
			T[] array = new T[num];
			if (this.buffer != null)
			{
				Array.Copy(this.buffer, array, this.size);
			}
			this.buffer = array;
		}
		Array.Copy(items, 0, this.buffer, this.size, count);
		this.size += count;
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x00050874 File Offset: 0x0004EA74
	public void Insert(int index, T item)
	{
		if (this.buffer == null || this.size == this.buffer.Length)
		{
			this.AllocateMore();
		}
		if (index < this.size)
		{
			for (int i = this.size; i > index; i--)
			{
				this.buffer[i] = this.buffer[i - 1];
			}
			this.buffer[index] = item;
			this.size++;
		}
		else
		{
			this.Add(item);
		}
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x0005090C File Offset: 0x0004EB0C
	public bool Contains(T item)
	{
		if (this.buffer == null)
		{
			return false;
		}
		for (int i = 0; i < this.size; i++)
		{
			if (this.buffer[i].Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x00050964 File Offset: 0x0004EB64
	public bool Remove(T item)
	{
		if (this.buffer != null)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.size; i++)
			{
				if (@default.Equals(this.buffer[i], item))
				{
					this.size--;
					this.buffer[i] = default(T);
					for (int j = i; j < this.size; j++)
					{
						this.buffer[j] = this.buffer[j + 1];
					}
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x00050A08 File Offset: 0x0004EC08
	public void RemoveAt(int index)
	{
		if (this.buffer != null && index < this.size)
		{
			this.size--;
			this.buffer[index] = default(T);
			for (int i = index; i < this.size; i++)
			{
				this.buffer[i] = this.buffer[i + 1];
			}
		}
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x00050A80 File Offset: 0x0004EC80
	public T[] ToArray()
	{
		this.Trim();
		return this.buffer;
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x00050A90 File Offset: 0x0004EC90
	public void Sort(Comparison<T> comparer)
	{
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 1; i < this.size; i++)
			{
				if (comparer(this.buffer[i - 1], this.buffer[i]) > 0)
				{
					T t = this.buffer[i];
					this.buffer[i] = this.buffer[i - 1];
					this.buffer[i - 1] = t;
					flag = true;
				}
			}
		}
	}

	// Token: 0x04000AE4 RID: 2788
	public T[] buffer;

	// Token: 0x04000AE5 RID: 2789
	public int size;
}
