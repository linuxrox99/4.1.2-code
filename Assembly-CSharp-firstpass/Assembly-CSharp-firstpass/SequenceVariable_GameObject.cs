using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FE RID: 254
[MenuItem(Path = "Variables/GameObject", VariableType = typeof(GameObject))]
public class SequenceVariable_GameObject : Variable
{
	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000752 RID: 1874 RVA: 0x000258F4 File Offset: 0x00023AF4
	// (set) Token: 0x06000753 RID: 1875 RVA: 0x000258FC File Offset: 0x00023AFC
	public override object Value
	{
		get
		{
			return this.GameObject;
		}
		set
		{
			this.GameObject = value as GameObject;
			base.ValueChanged();
		}
	}

	// Token: 0x040004B0 RID: 1200
	private GameObject GameObject;
}
