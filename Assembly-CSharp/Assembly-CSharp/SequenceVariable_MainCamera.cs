using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000178 RID: 376
[MenuItem(Path = "Variables/Main Camera", VariableType = typeof(GameObject))]
public class SequenceVariable_MainCamera : Variable
{
	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06000799 RID: 1945 RVA: 0x0002CD80 File Offset: 0x0002AF80
	// (set) Token: 0x0600079A RID: 1946 RVA: 0x0002CDA0 File Offset: 0x0002AFA0
	public override object Value
	{
		get
		{
			if (Camera.main != null)
			{
				return Camera.main.gameObject;
			}
			return null;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
