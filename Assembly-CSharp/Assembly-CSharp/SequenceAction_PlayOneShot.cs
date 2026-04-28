using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EA RID: 234
[MenuItem(Path = "Actions/Play One Shot Audio")]
public class SequenceAction_PlayOneShot : EB.Sequence.Runtime.Action
{
	// Token: 0x0600061D RID: 1565 RVA: 0x00025C14 File Offset: 0x00023E14
	[Entry]
	public void Play()
	{
		if (this._audioEvent != null && this._audioEvent.GetComponent<AudioEvent>() != null)
		{
			AudioEvent component = this._audioEvent.GetComponent<AudioEvent>();
			if (component.m_Loop)
			{
				this._audioEmitter = AudioBridge.PlayLooping(component);
			}
			else
			{
				AudioBridge.Play(component);
				this.Finished.Invoke();
			}
		}
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x00025C84 File Offset: 0x00023E84
	[Entry]
	public void Stop()
	{
		if (this._audioEmitter != null)
		{
			this._audioEmitter.Stop(false, false);
			global::UnityEngine.Object.Destroy(this._audioEmitter);
			this.Finished.Invoke();
		}
	}

	// Token: 0x04000595 RID: 1429
	[Property]
	public GameObject _audioEvent;

	// Token: 0x04000596 RID: 1430
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x04000597 RID: 1431
	private AudioEmitter _audioEmitter;
}
