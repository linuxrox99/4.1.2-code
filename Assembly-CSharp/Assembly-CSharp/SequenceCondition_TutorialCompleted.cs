using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200015F RID: 351
[MenuItem(Path = "Conditions/Tutorial Completed")]
public class SequenceCondition_TutorialCompleted : Condition
{
	// Token: 0x06000755 RID: 1877 RVA: 0x0002C180 File Offset: 0x0002A380
	public override bool Update()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 17)
		{
			this.TutorialCompleted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.TutorialNotCompleted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000741 RID: 1857
	[Trigger(EditorName = "Tutorial Completed")]
	public Trigger TutorialCompleted = new Trigger();

	// Token: 0x04000742 RID: 1858
	[Trigger(EditorName = "Tutorial Not Completed")]
	public Trigger TutorialNotCompleted = new Trigger();

	// Token: 0x04000743 RID: 1859
	[Property]
	public bool onlyTriggerOnce;
}
