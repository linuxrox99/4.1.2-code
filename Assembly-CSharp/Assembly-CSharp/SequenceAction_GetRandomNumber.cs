using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C6 RID: 198
[MenuItem(Path = "Actions/Get Random Number")]
public class SequenceAction_GetRandomNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x06000589 RID: 1417 RVA: 0x00022BF0 File Offset: 0x00020DF0
	[Entry]
	public void In()
	{
		this.Number.Value = Mathf.RoundToInt(global::UnityEngine.Random.Range(this.Min, this.Max));
		this.Out.Invoke();
	}

	// Token: 0x04000526 RID: 1318
	[Property]
	public float Min;

	// Token: 0x04000527 RID: 1319
	[Property]
	public float Max = 1f;

	// Token: 0x04000528 RID: 1320
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = new Variable();

	// Token: 0x04000529 RID: 1321
	[Trigger]
	public Trigger Out = new Trigger();
}
