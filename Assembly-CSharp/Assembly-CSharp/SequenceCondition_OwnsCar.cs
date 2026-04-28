using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000154 RID: 340
[MenuItem(Path = "Conditions/OwnsCar")]
public class SequenceCondition_OwnsCar : Condition
{
	// Token: 0x0600073F RID: 1855 RVA: 0x0002B8F4 File Offset: 0x00029AF4
	public override bool Update()
	{
		if (CarManager.Instance.OwnedCars.Count > 0)
		{
			this.OwnsCar.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.NoCar.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000711 RID: 1809
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000712 RID: 1810
	[Trigger]
	public Trigger OwnsCar = new Trigger();

	// Token: 0x04000713 RID: 1811
	[Trigger]
	public Trigger NoCar = new Trigger();
}
