using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000116 RID: 278
[MenuItem(Path = "Actions/Toggle Map Top Bar Input")]
public class SequenceAction_ToggleMapTopBarInput : EB.Sequence.Runtime.Action
{
	// Token: 0x0600069B RID: 1691 RVA: 0x000286B0 File Offset: 0x000268B0
	[Entry]
	public void TurnInputOn()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapTopBarUI componentInChildren = screen.GetComponentInChildren<MapTopBarUI>();
			if (componentInChildren != null)
			{
				componentInChildren.ToggleInput(true);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x00028700 File Offset: 0x00026900
	[Entry]
	public void TurnInputOff()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapTopBarUI componentInChildren = screen.GetComponentInChildren<MapTopBarUI>();
			if (componentInChildren != null)
			{
				componentInChildren.ToggleInput(false);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0400062B RID: 1579
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
