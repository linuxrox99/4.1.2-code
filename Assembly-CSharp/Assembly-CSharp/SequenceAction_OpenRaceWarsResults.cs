using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E0 RID: 224
[MenuItem(Path = "Actions/Open Race Wars Results")]
public class SequenceAction_OpenRaceWarsResults : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000606 RID: 1542 RVA: 0x00025240 File Offset: 0x00023440
	[Entry]
	public void Open()
	{
		global::EB.Debug.Log("About to open the race wars results screen!!!!!!", new object[0]);
		GameObject gameObject = ScreenManager.Instance.OpenScreen("RaceWarsResultsUI", false);
		if (gameObject != null)
		{
			RaceWarsResultsUI component = gameObject.GetComponent<RaceWarsResultsUI>();
			if (component != null)
			{
				component.Callback = delegate(RaceWarsResultsUI.RACEWARS_RESULT_ACTION resultAction)
				{
					if (resultAction == RaceWarsResultsUI.RACEWARS_RESULT_ACTION.NEXT)
					{
						this.OnNext.Invoke();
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
	}

	// Token: 0x04000579 RID: 1401
	[Trigger]
	public Trigger OnNext = new Trigger();
}
