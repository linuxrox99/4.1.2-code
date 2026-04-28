using System;

// Token: 0x02000271 RID: 625
[Serializable]
public class BMSymbol
{
	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x0600125A RID: 4698 RVA: 0x00050620 File Offset: 0x0004E820
	public int length
	{
		get
		{
			if (this.mLength == 0)
			{
				this.mLength = this.sequence.Length;
			}
			return this.mLength;
		}
	}

	// Token: 0x04000ADE RID: 2782
	public string sequence;

	// Token: 0x04000ADF RID: 2783
	public int x;

	// Token: 0x04000AE0 RID: 2784
	public int y;

	// Token: 0x04000AE1 RID: 2785
	public int width;

	// Token: 0x04000AE2 RID: 2786
	public int height;

	// Token: 0x04000AE3 RID: 2787
	private int mLength;
}
