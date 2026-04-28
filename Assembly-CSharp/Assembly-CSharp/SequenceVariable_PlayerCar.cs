using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000179 RID: 377
[MenuItem(Path = "Variables/Player Car", VariableType = typeof(GameObject))]
public class SequenceVariable_PlayerCar : Variable
{
	// Token: 0x170000FE RID: 254
	// (get) Token: 0x0600079C RID: 1948 RVA: 0x0002CDB8 File Offset: 0x0002AFB8
	// (set) Token: 0x0600079D RID: 1949 RVA: 0x0002CE0C File Offset: 0x0002B00C
	public override object Value
	{
		get
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (!(gameObject != null))
			{
				global::EB.Debug.LogError("Cannot find LOCATOR_PLAYER", new object[0]);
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
