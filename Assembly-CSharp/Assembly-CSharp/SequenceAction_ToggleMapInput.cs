using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000114 RID: 276
[MenuItem(Path = "Actions/Toggle Map Input")]
public class SequenceAction_ToggleMapInput : EB.Sequence.Runtime.Action
{
	// Token: 0x06000696 RID: 1686 RVA: 0x00028510 File Offset: 0x00026710
	[Entry]
	public void TurnInputOn()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				component.IgnoreInput = false;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x00028560 File Offset: 0x00026760
	[Entry]
	public void TurnInputOff()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				component.IgnoreInput = true;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000624 RID: 1572
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
