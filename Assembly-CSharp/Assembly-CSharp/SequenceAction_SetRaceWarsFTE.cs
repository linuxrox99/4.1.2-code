using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000FE RID: 254
[MenuItem(Path = "Actions/Set Race Wars FTE")]
public class SequenceAction_SetRaceWarsFTE : EB.Sequence.Runtime.Action
{
	// Token: 0x06000656 RID: 1622 RVA: 0x000271A8 File Offset: 0x000253A8
	[Entry]
	public void SetFTECompleted()
	{
		RaceWarsManager.Instance.CompletedFTE = true;
		RaceWarsManager.Instance.RuningLastTutorial = false;
		this.Finished.Invoke();
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x000271CC File Offset: 0x000253CC
	[Entry]
	public void SetLastTutorialStarted()
	{
		RaceWarsManager.Instance.RuningLastTutorial = true;
		this.Finished.Invoke();
	}

	// Token: 0x040005DF RID: 1503
	[Trigger]
	public Trigger Finished = new Trigger();
}
