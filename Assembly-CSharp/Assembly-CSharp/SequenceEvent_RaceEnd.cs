using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000171 RID: 369
[MenuItem(Path = "Events/Race End")]
public class SequenceEvent_RaceEnd : EB.Sequence.Runtime.Event
{
	// Token: 0x06000785 RID: 1925 RVA: 0x0002CC24 File Offset: 0x0002AE24
	public override bool CheckActivate(GameObject instigator, object target)
	{
		return true;
	}
}
