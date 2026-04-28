using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000138 RID: 312
[MenuItem(Path = "Conditions/Has Fuel")]
public class SequenceCondition_HasFuel : Condition
{
	// Token: 0x06000700 RID: 1792 RVA: 0x0002A474 File Offset: 0x00028674
	public override bool Update()
	{
		if (Profile.Instance.Energy > 0)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040006A9 RID: 1705
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006AA RID: 1706
	[Trigger]
	public Trigger False = new Trigger();
}
