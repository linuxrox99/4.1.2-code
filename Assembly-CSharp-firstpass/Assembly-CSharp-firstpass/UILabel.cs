using System;
using EB;
using UnityEngine;

// Token: 0x020002A5 RID: 677
[AddComponentMenu("NGUI/UI/Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget
{
	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06001411 RID: 5137 RVA: 0x0005CB30 File Offset: 0x0005AD30
	// (set) Token: 0x06001412 RID: 5138 RVA: 0x0005CBC8 File Offset: 0x0005ADC8
	private bool hasChanged
	{
		get
		{
			return this.mShouldBeProcessed || this.mLastText != this.text || this.mLastWidth != this.mMaxLineWidth || this.mLastEncoding != this.mEncoding || this.mLastCount != this.mMaxLineCount || this.mLastPass != this.mPassword || this.mLastShow != this.mShowLastChar || this.mLastEffect != this.mEffectStyle;
		}
		set
		{
			if (value)
			{
				this.mChanged = true;
				this.mShouldBeProcessed = true;
			}
			else
			{
				this.mShouldBeProcessed = false;
				this.mLastText = this.text;
				this.mLastWidth = this.mMaxLineWidth;
				this.mLastEncoding = this.mEncoding;
				this.mLastCount = this.mMaxLineCount;
				this.mLastPass = this.mPassword;
				this.mLastShow = this.mShowLastChar;
				this.mLastEffect = this.mEffectStyle;
			}
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06001413 RID: 5139 RVA: 0x0005CC4C File Offset: 0x0005AE4C
	// (set) Token: 0x06001414 RID: 5140 RVA: 0x0005CC54 File Offset: 0x0005AE54
	public UIFontBase font
	{
		get
		{
			return this.mFont;
		}
		set
		{
			if (this.mFont != value)
			{
				this.mFont = value;
				this.material = ((!(this.mFont != null)) ? null : this.mFont.material);
				this.mChanged = true;
				this.hasChanged = true;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06001415 RID: 5141 RVA: 0x0005CCB8 File Offset: 0x0005AEB8
	// (set) Token: 0x06001416 RID: 5142 RVA: 0x0005CCC0 File Offset: 0x0005AEC0
	public string text
	{
		get
		{
			return this.mText;
		}
		set
		{
			if (Application.isPlaying && value != null && value.StartsWith("ID_"))
			{
				this._id = value;
				value = Localizer.GetString(value);
				if (this.font.onlyUppercase)
				{
					value = value.ToUpper();
				}
			}
			else
			{
				this._id = string.Empty;
			}
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(this.mText))
				{
					this.mText = string.Empty;
				}
				this.hasChanged = true;
			}
			else if (this.mText != value)
			{
				this.mText = value;
				this.ProcessText();
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x06001417 RID: 5143 RVA: 0x0005CD7C File Offset: 0x0005AF7C
	// (set) Token: 0x06001418 RID: 5144 RVA: 0x0005CD84 File Offset: 0x0005AF84
	public bool supportEncoding
	{
		get
		{
			return this.mEncoding;
		}
		set
		{
			if (this.mEncoding != value)
			{
				this.mEncoding = value;
				this.hasChanged = true;
				if (value)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x06001419 RID: 5145 RVA: 0x0005CDB0 File Offset: 0x0005AFB0
	// (set) Token: 0x0600141A RID: 5146 RVA: 0x0005CDB8 File Offset: 0x0005AFB8
	public UIFontBase.SymbolStyle symbolStyle
	{
		get
		{
			return this.mSymbols;
		}
		set
		{
			if (this.mSymbols != value)
			{
				this.mSymbols = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x0600141B RID: 5147 RVA: 0x0005CDD4 File Offset: 0x0005AFD4
	// (set) Token: 0x0600141C RID: 5148 RVA: 0x0005CDDC File Offset: 0x0005AFDC
	public int lineWidth
	{
		get
		{
			return this.mMaxLineWidth;
		}
		set
		{
			if (this.mMaxLineWidth != value)
			{
				this.mMaxLineWidth = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x0600141D RID: 5149 RVA: 0x0005CDF8 File Offset: 0x0005AFF8
	// (set) Token: 0x0600141E RID: 5150 RVA: 0x0005CE08 File Offset: 0x0005B008
	public bool multiLine
	{
		get
		{
			return this.mMaxLineCount != 1;
		}
		set
		{
			if (this.mMaxLineCount != 1 != value)
			{
				this.mMaxLineCount = ((!value) ? 1 : 0);
				this.hasChanged = true;
				if (value)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x0600141F RID: 5151 RVA: 0x0005CE44 File Offset: 0x0005B044
	// (set) Token: 0x06001420 RID: 5152 RVA: 0x0005CE4C File Offset: 0x0005B04C
	public int maxLineCount
	{
		get
		{
			return this.mMaxLineCount;
		}
		set
		{
			if (this.mMaxLineCount != value)
			{
				this.mMaxLineCount = Mathf.Max(value, 0);
				this.hasChanged = true;
				if (value == 1)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06001421 RID: 5153 RVA: 0x0005CE88 File Offset: 0x0005B088
	// (set) Token: 0x06001422 RID: 5154 RVA: 0x0005CE90 File Offset: 0x0005B090
	public bool password
	{
		get
		{
			return this.mPassword;
		}
		set
		{
			if (this.mPassword != value)
			{
				if (value)
				{
					this.mMaxLineCount = 1;
					this.mEncoding = false;
				}
				this.mPassword = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06001423 RID: 5155 RVA: 0x0005CECC File Offset: 0x0005B0CC
	// (set) Token: 0x06001424 RID: 5156 RVA: 0x0005CED4 File Offset: 0x0005B0D4
	public bool showLastPasswordChar
	{
		get
		{
			return this.mShowLastChar;
		}
		set
		{
			if (this.mShowLastChar != value)
			{
				this.mShowLastChar = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06001425 RID: 5157 RVA: 0x0005CEF0 File Offset: 0x0005B0F0
	// (set) Token: 0x06001426 RID: 5158 RVA: 0x0005CEF8 File Offset: 0x0005B0F8
	public UILabel.Effect effectStyle
	{
		get
		{
			return this.mEffectStyle;
		}
		set
		{
			if (this.mEffectStyle != value)
			{
				this.mEffectStyle = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06001427 RID: 5159 RVA: 0x0005CF14 File Offset: 0x0005B114
	// (set) Token: 0x06001428 RID: 5160 RVA: 0x0005CF1C File Offset: 0x0005B11C
	public Color effectColor
	{
		get
		{
			return this.mEffectColor;
		}
		set
		{
			if (!this.mEffectColor.Equals(value))
			{
				this.mEffectColor = value;
				if (this.mEffectStyle != UILabel.Effect.None)
				{
					this.hasChanged = true;
				}
			}
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x06001429 RID: 5161 RVA: 0x0005CF50 File Offset: 0x0005B150
	// (set) Token: 0x0600142A RID: 5162 RVA: 0x0005CF58 File Offset: 0x0005B158
	public Vector2 effectDistance
	{
		get
		{
			return this.mEffectDistance;
		}
		set
		{
			if (this.mEffectDistance != value)
			{
				this.mEffectDistance = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x0600142B RID: 5163 RVA: 0x0005CF7C File Offset: 0x0005B17C
	public string processedText
	{
		get
		{
			if (this.mLastScale != base.cachedTransform.localScale)
			{
				this.mLastScale = base.cachedTransform.localScale;
				this.mShouldBeProcessed = true;
			}
			if (this.hasChanged)
			{
				this.ProcessText();
			}
			return this.mProcessedText;
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x0600142C RID: 5164 RVA: 0x0005CFD4 File Offset: 0x0005B1D4
	public override Material material
	{
		get
		{
			Material material = base.material;
			if (material == null)
			{
				material = ((!(this.mFont != null)) ? null : this.mFont.material);
				this.material = material;
			}
			return material;
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x0600142D RID: 5165 RVA: 0x0005D020 File Offset: 0x0005B220
	public override Vector2 relativeSize
	{
		get
		{
			if (this.mFont == null)
			{
				return Vector3.one;
			}
			if (this.hasChanged)
			{
				this.ProcessText();
			}
			return this.mSize;
		}
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x0005D068 File Offset: 0x0005B268
	protected override void OnStart()
	{
		if (this.mLineWidth > 0f)
		{
			this.mMaxLineWidth = Mathf.RoundToInt(this.mLineWidth);
			this.mLineWidth = 0f;
		}
		if (!this.mMultiline)
		{
			this.mMaxLineCount = 1;
			this.mMultiline = true;
		}
		if (Application.isPlaying && this.text.StartsWith("ID_"))
		{
			this.text = this.text;
		}
		this.mPremultiply = this.font != null && this.font.material != null && this.font.material.shader.name.Contains("Premultiplied");
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x0005D134 File Offset: 0x0005B334
	public override void MarkAsChanged()
	{
		this.hasChanged = true;
		base.MarkAsChanged();
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x0005D144 File Offset: 0x0005B344
	private void ProcessText()
	{
		this.mChanged = true;
		this.hasChanged = false;
		this.mLastText = this.mText;
		this.mProcessedText = this.mText.Replace("\\n", "\n");
		if (this.mPassword)
		{
			string text = string.Empty;
			if (this.mShowLastChar)
			{
				int i = 0;
				int num = this.mProcessedText.Length - 1;
				while (i < num)
				{
					text += "*";
					i++;
				}
				if (this.mProcessedText.Length > 0)
				{
					text += this.mProcessedText[this.mProcessedText.Length - 1];
				}
			}
			else
			{
				int j = 0;
				int length = this.mProcessedText.Length;
				while (j < length)
				{
					text += "*";
					j++;
				}
			}
			this.mProcessedText = this.mFont.WrapText(text, (float)this.mMaxLineWidth / base.cachedTransform.localScale.x, this.mMaxLineCount, false, UIFontBase.SymbolStyle.None);
		}
		else if (this.mMaxLineWidth > 0)
		{
			this.mProcessedText = this.mFont.WrapText(this.mProcessedText, (float)this.mMaxLineWidth / base.cachedTransform.localScale.x, this.mMaxLineCount, this.mEncoding, this.mSymbols);
		}
		else if (this.mMaxLineCount > 0)
		{
			this.mProcessedText = this.mFont.WrapText(this.mProcessedText, 100000f, this.mMaxLineCount, this.mEncoding, this.mSymbols);
		}
		this.mSize = (string.IsNullOrEmpty(this.mProcessedText) ? Vector2.one : this.mFont.CalculatePrintedSize(this.mProcessedText, this.mEncoding, this.mSymbols));
		float x = base.cachedTransform.localScale.x;
		this.mSize.x = Mathf.Max(this.mSize.x, (!(this.mFont != null) || x <= 1f) ? 1f : ((float)this.lineWidth / x));
		this.mSize.y = Mathf.Max(this.mSize.y, 1f);
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x0005D3C4 File Offset: 0x0005B5C4
	public void MakePositionPerfect()
	{
		float pixelSize = this.font.pixelSize;
		Vector3 localScale = base.cachedTransform.localScale;
		if (this.mFont.size == Mathf.RoundToInt(localScale.x / pixelSize) && this.mFont.size == Mathf.RoundToInt(localScale.y / pixelSize) && base.cachedTransform.localRotation == Quaternion.identity)
		{
			Vector2 vector = this.relativeSize * localScale.x;
			int num = Mathf.RoundToInt(vector.x / pixelSize);
			int num2 = Mathf.RoundToInt(vector.y / pixelSize);
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)Mathf.FloorToInt(localPosition.x / pixelSize);
			localPosition.y = (float)Mathf.CeilToInt(localPosition.y / pixelSize);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
			{
				localPosition.x += 0.5f;
			}
			if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
			{
				localPosition.y -= 0.5f;
			}
			localPosition.x *= pixelSize;
			localPosition.y *= pixelSize;
			if (base.cachedTransform.localPosition != localPosition)
			{
				base.cachedTransform.localPosition = localPosition;
			}
		}
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x0005D584 File Offset: 0x0005B784
	public override void MakePixelPerfect()
	{
		if (this.mFont != null)
		{
			float pixelSize = this.font.pixelSize;
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = (float)this.mFont.size * pixelSize;
			localScale.y = localScale.x;
			localScale.z = 1f;
			Vector2 vector = this.relativeSize * localScale.x;
			int num = Mathf.RoundToInt(vector.x / pixelSize);
			int num2 = Mathf.RoundToInt(vector.y / pixelSize);
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)(Mathf.CeilToInt(localPosition.x / pixelSize * 4f) >> 2);
			localPosition.y = (float)(Mathf.CeilToInt(localPosition.y / pixelSize * 4f) >> 2);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			if (base.cachedTransform.localRotation == Quaternion.identity)
			{
				if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
				{
					localPosition.x += 0.5f;
				}
				if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
				{
					localPosition.y -= 0.5f;
				}
			}
			localPosition.x *= pixelSize;
			localPosition.y *= pixelSize;
			base.cachedTransform.localPosition = localPosition;
			base.cachedTransform.localScale = localScale;
		}
		else
		{
			base.MakePixelPerfect();
		}
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x0005D758 File Offset: 0x0005B958
	private void ApplyShadow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, int start, int end, float x, float y)
	{
		Color color = this.mEffectColor;
		color.a *= base.alpha * this.mPanel.alpha;
		Color32 color2 = ((!this.font.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		for (int i = start; i < end; i++)
		{
			verts.Add(verts.buffer[i]);
			uvs.Add(uvs.buffer[i]);
			cols.Add(cols.buffer[i]);
			Vector3 vector = verts.buffer[i];
			vector.x += x;
			vector.y += y;
			verts.buffer[i] = vector;
			cols.buffer[i] = color2;
		}
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x0005D860 File Offset: 0x0005BA60
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		if (this.mFont == null)
		{
			return;
		}
		this.MakePositionPerfect();
		UIWidget.Pivot pivot = base.pivot;
		int num = verts.size;
		Color color = base.color;
		if (Localizer.ShowStatuses && !string.IsNullOrEmpty(this._id))
		{
			Color color2 = color;
			color = Localizer.GetColor(this._id);
			color.a = color2.a;
		}
		color.a *= this.mPanel.alpha;
		if (this.font.premultipliedAlpha)
		{
			color = NGUITools.ApplyPMA(color);
		}
		if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.TopLeft || pivot == UIWidget.Pivot.BottomLeft)
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Left, 0, this.mPremultiply);
		}
		else if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Right, Mathf.RoundToInt(this.relativeSize.x * (float)this.mFont.size), this.mPremultiply);
		}
		else
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Center, Mathf.RoundToInt(this.relativeSize.x * (float)this.mFont.size), this.mPremultiply);
		}
		if (this.effectStyle != UILabel.Effect.None)
		{
			Vector3 localScale = base.cachedTransform.localScale;
			if (localScale.x == 0f || localScale.y == 0f)
			{
				return;
			}
			int num2 = verts.size;
			float num3 = 1f / (float)this.mFont.size;
			float num4 = num3 * this.mEffectDistance.x;
			float num5 = num3 * this.mEffectDistance.y;
			this.ApplyShadow(verts, uvs, cols, num, num2, num4, -num5);
			if (this.effectStyle == UILabel.Effect.Outline)
			{
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, -num4, num5);
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, num4, num5);
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, -num4, -num5);
			}
		}
	}

	// Token: 0x04000C50 RID: 3152
	[HideInInspector]
	[SerializeField]
	private UIFontBase mFont;

	// Token: 0x04000C51 RID: 3153
	[SerializeField]
	[HideInInspector]
	private string mText = string.Empty;

	// Token: 0x04000C52 RID: 3154
	[SerializeField]
	[HideInInspector]
	private int mMaxLineWidth;

	// Token: 0x04000C53 RID: 3155
	[HideInInspector]
	[SerializeField]
	private bool mEncoding = true;

	// Token: 0x04000C54 RID: 3156
	[SerializeField]
	[HideInInspector]
	private int mMaxLineCount;

	// Token: 0x04000C55 RID: 3157
	[HideInInspector]
	[SerializeField]
	private bool mPassword;

	// Token: 0x04000C56 RID: 3158
	[HideInInspector]
	[SerializeField]
	private bool mShowLastChar;

	// Token: 0x04000C57 RID: 3159
	[SerializeField]
	[HideInInspector]
	private UILabel.Effect mEffectStyle;

	// Token: 0x04000C58 RID: 3160
	[SerializeField]
	[HideInInspector]
	private Color mEffectColor = Color.black;

	// Token: 0x04000C59 RID: 3161
	[SerializeField]
	[HideInInspector]
	private UIFontBase.SymbolStyle mSymbols = UIFontBase.SymbolStyle.Uncolored;

	// Token: 0x04000C5A RID: 3162
	[SerializeField]
	[HideInInspector]
	private Vector2 mEffectDistance = Vector2.one;

	// Token: 0x04000C5B RID: 3163
	[SerializeField]
	[HideInInspector]
	private float mLineWidth;

	// Token: 0x04000C5C RID: 3164
	[SerializeField]
	[HideInInspector]
	private bool mMultiline = true;

	// Token: 0x04000C5D RID: 3165
	private bool mShouldBeProcessed = true;

	// Token: 0x04000C5E RID: 3166
	private string mProcessedText;

	// Token: 0x04000C5F RID: 3167
	private Vector3 mLastScale = Vector3.one;

	// Token: 0x04000C60 RID: 3168
	private string mLastText = string.Empty;

	// Token: 0x04000C61 RID: 3169
	private int mLastWidth;

	// Token: 0x04000C62 RID: 3170
	private bool mLastEncoding = true;

	// Token: 0x04000C63 RID: 3171
	private int mLastCount;

	// Token: 0x04000C64 RID: 3172
	private bool mLastPass;

	// Token: 0x04000C65 RID: 3173
	private bool mLastShow;

	// Token: 0x04000C66 RID: 3174
	private UILabel.Effect mLastEffect;

	// Token: 0x04000C67 RID: 3175
	private Vector3 mSize = Vector3.zero;

	// Token: 0x04000C68 RID: 3176
	private bool mPremultiply;

	// Token: 0x04000C69 RID: 3177
	private string _id = string.Empty;

	// Token: 0x020002A6 RID: 678
	public enum Effect
	{
		// Token: 0x04000C6B RID: 3179
		None,
		// Token: 0x04000C6C RID: 3180
		Shadow,
		// Token: 0x04000C6D RID: 3181
		Outline
	}
}
