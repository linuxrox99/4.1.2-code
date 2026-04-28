using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F9 RID: 249
[MenuItem(Path = "Events/Enter")]
public class SequenceEvent_Enter : EB.Sequence.Runtime.Event
{
	// Token: 0x06000746 RID: 1862 RVA: 0x000256BC File Offset: 0x000238BC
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

	// Token: 0x06000747 RID: 1863 RVA: 0x00025710 File Offset: 0x00023910
	private bool CheckFilter(GameObject go, Variable filter)
	{
		return filter.IsNull || Utils.Contains<GameObject>(filter.Value, go);
	}

	// Token: 0x040004A4 RID: 1188
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Source = Variable.Null;

	// Token: 0x040004A5 RID: 1189
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040004A6 RID: 1190
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable SourceOut = Variable.Null;

	// Token: 0x040004A7 RID: 1191
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable TargetOut = Variable.Null;
}
