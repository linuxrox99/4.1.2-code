using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BA RID: 186
[MenuItem(Path = "Actions/Fill Online Fuel")]
public class SequenceAction_FillOnlineFuel : EB.Sequence.Runtime.Action
{
	// Token: 0x0600056B RID: 1387 RVA: 0x00022490 File Offset: 0x00020690
	[Entry]
	public void Fill()
	{
		if (Profile.Instance != null)
		{
			Profile.Instance.RefillOnlineFuel();
		}
		this.Out.Invoke();
	}

	// Token: 0x04000502 RID: 1282
	[Trigger]
	public Trigger Out = new Trigger();
}
