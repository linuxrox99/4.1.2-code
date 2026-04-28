using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014E RID: 334
[MenuItem(Path = "Conditions/Is Trial Track Complete")]
public class SequenceCondition_IsTrialTrackComplete : Condition
{
	// Token: 0x06000733 RID: 1843 RVA: 0x0002B508 File Offset: 0x00029708
	public override bool Update()
	{
		if (!(Profile.Instance != null) || !(TournamentCarUseTracker.Instance != null) || TournamentManager.Instance.Latest == null)
		{
			return true;
		}
		if (!TournamentManager.Instance.Latest.IsActive() || !TournamentManager.Instance.Latest.isTestTrackEvent)
		{
			this.NoEvent.Invoke();
			return false;
		}
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId))
		{
			this.Complete.Invoke();
			return false;
		}
		this.NotComplete.Invoke();
		return false;
	}

	// Token: 0x040006FA RID: 1786
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x040006FB RID: 1787
	[Trigger]
	public Trigger NotComplete = new Trigger();

	// Token: 0x040006FC RID: 1788
	[Trigger]
	public Trigger NoEvent = new Trigger();
}
