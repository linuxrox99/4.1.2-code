using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000113 RID: 275
[MenuItem(Path = "Actions/Toggle Map Info Tab")]
public class SequenceAction_ToggleMapInfoTab : EB.Sequence.Runtime.Action
{
	// Token: 0x06000693 RID: 1683 RVA: 0x00028448 File Offset: 0x00026648
	[Entry]
	public void Show()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				NGUITools.SetActive(component._infoPanel, true);
				component.Show(0f);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x000284A8 File Offset: 0x000266A8
	[Entry]
	public void Hide()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				NGUITools.SetActive(component._infoPanel, false);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000623 RID: 1571
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
