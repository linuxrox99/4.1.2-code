using System;
using UnityEngine;

// Token: 0x0200029F RID: 671
public abstract class UIFontBase : MonoBehaviour
{
	// Token: 0x17000348 RID: 840
	// (get) Token: 0x060013F0 RID: 5104
	// (set) Token: 0x060013F1 RID: 5105
	public abstract Material material { get; set; }

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x060013F2 RID: 5106
	// (set) Token: 0x060013F3 RID: 5107
	public abstract float pixelSize { get; set; }

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x060013F4 RID: 5108
	public abstract int size { get; }

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x060013F5 RID: 5109
	public abstract bool premultipliedAlpha { get; }

	// Token: 0x060013F6 RID: 5110
	public abstract Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060013F7 RID: 5111
	public abstract string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060013F8 RID: 5112
	public abstract void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply);

	// Token: 0x060013F9 RID: 5113
	public abstract string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060013FA RID: 5114 RVA: 0x0005BCFC File Offset: 0x00059EFC
	public static bool CheckIfRelated(UIFontBase a, UIFontBase b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x0005BD48 File Offset: 0x00059F48
	public virtual bool References(UIFontBase font)
	{
		return !(font == null) && (font == this || font.material == this.material);
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x0005BD8C File Offset: 0x00059F8C
	public virtual void MarkAsDirty()
	{
		UILabel[] array = NGUITools.FindActive<UILabel>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UILabel uilabel = array[i];
			if (uilabel.enabled && NGUITools.GetActive(uilabel.gameObject) && UIFontBase.CheckIfRelated(this, uilabel.font))
			{
				uilabel.MarkAsChanged();
			}
			i++;
		}
	}

	// Token: 0x04000C27 RID: 3111
	public bool onlyUppercase;

	// Token: 0x020002A0 RID: 672
	public enum Alignment
	{
		// Token: 0x04000C29 RID: 3113
		Left,
		// Token: 0x04000C2A RID: 3114
		Center,
		// Token: 0x04000C2B RID: 3115
		Right
	}

	// Token: 0x020002A1 RID: 673
	public enum SymbolStyle
	{
		// Token: 0x04000C2D RID: 3117
		None,
		// Token: 0x04000C2E RID: 3118
		Uncolored,
		// Token: 0x04000C2F RID: 3119
		Colored
	}
}
