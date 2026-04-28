using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014F RID: 335
[MenuItem(Path = "Conditions/Is Tutorial Id")]
public class SequenceCondition_IsTutorialId : Condition
{
	// Token: 0x06000735 RID: 1845 RVA: 0x0002B5E8 File Offset: 0x000297E8
	public override bool Update()
	{
		bool flag = false;
		if (Profile.Instance.LastCompletedTutorialId < 17)
		{
			foreach (int num in this.TutorialIDs)
			{
				if (TutorialManager.Instance.CurrentTutorialId == num)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			this.IsTutorialId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotTutorialId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006FD RID: 1789
	[Property]
	public int[] TutorialIDs = new int[1];

	// Token: 0x040006FE RID: 1790
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006FF RID: 1791
	[Trigger]
	public Trigger IsTutorialId = new Trigger();

	// Token: 0x04000700 RID: 1792
	[Trigger]
	public Trigger IsNotTutorialId = new Trigger();
}
