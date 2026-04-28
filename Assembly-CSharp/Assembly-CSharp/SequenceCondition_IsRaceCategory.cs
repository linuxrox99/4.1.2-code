using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000145 RID: 325
[MenuItem(Path = "Conditions/Current Race Is Category")]
public class SequenceCondition_IsRaceCategory : Condition
{
	// Token: 0x0600071F RID: 1823 RVA: 0x0002AF3C File Offset: 0x0002913C
	public override bool Update()
	{
		RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
		RaceDB.RACE_TYPE race_TYPE = RaceDB.RACE_TYPE.DRAG;
		if (this.CheckType)
		{
			race_TYPE = (RaceDB.RACE_TYPE)((int)Enum.Parse(typeof(RaceDB.RACE_TYPE), this.RaceType));
		}
		RaceDB.RACE_MODE race_MODE = RaceDB.RACE_MODE.STORY;
		if (this.CheckMode)
		{
			race_MODE = (RaceDB.RACE_MODE)((int)Enum.Parse(typeof(RaceDB.RACE_MODE), this.RaceMode));
		}
		bool flag = false;
		if (raceData != null)
		{
			if (this.CheckType && this.CheckMode)
			{
				flag = raceData.RaceType == race_TYPE && raceData.raceMode == race_MODE;
			}
			else if (this.CheckType)
			{
				flag = raceData.RaceType == race_TYPE;
			}
			else if (this.CheckMode)
			{
				flag = raceData.raceMode == race_MODE;
			}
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

	// Token: 0x040006DB RID: 1755
	[Property]
	public bool CheckType;

	// Token: 0x040006DC RID: 1756
	[Property]
	public string RaceType;

	// Token: 0x040006DD RID: 1757
	[Property]
	public bool CheckMode;

	// Token: 0x040006DE RID: 1758
	[Property]
	public string RaceMode = string.Empty;

	// Token: 0x040006DF RID: 1759
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006E0 RID: 1760
	[Trigger]
	public Trigger False = new Trigger();
}
