using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B9 RID: 185
[MenuItem(Path = "Actions/Fail Race")]
public class SequenceAction_FailRace : EB.Sequence.Runtime.Action
{
	// Token: 0x06000568 RID: 1384 RVA: 0x00022400 File Offset: 0x00020600
	[Entry]
	public void FailRace()
	{
		RaceManager.Instance.ForceEndRace();
		if (this.TimeScaleOverride > 0f)
		{
			this.setTimeScaleOverride = true;
		}
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x00022424 File Offset: 0x00020624
	public override bool Update()
	{
		if (!this.setTimeScaleOverride)
		{
			return false;
		}
		GameObject screen = ScreenManager.Instance.GetScreen("PreResultsUI");
		if (screen == null)
		{
			return false;
		}
		screen.SendMessage("SetTimeScaleOverride", this.TimeScaleOverride);
		this.setTimeScaleOverride = false;
		return true;
	}

	// Token: 0x04000500 RID: 1280
	[Property]
	public float TimeScaleOverride;

	// Token: 0x04000501 RID: 1281
	private bool setTimeScaleOverride;
}
