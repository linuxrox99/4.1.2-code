using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C4 RID: 196
[MenuItem(Path = "Actions/Get Player Currency")]
public class SequenceAction_GetPlayerCurrency : EB.Sequence.Runtime.Action
{
	// Token: 0x06000585 RID: 1413 RVA: 0x00022AA8 File Offset: 0x00020CA8
	[Entry]
	public void In()
	{
		this.SoftCurrency.Value = (float)Profile.Instance.SoftCurrency;
		this.CarTokens.Value = (float)Setup.Instance.InventoryListener.NumCarTokens;
		this.Out.Invoke();
	}

	// Token: 0x0400051F RID: 1311
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable SoftCurrency = new Variable();

	// Token: 0x04000520 RID: 1312
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable CarTokens = new Variable();

	// Token: 0x04000521 RID: 1313
	[Trigger]
	public Trigger Out = new Trigger();
}
