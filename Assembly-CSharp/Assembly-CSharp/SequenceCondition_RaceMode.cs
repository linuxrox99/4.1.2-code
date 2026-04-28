using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200015B RID: 347
[MenuItem(Path = "Conditions/Race Mode")]
public class SequenceCondition_RaceMode : Condition
{
	// Token: 0x0600074D RID: 1869 RVA: 0x0002BD18 File Offset: 0x00029F18
	public override bool Update()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.raceMode == RaceDB.RACE_MODE.LADDER)
		{
			this.Check1.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.DAILY)
		{
			this.Check2.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			this.Check3.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.STORY)
		{
			this.Check4.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			this.Check5.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.MISC)
		{
			this.Check6.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			this.Check7.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			this.Check8.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			this.Check9.Invoke();
		}
		return false;
	}

	// Token: 0x0400072A RID: 1834
	[Trigger(EditorName = "Ladder")]
	public Trigger Check1 = new Trigger();

	// Token: 0x0400072B RID: 1835
	[Trigger(EditorName = "Daily")]
	public Trigger Check2 = new Trigger();

	// Token: 0x0400072C RID: 1836
	[Trigger(EditorName = "Challenge")]
	public Trigger Check3 = new Trigger();

	// Token: 0x0400072D RID: 1837
	[Trigger(EditorName = "Story")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400072E RID: 1838
	[Trigger(EditorName = "Boss Pink Slip")]
	public Trigger Check5 = new Trigger();

	// Token: 0x0400072F RID: 1839
	[Trigger(EditorName = "Misc")]
	public Trigger Check6 = new Trigger();

	// Token: 0x04000730 RID: 1840
	[Trigger(EditorName = "Online")]
	public Trigger Check7 = new Trigger();

	// Token: 0x04000731 RID: 1841
	[Trigger(EditorName = "Test Track")]
	public Trigger Check8 = new Trigger();

	// Token: 0x04000732 RID: 1842
	[Trigger(EditorName = "Race Wars")]
	public Trigger Check9 = new Trigger();
}
