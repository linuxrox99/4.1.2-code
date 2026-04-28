using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000224 RID: 548
[Serializable]
public class InvGameItem
{
	// Token: 0x060010EB RID: 4331 RVA: 0x00046C04 File Offset: 0x00044E04
	public InvGameItem(int id)
	{
		this.mBaseItemID = id;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00046C24 File Offset: 0x00044E24
	public InvGameItem(int id, InvBaseItem bi)
	{
		this.mBaseItemID = id;
		this.mBaseItem = bi;
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x060010ED RID: 4333 RVA: 0x00046C54 File Offset: 0x00044E54
	public int baseItemID
	{
		get
		{
			return this.mBaseItemID;
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x060010EE RID: 4334 RVA: 0x00046C5C File Offset: 0x00044E5C
	public InvBaseItem baseItem
	{
		get
		{
			if (this.mBaseItem == null)
			{
				this.mBaseItem = InvDatabase.FindByID(this.baseItemID);
			}
			return this.mBaseItem;
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x060010EF RID: 4335 RVA: 0x00046C8C File Offset: 0x00044E8C
	public string name
	{
		get
		{
			if (this.baseItem == null)
			{
				return null;
			}
			return this.quality.ToString() + " " + this.baseItem.name;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x060010F0 RID: 4336 RVA: 0x00046CCC File Offset: 0x00044ECC
	public float statMultiplier
	{
		get
		{
			float num = 0f;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				num = 0f;
				break;
			case InvGameItem.Quality.Cursed:
				num = -1f;
				break;
			case InvGameItem.Quality.Damaged:
				num = 0.25f;
				break;
			case InvGameItem.Quality.Worn:
				num = 0.9f;
				break;
			case InvGameItem.Quality.Sturdy:
				num = 1f;
				break;
			case InvGameItem.Quality.Polished:
				num = 1.1f;
				break;
			case InvGameItem.Quality.Improved:
				num = 1.25f;
				break;
			case InvGameItem.Quality.Crafted:
				num = 1.5f;
				break;
			case InvGameItem.Quality.Superior:
				num = 1.75f;
				break;
			case InvGameItem.Quality.Enchanted:
				num = 2f;
				break;
			case InvGameItem.Quality.Epic:
				num = 2.5f;
				break;
			case InvGameItem.Quality.Legendary:
				num = 3f;
				break;
			}
			float num2 = (float)this.itemLevel / 50f;
			return num * Mathf.Lerp(num2, num2 * num2, 0.5f);
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x060010F1 RID: 4337 RVA: 0x00046DC8 File Offset: 0x00044FC8
	public Color color
	{
		get
		{
			Color color = Color.white;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				color = new Color(0.4f, 0.2f, 0.2f);
				break;
			case InvGameItem.Quality.Cursed:
				color = Color.red;
				break;
			case InvGameItem.Quality.Damaged:
				color = new Color(0.4f, 0.4f, 0.4f);
				break;
			case InvGameItem.Quality.Worn:
				color = new Color(0.7f, 0.7f, 0.7f);
				break;
			case InvGameItem.Quality.Sturdy:
				color = new Color(1f, 1f, 1f);
				break;
			case InvGameItem.Quality.Polished:
				color = NGUIMath.HexToColor(3774856959U);
				break;
			case InvGameItem.Quality.Improved:
				color = NGUIMath.HexToColor(2480359935U);
				break;
			case InvGameItem.Quality.Crafted:
				color = NGUIMath.HexToColor(1325334783U);
				break;
			case InvGameItem.Quality.Superior:
				color = NGUIMath.HexToColor(12255231U);
				break;
			case InvGameItem.Quality.Enchanted:
				color = NGUIMath.HexToColor(1937178111U);
				break;
			case InvGameItem.Quality.Epic:
				color = NGUIMath.HexToColor(2516647935U);
				break;
			case InvGameItem.Quality.Legendary:
				color = NGUIMath.HexToColor(4287627519U);
				break;
			}
			return color;
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x00046F08 File Offset: 0x00045108
	public List<InvStat> CalculateStats()
	{
		List<InvStat> list = new List<InvStat>();
		if (this.baseItem != null)
		{
			float statMultiplier = this.statMultiplier;
			List<InvStat> stats = this.baseItem.stats;
			int i = 0;
			int count = stats.Count;
			while (i < count)
			{
				InvStat invStat = stats[i];
				int num = Mathf.RoundToInt(statMultiplier * (float)invStat.amount);
				if (num != 0)
				{
					bool flag = false;
					int j = 0;
					int count2 = list.Count;
					while (j < count2)
					{
						InvStat invStat2 = list[j];
						if (invStat2.id == invStat.id && invStat2.modifier == invStat.modifier)
						{
							invStat2.amount += num;
							flag = true;
							break;
						}
						j++;
					}
					if (!flag)
					{
						list.Add(new InvStat
						{
							id = invStat.id,
							amount = num,
							modifier = invStat.modifier
						});
					}
				}
				i++;
			}
			list.Sort(new Comparison<InvStat>(InvStat.CompareArmor));
		}
		return list;
	}

	// Token: 0x04000910 RID: 2320
	[SerializeField]
	private int mBaseItemID;

	// Token: 0x04000911 RID: 2321
	public InvGameItem.Quality quality = InvGameItem.Quality.Sturdy;

	// Token: 0x04000912 RID: 2322
	public int itemLevel = 1;

	// Token: 0x04000913 RID: 2323
	private InvBaseItem mBaseItem;

	// Token: 0x02000225 RID: 549
	public enum Quality
	{
		// Token: 0x04000915 RID: 2325
		Broken,
		// Token: 0x04000916 RID: 2326
		Cursed,
		// Token: 0x04000917 RID: 2327
		Damaged,
		// Token: 0x04000918 RID: 2328
		Worn,
		// Token: 0x04000919 RID: 2329
		Sturdy,
		// Token: 0x0400091A RID: 2330
		Polished,
		// Token: 0x0400091B RID: 2331
		Improved,
		// Token: 0x0400091C RID: 2332
		Crafted,
		// Token: 0x0400091D RID: 2333
		Superior,
		// Token: 0x0400091E RID: 2334
		Enchanted,
		// Token: 0x0400091F RID: 2335
		Epic,
		// Token: 0x04000920 RID: 2336
		Legendary,
		// Token: 0x04000921 RID: 2337
		_LastDoNotUse
	}
}
