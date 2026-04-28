using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EE RID: 238
[MenuItem(Path = "Actions/Restart Race")]
public class SequenceAction_RestartRace : EB.Sequence.Runtime.Action
{
	// Token: 0x06000631 RID: 1585 RVA: 0x000268CC File Offset: 0x00024ACC
	[Entry]
	public void Restart()
	{
		ScreenManager.Instance.CloseScreen("HudUI");
		Setup.Instance.Restart();
		this.Out.Invoke();
	}

	// Token: 0x040005B4 RID: 1460
	[Trigger]
	public Trigger Out = new Trigger();
}
