using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000188 RID: 392
	public class RedeemerStaticDisplayMapping : IRedeemerDisplayMapping
	{
		// Token: 0x06000BE9 RID: 3049 RVA: 0x00034C10 File Offset: 0x00032E10
		public RedeemerStaticDisplayMapping(Hashtable data = null)
			: base(string.Empty, string.Empty)
		{
			this.Texture = string.Empty;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = string.Empty;
			if (data != null)
			{
				base.Type = Dot.String("type", data, string.Empty);
				base.Data = Dot.String("data", data, string.Empty);
				this.Texture = Dot.String("texture", data, string.Empty);
				this.QuantityColour = Dot.Colour("color_quantity", data, Color.white);
				this.BackgroundColour = Dot.Colour("color_background", data, Color.white);
				this.Label = Dot.String("label", data, string.Empty);
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00034CE4 File Offset: 0x00032EE4
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = label;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00034D14 File Offset: 0x00032F14
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label, string description)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = label;
			this.Description = description;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00034D4C File Offset: 0x00032F4C
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label, string description, Color quantityColour, Color backgroundColour)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = quantityColour;
			this.BackgroundColour = backgroundColour;
			this.Label = label;
			this.Description = description;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00034D80 File Offset: 0x00032F80
		public override string GetTexture(RedeemerItem item, bool large)
		{
			return this.Texture;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00034D88 File Offset: 0x00032F88
		public override Color GetQuantityColour(RedeemerItem item)
		{
			return this.QuantityColour;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00034D90 File Offset: 0x00032F90
		public override Color GetBackgroundColour(RedeemerItem item)
		{
			return this.BackgroundColour;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00034D98 File Offset: 0x00032F98
		public override string GetLabel(RedeemerItem item)
		{
			return this.Label;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00034DA0 File Offset: 0x00032FA0
		public override string GetDescription(RedeemerItem item)
		{
			return this.Description;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x00034DA8 File Offset: 0x00032FA8
		public override bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Texture) && !string.IsNullOrEmpty(this.Label) && !string.IsNullOrEmpty(base.Type) && !string.IsNullOrEmpty(base.Data);
			}
		}

		// Token: 0x040006D0 RID: 1744
		public readonly string Texture;

		// Token: 0x040006D1 RID: 1745
		public readonly Color QuantityColour;

		// Token: 0x040006D2 RID: 1746
		public readonly Color BackgroundColour;

		// Token: 0x040006D3 RID: 1747
		public readonly string Label;

		// Token: 0x040006D4 RID: 1748
		public readonly string Description;
	}
}
