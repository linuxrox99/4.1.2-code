using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000170 RID: 368
[MenuItem(Path = "Events/On Race Selected")]
public class SequenceEvent_OnRaceSelected : EB.Sequence.Runtime.Event
{
	// Token: 0x06000783 RID: 1923 RVA: 0x0002CBE8 File Offset: 0x0002ADE8
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this._raceID) || this._raceID == text;
	}

	// Token: 0x04000778 RID: 1912
	[Property]
	public string _raceID = string.Empty;
}
