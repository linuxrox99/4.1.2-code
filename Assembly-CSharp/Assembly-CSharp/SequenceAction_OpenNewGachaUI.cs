using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DE RID: 222
[MenuItem(Path = "Actions/Open Tutorial New GachaUI")]
public class SequenceAction_OpenNewGachaUI : EB.Sequence.Runtime.Action
{
	// Token: 0x06000600 RID: 1536 RVA: 0x00025048 File Offset: 0x00023248
	[Entry]
	public void Set()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("NewGachaUI", false);
		if (gameObject != null && !string.IsNullOrEmpty(this._gachaSet))
		{
			NewGachaUI component = gameObject.GetComponent<NewGachaUI>();
			if (component != null)
			{
				component.DefaultBoxType = (GachaBoxObject.BOX_TYPE)this._boxType;
				foreach (GachaTab.TabInfo tabInfo in component._tabs)
				{
					if (tabInfo.boxType == component.DefaultBoxType)
					{
						tabInfo.gachaSet = this._gachaSet;
					}
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000575 RID: 1397
	[Property]
	public string _gachaSet = string.Empty;

	// Token: 0x04000576 RID: 1398
	[Property(MapTo = typeof(GachaBoxObject.BOX_TYPE))]
	public int _boxType = 1;

	// Token: 0x04000577 RID: 1399
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
