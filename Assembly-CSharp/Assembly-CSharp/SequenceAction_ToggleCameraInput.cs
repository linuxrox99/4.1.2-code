using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010F RID: 271
[MenuItem(Path = "Actions/Toggle Camera Input")]
public class SequenceAction_ToggleCameraInput : EB.Sequence.Runtime.Action
{
	// Token: 0x06000686 RID: 1670 RVA: 0x0002813C File Offset: 0x0002633C
	[Entry]
	public void TurnOn()
	{
		UICameraController.Instance.ToggleEnableInput(true);
		this.TurnedOn.Invoke();
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x00028154 File Offset: 0x00026354
	[Entry]
	public void TurnOff()
	{
		UICameraController.Instance.ToggleEnableInput(false);
		this.TurnedOff.Invoke();
	}

	// Token: 0x0400061A RID: 1562
	[Trigger(EditorName = "Turned On")]
	public Trigger TurnedOn = new Trigger();

	// Token: 0x0400061B RID: 1563
	[Trigger(EditorName = "Turned Off")]
	public Trigger TurnedOff = new Trigger();
}
