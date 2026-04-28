using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000133 RID: 307
[MenuItem(Path = "Conditions/Check PU Level")]
public class SequenceCondition_CheckPULevel : Condition
{
	// Token: 0x060006F3 RID: 1779 RVA: 0x0002A190 File Offset: 0x00028390
	public override bool Update()
	{
		if (Profile.Instance.Recipe._engineUpgradeList[this._upgradeCategory] + 1 == this._upgradeLevel)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x04000698 RID: 1688
	[Property(MapTo = typeof(CarDB.ENGINE_UPGRADE_CATEGORY))]
	public int _upgradeCategory = 6;

	// Token: 0x04000699 RID: 1689
	[Property]
	public int _upgradeLevel;

	// Token: 0x0400069A RID: 1690
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x0400069B RID: 1691
	[Trigger]
	public Trigger False = new Trigger();
}
