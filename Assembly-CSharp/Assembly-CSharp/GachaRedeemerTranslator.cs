using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D2 RID: 466
public class GachaRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00046058 File Offset: 0x00044258
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			return new List<IRedeemerDisplayMapping>
			{
				new RedeemerDynamicDisplayMapping("gs", "*", new Function<string, RedeemerItem, bool>(this.TextureCallback), new Function<string, RedeemerItem>(this.LabelCallback), null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f))
			};
		}
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x000460CC File Offset: 0x000442CC
	private string TextureCallback(RedeemerItem item, bool large = false)
	{
		string text = Hub.Instance.GachaManager.GetTokenTexture(item.Data);
		if (string.IsNullOrEmpty(text))
		{
			text = "ui_gacha/free_gagha_spin_gold";
		}
		return text;
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x00046104 File Offset: 0x00044304
	private string LabelCallback(RedeemerItem item)
	{
		string text = Hub.Instance.GachaManager.GetTokenLabel(item.Data);
		if (string.IsNullOrEmpty(text))
		{
			text = item.Data;
		}
		return text;
	}
}
