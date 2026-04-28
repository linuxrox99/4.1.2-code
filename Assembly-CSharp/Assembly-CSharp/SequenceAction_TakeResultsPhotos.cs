using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010B RID: 267
[MenuItem(Path = "Actions/Take Results Photos")]
public class SequenceAction_TakeResultsPhotos : EB.Sequence.Runtime.Action
{
	// Token: 0x06000677 RID: 1655 RVA: 0x00027E88 File Offset: 0x00026088
	[Entry]
	public void TakePlayerPhoto()
	{
		PhotoManager.Instance.TakePlayerRaceStartPhoto();
		if (Profile.Instance.LastCompletedTutorialId >= 17)
		{
			PhotoManager.Instance.TakeSharingPhoto();
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x00027EC8 File Offset: 0x000260C8
	[Entry]
	public void TakeAIPhoto()
	{
		PhotoManager.Instance.TakeAiRaceStartPhoto();
		this.Finished.Invoke();
	}

	// Token: 0x0400060C RID: 1548
	[Trigger]
	public Trigger Finished = new Trigger();
}
