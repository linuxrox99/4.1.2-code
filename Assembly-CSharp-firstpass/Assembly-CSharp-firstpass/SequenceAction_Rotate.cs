using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EC RID: 236
[MenuItem(Path = "Actions/Rotate")]
public class SequenceAction_Rotate : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000722 RID: 1826 RVA: 0x00024A90 File Offset: 0x00022C90
	[Entry]
	public void Rotate()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogError("No Target to rotate", new object[0]);
			return;
		}
		gameObject.transform.rotation = Quaternion.Euler(this.X, this.Y, this.Z);
	}

	// Token: 0x04000462 RID: 1122
	[Property]
	public float X;

	// Token: 0x04000463 RID: 1123
	[Property]
	public float Y;

	// Token: 0x04000464 RID: 1124
	[Property]
	public float Z;

	// Token: 0x04000465 RID: 1125
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;
}
