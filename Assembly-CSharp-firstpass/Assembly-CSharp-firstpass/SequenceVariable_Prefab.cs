using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000102 RID: 258
[MenuItem(Path = "Variables/Prefab", VariableType = typeof(GameObject))]
public class SequenceVariable_Prefab : Variable
{
	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000763 RID: 1891 RVA: 0x00025BE0 File Offset: 0x00023DE0
	// (set) Token: 0x06000764 RID: 1892 RVA: 0x00025BE8 File Offset: 0x00023DE8
	public override object Value
	{
		get
		{
			return this.Prefab;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x040004B7 RID: 1207
	[Property]
	public GameObject Prefab;
}
