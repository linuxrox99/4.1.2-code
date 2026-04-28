using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BF RID: 191
[MenuItem(Path = "Actions/Get Current Car Class")]
public class SequenceAction_GetCurrentCarClass : EB.Sequence.Runtime.Action
{
	// Token: 0x0600057A RID: 1402 RVA: 0x00022720 File Offset: 0x00020920
	[Entry]
	public void In()
	{
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		this.CarClass.Value = (float)recipe.CarClass;
		this.Out.Invoke();
	}

	// Token: 0x0400050F RID: 1295
	[Variable]
	public Variable CarClass = new Variable();

	// Token: 0x04000510 RID: 1296
	[Trigger]
	public Trigger Out = new Trigger();
}
