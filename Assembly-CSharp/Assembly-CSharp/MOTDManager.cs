using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001BE RID: 446
public class MOTDManager
{
	// Token: 0x06000AAF RID: 2735 RVA: 0x000426C8 File Offset: 0x000408C8
	public static void Initialize()
	{
		List<MOTDTemplate> templates = Hub.Instance.MOTDManager.Templates;
		foreach (MOTDTemplate motdtemplate in templates)
		{
			if (motdtemplate.IsValid)
			{
				List<string> templateImageParams = global::MOTDManager.GetTemplateImageParams(motdtemplate.Name);
				foreach (string text in templateImageParams)
				{
					string paramAsImage = motdtemplate.GetParamAsImage(text);
					if (!string.IsNullOrEmpty(paramAsImage))
					{
						Cache.Precache(paramAsImage, delegate(string filePath)
						{
						});
					}
				}
			}
		}
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x000427D0 File Offset: 0x000409D0
	public static List<string> GetTemplateImageParams(string template)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(template))
		{
			if (template != null)
			{
				if (global::MOTDManager.<>f__switch$map1 == null)
				{
					global::MOTDManager.<>f__switch$map1 = new Dictionary<string, int>(2)
					{
						{ "motd_1_image", 0 },
						{ "motd_sale", 0 }
					};
				}
				int num;
				if (global::MOTDManager.<>f__switch$map1.TryGetValue(template, out num))
				{
					if (num == 0)
					{
						list.Add("imageURL");
					}
				}
			}
		}
		return list;
	}
}
