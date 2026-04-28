using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000156 RID: 342
[MenuItem(Path = "Conditions/Player Finished Race In Game")]
public class SequenceCondition_PlayerFinishedRaceInGame : Condition
{
	// Token: 0x06000743 RID: 1859 RVA: 0x0002B9DC File Offset: 0x00029BDC
	public override bool Update()
	{
		bool flag = false;
		if (Profile.Instance != null && !string.IsNullOrEmpty(Profile.Instance.JustfinishedRaceIdInGame))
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

	// Token: 0x0400071C RID: 1820
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x0400071D RID: 1821
	[Trigger]
	public Trigger False = new Trigger();
}
