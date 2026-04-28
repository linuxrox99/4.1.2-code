using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000172 RID: 370
[MenuItem(Path = "Variables/AI Car", VariableType = typeof(GameObject))]
public class SequenceVariable_AICar : Variable
{
	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000787 RID: 1927 RVA: 0x0002CC30 File Offset: 0x0002AE30
	// (set) Token: 0x06000788 RID: 1928 RVA: 0x0002CC84 File Offset: 0x0002AE84
	public override object Value
	{
		get
		{
			GameObject gameObject = GameObject.Find("LOCATOR_AI");
			if (!(gameObject != null))
			{
				global::EB.Debug.LogError("Cannot find LOCATOR_AI", new object[0]);
				return null;
			}
			CarEngine componentInChildren = gameObject.GetComponentInChildren<CarEngine>();
			if (componentInChildren == null)
			{
				return null;
			}
			return componentInChildren.gameObject;
		}
		set
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
