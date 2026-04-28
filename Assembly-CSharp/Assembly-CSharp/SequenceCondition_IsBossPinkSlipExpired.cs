using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013A RID: 314
[MenuItem(Path = "Conditions/Is Boss PinkSlip Expired")]
public class SequenceCondition_IsBossPinkSlipExpired : Condition
{
	// Token: 0x06000704 RID: 1796 RVA: 0x0002A548 File Offset: 0x00028748
	public override bool Update()
	{
		string text = string.Empty;
		List<string> raceIds = RaceDB.GetRaceIds((MapManager.Class)this._tier, RaceDB.RACE_MODE.BOSS_PINK_SLIP);
		if (raceIds != null && raceIds.Count > 0)
		{
			text = raceIds[0];
		}
		int bossPinkSlipExpiryTime = Profile.Instance.GetBossPinkSlipExpiryTime((MapManager.Class)this._tier);
		if (bossPinkSlipExpiryTime == Profile.BOSS_PINK_SLIP_DISABLED || bossPinkSlipExpiryTime == Profile.BOSS_PINK_SLIP_ENABLED || bossPinkSlipExpiryTime > Time.Now)
		{
			this.IsNotExpired.Invoke();
		}
		else
		{
			this.IsExpired.Invoke();
		}
		return !this.OnlyCheckOnce;
	}

	// Token: 0x040006AE RID: 1710
	[Property(MapTo = typeof(MapManager.Class))]
	public int _tier = 1;

	// Token: 0x040006AF RID: 1711
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006B0 RID: 1712
	[Trigger]
	public Trigger IsExpired = new Trigger();

	// Token: 0x040006B1 RID: 1713
	[Trigger]
	public Trigger IsNotExpired = new Trigger();
}
