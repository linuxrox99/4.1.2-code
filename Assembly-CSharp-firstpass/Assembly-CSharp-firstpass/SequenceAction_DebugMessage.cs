using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E2 RID: 226
[MenuItem(Path = "Actions/Print Debug Message")]
public class SequenceAction_DebugMessage : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000704 RID: 1796 RVA: 0x00024158 File Offset: 0x00022358
	[Entry]
	public void Fire()
	{
		Debug.LogWarning(this.Text, new object[0]);
		this.Finished.Invoke();
	}

	// Token: 0x0400043A RID: 1082
	[Property]
	public string Text = string.Empty;

	// Token: 0x0400043B RID: 1083
	[Trigger]
	public Trigger Finished = new Trigger();
}
