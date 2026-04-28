using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CE RID: 206
[MenuItem(Path = "Actions/Jump To Race")]
public class SequenceAction_JumpToRace : EB.Sequence.Runtime.Action
{
	// Token: 0x060005D7 RID: 1495 RVA: 0x00024648 File Offset: 0x00022848
	[Entry]
	public void Run()
	{
		if (DebugSettings.DemoRaceType != DebugSettings.DEBUG_SETTING_NONE)
		{
			this.StartDemoRace();
			return;
		}
		if (Setup.Instance.RestartRace)
		{
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				this.StartBossPinkSlip.Invoke();
			}
			else
			{
				this.StartRace();
				this.RaceStarted.Invoke();
			}
			return;
		}
		if (Profile.Instance.LastCompletedTutorialId >= 17 && !Setup.Instance.RestartRace)
		{
			this.CannotStartRace.Invoke();
			return;
		}
		string tutorialRaceId = TutorialManager.GetTutorialRaceId(Profile.Instance.GetNextTutorialId());
		if (tutorialRaceId.Equals(string.Empty) && !Setup.Instance.RestartRace)
		{
			this.CannotStartRace.Invoke();
			return;
		}
		Profile.Instance.CurrentRaceId = tutorialRaceId;
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00024734 File Offset: 0x00022934
	private void StartRace()
	{
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Camera.mainCamera.transform.position = new Vector3(Camera.mainCamera.transform.position.x, 400f, Camera.mainCamera.transform.position.z);
		Camera.mainCamera.transform.eulerAngles = new Vector3(90f, -90f, 0f);
		EB.Sequence.Runtime.Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
		Profile.Instance.Save();
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x000247E0 File Offset: 0x000229E0
	private void StartDemoRace()
	{
		switch (DebugSettings.DemoRaceType)
		{
		case 0:
			if (this.DemoJumpToDragRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			Profile.Instance.CurrentRaceId = this.DemoJumpToDragRaceID;
			break;
		case 1:
			if (this.DemoJumpToDriftRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			Profile.Instance.CurrentRaceId = this.DemoJumpToDriftRaceID;
			break;
		case 2:
			if (this.DemoJumpToHeistRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			if (DebugSettings.DemoHeistId == 1)
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID;
			}
			else if (DebugSettings.DemoHeistId == 2)
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID_02;
			}
			else
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID_03;
			}
			break;
		default:
			this.CannotStartRace.Invoke();
			return;
		}
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x04000553 RID: 1363
	[Property]
	public string DemoJumpToDragRaceID = string.Empty;

	// Token: 0x04000554 RID: 1364
	[Property]
	public string DemoJumpToDriftRaceID = string.Empty;

	// Token: 0x04000555 RID: 1365
	[Property]
	public string DemoJumpToHeistRaceID = string.Empty;

	// Token: 0x04000556 RID: 1366
	[Property]
	public string DemoJumpToHeistRaceID_02 = string.Empty;

	// Token: 0x04000557 RID: 1367
	[Property]
	public string DemoJumpToHeistRaceID_03 = string.Empty;

	// Token: 0x04000558 RID: 1368
	[Trigger]
	public Trigger RaceStarted = new Trigger();

	// Token: 0x04000559 RID: 1369
	[Trigger]
	public Trigger CannotStartRace = new Trigger();

	// Token: 0x0400055A RID: 1370
	[Trigger]
	public Trigger StartBossPinkSlip = new Trigger();
}
