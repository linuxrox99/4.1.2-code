using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D0 RID: 464
public class CarRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00045DE0 File Offset: 0x00043FE0
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			return new List<IRedeemerDisplayMapping>
			{
				new RedeemerDynamicDisplayMapping("car", "*", new Function<string, RedeemerItem, bool>(this.TextureCallback), new Function<string, RedeemerItem>(this.LabelCallback), null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f)),
				new RedeemerDynamicDisplayMapping("elite", "*", new Function<string, RedeemerItem, bool>(this.EliteTextureCallback), new Function<string, RedeemerItem>(this.LabelCallback), null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f))
			};
		}
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x00045EB4 File Offset: 0x000440B4
	private string TextureCallback(RedeemerItem item, bool large = false)
	{
		string text = "ui_thumbnails/";
		string text2 = "car_attribute_" + item.Data + ((!large) ? string.Empty : "_large");
		return text + text2;
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x00045EF4 File Offset: 0x000440F4
	private string EliteTextureCallback(RedeemerItem item, bool large = false)
	{
		string text = item.Data;
		int num = text.IndexOf('@');
		if (num >= 0)
		{
			text = text.Substring(0, num - 1);
		}
		string text2 = "ui_elite_thumbnails/";
		string text3 = "car_attribute_" + text + ((!large) ? string.Empty : "_large");
		return text2 + text3;
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x00045F54 File Offset: 0x00044154
	private string LabelCallback(RedeemerItem item)
	{
		string text = "car_attribute_" + item.Data;
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text);
		return (carMetaData == null) ? string.Empty : carMetaData.friendlyName;
	}
}
