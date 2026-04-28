using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014B RID: 331
[MenuItem(Path = "Conditions/Is Samsung Rewarded")]
public class SequenceCondition_IsSamsungRewarded : Condition
{
	// Token: 0x0600072D RID: 1837 RVA: 0x0002B370 File Offset: 0x00029570
	public override bool Update()
	{
		if (Profile.Instance != null && Profile.Instance.SamsungRewarded)
		{
			this.IsRewarded.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotRewarded.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006F0 RID: 1776
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006F1 RID: 1777
	[Trigger]
	public Trigger IsRewarded = new Trigger();

	// Token: 0x040006F2 RID: 1778
	[Trigger]
	public Trigger IsNotRewarded = new Trigger();
}
