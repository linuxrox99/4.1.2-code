using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BC RID: 188
[MenuItem(Path = "Actions/Fire Generic Game Event")]
public class SequenceAction_FireGenericGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x0600056F RID: 1391 RVA: 0x00022550 File Offset: 0x00020750
	[Entry]
	public void FireGameEvent()
	{
		SequenceEvent_GenericGameEvent.GenericGameEventTarget genericGameEventTarget = new SequenceEvent_GenericGameEvent.GenericGameEventTarget(this.gameEventName, this.instigator);
		Event.Activate(null, genericGameEventTarget, typeof(SequenceEvent_GenericGameEvent));
		this.Out.Invoke();
	}

	// Token: 0x04000506 RID: 1286
	[Property]
	public string gameEventName = string.Empty;

	// Token: 0x04000507 RID: 1287
	[Variable(ExpectedType = typeof(object), Direction = Direction.Out)]
	public Variable instigator = Variable.Null;

	// Token: 0x04000508 RID: 1288
	[Trigger]
	private Trigger Out = new Trigger();
}
