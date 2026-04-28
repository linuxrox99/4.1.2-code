using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000DA RID: 218
[MenuItem(Path = "Actions/Modify PinkSlip Race Counter")]
public class SequenceAction_ModifyPinkSlipRaceCounter : EB.Sequence.Runtime.Action
{
	// Token: 0x060005F5 RID: 1525 RVA: 0x00024CD0 File Offset: 0x00022ED0
	[Entry]
	public void Increment()
	{
		Profile.Instance.IncrementPinkSlipRaceCounter();
		this.Finished.Invoke();
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00024CE8 File Offset: 0x00022EE8
	[Entry]
	public void Reset()
	{
		Profile.Instance.ResetPinkSlipRaceCounter();
		this.Finished.Invoke();
	}

	// Token: 0x0400056D RID: 1389
	[Trigger]
	public Trigger Finished = new Trigger();
}
