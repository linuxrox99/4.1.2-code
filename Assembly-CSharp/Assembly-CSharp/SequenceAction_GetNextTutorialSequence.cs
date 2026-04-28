using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C2 RID: 194
[MenuItem(Path = "Actions/Get Next Tutorial Sequence")]
public class SequenceAction_GetNextTutorialSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x06000581 RID: 1409 RVA: 0x0002296C File Offset: 0x00020B6C
	[Entry]
	public void Run()
	{
		this.LastCompletedTutorialId.Value = Profile.Instance.LastCompletedTutorialId;
		int nextTutorialId = Profile.Instance.GetNextTutorialId();
		this.SequenceName.Value = "sequence_tutorial_" + nextTutorialId.ToString();
		this.TutorialCompleted.Value = (float)Convert.ToInt16(nextTutorialId > 17);
		TutorialManager.Instance.ActivateNextAvailableTutorial(nextTutorialId);
		this.Finished.Invoke();
	}

	// Token: 0x04000519 RID: 1305
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable SequenceName = Variable.Null;

	// Token: 0x0400051A RID: 1306
	[Variable(ExpectedType = typeof(int), Direction = Direction.Out)]
	public Variable LastCompletedTutorialId = Variable.Null;

	// Token: 0x0400051B RID: 1307
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable TutorialCompleted = Variable.Null;

	// Token: 0x0400051C RID: 1308
	[Trigger]
	public Trigger Finished = new Trigger();
}
