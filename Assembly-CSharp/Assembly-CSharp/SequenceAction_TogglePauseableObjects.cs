using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000117 RID: 279
[MenuItem(Path = "Actions/Toggle Pauseable Objects")]
public class SequenceAction_TogglePauseableObjects : EB.Sequence.Runtime.Action
{
	// Token: 0x0600069E RID: 1694 RVA: 0x00028770 File Offset: 0x00026970
	[Entry]
	public void Pause()
	{
		PauseManager.PauseAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
		this.Paused.Invoke();
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x00028790 File Offset: 0x00026990
	[Entry]
	public void Unpause()
	{
		PauseManager.ResumeAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		this.Unpaused.Invoke();
	}

	// Token: 0x0400062C RID: 1580
	[Trigger]
	public Trigger Paused = new Trigger();

	// Token: 0x0400062D RID: 1581
	[Trigger]
	public Trigger Unpaused = new Trigger();
}
