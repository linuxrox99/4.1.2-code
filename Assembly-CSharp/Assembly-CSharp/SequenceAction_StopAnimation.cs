using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000108 RID: 264
[MenuItem(Path = "Actions/Stop Animation")]
public class SequenceAction_StopAnimation : EB.Sequence.Runtime.Action
{
	// Token: 0x06000673 RID: 1651 RVA: 0x00027D50 File Offset: 0x00025F50
	[Entry]
	public void StopAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			if (this.animName != string.Empty)
			{
				if (gameObject.animation.GetClip(this.animName) != null)
				{
					gameObject.animation.Stop(this.animName);
				}
			}
			else
			{
				gameObject.animation.Stop();
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000605 RID: 1541
	[Property]
	public string animName = string.Empty;

	// Token: 0x04000606 RID: 1542
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000607 RID: 1543
	[Trigger]
	public Trigger Finished = new Trigger();
}
