using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C1 RID: 193
[MenuItem(Path = "Actions/Get Last Finished Race Info")]
public class SequenceAction_GetLastFinishedRaceInfo : EB.Sequence.Runtime.Action
{
	// Token: 0x0600057F RID: 1407 RVA: 0x000228A4 File Offset: 0x00020AA4
	[Entry]
	public void Evaluate()
	{
		this._lastRaceId.Value = Profile.Instance.JustFinishedRaceId;
		this._lastRaceClass.Value = RaceDB.GetClass(Profile.Instance.JustFinishedRaceId).ToString();
		this._lastRaceMode.Value = RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId).ToString();
		this._nextPinkSlipRaceId.Value = PinkSlipUI.GetNextPinkSlipRaceId();
		this.Evaluated.Invoke();
	}

	// Token: 0x04000514 RID: 1300
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceId = Variable.Null;

	// Token: 0x04000515 RID: 1301
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceClass = Variable.Null;

	// Token: 0x04000516 RID: 1302
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceMode = Variable.Null;

	// Token: 0x04000517 RID: 1303
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _nextPinkSlipRaceId = Variable.Null;

	// Token: 0x04000518 RID: 1304
	[Trigger]
	public Trigger Evaluated = new Trigger();
}
