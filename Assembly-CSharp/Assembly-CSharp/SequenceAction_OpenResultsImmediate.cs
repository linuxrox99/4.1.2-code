using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E1 RID: 225
[MenuItem(Path = "Actions/Open Results Immediate")]
public class SequenceAction_OpenResultsImmediate : EB.Sequence.Runtime.Action
{
	// Token: 0x06000609 RID: 1545 RVA: 0x000252F0 File Offset: 0x000234F0
	[Entry]
	public void Open()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("PreResultsUI");
		if (screen != null)
		{
			screen.SendMessage("OpenResultsUIImmediate");
		}
		this.Out.Invoke();
	}

	// Token: 0x0400057A RID: 1402
	[Trigger]
	public Trigger Out = new Trigger();
}
