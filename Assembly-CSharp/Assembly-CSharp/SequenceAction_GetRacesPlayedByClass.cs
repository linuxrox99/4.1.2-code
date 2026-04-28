using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C5 RID: 197
[MenuItem(Path = "Actions/Get Races Played By Class")]
public class SequenceAction_GetRacesPlayedByClass : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000587 RID: 1415 RVA: 0x00022B34 File Offset: 0x00020D34
	[Entry]
	public void In()
	{
		if (Profile.Instance != null)
		{
			float num = Profile.Instance.GetRacesPlayedByClass((MapManager.Class)this._mapClass);
			Debug.LogWarning("Races played in class {0} == {1}", new object[]
			{
				(MapManager.Class)this._mapClass,
				num
			});
			if (!this.IncludeRaceWars)
			{
				num -= Profile.Instance.GetRaceWarsPlayedByClass((MapManager.Class)this._mapClass);
			}
			this._racesPlayed.Value = num;
		}
		this.Out.Invoke();
	}

	// Token: 0x04000522 RID: 1314
	[Property(MapTo = typeof(MapManager.Class))]
	public int _mapClass = 1;

	// Token: 0x04000523 RID: 1315
	[Property]
	public bool IncludeRaceWars = true;

	// Token: 0x04000524 RID: 1316
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _racesPlayed = new Variable();

	// Token: 0x04000525 RID: 1317
	[Trigger]
	public Trigger Out = new Trigger();
}
