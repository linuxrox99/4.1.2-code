using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200012F RID: 303
[MenuItem(Path = "Actions/Use Director Camera")]
public class SequenceAction_UseDirector : EB.Sequence.Runtime.Action
{
	// Token: 0x060006E9 RID: 1769 RVA: 0x00029FD0 File Offset: 0x000281D0
	[Entry]
	public void UseDirectorCamera()
	{
		GameObject.Find("Main Camera").BroadcastMessage("OnDirectorControl");
		this.Finished.Invoke();
	}

	// Token: 0x0400068E RID: 1678
	[Trigger]
	public Trigger Finished = new Trigger();
}
