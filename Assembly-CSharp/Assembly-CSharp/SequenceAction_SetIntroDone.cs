using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F7 RID: 247
[MenuItem(Path = "Actions/Set Intro Done")]
public class SequenceAction_SetIntroDone : EB.Sequence.Runtime.Action
{
	// Token: 0x06000647 RID: 1607 RVA: 0x00026E38 File Offset: 0x00025038
	[Entry]
	public void Done()
	{
		Setup.Instance.introDone = true;
	}
}
