using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D1 RID: 209
[MenuItem(Path = "Actions/Link")]
public class SequenceAction_Link : EB.Sequence.Runtime.Action
{
	// Token: 0x060005DF RID: 1503 RVA: 0x00024A78 File Offset: 0x00022C78
	[Entry]
	public void In()
	{
		this.Out.Invoke();
	}

	// Token: 0x0400055E RID: 1374
	[Trigger]
	public Trigger Out = new Trigger();
}
