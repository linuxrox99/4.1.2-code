using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000147 RID: 327
[MenuItem(Path = "Conditions/Current Race Is RaceId")]
public class SequenceCondition_IsRaceId : Condition
{
	// Token: 0x06000723 RID: 1827 RVA: 0x0002B0D0 File Offset: 0x000292D0
	public override bool Update()
	{
		if (RaceManager.Instance.RaceData != null && RaceManager.Instance.RaceData.raceID.Equals(this.RaceId))
		{
			this.IsRaceId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotRaceId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006E4 RID: 1764
	[Property]
	public string RaceId = string.Empty;

	// Token: 0x040006E5 RID: 1765
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006E6 RID: 1766
	[Trigger]
	public Trigger IsRaceId = new Trigger();

	// Token: 0x040006E7 RID: 1767
	[Trigger]
	public Trigger IsNotRaceId = new Trigger();
}
