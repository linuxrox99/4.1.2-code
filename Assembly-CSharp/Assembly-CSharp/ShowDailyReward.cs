using System;

// Token: 0x020001E7 RID: 487
public class ShowDailyReward : PopupShowConditions
{
	// Token: 0x06000C06 RID: 3078 RVA: 0x00048464 File Offset: 0x00046664
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		bool flag = UnlocksManager.Instance.IsUnlocked("tutorial_gacha_1") && !UnlocksManager.Instance.IsUnlocked("tutorial_gacha_2");
		if (flag)
		{
			return false;
		}
		DailyRewardManager.Instance.GetRewards();
		if (DailyRewardManager.Instance.UserHasSeenRewards || !DailyRewardManager.Instance.IsCollectable)
		{
			base.SkipThisPopup = true;
			return false;
		}
		return true;
	}
}
