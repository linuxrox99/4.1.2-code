using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000BB RID: 187
[MenuItem(Path = "Actions/Fire Game Event With Param")]
public class SequenceAction_FireGameEventWithGameObject : EB.Sequence.Runtime.Action
{
	// Token: 0x0600056D RID: 1389 RVA: 0x000224E4 File Offset: 0x000206E4
	[Entry]
	public void FireGameEvent()
	{
		EB.Sequence.Runtime.Event.Activate((GameObject)this.instigator.Value, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x04000503 RID: 1283
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x04000504 RID: 1284
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable instigator = Variable.Null;

	// Token: 0x04000505 RID: 1285
	[Trigger]
	private Trigger Out = new Trigger();
}
