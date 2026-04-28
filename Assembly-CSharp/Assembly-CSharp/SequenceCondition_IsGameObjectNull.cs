using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013E RID: 318
[MenuItem(Path = "Conditions/Is GameObject Null")]
public class SequenceCondition_IsGameObjectNull : Condition
{
	// Token: 0x0600070C RID: 1804 RVA: 0x0002A8A4 File Offset: 0x00028AA4
	public override bool Update()
	{
		if (this.Target.Value == null)
		{
			this.IsNull.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006BC RID: 1724
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040006BD RID: 1725
	[Property]
	public bool _onlyTriggerOnce;

	// Token: 0x040006BE RID: 1726
	[Trigger]
	public Trigger IsNull = new Trigger();
}
