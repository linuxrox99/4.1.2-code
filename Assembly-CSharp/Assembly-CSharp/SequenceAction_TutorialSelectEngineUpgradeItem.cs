using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000129 RID: 297
[MenuItem(Path = "Actions/Tutorial Select Engine Upgrade Item")]
public class SequenceAction_TutorialSelectEngineUpgradeItem : EB.Sequence.Runtime.Action
{
	// Token: 0x060006DD RID: 1757 RVA: 0x00029D5C File Offset: 0x00027F5C
	[Entry]
	public void Select()
	{
		if (ScreenManager.Instance.IsScreenOpen("PerformanceUpgradeUI"))
		{
			PerformanceUpgradeUI component = ScreenManager.Instance.GetScreen("PerformanceUpgradeUI").GetComponent<PerformanceUpgradeUI>();
			component.SelectPerformanceUpgradeItem((CarDB.ENGINE_UPGRADE_CATEGORY)this._engineUpgradeToSelect);
		}
		this.Out.Invoke();
	}

	// Token: 0x0400067C RID: 1660
	[Property(MapTo = typeof(CarDB.ENGINE_UPGRADE_CATEGORY))]
	public int _engineUpgradeToSelect;

	// Token: 0x0400067D RID: 1661
	private PerformanceUpgradeUI _performanceUpgradeUI;

	// Token: 0x0400067E RID: 1662
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
