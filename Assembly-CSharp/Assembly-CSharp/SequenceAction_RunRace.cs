using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F0 RID: 240
[MenuItem(Path = "Actions/Run Race")]
public class SequenceAction_RunRace : EB.Sequence.Runtime.Action
{
	// Token: 0x06000637 RID: 1591 RVA: 0x00026980 File Offset: 0x00024B80
	[Entry]
	public void Run()
	{
		string text = this._raceId.Value.ToString();
		Profile.Instance.CurrentRaceId = text;
		Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetClass(text), RaceDB.GetRaceMode(text), RaceDB.RACE_TYPE.DRAG);
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x000269D8 File Offset: 0x00024BD8
	private void StartRace()
	{
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
		Profile.Instance.Save();
	}

	// Token: 0x040005B6 RID: 1462
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _raceId = Variable.Null;

	// Token: 0x040005B7 RID: 1463
	[Trigger]
	public Trigger RaceStarted = new Trigger();
}
