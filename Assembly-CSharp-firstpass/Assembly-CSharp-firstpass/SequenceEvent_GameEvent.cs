using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FA RID: 250
[MenuItem(Path = "Events/Game Event")]
public class SequenceEvent_GameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x06000749 RID: 1865 RVA: 0x00025754 File Offset: 0x00023954
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (target.ToString() == this.eventName)
		{
			this.Instigator.Value = instigator;
			return true;
		}
		return false;
	}

	// Token: 0x040004A8 RID: 1192
	[Property]
	public string eventName = string.Empty;

	// Token: 0x040004A9 RID: 1193
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Instigator = Variable.Null;
}
