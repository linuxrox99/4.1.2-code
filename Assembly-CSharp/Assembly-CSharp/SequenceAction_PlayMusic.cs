using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E9 RID: 233
[MenuItem(Path = "Actions/PLayMusic")]
public class SequenceAction_PlayMusic : EB.Sequence.Runtime.Action
{
	// Token: 0x0600061B RID: 1563 RVA: 0x00025BA0 File Offset: 0x00023DA0
	[Entry]
	public void Play()
	{
		if (this._audioEvent == null || this._audioEvent.GetComponent<AudioEvent>() == null)
		{
			Messenger.BroadcastToAllListeners("SetAudioJukeboxAudioEventNull");
		}
		else
		{
			AudioEvent component = this._audioEvent.GetComponent<AudioEvent>();
			Messenger<AudioEvent>.BroadcastToAllListeners("SetAudioJukeboxAudioEvent", ref component);
		}
	}

	// Token: 0x04000593 RID: 1427
	[Property]
	public GameObject _audioEvent;

	// Token: 0x04000594 RID: 1428
	[Trigger]
	public Trigger Finished = new Trigger();
}
