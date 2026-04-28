using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014D RID: 333
[MenuItem(Path = "Conditions/Is Sony Rewarded")]
public class SequenceCondition_IsSonyRewarded : Condition
{
	// Token: 0x06000731 RID: 1841 RVA: 0x0002B478 File Offset: 0x00029678
	public override bool Update()
	{
		if (Profile.Instance != null && Profile.Instance.SonyRewarded)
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

	// Token: 0x040006F7 RID: 1783
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006F8 RID: 1784
	[Trigger]
	public Trigger IsRewarded = new Trigger();

	// Token: 0x040006F9 RID: 1785
	[Trigger]
	public Trigger IsNotRewarded = new Trigger();
}
