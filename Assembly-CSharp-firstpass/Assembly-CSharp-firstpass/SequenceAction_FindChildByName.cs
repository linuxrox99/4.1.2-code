using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E4 RID: 228
[MenuItem(Path = "Actions/Find Child By Name")]
public class SequenceAction_FindChildByName : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000708 RID: 1800 RVA: 0x00024240 File Offset: 0x00022440
	[Entry]
	public void In()
	{
		GameObject value = this.Parent.GetValue<GameObject>();
		if (value != null)
		{
			this.Child.Value = Util.GetObjectExactMatch(this.Parent.GetValue<GameObject>(), this.Name);
		}
		this.Out.Invoke();
	}

	// Token: 0x0400043E RID: 1086
	[Variable(ExpectedType = typeof(GameObject))]
	public new Variable Parent = new Variable();

	// Token: 0x0400043F RID: 1087
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = new Variable();

	// Token: 0x04000440 RID: 1088
	[Property]
	public string Name = string.Empty;

	// Token: 0x04000441 RID: 1089
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
