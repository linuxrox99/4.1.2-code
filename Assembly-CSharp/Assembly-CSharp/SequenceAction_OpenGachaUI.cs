using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DD RID: 221
[MenuItem(Path = "Actions/Open Gacha Screen")]
public class SequenceAction_OpenGachaUI : EB.Sequence.Runtime.Action
{
	// Token: 0x060005FE RID: 1534 RVA: 0x00024FC8 File Offset: 0x000231C8
	[Entry]
	public void Open()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("GachaUI", false);
		if (!string.IsNullOrEmpty(this.GachaSet))
		{
			GachaUI component = gameObject.GetComponent<GachaUI>();
			if (component != null)
			{
				component._gachaSet = this.GachaSet;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000573 RID: 1395
	[Property]
	public string GachaSet = string.Empty;

	// Token: 0x04000574 RID: 1396
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
