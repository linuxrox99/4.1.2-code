using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200017E RID: 382
[MenuItem(Path = "Variables/Scene Object", VariableType = typeof(GameObject))]
public class SequenceVariable_SceneObject : Variable
{
	// Token: 0x17000102 RID: 258
	// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0002CEE4 File Offset: 0x0002B0E4
	// (set) Token: 0x060007A9 RID: 1961 RVA: 0x0002CF0C File Offset: 0x0002B10C
	public override object Value
	{
		get
		{
			if (GameObject.Find(this.Name) != null)
			{
				return GameObject.Find(this.Name);
			}
			return null;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x04000782 RID: 1922
	[Property]
	public string Name = string.Empty;
}
