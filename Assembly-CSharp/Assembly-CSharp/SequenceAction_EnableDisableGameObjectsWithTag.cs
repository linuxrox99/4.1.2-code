using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B6 RID: 182
[MenuItem(Path = "Actions/Enable or Disable Game Objects with Tag")]
public class SequenceAction_EnableDisableGameObjectsWithTag : EB.Sequence.Runtime.Action
{
	// Token: 0x0600055F RID: 1375 RVA: 0x000221D4 File Offset: 0x000203D4
	[Entry]
	public void Enable()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			gameObject.SetActiveRecursively(true);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x00022218 File Offset: 0x00020418
	[Entry]
	public void Disable()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			gameObject.SetActiveRecursively(false);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004F6 RID: 1270
	[Property]
	public string Tag = string.Empty;

	// Token: 0x040004F7 RID: 1271
	[Trigger]
	public Trigger Finished = new Trigger();
}
