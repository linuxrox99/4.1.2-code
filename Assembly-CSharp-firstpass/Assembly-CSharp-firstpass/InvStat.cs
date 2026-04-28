using System;

// Token: 0x02000226 RID: 550
[Serializable]
public class InvStat
{
	// Token: 0x060010F4 RID: 4340 RVA: 0x0004703C File Offset: 0x0004523C
	public static string GetName(InvStat.Identifier i)
	{
		return i.ToString();
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0004704C File Offset: 0x0004524C
	public static string GetDescription(InvStat.Identifier i)
	{
		switch (i)
		{
		case InvStat.Identifier.Strength:
			return "Strength increases melee damage";
		case InvStat.Identifier.Constitution:
			return "Constitution increases health";
		case InvStat.Identifier.Agility:
			return "Agility increases armor";
		case InvStat.Identifier.Intelligence:
			return "Intelligence increases mana";
		case InvStat.Identifier.Damage:
			return "Damage adds to the amount of damage done in combat";
		case InvStat.Identifier.Crit:
			return "Crit increases the chance of landing a critical strike";
		case InvStat.Identifier.Armor:
			return "Armor protects from damage";
		case InvStat.Identifier.Health:
			return "Health prolongs life";
		case InvStat.Identifier.Mana:
			return "Mana increases the number of spells that can be cast";
		default:
			return null;
		}
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x000470C4 File Offset: 0x000452C4
	public static int CompareArmor(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Armor)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Damage)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x00047198 File Offset: 0x00045398
	public static int CompareWeapon(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Damage)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Armor)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x04000922 RID: 2338
	public InvStat.Identifier id;

	// Token: 0x04000923 RID: 2339
	public InvStat.Modifier modifier;

	// Token: 0x04000924 RID: 2340
	public int amount;

	// Token: 0x02000227 RID: 551
	public enum Identifier
	{
		// Token: 0x04000926 RID: 2342
		Strength,
		// Token: 0x04000927 RID: 2343
		Constitution,
		// Token: 0x04000928 RID: 2344
		Agility,
		// Token: 0x04000929 RID: 2345
		Intelligence,
		// Token: 0x0400092A RID: 2346
		Damage,
		// Token: 0x0400092B RID: 2347
		Crit,
		// Token: 0x0400092C RID: 2348
		Armor,
		// Token: 0x0400092D RID: 2349
		Health,
		// Token: 0x0400092E RID: 2350
		Mana,
		// Token: 0x0400092F RID: 2351
		Other
	}

	// Token: 0x02000228 RID: 552
	public enum Modifier
	{
		// Token: 0x04000931 RID: 2353
		Added,
		// Token: 0x04000932 RID: 2354
		Percent
	}
}
