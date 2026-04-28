using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200017A RID: 378
	public class MOTDTemplate
	{
		// Token: 0x06000B34 RID: 2868 RVA: 0x000333AC File Offset: 0x000315AC
		public MOTDTemplate(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Title = string.Empty;
			this.CallToAction = string.Empty;
			this.ActionButton = string.Empty;
			this.ActionImage = string.Empty;
			this.ActionColour = Color.white;
			this.Params = new Dictionary<string, string>();
			this.CDN = string.Empty;
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Title = Dot.String("title", data, string.Empty);
				this.CallToAction = Dot.String("calltoaction", data, string.Empty);
				this.ActionButton = Dot.String("actionbutton", data, string.Empty);
				this.CDN = Dot.String("cdn", data, string.Empty);
				this.ActionImage = Dot.String("actionimage", data, string.Empty);
				if (!string.IsNullOrEmpty(this.ActionImage))
				{
					this.ActionImage = this.CDN + "/" + this.ActionImage;
				}
				this.ActionColour = Dot.Colour("actioncolour", data, Color.white);
				Hashtable hashtable = Dot.Object("params", data, new Hashtable());
				foreach (object obj in hashtable.Keys)
				{
					string text = obj as string;
					string text2 = hashtable[text] as string;
					if (text != null && text2 != null)
					{
						this.Params[text] = text2;
					}
				}
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00033580 File Offset: 0x00031780
		public string GetParamAsImage(string param)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.CDN))
			{
				string text2 = null;
				if (this.Params.TryGetValue(param, out text2) && !string.IsNullOrEmpty(text2))
				{
					text = this.CDN + "/" + text2;
				}
			}
			return text;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x000335D8 File Offset: 0x000317D8
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x000335E8 File Offset: 0x000317E8
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x000335F0 File Offset: 0x000317F0
		public string Name { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x000335FC File Offset: 0x000317FC
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x00033604 File Offset: 0x00031804
		public string Title { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00033610 File Offset: 0x00031810
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x00033618 File Offset: 0x00031818
		public string CallToAction { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00033624 File Offset: 0x00031824
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x0003362C File Offset: 0x0003182C
		public string ActionButton { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00033638 File Offset: 0x00031838
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00033640 File Offset: 0x00031840
		public string ActionImage { get; private set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0003364C File Offset: 0x0003184C
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x00033654 File Offset: 0x00031854
		public Color ActionColour { get; private set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00033660 File Offset: 0x00031860
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x00033668 File Offset: 0x00031868
		private string CDN { get; set; }

		// Token: 0x04000696 RID: 1686
		public readonly Dictionary<string, string> Params;
	}
}
