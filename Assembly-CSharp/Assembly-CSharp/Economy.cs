using System;
using UnityEngine;

// Token: 0x020001CB RID: 459
public class Economy : MonoBehaviour
{
	// Token: 0x06000B1C RID: 2844 RVA: 0x00044F4C File Offset: 0x0004314C
	public static int GetStartBonusCashPerfect()
	{
		return (int)((float)Tuning.Instance.StartBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x00044F80 File Offset: 0x00043180
	public static int GetStartBonusCashGreat()
	{
		return (int)((float)Tuning.Instance.StartBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x00044FB4 File Offset: 0x000431B4
	public static int GetShiftBonusCashPerfect()
	{
		return (int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x00044FE8 File Offset: 0x000431E8
	public static int GetShiftBonusCashGreat()
	{
		return (int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x0004501C File Offset: 0x0004321C
	public static int GetDriftBonusCashPerfect()
	{
		return Tuning.Instance.DriftBonusPerfect;
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x00045028 File Offset: 0x00043228
	public static int GetDriftBonusCashGreat()
	{
		return Tuning.Instance.DriftBonusGreat;
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x00045034 File Offset: 0x00043234
	public static float GetXPForSoftCurrencySpentMultiplier()
	{
		return Tuning.Instance.XpForSoftCurrencyMultiplier;
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x00045040 File Offset: 0x00043240
	public static float GetXPForHardCurrencySpentMultiplier()
	{
		return Tuning.Instance.XpForHardCurrencyMultiplier;
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0004504C File Offset: 0x0004324C
	public static int ConvertHardToSoft(int hardAmount)
	{
		float num = Mathf.Pow((float)hardAmount, 2f);
		num /= Tuning.Instance.SoftToHardCurrencyConversion;
		return Mathf.RoundToInt(num);
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0004507C File Offset: 0x0004327C
	public static int ConvertSoftToHard(int softAmount)
	{
		float num = (float)softAmount * Tuning.Instance.SoftToHardCurrencyConversion;
		num = Mathf.Sqrt(num);
		return Mathf.RoundToInt(num);
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x000450A4 File Offset: 0x000432A4
	public static int CalculateXPForSoftSpent(int value, bool applyMemberDiscount = true)
	{
		if (value > 0)
		{
			float num = (float)value * Economy.GetXPForSoftCurrencySpentMultiplier();
			if (applyMemberDiscount && PremiumAccountManager.Instance.IsMember())
			{
				float num2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				num *= num2;
			}
			return Mathf.RoundToInt(num);
		}
		return 0;
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x000450F4 File Offset: 0x000432F4
	public static int CalculateXPForHardSpent(int value, bool applyMemberDiscount = true)
	{
		if (value > 0)
		{
			int num = Economy.ConvertHardToSoft(value);
			float num2 = (float)num * Economy.GetXPForHardCurrencySpentMultiplier();
			if (applyMemberDiscount && PremiumAccountManager.Instance.IsMember())
			{
				float num3 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				num2 *= num3;
			}
			return Mathf.RoundToInt(num2);
		}
		return 0;
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x0004514C File Offset: 0x0004334C
	public static int CalculateXPForVisualUpgradeHardSpent(CarClass.CAR_CLASS carClass, CarDB.VisualUpgradeMetaData vumd, bool applyMemberDiscount = true)
	{
		if (vumd != null)
		{
			float num = Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)carClass];
			return Mathf.RoundToInt((float)Economy.CalculateXPForSoftSpent(Mathf.RoundToInt(Mathf.Abs(vumd.visualUpgradeSoftCurrency) * num), applyMemberDiscount) * Tuning.Instance.HardBonusXPMultiplier);
		}
		return 0;
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x00045198 File Offset: 0x00043398
	public static int CalculateXPForEngineUpgradeHardSpent(CarEngineUpgrade.UpgradeAttributes upgradeData, int upgradeIndex, bool applyMemberDiscount = true)
	{
		if (upgradeData != null)
		{
			return Mathf.RoundToInt((float)Economy.CalculateXPForSoftSpent(upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, upgradeIndex, 0f), applyMemberDiscount) * Tuning.Instance.HardBonusXPMultiplier);
		}
		return 0;
	}

	// Token: 0x04000AE6 RID: 2790
	private static int _baseStartBonusCash_Perfect = 25;

	// Token: 0x04000AE7 RID: 2791
	private static int _baseStartBonusCash_Great = 10;

	// Token: 0x04000AE8 RID: 2792
	private static int _baseShiftBonusCash_Perfect = 10;

	// Token: 0x04000AE9 RID: 2793
	private static int _baseShiftBonusCash_Great = 5;

	// Token: 0x04000AEA RID: 2794
	private static int _baseDriftBonusCash_Perfect = 10;

	// Token: 0x04000AEB RID: 2795
	private static int _baseDriftBonusCash_Great = 5;

	// Token: 0x04000AEC RID: 2796
	private static float _xpForSoftCurrencySpentMultiplier = 0.02f;

	// Token: 0x04000AED RID: 2797
	private static float _xpForHardCurrencySpentMultiplier = 0.02f;

	// Token: 0x04000AEE RID: 2798
	private static float _softToHardConversionMultiplier = 0.02f;
}
