using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C9 RID: 201
[MenuItem(Path = "Actions/Grant Currency")]
public class SequenceAction_GrantCurrency : EB.Sequence.Runtime.Action
{
	// Token: 0x06000590 RID: 1424 RVA: 0x00022D2C File Offset: 0x00020F2C
	[Entry]
	public void Reward()
	{
		Profile.Instance.AddSoftCurrency(this.SoftAmount);
		this.Finished.Invoke();
	}

	// Token: 0x0400052F RID: 1327
	[Property]
	public int SoftAmount;

	// Token: 0x04000530 RID: 1328
	[Trigger]
	public Trigger Finished = new Trigger();
}
