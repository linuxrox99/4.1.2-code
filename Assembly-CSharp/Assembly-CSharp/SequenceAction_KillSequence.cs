using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CF RID: 207
[MenuItem(Path = "Actions/Kill Sequence")]
public class SequenceAction_KillSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x060005DB RID: 1499 RVA: 0x00024914 File Offset: 0x00022B14
	[Entry]
	public void Destroy()
	{
		if (base.Parent != null)
		{
			base.Parent.KillSequence();
		}
	}
}
