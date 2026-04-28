using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011B RID: 283
[MenuItem(Path = "Actions/Toggle Should Stay in Garage")]
public class SequenceAction_ToggleShouldStayInGarage : EB.Sequence.Runtime.Action
{
	// Token: 0x060006AB RID: 1707 RVA: 0x00028978 File Offset: 0x00026B78
	[Entry]
	public void Toggle()
	{
		UserGuideManager.Instance.ShouldStayInGarage = this.enable;
		this.Out.Invoke();
	}

	// Token: 0x04000637 RID: 1591
	[Property]
	public bool enable;

	// Token: 0x04000638 RID: 1592
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
