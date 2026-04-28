using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B4 RID: 180
[MenuItem(Path = "Actions/Destroy Game Objects with Tag")]
public class SequenceAction_DestroyGameObjectsWithTag : EB.Sequence.Runtime.Action
{
	// Token: 0x0600055A RID: 1370 RVA: 0x0002200C File Offset: 0x0002020C
	[Entry]
	public void Destroy()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004F1 RID: 1265
	[Property]
	public string Tag = string.Empty;

	// Token: 0x040004F2 RID: 1266
	[Trigger]
	public Trigger Finished = new Trigger();
}
