using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200015D RID: 349
[MenuItem(Path = "Conditions/Race Type")]
public class SequenceCondition_RaceType : Condition
{
	// Token: 0x06000751 RID: 1873 RVA: 0x0002BF0C File Offset: 0x0002A10C
	public override bool Update()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			this.Check1.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT)
		{
			this.Check2.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this.Check3.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			this.Check4.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.LAP)
		{
			this.Check5.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this.Check6.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.Check7.Invoke();
		}
		return false;
	}

	// Token: 0x04000736 RID: 1846
	[Trigger(EditorName = "Drag")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000737 RID: 1847
	[Trigger(EditorName = "Drift")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000738 RID: 1848
	[Trigger(EditorName = "Warehouse")]
	public Trigger Check3 = new Trigger();

	// Token: 0x04000739 RID: 1849
	[Trigger(EditorName = "Heist")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400073A RID: 1850
	[Trigger(EditorName = "Lap")]
	public Trigger Check5 = new Trigger();

	// Token: 0x0400073B RID: 1851
	[Trigger(EditorName = "Speed Trap")]
	public Trigger Check6 = new Trigger();

	// Token: 0x0400073C RID: 1852
	[Trigger(EditorName = "Drift Lap")]
	public Trigger Check7 = new Trigger();
}
