using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013B RID: 315
[MenuItem(Path = "Conditions/Is Class Complete")]
public class SequenceCondition_IsClassComplete : Condition
{
	// Token: 0x06000706 RID: 1798 RVA: 0x0002A618 File Offset: 0x00028818
	public override bool Update()
	{
		if (Profile.Instance != null)
		{
			if (Profile.Instance.IsRaceClassCompleted((MapManager.Class)this._mapClass, (RaceDB.RACE_MODE)this._raceMode))
			{
				this.Complete.Invoke();
			}
			else
			{
				this.NotComplete.Invoke();
			}
		}
		return false;
	}

	// Token: 0x040006B2 RID: 1714
	[Property(MapTo = typeof(MapManager.Class))]
	public int _mapClass = 1;

	// Token: 0x040006B3 RID: 1715
	[Property(MapTo = typeof(RaceDB.RACE_MODE))]
	public int _raceMode = 3;

	// Token: 0x040006B4 RID: 1716
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x040006B5 RID: 1717
	[Trigger]
	public Trigger NotComplete = new Trigger();
}
