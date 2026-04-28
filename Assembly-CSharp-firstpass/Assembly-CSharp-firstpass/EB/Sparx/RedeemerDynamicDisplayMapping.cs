using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000189 RID: 393
	public class RedeemerDynamicDisplayMapping : IRedeemerDisplayMapping
	{
		// Token: 0x06000BF3 RID: 3059 RVA: 0x00034DF8 File Offset: 0x00032FF8
		public RedeemerDynamicDisplayMapping(string type, string data, Function<string, RedeemerItem, bool> texture, Function<string, RedeemerItem> label, Function<string, RedeemerItem> description, Color quantityColour, Color backgroundColour)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = quantityColour;
			this.BackgroundColour = backgroundColour;
			this.Label = label;
			this.Description = description;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00034E2C File Offset: 0x0003302C
		public override string GetTexture(RedeemerItem item, bool large)
		{
			return (this.Texture == null) ? string.Empty : this.Texture(item, large);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00034E5C File Offset: 0x0003305C
		public override Color GetQuantityColour(RedeemerItem item)
		{
			return this.QuantityColour;
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00034E64 File Offset: 0x00033064
		public override Color GetBackgroundColour(RedeemerItem item)
		{
			return this.BackgroundColour;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00034E6C File Offset: 0x0003306C
		public override string GetLabel(RedeemerItem item)
		{
			return (this.Label == null) ? string.Empty : this.Label(item);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00034E90 File Offset: 0x00033090
		public override string GetDescription(RedeemerItem item)
		{
			return (this.Description == null) ? string.Empty : this.Description(item);
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00034EB4 File Offset: 0x000330B4
		public override bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040006D5 RID: 1749
		public readonly Color QuantityColour;

		// Token: 0x040006D6 RID: 1750
		public readonly Color BackgroundColour;

		// Token: 0x040006D7 RID: 1751
		private Function<string, RedeemerItem, bool> Texture;

		// Token: 0x040006D8 RID: 1752
		private Function<string, RedeemerItem> Label;

		// Token: 0x040006D9 RID: 1753
		private Function<string, RedeemerItem> Description;
	}
}
