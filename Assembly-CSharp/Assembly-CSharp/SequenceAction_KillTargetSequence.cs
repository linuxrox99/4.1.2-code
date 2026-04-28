using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D0 RID: 208
[MenuItem(Path = "Actions/Kill Target Sequence")]
public class SequenceAction_KillTargetSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005DD RID: 1501 RVA: 0x00024960 File Offset: 0x00022B60
	[Entry]
	public void Destroy()
	{
		if (this.sequenceName != string.Empty)
		{
			GameObject gameObject = GameObject.Find(this.sequenceName);
			if (gameObject == null)
			{
				gameObject = GameObject.Find(this.sequenceName + "(Clone)");
			}
			if (gameObject != null)
			{
				global::EB.Debug.Log("SequenceAction_KillTargetSequence Sequence Destroyed " + this.sequenceName, new object[0]);
				Sequence component = gameObject.GetComponent<Sequence>();
				component.KillSequence();
			}
			else
			{
				global::EB.Debug.Log("SequenceAction_KillTargetSequence Cannot destroy sequence " + this.sequenceName, new object[0]);
			}
		}
		else if (this.Sequence.Value != null)
		{
			Sequence component2 = ((GameObject)this.Sequence.Value).GetComponent<Sequence>();
			if (component2 != null)
			{
				component2.KillSequence();
			}
		}
		else
		{
			global::EB.Debug.Log("SequenceAction_KillTargetSequence: ERROR - No sequence name specified", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400055B RID: 1371
	[Property(Hint = "Sequence", NonEditable = true)]
	public string sequenceName = string.Empty;

	// Token: 0x0400055C RID: 1372
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;

	// Token: 0x0400055D RID: 1373
	[Trigger]
	public Trigger Finished = new Trigger();
}
