using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014A RID: 330
[MenuItem(Path = "Conditions/Is Race Wars Trials Running")]
public class SequenceCondition_IsRaceWarsTrialsRunning : Condition
{
	// Token: 0x0600072B RID: 1835 RVA: 0x0002B2DC File Offset: 0x000294DC
	public override bool Update()
	{
		bool flag = false;
		if (TournamentManager.Instance != null && TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && TournamentManager.Instance.Latest.isTestTrackEvent)
		{
			flag = true;
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040006EE RID: 1774
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006EF RID: 1775
	[Trigger]
	public Trigger False = new Trigger();
}
