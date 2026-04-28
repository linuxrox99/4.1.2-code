using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000C8 RID: 200
[MenuItem(Path = "Actions/Grant CarTokens")]
public class SequenceAction_GrantCarTokens : EB.Sequence.Runtime.Action
{
	// Token: 0x0600058D RID: 1421 RVA: 0x00022CC0 File Offset: 0x00020EC0
	[Entry]
	public void Reward()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.InventoryManager.AddItem("ct", this.TokenAmount);
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x00022D00 File Offset: 0x00020F00
	[Entry]
	public void OnInventoryUpdated()
	{
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Finished.Invoke();
	}

	// Token: 0x0400052D RID: 1325
	[Property]
	public int TokenAmount;

	// Token: 0x0400052E RID: 1326
	[Trigger]
	public Trigger Finished = new Trigger();
}
