using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EE RID: 238
[MenuItem(Path = "Actions/Send Message")]
public class SequenceAction_SendMessage : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000727 RID: 1831 RVA: 0x00024C9C File Offset: 0x00022E9C
	[Entry]
	public void Fire()
	{
		GameObject gameObject = (GameObject)this.target.Value;
		if (gameObject != null && this.arg.Value != null)
		{
			gameObject.SendMessage(this.functionName, this.arg.Value, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject != null)
		{
			gameObject.SendMessage(this.functionName, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject == null)
		{
			global::EB.Debug.LogWarning("GameObject is null at: " + this.ToString(), new object[0]);
		}
		else if (this.arg.Value == null)
		{
			global::EB.Debug.LogWarning("Argument is null at: " + this.ToString(), new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400046C RID: 1132
	[Property]
	public string functionName = string.Empty;

	// Token: 0x0400046D RID: 1133
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable target = Variable.Null;

	// Token: 0x0400046E RID: 1134
	[Variable]
	public Variable arg = Variable.Null;

	// Token: 0x0400046F RID: 1135
	[Trigger]
	public Trigger Finished = new Trigger();
}
