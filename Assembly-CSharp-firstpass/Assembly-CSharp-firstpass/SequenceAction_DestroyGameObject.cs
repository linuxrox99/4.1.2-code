using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[MenuItem(Path = "Actions/Destroy GameObject")]
public class SequenceAction_DestroyGameObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000706 RID: 1798 RVA: 0x00024198 File Offset: 0x00022398
	[Entry]
	public void Destroy()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogWarning("No Target to destroy. Sequence: " + base.Parent.name, new object[0]);
			this.Out.Invoke();
			return;
		}
		global::UnityEngine.Object.Destroy(gameObject);
		this.Out.Invoke();
	}

	// Token: 0x0400043C RID: 1084
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400043D RID: 1085
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
