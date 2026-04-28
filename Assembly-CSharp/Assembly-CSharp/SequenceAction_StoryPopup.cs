using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000109 RID: 265
[MenuItem(Path = "Actions/Story Popup")]
public class SequenceAction_StoryPopup : EB.Sequence.Runtime.Action
{
	// Token: 0x06000675 RID: 1653 RVA: 0x00027DE0 File Offset: 0x00025FE0
	[Entry]
	public void ShowStoryPopup()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (this._popupType == 0)
		{
			if (raceDB.popupStartRace.Equals(string.Empty))
			{
				Event.Activate(null, "OnStartRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
				return;
			}
		}
		else if (raceDB.popupEndRace.Equals(string.Empty))
		{
			Event.Activate(null, "OnEndRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
			return;
		}
		ScreenManager.Instance.OpenPopup("StoryPopupUI", true);
	}

	// Token: 0x04000608 RID: 1544
	[Property(MapTo = typeof(SequenceAction_StoryPopup.STORY_POPUP_TYPE))]
	public int _popupType;

	// Token: 0x0200010A RID: 266
	private enum STORY_POPUP_TYPE
	{
		// Token: 0x0400060A RID: 1546
		START_RACE,
		// Token: 0x0400060B RID: 1547
		END_RACE
	}
}
