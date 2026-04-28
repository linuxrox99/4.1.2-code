using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E5 RID: 229
[MenuItem(Path = "Actions/Override PinkSlip PI")]
public class SequenceAction_OverridePinkSlipPI : EB.Sequence.Runtime.Action
{
	// Token: 0x06000613 RID: 1555 RVA: 0x000255E0 File Offset: 0x000237E0
	[Entry]
	public void Run()
	{
		string nextPinkSlipRaceId = PinkSlipUI.GetNextPinkSlipRaceId();
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(nextPinkSlipRaceId);
		raceDB.OverrideAICarType(RaceDB.CAR_TYPE.PINK_SLIP_MATCHED);
		this.OnComplete.Invoke();
	}

	// Token: 0x04000586 RID: 1414
	[Trigger]
	public Trigger OnComplete = new Trigger();
}
