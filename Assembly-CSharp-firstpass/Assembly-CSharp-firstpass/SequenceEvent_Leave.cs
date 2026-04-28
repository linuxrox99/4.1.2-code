using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FB RID: 251
[MenuItem(Path = "Events/Leave")]
public class SequenceEvent_Leave : EB.Sequence.Runtime.Event
{
	// Token: 0x0600074B RID: 1867 RVA: 0x000257BC File Offset: 0x000239BC
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.CheckFilter(instigator, this.Source) && this.CheckFilter(target as GameObject, this.Target))
		{
			this.SourceOut.Value = instigator;
			this.TargetOut.Value = target;
			return true;
		}
		return false;
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x00025810 File Offset: 0x00023A10
	private bool CheckFilter(GameObject go, Variable filter)
	{
		return filter.IsNull || Utils.Contains<GameObject>(filter.Value, go);
	}

	// Token: 0x040004AA RID: 1194
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Source = Variable.Null;

	// Token: 0x040004AB RID: 1195
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040004AC RID: 1196
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable SourceOut = Variable.Null;

	// Token: 0x040004AD RID: 1197
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable TargetOut = Variable.Null;
}
