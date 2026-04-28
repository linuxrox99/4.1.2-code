using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FF RID: 255
[MenuItem(Path = "Actions/Set Time Scale")]
public class SequenceAction_SetTimeScale : EB.Sequence.Runtime.Action
{
	// Token: 0x06000659 RID: 1625 RVA: 0x00027204 File Offset: 0x00025404
	[Entry]
	public void Set()
	{
		Time.timeScale = this._timeScale;
		this.Out.Invoke();
	}

	// Token: 0x040005E0 RID: 1504
	[Property]
	public float _timeScale = 1f;

	// Token: 0x040005E1 RID: 1505
	[Trigger]
	public Trigger Out = new Trigger();
}
