using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000132 RID: 306
[MenuItem(Path = "Actions/Visual Upgrade Toggle Hidden")]
public class SequenceAction_VisualUpgradeToggleHidden : EB.Sequence.Runtime.Action
{
	// Token: 0x060006F0 RID: 1776 RVA: 0x0002A110 File Offset: 0x00028310
	[Entry]
	public void Hide()
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(this._visualUpgradeHash);
		visualUpgradeMetaData.visualUpgradeHidden = true;
		this.Out.Invoke();
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x0002A13C File Offset: 0x0002833C
	[Entry]
	public void Unhide()
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(this._visualUpgradeHash);
		visualUpgradeMetaData.visualUpgradeHidden = false;
		this.Out.Invoke();
	}

	// Token: 0x04000696 RID: 1686
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x04000697 RID: 1687
	[Property]
	public int _visualUpgradeHash;
}
