using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011F RID: 287
[MenuItem(Path = "Actions/VU Item Toggle Selected")]
public class SequenceAction_ToggleVUSelected : EB.Sequence.Runtime.Action
{
	// Token: 0x060006B9 RID: 1721 RVA: 0x00028D50 File Offset: 0x00026F50
	[Entry]
	public void Start()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			this._vuItems = screen.GetComponentsInChildren<ScrollListItemVisualUpgrade>();
			foreach (ScrollListItemVisualUpgrade scrollListItemVisualUpgrade in this._vuItems)
			{
				if (scrollListItemVisualUpgrade.VisualUpgradeMetadata.Hash == this._vuHash)
				{
					scrollListItemVisualUpgrade.ToggleItemSelected(true);
					screen.GetComponent<VisualUpgradeUI>().OnVisualUpgradeClicked(CarDB.GetVisualUpgradeMetaData(this._vuHash));
				}
				else
				{
					scrollListItemVisualUpgrade.ToggleItemSelected(false);
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0400064B RID: 1611
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x0400064C RID: 1612
	[Property]
	public int _vuHash;

	// Token: 0x0400064D RID: 1613
	private ScrollListItemVisualUpgrade[] _vuItems;
}
