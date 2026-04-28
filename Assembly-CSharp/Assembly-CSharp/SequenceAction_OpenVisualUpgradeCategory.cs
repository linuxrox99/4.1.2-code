using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[MenuItem(Path = "Actions/Open Visual Upgrade Category")]
public class SequenceAction_OpenVisualUpgradeCategory : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600060E RID: 1550 RVA: 0x00025408 File Offset: 0x00023608
	[Entry]
	public void Open()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			this._vuItems = screen.GetComponentsInChildren<ScrollListItemVisualUpgrade>();
			foreach (ScrollListItemVisualUpgrade scrollListItemVisualUpgrade in this._vuItems)
			{
				if (scrollListItemVisualUpgrade.VisualUpgradeCategory == (CarDB.VISUAL_UPGRADE_CATEGORY)this._vuCategory)
				{
					scrollListItemVisualUpgrade.ToggleItemSelected(true);
					this._myItem = scrollListItemVisualUpgrade;
					Coroutines.Run(this.WaitToOpenScreen(this._openScreenDelay));
					break;
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x000254A0 File Offset: 0x000236A0
	private IEnumerator WaitToOpenScreen(float delay)
	{
		yield return new WaitForSeconds(delay);
		this._myItem.OnScrollItemClicked();
		this.Opened.Invoke();
		yield break;
	}

	// Token: 0x0400057C RID: 1404
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x0400057D RID: 1405
	[Trigger]
	public Trigger Opened = new Trigger();

	// Token: 0x0400057E RID: 1406
	[Property(MapTo = typeof(CarDB.VISUAL_UPGRADE_CATEGORY))]
	public int _vuCategory = 7;

	// Token: 0x0400057F RID: 1407
	[Property]
	public float _openScreenDelay;

	// Token: 0x04000580 RID: 1408
	private ScrollListItemVisualUpgrade[] _vuItems;

	// Token: 0x04000581 RID: 1409
	private ScrollListItemVisualUpgrade _myItem;
}
