using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[MenuItem(Path = "Actions/Set Gacha Set")]
public class SequenceAction_SetGachaSet : EB.Sequence.Runtime.Action
{
	// Token: 0x06000645 RID: 1605 RVA: 0x00026DCC File Offset: 0x00024FCC
	[Entry]
	public void Set()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("NewGachaUI");
		if (!string.IsNullOrEmpty(this.GachaSet))
		{
			NewGachaUI component = screen.GetComponent<NewGachaUI>();
			if (component != null)
			{
				component.ActiveTab.Info.gachaSet = this.GachaSet;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x040005C9 RID: 1481
	[Property]
	public string GachaSet = string.Empty;

	// Token: 0x040005CA RID: 1482
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
