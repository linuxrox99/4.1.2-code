using System;
using EB;
using UnityEngine;

// Token: 0x020000BC RID: 188
public class EBFontSelector : UIFontBase
{
	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0001D490 File Offset: 0x0001B690
	private UIFontBase _font
	{
		get
		{
			this.SelectFont();
			return this._selected;
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0001D4A0 File Offset: 0x0001B6A0
	private void SelectFont()
	{
		Language language = ((!Application.isPlaying) ? Language.English : Localizer.Current);
		if (this._selected && language == this._selectedLanguage)
		{
			return;
		}
		this._selectedLanguage = language;
		foreach (EBFontSelector.FontOption fontOption in this.Fonts)
		{
			if (fontOption.language == language)
			{
				global::EB.Debug.Log("Loading {0} Font: {1}", new object[] { base.name, fontOption.fontPath });
				this._selected = Assets.Load<UIFontBase>(fontOption.fontPath, false);
				return;
			}
		}
		foreach (EBFontSelector.FontOption fontOption2 in this.Fonts)
		{
			if (fontOption2.language == Language.Unknown)
			{
				global::EB.Debug.Log("Loading {0} Default Font: {1}", new object[] { base.name, fontOption2.fontPath });
				this._selected = Assets.Load<UIFontBase>(fontOption2.fontPath, false);
				return;
			}
		}
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0001D5B4 File Offset: 0x0001B7B4
	public override Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.CalculatePrintedSize(text, encoding, symbolStyle);
		}
		return Vector2.zero;
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x0001D5E8 File Offset: 0x0001B7E8
	public override void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply)
	{
		if (this._font)
		{
			this._font.Print(text, color, verts, uvs, cols, encoding, symbolStyle, alignment, lineWidth, premultiply);
		}
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x0001D624 File Offset: 0x0001B824
	public override string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.WrapText(text, maxWidth, maxLineCount, encoding, symbolStyle);
		}
		return text;
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x0001D658 File Offset: 0x0001B858
	public override string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.GetEndOfLineThatFits(text, maxWidth, encoding, symbolStyle);
		}
		return string.Empty;
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001D68C File Offset: 0x0001B88C
	// (set) Token: 0x060005CA RID: 1482 RVA: 0x0001D6B8 File Offset: 0x0001B8B8
	public override Material material
	{
		get
		{
			if (this._font)
			{
				return this._font.material;
			}
			return null;
		}
		set
		{
			if (this._font)
			{
				this._font.material = this.material;
			}
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001D6E8 File Offset: 0x0001B8E8
	// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001D718 File Offset: 0x0001B918
	public override float pixelSize
	{
		get
		{
			if (this._font)
			{
				return this._font.pixelSize;
			}
			return 1f;
		}
		set
		{
			if (this._font)
			{
				this._font.pixelSize = value;
			}
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001D738 File Offset: 0x0001B938
	public override int size
	{
		get
		{
			if (this._font)
			{
				return this._font.size;
			}
			return 1;
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001D764 File Offset: 0x0001B964
	public override bool premultipliedAlpha
	{
		get
		{
			return this._font && this._font.premultipliedAlpha;
		}
	}

	// Token: 0x0400036C RID: 876
	private UIFontBase _selected;

	// Token: 0x0400036D RID: 877
	private Language _selectedLanguage;

	// Token: 0x0400036E RID: 878
	public EBFontSelector.FontOption[] Fonts = new EBFontSelector.FontOption[0];

	// Token: 0x020000BD RID: 189
	[global::System.Serializable]
	public class FontOption
	{
		// Token: 0x0400036F RID: 879
		public Language language;

		// Token: 0x04000370 RID: 880
		public string fontPath = string.Empty;
	}
}
