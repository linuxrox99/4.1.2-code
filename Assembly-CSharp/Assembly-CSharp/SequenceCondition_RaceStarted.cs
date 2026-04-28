using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200015C RID: 348
[MenuItem(Path = "Conditions/Race Started")]
public class SequenceCondition_RaceStarted : Condition
{
	// Token: 0x0600074F RID: 1871 RVA: 0x0002BE4C File Offset: 0x0002A04C
	public override bool Update()
	{
		if (RaceManager.Instance.RaceStarted)
		{
			this.RaceStarted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.RaceNotStarted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000733 RID: 1843
	[Trigger(EditorName = "Race Started")]
	public Trigger RaceStarted = new Trigger();

	// Token: 0x04000734 RID: 1844
	[Trigger(EditorName = "Race Not Started")]
	public Trigger RaceNotStarted = new Trigger();

	// Token: 0x04000735 RID: 1845
	[Property]
	public bool onlyTriggerOnce;
}
