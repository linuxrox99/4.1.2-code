using System;
using System.Globalization;
using UnityEngine;

// Token: 0x0200023A RID: 570
[RequireComponent(typeof(UILabel))]
[AddComponentMenu("NGUI/Examples/Typewriter Effect")]
public class TypewriterEffect : MonoBehaviour
{
	// Token: 0x06001129 RID: 4393 RVA: 0x00048178 File Offset: 0x00046378
	private void Update()
	{
		if (!this.destroyMe && !this.destroyed)
		{
			if (this.mLabel == null)
			{
				this.mLabel = base.GetComponent<UILabel>();
				this.mLabel.symbolStyle = UIFontBase.SymbolStyle.None;
				this.mText = this.mLabel.font.WrapText(this.mLabel.text, (float)this.mLabel.lineWidth / this.mLabel.cachedTransform.localScale.x, this.mLabel.maxLineCount, false, UIFontBase.SymbolStyle.None);
			}
			if (this.mOffset < this.mText.Length)
			{
				if (this.mNextChar <= Time.time)
				{
					this.charsPerSecond = Mathf.Max(1, this.charsPerSecond);
					float num = 1f / (float)this.charsPerSecond;
					char c = this.mText[this.mOffset];
					if (c == '.' || c == '\n' || c == '!' || c == '?')
					{
						num *= 4f;
					}
					this.mNextChar = Time.time + num;
					int num2 = 1;
					if (num < Time.deltaTime)
					{
						num2 = Mathf.Max(1, Mathf.RoundToInt(Time.deltaTime / num));
					}
					this.mOffset += num2;
					string text = this.mText.Substring(0, Mathf.Min(this.mOffset, this.mText.Length));
					if (text[text.Length - 1].Equals('\\'))
					{
						int num3 = (int)this.mText[text.Length];
						if (this.mText[text.Length].Equals('n'))
						{
							this.mOffset++;
						}
					}
					if (this.mLabel.supportEncoding)
					{
						int num4 = text.LastIndexOf('[');
						if (num4 >= 0)
						{
							int num5 = text.LastIndexOf(']');
							int num6 = this.mText.IndexOf(']', num4);
							if (num6 - num4 <= 7 && (num5 == -1 || num5 < num4))
							{
								if (num6 - num4 == 7)
								{
									string text2 = this.mText.Substring(num4 + 1, 6);
									int num7 = 0;
									if (int.TryParse(text2, NumberStyles.HexNumber, NumberFormatInfo.CurrentInfo, out num7))
									{
										this.mOffset = num6 + 1;
									}
								}
								else if (num6 - num4 == 2)
								{
									string text3 = this.mText.Substring(num4, 3);
									if (text3.Equals("[-]"))
									{
										this.mOffset = num6 + 1;
									}
								}
							}
						}
					}
					this.mLabel.text = this.mText.Substring(0, Mathf.Min(this.mOffset, this.mText.Length));
				}
			}
			else
			{
				this.destroyMe = true;
			}
		}
		if (this.destroyMe && !this.destroyed)
		{
			this.destroyed = true;
			global::UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x00048488 File Offset: 0x00046688
	public void Complete()
	{
		if (!string.IsNullOrEmpty(this.mText) && this.mOffset < this.mText.Length && this.mLabel != null)
		{
			this.mLabel.text = this.mText;
			this.mOffset = this.mText.Length;
		}
		this.destroyMe = true;
	}

	// Token: 0x04000964 RID: 2404
	public int charsPerSecond = 40;

	// Token: 0x04000965 RID: 2405
	private UILabel mLabel;

	// Token: 0x04000966 RID: 2406
	private string mText;

	// Token: 0x04000967 RID: 2407
	private int mOffset;

	// Token: 0x04000968 RID: 2408
	private float mNextChar;

	// Token: 0x04000969 RID: 2409
	private bool destroyMe;

	// Token: 0x0400096A RID: 2410
	private bool destroyed;
}
