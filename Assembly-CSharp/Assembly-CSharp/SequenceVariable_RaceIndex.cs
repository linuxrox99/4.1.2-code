using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200017B RID: 379
[MenuItem(Path = "Variables/Race Index", VariableType = typeof(GameObject))]
public class SequenceVariable_RaceIndex : Variable
{
	// Token: 0x17000100 RID: 256
	// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0002CE60 File Offset: 0x0002B060
	// (set) Token: 0x060007A2 RID: 1954 RVA: 0x0002CE8C File Offset: 0x0002B08C
	public override object Value
	{
		get
		{
			string currentRaceId = Profile.Instance.CurrentRaceId;
			int raceIndex = MapManager.Instance.GetRaceIndex(currentRaceId);
			return raceIndex;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
