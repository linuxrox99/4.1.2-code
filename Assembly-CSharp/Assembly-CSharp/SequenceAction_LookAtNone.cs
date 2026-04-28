using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[MenuItem(Path = "Actions/Look At (None)")]
public class SequenceAction_LookAtNone : EB.Sequence.Runtime.Action
{
	// Token: 0x060005F3 RID: 1523 RVA: 0x00024C84 File Offset: 0x00022E84
	[Entry]
	public void LookAtCar()
	{
		GameObject.Find("Main Camera").GetComponentInChildren<DragCameraController>().gameObject.SendMessage("DirectorNoLookAt");
		this.Finished.Invoke();
	}

	// Token: 0x0400056C RID: 1388
	[Trigger]
	public Trigger Finished = new Trigger();
}
