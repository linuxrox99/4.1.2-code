using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CA RID: 202
[MenuItem(Path = "Actions/Grant XP")]
public class SequenceAction_GrantXp : EB.Sequence.Runtime.Action
{
	// Token: 0x06000592 RID: 1426 RVA: 0x00022D60 File Offset: 0x00020F60
	[Entry]
	public void Reward()
	{
		Profile.Instance.AddXP(this.amount);
		this.Finished.Invoke();
	}

	// Token: 0x04000531 RID: 1329
	[Property]
	public int amount;

	// Token: 0x04000532 RID: 1330
	[Trigger]
	public Trigger Finished = new Trigger();
}
