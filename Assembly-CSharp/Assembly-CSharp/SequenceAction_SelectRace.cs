using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F3 RID: 243
[MenuItem(Path = "Actions/Select Race")]
public class SequenceAction_SelectRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600063F RID: 1599 RVA: 0x00026BFC File Offset: 0x00024DFC
	[Entry]
	public void Select()
	{
		Profile.Instance.CurrentRaceId = this._raceId;
		if (MapUI.Instance != null)
		{
			MapUI.Instance.UpdateRaceInfo(RaceDB.GetRaceDB(this._raceId));
		}
		Profile.Instance.CurrentMapId = this._mapId;
		if (UICameraController.Instance != null)
		{
			UICameraController.Instance.UpdateMapUI(MapManager.Instance.FindChild(Profile.Instance.CurrentMapId), this._updateCamera);
		}
		Profile.Instance.Save();
		this.Out.Invoke();
	}

	// Token: 0x040005C0 RID: 1472
	[Property]
	public string _raceId = "e_story_01";

	// Token: 0x040005C1 RID: 1473
	[Property]
	public string _mapId = "e_story_01";

	// Token: 0x040005C2 RID: 1474
	[Property]
	public bool _updateCamera = true;

	// Token: 0x040005C3 RID: 1475
	[Trigger]
	public Trigger Out = new Trigger();
}
