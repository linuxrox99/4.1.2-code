using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000AD RID: 173
[MenuItem(Path = "Actions/Camera Shake")]
public class SequenceAction_CameraShake : EB.Sequence.Runtime.Action
{
	// Token: 0x06000546 RID: 1350 RVA: 0x000219E0 File Offset: 0x0001FBE0
	[Entry]
	public void Enable()
	{
		GameObject.Find("DC").GetComponent<CameraShake>().Enable(true);
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x000219F8 File Offset: 0x0001FBF8
	[Entry]
	public void Disable()
	{
		GameObject.Find("DC").GetComponent<CameraShake>().Enable(false);
	}

	// Token: 0x040004DC RID: 1244
	[Property]
	public int amount;
}
