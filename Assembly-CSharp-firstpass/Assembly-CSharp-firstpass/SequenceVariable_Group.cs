using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FF RID: 255
[MenuItem(Path = "Variables/Group", VariableType = typeof(GameObject))]
public class SequenceVariable_Group : Variable
{
	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000755 RID: 1877 RVA: 0x00025924 File Offset: 0x00023B24
	// (set) Token: 0x06000756 RID: 1878 RVA: 0x00025934 File Offset: 0x00023B34
	public override object Value
	{
		get
		{
			return this._items.ToArray();
		}
		set
		{
			if (value != null)
			{
				if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object obj in enumerable)
					{
						this._items.Add(obj);
					}
				}
				else
				{
					this._items.Add(value);
				}
			}
			else
			{
				this._items.Clear();
			}
		}
	}

	// Token: 0x040004B1 RID: 1201
	private List<object> _items = new List<object>();
}
