using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020002B2 RID: 690
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour
{
	// Token: 0x060014A2 RID: 5282 RVA: 0x000613BC File Offset: 0x0005F5BC
	public void Clear()
	{
		this.mParagraphs.Clear();
		this.UpdateVisibleText();
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x000613D0 File Offset: 0x0005F5D0
	public void Add(string text)
	{
		this.Add(text, true);
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x000613DC File Offset: 0x0005F5DC
	protected void Add(string text, bool updateVisible)
	{
		UITextList.Paragraph paragraph;
		if (this.mParagraphs.Count < this.maxEntries)
		{
			paragraph = new UITextList.Paragraph();
		}
		else
		{
			paragraph = this.mParagraphs[0];
			this.mParagraphs.RemoveAt(0);
		}
		paragraph.text = text;
		this.mParagraphs.Add(paragraph);
		if (this.textLabel != null && this.textLabel.font != null)
		{
			paragraph.lines = this.textLabel.font.WrapText(paragraph.text, this.maxWidth / this.textLabel.transform.localScale.y, this.textLabel.maxLineCount, this.textLabel.supportEncoding, this.textLabel.symbolStyle).Split(this.mSeparator);
			this.mTotalLines = 0;
			int i = 0;
			int count = this.mParagraphs.Count;
			while (i < count)
			{
				this.mTotalLines += this.mParagraphs[i].lines.Length;
				i++;
			}
		}
		if (updateVisible)
		{
			this.UpdateVisibleText();
		}
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x00061518 File Offset: 0x0005F718
	private void Awake()
	{
		if (this.textLabel == null)
		{
			this.textLabel = base.GetComponentInChildren<UILabel>();
		}
		if (this.textLabel != null)
		{
			this.textLabel.lineWidth = 0;
		}
		Collider collider = base.collider;
		if (collider != null)
		{
			if (this.maxHeight <= 0f)
			{
				this.maxHeight = collider.bounds.size.y / base.transform.lossyScale.y;
			}
			if (this.maxWidth <= 0f)
			{
				this.maxWidth = collider.bounds.size.x / base.transform.lossyScale.x;
			}
		}
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x000615F8 File Offset: 0x0005F7F8
	private void OnSelect(bool selected)
	{
		this.mSelected = selected;
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x00061604 File Offset: 0x0005F804
	protected void UpdateVisibleText()
	{
		if (this.textLabel != null)
		{
			UIFontBase font = this.textLabel.font;
			if (font != null)
			{
				int num = 0;
				int num2 = ((this.maxHeight <= 0f) ? 100000 : Mathf.FloorToInt(this.maxHeight / this.textLabel.cachedTransform.localScale.y));
				int num3 = Mathf.RoundToInt(this.mScroll);
				if (num2 + num3 > this.mTotalLines)
				{
					num3 = Mathf.Max(0, this.mTotalLines - num2);
					this.mScroll = (float)num3;
				}
				if (this.style == UITextList.Style.Chat)
				{
					num3 = Mathf.Max(0, this.mTotalLines - num2 - num3);
				}
				StringBuilder stringBuilder = new StringBuilder();
				int i = 0;
				int count = this.mParagraphs.Count;
				while (i < count)
				{
					UITextList.Paragraph paragraph = this.mParagraphs[i];
					int j = 0;
					int num4 = paragraph.lines.Length;
					while (j < num4)
					{
						string text = paragraph.lines[j];
						if (num3 > 0)
						{
							num3--;
						}
						else
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append("\n");
							}
							stringBuilder.Append(text);
							num++;
							if (num >= num2)
							{
								break;
							}
						}
						j++;
					}
					if (num >= num2)
					{
						break;
					}
					i++;
				}
				this.textLabel.text = stringBuilder.ToString();
			}
		}
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x00061794 File Offset: 0x0005F994
	private void OnScroll(float val)
	{
		if (this.mSelected && this.supportScrollWheel)
		{
			val *= ((this.style != UITextList.Style.Chat) ? (-10f) : 10f);
			this.mScroll = Mathf.Max(0f, this.mScroll + val);
			this.UpdateVisibleText();
		}
	}

	// Token: 0x04000CC6 RID: 3270
	public UITextList.Style style;

	// Token: 0x04000CC7 RID: 3271
	public UILabel textLabel;

	// Token: 0x04000CC8 RID: 3272
	public float maxWidth;

	// Token: 0x04000CC9 RID: 3273
	public float maxHeight;

	// Token: 0x04000CCA RID: 3274
	public int maxEntries = 50;

	// Token: 0x04000CCB RID: 3275
	public bool supportScrollWheel = true;

	// Token: 0x04000CCC RID: 3276
	protected char[] mSeparator = new char[] { '\n' };

	// Token: 0x04000CCD RID: 3277
	protected List<UITextList.Paragraph> mParagraphs = new List<UITextList.Paragraph>();

	// Token: 0x04000CCE RID: 3278
	protected float mScroll;

	// Token: 0x04000CCF RID: 3279
	protected bool mSelected;

	// Token: 0x04000CD0 RID: 3280
	protected int mTotalLines;

	// Token: 0x020002B3 RID: 691
	public enum Style
	{
		// Token: 0x04000CD2 RID: 3282
		Text,
		// Token: 0x04000CD3 RID: 3283
		Chat
	}

	// Token: 0x020002B4 RID: 692
	protected class Paragraph
	{
		// Token: 0x04000CD4 RID: 3284
		public string text;

		// Token: 0x04000CD5 RID: 3285
		public string[] lines;
	}
}
