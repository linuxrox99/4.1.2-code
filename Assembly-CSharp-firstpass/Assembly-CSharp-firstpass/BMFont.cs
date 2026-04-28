using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200026F RID: 623
[Serializable]
public class BMFont
{
	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06001240 RID: 4672 RVA: 0x000500AC File Offset: 0x0004E2AC
	public bool isValid
	{
		get
		{
			return this.mSaved.Count > 0 || this.LegacyCheck();
		}
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06001241 RID: 4673 RVA: 0x000500C8 File Offset: 0x0004E2C8
	// (set) Token: 0x06001242 RID: 4674 RVA: 0x000500D0 File Offset: 0x0004E2D0
	public int charSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			this.mSize = value;
		}
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06001243 RID: 4675 RVA: 0x000500DC File Offset: 0x0004E2DC
	// (set) Token: 0x06001244 RID: 4676 RVA: 0x000500E4 File Offset: 0x0004E2E4
	public int baseOffset
	{
		get
		{
			return this.mBase;
		}
		set
		{
			this.mBase = value;
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06001245 RID: 4677 RVA: 0x000500F0 File Offset: 0x0004E2F0
	// (set) Token: 0x06001246 RID: 4678 RVA: 0x000500F8 File Offset: 0x0004E2F8
	public int texWidth
	{
		get
		{
			return this.mWidth;
		}
		set
		{
			this.mWidth = value;
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06001247 RID: 4679 RVA: 0x00050104 File Offset: 0x0004E304
	// (set) Token: 0x06001248 RID: 4680 RVA: 0x0005010C File Offset: 0x0004E30C
	public int texHeight
	{
		get
		{
			return this.mHeight;
		}
		set
		{
			this.mHeight = value;
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06001249 RID: 4681 RVA: 0x00050118 File Offset: 0x0004E318
	public int glyphCount
	{
		get
		{
			return (!this.isValid) ? 0 : this.mSaved.Count;
		}
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x0600124A RID: 4682 RVA: 0x00050138 File Offset: 0x0004E338
	// (set) Token: 0x0600124B RID: 4683 RVA: 0x00050140 File Offset: 0x0004E340
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			this.mSpriteName = value;
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x0600124C RID: 4684 RVA: 0x0005014C File Offset: 0x0004E34C
	public List<BMSymbol> symbols
	{
		get
		{
			return this.mSymbols;
		}
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00050154 File Offset: 0x0004E354
	public bool LegacyCheck()
	{
		if (this.mGlyphs != null && this.mGlyphs.Length > 0)
		{
			int i = 0;
			int num = this.mGlyphs.Length;
			while (i < num)
			{
				BMGlyph bmglyph = this.mGlyphs[i];
				if (bmglyph != null)
				{
					bmglyph.index = i;
					this.mSaved.Add(bmglyph);
					this.mDict.Add(i, bmglyph);
				}
				i++;
			}
			this.mGlyphs = null;
			return true;
		}
		return false;
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x000501D0 File Offset: 0x0004E3D0
	private int GetArraySize(int index)
	{
		if (index < 256)
		{
			return 256;
		}
		if (index < 65536)
		{
			return 65536;
		}
		if (index < 262144)
		{
			return 262144;
		}
		return 0;
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00050214 File Offset: 0x0004E414
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		BMGlyph bmglyph = null;
		if (this.mDict.Count == 0)
		{
			if (this.mSaved.Count == 0)
			{
				this.LegacyCheck();
			}
			else
			{
				int i = 0;
				int count = this.mSaved.Count;
				while (i < count)
				{
					BMGlyph bmglyph2 = this.mSaved[i];
					this.mDict.Add(bmglyph2.index, bmglyph2);
					i++;
				}
			}
		}
		if (!this.mDict.TryGetValue(index, out bmglyph) && createIfMissing)
		{
			bmglyph = new BMGlyph();
			bmglyph.index = index;
			this.mSaved.Add(bmglyph);
			this.mDict.Add(index, bmglyph);
		}
		return bmglyph;
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x000502CC File Offset: 0x0004E4CC
	public BMGlyph GetGlyph(int index)
	{
		return this.GetGlyph(index, false);
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x000502D8 File Offset: 0x0004E4D8
	public BMSymbol GetSymbol(string sequence, bool createIfMissing)
	{
		int i = 0;
		int count = this.mSymbols.Count;
		while (i < count)
		{
			BMSymbol bmsymbol = this.mSymbols[i];
			if (bmsymbol.sequence == sequence)
			{
				return bmsymbol;
			}
			i++;
		}
		if (createIfMissing)
		{
			BMSymbol bmsymbol2 = new BMSymbol();
			bmsymbol2.sequence = sequence;
			this.mSymbols.Add(bmsymbol2);
			return bmsymbol2;
		}
		return null;
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00050348 File Offset: 0x0004E548
	public BMSymbol MatchSymbol(string text, int offset, int textLength)
	{
		int count = this.mSymbols.Count;
		if (count == 0)
		{
			return null;
		}
		textLength -= offset;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bmsymbol = this.mSymbols[i];
			int length = bmsymbol.length;
			if (length != 0 && textLength >= length)
			{
				bool flag = true;
				for (int j = 0; j < length; j++)
				{
					if (text[offset + j] != bmsymbol.sequence[j])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return bmsymbol;
				}
			}
		}
		return null;
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x000503F0 File Offset: 0x0004E5F0
	public void Clear()
	{
		this.mGlyphs = null;
		this.mDict.Clear();
		this.mSaved.Clear();
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x00050410 File Offset: 0x0004E610
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		if (this.isValid)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph = this.mSaved[i];
				if (bmglyph != null)
				{
					bmglyph.Trim(xMin, yMin, xMax, yMax);
				}
				i++;
			}
		}
	}

	// Token: 0x04000ACB RID: 2763
	[SerializeField]
	[HideInInspector]
	private BMGlyph[] mGlyphs;

	// Token: 0x04000ACC RID: 2764
	[SerializeField]
	[HideInInspector]
	private int mSize;

	// Token: 0x04000ACD RID: 2765
	[SerializeField]
	[HideInInspector]
	private int mBase;

	// Token: 0x04000ACE RID: 2766
	[HideInInspector]
	[SerializeField]
	private int mWidth;

	// Token: 0x04000ACF RID: 2767
	[SerializeField]
	[HideInInspector]
	private int mHeight;

	// Token: 0x04000AD0 RID: 2768
	[HideInInspector]
	[SerializeField]
	private string mSpriteName;

	// Token: 0x04000AD1 RID: 2769
	[HideInInspector]
	[SerializeField]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	// Token: 0x04000AD2 RID: 2770
	[SerializeField]
	[HideInInspector]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	// Token: 0x04000AD3 RID: 2771
	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();
}
