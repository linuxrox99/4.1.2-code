using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F1 RID: 241
[MenuItem(Path = "Actions/Set Value")]
public class SequenceAction_SetValue : EB.Sequence.Runtime.Action
{
	// Token: 0x0600072E RID: 1838 RVA: 0x00024F10 File Offset: 0x00023110
	[Entry]
	public void Set()
	{
		this.Target.Value = (float)this.value;
		this.Finished.Invoke();
	}

	// Token: 0x0400047A RID: 1146
	[Property]
	public int value;

	// Token: 0x0400047B RID: 1147
	[Variable(ExpectedType = typeof(float))]
	public Variable Target = Variable.Null;

	// Token: 0x0400047C RID: 1148
	[Trigger]
	public Trigger Finished = new Trigger();
}
