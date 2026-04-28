using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FD RID: 253
[MenuItem(Path = "Events/Sequence Started")]
public class SequenceEvent_SequenceStarted : EB.Sequence.Runtime.Event
{
	// Token: 0x06000750 RID: 1872 RVA: 0x000258A0 File Offset: 0x00023AA0
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.Sequence.IsNull)
		{
			return instigator == base.Parent.gameObject;
		}
		return Utils.Filter<GameObject>(this.Sequence, instigator);
	}

	// Token: 0x040004AF RID: 1199
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;
}
