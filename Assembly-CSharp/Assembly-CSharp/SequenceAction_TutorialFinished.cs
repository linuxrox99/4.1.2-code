using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000123 RID: 291
[MenuItem(Path = "Actions/Tutorial Finished")]
public class SequenceAction_TutorialFinished : EB.Sequence.Runtime.Action
{
	// Token: 0x060006C7 RID: 1735 RVA: 0x000298A8 File Offset: 0x00027AA8
	[Entry]
	public void In()
	{
		Profile.Instance.LastCompletedTutorialId = Profile.Instance.GetNextTutorialId();
		this.Out.Invoke();
	}

	// Token: 0x0400066B RID: 1643
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
