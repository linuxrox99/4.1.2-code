using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[MenuItem(Path = "Actions/Play Animations In Children")]
public class SequenceAction_PlayAnimationsInChildren : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000619 RID: 1561 RVA: 0x00025B10 File Offset: 0x00023D10
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			foreach (Animation animation in gameObject.GetComponentsInChildren<Animation>())
			{
				if (animation.GetClipCount() > 0)
				{
					animation.Play();
				}
			}
		}
		else
		{
			global::EB.Debug.LogWarning("ANIMATION CANNOT BE PLAYED ON TARGET. TARGET DOES NOT EXIST.", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000591 RID: 1425
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000592 RID: 1426
	[Trigger]
	public Trigger Finished = new Trigger();
}
