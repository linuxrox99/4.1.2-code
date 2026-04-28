using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200016F RID: 367
[MenuItem(Path = "Events/On Race Complete")]
public class SequenceEvent_OnRaceComplete : EB.Sequence.Runtime.Event
{
	// Token: 0x06000781 RID: 1921 RVA: 0x0002CBAC File Offset: 0x0002ADAC
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target as string;
		return this.RaceID == text;
	}

	// Token: 0x04000777 RID: 1911
	[Property]
	public string RaceID = string.Empty;
}
