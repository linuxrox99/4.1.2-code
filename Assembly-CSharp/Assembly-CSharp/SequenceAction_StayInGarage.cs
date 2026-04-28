using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000107 RID: 263
[MenuItem(Path = "Actions/Stay In Garage If Race Complete")]
public class SequenceAction_StayInGarage : EB.Sequence.Runtime.Action
{
	// Token: 0x06000671 RID: 1649 RVA: 0x00027CD4 File Offset: 0x00025ED4
	[Entry]
	public void CheckStayInGarage()
	{
		if (this.RaceIdToCheck != string.Empty)
		{
			bool flag = Profile.Instance.IsRaceWon(this.RaceIdToCheck);
			if (flag)
			{
				UserGuideManager.Instance.ShouldStayInGarage = true;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000603 RID: 1539
	[Property]
	public string RaceIdToCheck = string.Empty;

	// Token: 0x04000604 RID: 1540
	[Trigger(EditorName = "On Checked")]
	public Trigger Out = new Trigger();
}
