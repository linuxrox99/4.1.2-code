using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000141 RID: 321
[MenuItem(Path = "Conditions/Car Is Past Distance")]
public class SequenceCondition_IsPastDistance : Condition
{
	// Token: 0x06000712 RID: 1810 RVA: 0x0002AA1C File Offset: 0x00028C1C
	public override bool Activate()
	{
		GameObject value = this.Target.GetValue<GameObject>();
		if (value != null)
		{
			this._carControl = value.GetComponentInChildren<CarController>();
		}
		else
		{
			global::EB.Debug.LogWarning("Target is NULL | NodeId: {0}", new object[] { base.Id });
		}
		return base.Activate();
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0002AA78 File Offset: 0x00028C78
	public override bool Update()
	{
		if (this._carControl == null)
		{
			global::EB.Debug.LogWarning("Could not find CarController component on Target | NodeId: {0}", new object[] { base.Id });
			this.AutoCheck = false;
			return false;
		}
		if (this._carControl.DistanceTravelled > this.Distance)
		{
			this.IsPastDistance.Invoke();
			if (this.OnlyCheckOnce || this.CheckUntilTrue)
			{
				return false;
			}
		}
		else if (this._carControl.DistanceTravelled < this.Distance)
		{
			this.IsNotPastDistance.Invoke();
			if (this.OnlyCheckOnce && !this.CheckUntilTrue)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006C4 RID: 1732
	[Property]
	public float Distance;

	// Token: 0x040006C5 RID: 1733
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006C6 RID: 1734
	[Property]
	public bool CheckUntilTrue;

	// Token: 0x040006C7 RID: 1735
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040006C8 RID: 1736
	[Trigger]
	public Trigger IsPastDistance = new Trigger();

	// Token: 0x040006C9 RID: 1737
	[Trigger]
	public Trigger IsNotPastDistance = new Trigger();

	// Token: 0x040006CA RID: 1738
	private CarController _carControl;
}
