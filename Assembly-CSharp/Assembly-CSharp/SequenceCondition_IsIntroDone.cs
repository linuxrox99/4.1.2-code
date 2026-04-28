using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000140 RID: 320
[MenuItem(Path = "Conditions/Is Intro Done")]
public class SequenceCondition_IsIntroDone : Condition
{
	// Token: 0x06000710 RID: 1808 RVA: 0x0002A9B8 File Offset: 0x00028BB8
	[Entry]
	public void CheckIntro()
	{
		if (Setup.Instance.introDone)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
	}

	// Token: 0x040006C2 RID: 1730
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006C3 RID: 1731
	[Trigger]
	public Trigger False = new Trigger();
}
