using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001BA RID: 442
public class FireNameAsGameEvent : MonoBehaviour
{
	// Token: 0x06000AA0 RID: 2720 RVA: 0x000424AC File Offset: 0x000406AC
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player" || col.tag == "FlipCar")
		{
			EB.Sequence.Component.Activate(base.gameObject, base.gameObject.name, typeof(SequenceEvent_GameEvent));
		}
	}
}
