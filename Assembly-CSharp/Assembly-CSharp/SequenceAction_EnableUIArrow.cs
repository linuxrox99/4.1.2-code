using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000161 RID: 353
[MenuItem(Path = "Actions/Enable UI Arrow")]
public class SequenceAction_EnableUIArrow : EB.Sequence.Runtime.Action
{
	// Token: 0x0600075B RID: 1883 RVA: 0x0002C308 File Offset: 0x0002A508
	public override void Dispose()
	{
		if (this.show && this.autoHide)
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, false);
		}
		base.Dispose();
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x0002C338 File Offset: 0x0002A538
	[Entry]
	public void Process()
	{
		if (this.show)
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, true);
		}
		else
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, false);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000749 RID: 1865
	[Property]
	public string tutorialId;

	// Token: 0x0400074A RID: 1866
	[Property]
	public bool show = true;

	// Token: 0x0400074B RID: 1867
	[Property]
	public bool autoHide = true;

	// Token: 0x0400074C RID: 1868
	[Trigger]
	public Trigger Finished = new Trigger();
}
