using System;
using UnityEngine;

// Token: 0x020002D3 RID: 723
public static class OnlineRaceUIHelper
{
	// Token: 0x06001540 RID: 5440 RVA: 0x00088458 File Offset: 0x00086658
	public static int GetCurrentDisplayBonus()
	{
		return OnlineRaceUIHelper.GetDisplayBonusForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak());
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x0008846C File Offset: 0x0008666C
	public static int GetPreviousDisplayBonus()
	{
		int num = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1;
		if (num < 0)
		{
			num = 0;
		}
		return OnlineRaceUIHelper.GetDisplayBonusForStreak(num);
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x00088498 File Offset: 0x00086698
	public static int GetDisplayBonusForStreak(int streak)
	{
		float multiplierForStreak = OnlineRaceManager.Instance.GetMultiplierForStreak(streak);
		return Mathf.RoundToInt(multiplierForStreak * 100f);
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x000884C0 File Offset: 0x000866C0
	public static float GetCurrentMultiplier()
	{
		float multiplier = OnlineRaceManager.Instance.Multiplier;
		return 1f + multiplier;
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x000884E4 File Offset: 0x000866E4
	public static float GetMultiplierForStreak(int streak)
	{
		float multiplierForStreak = OnlineRaceManager.Instance.GetMultiplierForStreak(streak);
		return 1f + multiplierForStreak;
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x00088508 File Offset: 0x00086708
	public static int GetDisplayBonusPerStreakIncrease()
	{
		return Mathf.RoundToInt(Tuning.Instance.OnlineRaceMultiplierIncPerWin * 100f);
	}
}
