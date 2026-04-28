using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000149 RID: 329
[MenuItem(Path = "Conditions/Is Race Wars Running")]
public class SequenceCondition_IsRaceWarsRunning : Condition
{
	// Token: 0x06000729 RID: 1833 RVA: 0x0002B270 File Offset: 0x00029470
	public override bool Update()
	{
		bool flag = false;
		if (RaceWarsManager.Instance != null)
		{
			flag = RaceWarsManager.Instance.RaceWarsOn;
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040006EC RID: 1772
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006ED RID: 1773
	[Trigger]
	public Trigger False = new Trigger();
}
