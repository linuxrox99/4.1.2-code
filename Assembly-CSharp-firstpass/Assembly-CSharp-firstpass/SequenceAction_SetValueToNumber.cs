using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F2 RID: 242
[MenuItem(Path = "Actions/Set Value to Number")]
public class SequenceAction_SetValueToNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x06000730 RID: 1840 RVA: 0x00024F6C File Offset: 0x0002316C
	[Entry]
	public void Set()
	{
		float num = (float)this.ToThisNumber.Value;
		if (this.clamp)
		{
			num = Mathf.Clamp(num, this.minValue, this.maxValue);
		}
		this.SetThisNumber.Value = num;
		this.Finished.Invoke();
	}

	// Token: 0x0400047D RID: 1149
	[Variable(ExpectedType = typeof(float))]
	public Variable SetThisNumber = Variable.Null;

	// Token: 0x0400047E RID: 1150
	[Variable(ExpectedType = typeof(float))]
	public Variable ToThisNumber = Variable.Null;

	// Token: 0x0400047F RID: 1151
	[Property]
	public bool clamp;

	// Token: 0x04000480 RID: 1152
	[Property]
	public float minValue;

	// Token: 0x04000481 RID: 1153
	[Property]
	public float maxValue;

	// Token: 0x04000482 RID: 1154
	[Trigger]
	public Trigger Finished = new Trigger();
}
