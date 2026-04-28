using System;
using System.Collections.Generic;

// Token: 0x02000270 RID: 624
[Serializable]
public class BMGlyph
{
	// Token: 0x06001256 RID: 4694 RVA: 0x0005046C File Offset: 0x0004E66C
	public int GetKerning(int previousChar)
	{
		if (this.kerning != null)
		{
			int i = 0;
			int count = this.kerning.Count;
			while (i < count)
			{
				if (this.kerning[i] == previousChar)
				{
					return this.kerning[i + 1];
				}
				i += 2;
			}
		}
		return 0;
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x000504C4 File Offset: 0x0004E6C4
	public void SetKerning(int previousChar, int amount)
	{
		if (this.kerning == null)
		{
			this.kerning = new List<int>();
		}
		for (int i = 0; i < this.kerning.Count; i += 2)
		{
			if (this.kerning[i] == previousChar)
			{
				this.kerning[i + 1] = amount;
				return;
			}
		}
		this.kerning.Add(previousChar);
		this.kerning.Add(amount);
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x00050540 File Offset: 0x0004E740
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		int num = this.x + this.width;
		int num2 = this.y + this.height;
		if (this.x < xMin)
		{
			int num3 = xMin - this.x;
			this.x += num3;
			this.width -= num3;
			this.offsetX += num3;
		}
		if (this.y < yMin)
		{
			int num4 = yMin - this.y;
			this.y += num4;
			this.height -= num4;
			this.offsetY += num4;
		}
		if (num > xMax)
		{
			this.width -= num - xMax;
		}
		if (num2 > yMax)
		{
			this.height -= num2 - yMax;
		}
	}

	// Token: 0x04000AD4 RID: 2772
	public int index;

	// Token: 0x04000AD5 RID: 2773
	public int x;

	// Token: 0x04000AD6 RID: 2774
	public int y;

	// Token: 0x04000AD7 RID: 2775
	public int width;

	// Token: 0x04000AD8 RID: 2776
	public int height;

	// Token: 0x04000AD9 RID: 2777
	public int offsetX;

	// Token: 0x04000ADA RID: 2778
	public int offsetY;

	// Token: 0x04000ADB RID: 2779
	public int advance;

	// Token: 0x04000ADC RID: 2780
	public int channel;

	// Token: 0x04000ADD RID: 2781
	public List<int> kerning;
}
