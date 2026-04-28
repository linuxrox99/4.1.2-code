using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FB RID: 251
[MenuItem(Path = "Actions/Set Parent")]
public class SequenceAction_SetParent : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600064F RID: 1615 RVA: 0x00026FEC File Offset: 0x000251EC
	[Entry]
	public void SetParent()
	{
		GameObject gameObject = (GameObject)this.Child.Value;
		GameObject gameObject2 = (GameObject)this.NewParent.Value;
		if (gameObject == null || gameObject2 == null)
		{
			global::EB.Debug.LogError("Missing child or parent", new object[0]);
			return;
		}
		if (gameObject.transform.parent != gameObject2.transform)
		{
			gameObject.transform.parent = gameObject2.transform;
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005D7 RID: 1495
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = Variable.Null;

	// Token: 0x040005D8 RID: 1496
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable NewParent = Variable.Null;

	// Token: 0x040005D9 RID: 1497
	[Trigger]
	public Trigger Finished = new Trigger();
}
