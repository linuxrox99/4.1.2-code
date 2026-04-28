using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000070 RID: 112
	internal class BitmapData
	{
		// Token: 0x060003EA RID: 1002 RVA: 0x00012BB4 File Offset: 0x00010DB4
		public BitmapData(Texture2D texture, float scale)
		{
			this._text = texture;
			this.height = Mathf.RoundToInt((float)texture.height * scale);
			this.width = Mathf.RoundToInt((float)texture.width * scale);
			this._invWidth = 1f / (float)this.width;
			this._invHeight = 1f / (float)this.height;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00012C1C File Offset: 0x00010E1C
		public Color getPixelColor(int x, int y)
		{
			float num = Mathf.Clamp01((float)x * this._invWidth);
			float num2 = Mathf.Clamp01((float)y * this._invHeight);
			return this._text.GetPixelBilinear(num, num2);
		}

		// Token: 0x0400020C RID: 524
		public int width;

		// Token: 0x0400020D RID: 525
		public int height;

		// Token: 0x0400020E RID: 526
		private Texture2D _text;

		// Token: 0x0400020F RID: 527
		private float _scale;

		// Token: 0x04000210 RID: 528
		private float _invWidth;

		// Token: 0x04000211 RID: 529
		private float _invHeight;
	}
}
