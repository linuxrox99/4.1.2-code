using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F2 RID: 242
[MenuItem(Path = "Actions/Screen Message")]
public class SequenceAction_ScreenManagerMessage : EB.Sequence.Runtime.Action
{
	// Token: 0x0600063D RID: 1597 RVA: 0x00026BA0 File Offset: 0x00024DA0
	[Entry]
	public void Broadcast()
	{
		ScreenManager.Instance.BroadcastMessage(this.Message, SendMessageOptions.DontRequireReceiver);
		this.Finished.Invoke();
	}

	// Token: 0x040005BE RID: 1470
	[Property]
	public string Message;

	// Token: 0x040005BF RID: 1471
	[Trigger]
	public Trigger Finished = new Trigger();
}
