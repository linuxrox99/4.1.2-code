using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200024B RID: 587
public class HeistStartBlock : MonoBehaviour
{
	// Token: 0x06000FCA RID: 4042 RVA: 0x0005C8B8 File Offset: 0x0005AAB8
	private void OutOfGarage(GameObject carObj)
	{
		if (carObj.transform.root.tag == "Player")
		{
			EB.Sequence.Component.Activate(base.gameObject, "OutOfGarage", typeof(SequenceEvent_GameEvent));
		}
	}
}
