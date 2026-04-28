using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EA RID: 234
[MenuItem(Path = "Actions/New Random")]
public class SequenceAction_NewRandom : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600071C RID: 1820 RVA: 0x000248B4 File Offset: 0x00022AB4
	[Entry]
	public void PickANewOne()
	{
		if (this.Number != null)
		{
			int num = (int)((float)this.Number.Value);
			int num2;
			for (num2 = num; num2 == num; num2 = global::UnityEngine.Random.Range(0, this.PossibleOutcomes.Length))
			{
			}
			this.Number.Value = (float)num2;
			this.Finished.Invoke();
		}
		else
		{
			global::EB.Debug.LogError("Number is null. Parent: " + this.ToString(), new object[0]);
		}
	}

	// Token: 0x0400045C RID: 1116
	[Property]
	public int[] PossibleOutcomes = new int[0];

	// Token: 0x0400045D RID: 1117
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = Variable.Null;

	// Token: 0x0400045E RID: 1118
	[Trigger]
	public Trigger Finished = new Trigger();
}
