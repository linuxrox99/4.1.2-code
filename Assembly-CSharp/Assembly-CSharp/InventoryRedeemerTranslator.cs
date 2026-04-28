using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D3 RID: 467
public class InventoryRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00046144 File Offset: 0x00044344
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			List<IRedeemerDisplayMapping> list = new List<IRedeemerDisplayMapping>();
			string text = "ui_gacha/";
			string text2 = text + "Gacha_Icons_";
			string text3 = "inv";
			list.Add(new RedeemerStaticDisplayMapping(text3, "ct", text + "Gacha_Icons_Token", Localizer.Format("ID_UI_GACHA_REWARDTYPE_CT", new object[0]), "ID_UI_ITEM_DESCRIPTION_CT", new Color(0.7765f, 0.4627f, 0.0902f, 1f), new Color(0.7765f, 0.4627f, 0.0902f, 1f)));
			list.Add(new RedeemerStaticDisplayMapping(text3, "jcan", text2 + "Jerrytank", Localizer.Format("ID_UI_GACHA_REWARDTYPE_JCAN", new object[0])));
			list.Add(new RedeemerStaticDisplayMapping(text3, "refill", text2 + "Refill", Localizer.Format("ID_UI_GACHA_REWARDTYPE_REFILL", new object[0])));
			list.Add(new RedeemerStaticDisplayMapping(text3, "fuel", text2 + "Fuel", Localizer.Format("ID_UI_GACHA_REWARDTYPE_FUEL", new object[0])));
			list.Add(new RedeemerStaticDisplayMapping(text3, "pu", text2 + "Perf", Localizer.Format("ID_UI_GACHA_REWARDTYPE_PU", new object[0]), "ID_UI_ITEM_DESCRIPTION_PU"));
			list.Add(new RedeemerStaticDisplayMapping(text3, "vu", text2 + "Visual", Localizer.Format("ID_UI_GACHA_REWARDTYPE_VU", new object[0]), "ID_UI_ITEM_DESCRIPTION_VU"));
			list.Add(new RedeemerStaticDisplayMapping(text3, "coins", text2 + "Silver", Localizer.Format("ID_UI_GACHA_REWARDTYPE_SC", new object[0]), "ID_UI_ITEM_DESCRIPTION_SC"));
			list.Add(new RedeemerStaticDisplayMapping(text3, "raffle_ticket", text + "raffle_ticket", Localizer.Format("ID_UI_LEADERBOARD_RAFFLE_TICKET", new object[0]), "ID_UI_LEADERBOARD_RAFFLE_TICKET"));
			list.Add(new RedeemerStaticDisplayMapping(text3, "ecl", text2 + "Promote_license", Localizer.Format("ID_UI_RACEWARS_PROMO_LICENSE", new object[0])));
			return list;
		}
	}
}
