using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AB RID: 171
[MenuItem(Path = "Actions/Beginner Sale")]
public class SequenceAction_BeginnerSale : EB.Sequence.Runtime.Action
{
	// Token: 0x06000541 RID: 1345 RVA: 0x00021968 File Offset: 0x0001FB68
	[Entry]
	public void StartBeginnerSale()
	{
		ScreenManager.Instance.OpenPopup("SaleUI", true);
	}

	// Token: 0x040004DA RID: 1242
	[Trigger]
	public Trigger Finished = new Trigger();
}
