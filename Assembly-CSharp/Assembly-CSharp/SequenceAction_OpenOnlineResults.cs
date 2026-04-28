using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DF RID: 223
[MenuItem(Path = "Actions/Open Online Results")]
public class SequenceAction_OpenOnlineResults : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000602 RID: 1538 RVA: 0x00025104 File Offset: 0x00023304
	[Entry]
	public void Open()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("OnlineResultsUI", false);
		if (gameObject != null)
		{
			OnlineResultsUI component = gameObject.GetComponent<OnlineResultsUI>();
			if (component != null)
			{
				component.Callback = delegate(OnlineResultsUI.ONLINE_RESULT_ACTION resultAction)
				{
					if (resultAction == OnlineResultsUI.ONLINE_RESULT_ACTION.NEXT)
					{
						this.OnNext.Invoke();
					}
					else
					{
						this.RestartOnlineRace();
					}
				};
				return;
			}
			global::EB.Debug.LogWarning("Cannot find screen script in object!", new object[0]);
		}
		else
		{
			global::EB.Debug.LogWarning("ScreenManager returned a null object!", new object[0]);
		}
		this.OnNext.Invoke();
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x00025184 File Offset: 0x00023384
	private void RestartOnlineRace()
	{
		bool flag = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE && Tuning.Instance.UseOnlineFuel;
		bool flag2;
		if (flag)
		{
			flag2 = Profile.Instance.UseOnlineFuel(1, Profile.Instance.CurrentRaceId, true);
		}
		else
		{
			flag2 = Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId, true, false);
		}
		if (flag2)
		{
			OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
			Setup.Instance.Restart();
		}
	}

	// Token: 0x04000578 RID: 1400
	[Trigger]
	public Trigger OnNext = new Trigger();
}
