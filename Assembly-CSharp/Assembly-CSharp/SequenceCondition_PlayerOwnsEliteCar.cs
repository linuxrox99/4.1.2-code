using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000158 RID: 344
[MenuItem(Path = "Conditions/Player Owns Elite Car")]
public class SequenceCondition_PlayerOwnsEliteCar : Condition
{
	// Token: 0x06000747 RID: 1863 RVA: 0x0002BAE0 File Offset: 0x00029CE0
	public override bool Update()
	{
		bool flag = false;
		if (CarManager.Instance != null)
		{
			List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
			for (int i = 0; i < ownedCars.Count; i++)
			{
				if (ownedCars[i].recipe.IsCurrentlyElite())
				{
					flag = true;
					break;
				}
			}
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

	// Token: 0x04000721 RID: 1825
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000722 RID: 1826
	[Trigger]
	public Trigger False = new Trigger();
}
