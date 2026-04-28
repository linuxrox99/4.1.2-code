using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D1 RID: 465
public class CurrencyRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00045F98 File Offset: 0x00044198
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			List<IRedeemerDisplayMapping> list = new List<IRedeemerDisplayMapping>();
			string text = "ui_gacha/";
			list.Add(new RedeemerStaticDisplayMapping("hc", "*", text + "Gacha_Icons_Gold", Localizer.Format("ID_UI_GACHA_REWARDTYPE_HC", new object[0]), "ID_UI_ITEM_DESCRIPTION_HC", new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f)));
			list.Add(new RedeemerStaticDisplayMapping("sc", "*", text + "Gacha_Icons_Silver", Localizer.Format("ID_UI_GACHA_REWARDTYPE_SC", new object[0]), "ID_UI_ITEM_DESCRIPTION_SC"));
			return list;
		}
	}
}
