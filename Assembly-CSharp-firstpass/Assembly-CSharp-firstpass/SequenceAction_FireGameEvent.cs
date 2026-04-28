using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E5 RID: 229
[MenuItem(Path = "Actions/Fire Game Event")]
public class SequenceAction_FireGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x0600070A RID: 1802 RVA: 0x000242B4 File Offset: 0x000224B4
	[Entry]
	public void FireGameEvent()
	{
		Event.Activate(null, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x04000442 RID: 1090
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x04000443 RID: 1091
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
