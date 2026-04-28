using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200016E RID: 366
[MenuItem(Path = "Events/OnDisconnect")]
public class SequenceEvent_OnDisconnect : EB.Sequence.Runtime.Event
{
	// Token: 0x0600077F RID: 1919 RVA: 0x0002CB94 File Offset: 0x0002AD94
	public override bool CheckActivate(GameObject instigator, object target)
	{
		return true;
	}
}
