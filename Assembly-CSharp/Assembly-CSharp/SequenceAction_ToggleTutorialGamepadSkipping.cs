using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011D RID: 285
[MenuItem(Path = "Actions/Toggle Tutorial Gamepad Skip")]
public class SequenceAction_ToggleTutorialGamepadSkipping : EB.Sequence.Runtime.Action
{
	// Token: 0x060006B1 RID: 1713 RVA: 0x00028AE8 File Offset: 0x00026CE8
	[Entry]
	public void ToggleOn()
	{
		TutorialManager.Instance.GamePadSkippingAllowed = true;
		this.Out.Invoke();
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x00028B00 File Offset: 0x00026D00
	[Entry]
	public void ToggleOff()
	{
		TutorialManager.Instance.GamePadSkippingAllowed = false;
		this.Out.Invoke();
	}

	// Token: 0x04000640 RID: 1600
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
