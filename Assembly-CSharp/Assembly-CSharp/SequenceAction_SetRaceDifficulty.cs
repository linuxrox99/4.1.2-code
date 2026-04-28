using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000FD RID: 253
[MenuItem(Path = "Actions/Set Race Difficulty")]
public class SequenceAction_SetRaceDifficulty : EB.Sequence.Runtime.Action
{
	// Token: 0x06000654 RID: 1620 RVA: 0x00027148 File Offset: 0x00025348
	[Entry]
	public void Set()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(this._raceId);
		raceDB.SetDifficulty(this._difficulty);
		if (this._time > 0f)
		{
			raceDB.aiTargetTime = this._time;
		}
		this.Out.Invoke();
	}

	// Token: 0x040005DB RID: 1499
	[Property]
	public string _raceId;

	// Token: 0x040005DC RID: 1500
	[Property]
	public string _difficulty;

	// Token: 0x040005DD RID: 1501
	[Property]
	public float _time = -1f;

	// Token: 0x040005DE RID: 1502
	[Trigger]
	public Trigger Out = new Trigger();
}
