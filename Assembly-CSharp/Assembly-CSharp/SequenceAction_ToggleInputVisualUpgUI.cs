using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000112 RID: 274
[MenuItem(Path = "Actions/Toggle Visual UI Input")]
public class SequenceAction_ToggleInputVisualUpgUI : EB.Sequence.Runtime.Action
{
	// Token: 0x06000690 RID: 1680 RVA: 0x00028394 File Offset: 0x00026594
	[Entry]
	public void TurnInputOn()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			VisualUpgradeUI component = screen.GetComponent<VisualUpgradeUI>();
			if (component != null)
			{
				component.AllowInput = true;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x000283E4 File Offset: 0x000265E4
	[Entry]
	public void TurnInputOff()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			VisualUpgradeUI component = screen.GetComponent<VisualUpgradeUI>();
			if (component != null)
			{
				component.AllowInput = false;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000622 RID: 1570
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
