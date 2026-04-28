using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000130 RID: 304
[MenuItem(Path = "Actions/Use Main Camera")]
public class SequenceAction_UseMainCamera : EB.Sequence.Runtime.Action
{
	// Token: 0x060006EB RID: 1771 RVA: 0x0002A008 File Offset: 0x00028208
	[Entry]
	public void UseMainCamera()
	{
		GameObject.Find("Main Camera").SendMessage("OnDirectorRelease");
		this.Finished.Invoke();
	}

	// Token: 0x0400068F RID: 1679
	[Trigger]
	public Trigger Finished = new Trigger();
}
