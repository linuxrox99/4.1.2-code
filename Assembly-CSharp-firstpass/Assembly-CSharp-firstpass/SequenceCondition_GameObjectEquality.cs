using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[MenuItem(Path = "Conditions/Game Object Equality")]
public class SequenceCondition_GameObjectEquality : Condition
{
	// Token: 0x0600073F RID: 1855 RVA: 0x000253E4 File Offset: 0x000235E4
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			GameObject gameObject = (GameObject)value;
			GameObject gameObject2 = (GameObject)value2;
			if (gameObject == gameObject2)
			{
				this.Check1.Invoke();
			}
			if (gameObject != gameObject2)
			{
				this.Check2.Invoke();
			}
		}
		else
		{
			global::EB.Debug.Log("Equality test failed, game object A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return false;
	}

	// Token: 0x04000496 RID: 1174
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x04000497 RID: 1175
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x04000498 RID: 1176
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000499 RID: 1177
	[Trigger(EditorName = "A != B")]
	public Trigger Check2 = new Trigger();
}
