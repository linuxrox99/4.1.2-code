using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000153 RID: 339
[MenuItem(Path = "Conditions/Number In Range")]
public class SequenceCondition_NumberInRange : Condition
{
	// Token: 0x0600073D RID: 1853 RVA: 0x0002B87C File Offset: 0x00029A7C
	public override bool Update()
	{
		float num = (float)this.A.Value;
		if (num > this._greaterThan && num < this._lessThan)
		{
			this.InRange.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400070C RID: 1804
	[Trigger(EditorName = "InRange")]
	public Trigger InRange = new Trigger();

	// Token: 0x0400070D RID: 1805
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x0400070E RID: 1806
	[Property]
	public float _greaterThan;

	// Token: 0x0400070F RID: 1807
	[Property]
	public float _lessThan;

	// Token: 0x04000710 RID: 1808
	[Variable(ExpectedType = typeof(float))]
	public Variable A = Variable.Null;
}
