using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D8 RID: 216
[MenuItem(Path = "Actions/Look At Car")]
public class SequenceAction_LookAtCar : EB.Sequence.Runtime.Action
{
	// Token: 0x060005F1 RID: 1521 RVA: 0x00024C38 File Offset: 0x00022E38
	[Entry]
	public void LookAtCar()
	{
		GameObject.Find("Main Camera").GetComponentInChildren<DragCameraController>().gameObject.SendMessage("DirectorLookAtCar");
		this.Finished.Invoke();
	}

	// Token: 0x0400056B RID: 1387
	[Trigger]
	public Trigger Finished = new Trigger();
}
