using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000220 RID: 544
[Serializable]
public class InvBaseItem
{
	// Token: 0x040008F4 RID: 2292
	public int id16;

	// Token: 0x040008F5 RID: 2293
	public string name;

	// Token: 0x040008F6 RID: 2294
	public string description;

	// Token: 0x040008F7 RID: 2295
	public InvBaseItem.Slot slot;

	// Token: 0x040008F8 RID: 2296
	public int minItemLevel = 1;

	// Token: 0x040008F9 RID: 2297
	public int maxItemLevel = 50;

	// Token: 0x040008FA RID: 2298
	public List<InvStat> stats = new List<InvStat>();

	// Token: 0x040008FB RID: 2299
	public GameObject attachment;

	// Token: 0x040008FC RID: 2300
	public Color color = Color.white;

	// Token: 0x040008FD RID: 2301
	public UIAtlas iconAtlas;

	// Token: 0x040008FE RID: 2302
	public string iconName = string.Empty;

	// Token: 0x02000221 RID: 545
	public enum Slot
	{
		// Token: 0x04000900 RID: 2304
		None,
		// Token: 0x04000901 RID: 2305
		Weapon,
		// Token: 0x04000902 RID: 2306
		Shield,
		// Token: 0x04000903 RID: 2307
		Body,
		// Token: 0x04000904 RID: 2308
		Shoulders,
		// Token: 0x04000905 RID: 2309
		Bracers,
		// Token: 0x04000906 RID: 2310
		Boots,
		// Token: 0x04000907 RID: 2311
		Trinket,
		// Token: 0x04000908 RID: 2312
		_LastDoNotUse
	}
}
