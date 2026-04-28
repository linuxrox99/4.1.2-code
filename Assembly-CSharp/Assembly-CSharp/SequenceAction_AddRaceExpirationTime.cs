using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AA RID: 170
[MenuItem(Path = "Actions/Add Race Expiration Time")]
public class SequenceAction_AddRaceExpirationTime : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600053F RID: 1343 RVA: 0x000218E4 File Offset: 0x0001FAE4
	[Entry]
	public void AddExpirationTime()
	{
		string text = this._raceId.Value.ToString();
		if (this.AddExpiryTimeIfNotPlayed && Profile.Instance.IsRacePlayed(text))
		{
			this.Done.Invoke();
			return;
		}
		Profile.Instance.AddBossPinkSlipExpiryTime(RaceDB.GetClass(text), Time.Now + Tuning.Instance.BossPinkSlipRaceTimeLimit);
		this.Done.Invoke();
	}

	// Token: 0x040004D6 RID: 1238
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _raceId = Variable.Null;

	// Token: 0x040004D7 RID: 1239
	[Property(MapTo = typeof(RaceDB.RACE_MODE))]
	public int RaceMode = 4;

	// Token: 0x040004D8 RID: 1240
	[Property]
	public bool AddExpiryTimeIfNotPlayed = true;

	// Token: 0x040004D9 RID: 1241
	[Trigger]
	public Trigger Done = new Trigger();
}
