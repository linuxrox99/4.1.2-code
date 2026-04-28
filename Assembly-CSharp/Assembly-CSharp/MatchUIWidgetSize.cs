using System;
using EB;
using UnityEngine;

// Token: 0x02000347 RID: 839
[ExecuteInEditMode]
public class MatchUIWidgetSize : MonoBehaviour
{
	// Token: 0x060019DD RID: 6621 RVA: 0x000B2494 File Offset: 0x000B0694
	private void Awake()
	{
		if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
		{
			this.resizeMe = base.GetComponent<UIWidget>();
		}
	}

	// Token: 0x060019DE RID: 6622 RVA: 0x000B24B0 File Offset: 0x000B06B0
	private void Update()
	{
		if (!Application.isPlaying && this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
		{
			this.resizeMe = base.GetComponent<UIWidget>();
		}
		if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget && this.resizeMe == null)
		{
			return;
		}
		if (this.widgetToMatch == null)
		{
			return;
		}
		if (this.widgetToMatch != this.prevWidgetToMatch)
		{
			this.prevWidgetToMatch = this.widgetToMatch;
			if (this.widgetToMatch is UILabel)
			{
				this.labelToMatch = this.widgetToMatch as UILabel;
			}
			else
			{
				this.labelToMatch = null;
			}
			this.Resize();
		}
		else if (this.widgetToMatch.HasChanged() || !Application.isPlaying)
		{
			this.Resize();
		}
		else if (this.labelToMatch != null && this.lastMatchedText != this.labelToMatch.text)
		{
			this.lastMatchedText = this.labelToMatch.text;
			this.Resize();
		}
	}

	// Token: 0x060019DF RID: 6623 RVA: 0x000B25D0 File Offset: 0x000B07D0
	public void Resize()
	{
		if (this.labelToMatch != null)
		{
			this.ResizeToMatchLabel();
		}
		else
		{
			this.ResizeToMatchWidget();
		}
	}

	// Token: 0x060019E0 RID: 6624 RVA: 0x000B2600 File Offset: 0x000B0800
	private int GetHeight(UIWidget w)
	{
		float num = 0f;
		if (w != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform, w.cachedTransform);
			num = bounds.max.y - bounds.min.y;
		}
		return Mathf.RoundToInt(num);
	}

	// Token: 0x060019E1 RID: 6625 RVA: 0x000B2658 File Offset: 0x000B0858
	private int GetWidth(UIWidget w)
	{
		float num = 0f;
		if (w != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform, w.cachedTransform);
			num = bounds.max.y - bounds.min.y;
		}
		return Mathf.RoundToInt(num);
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x000B26B0 File Offset: 0x000B08B0
	private void ResizeToMatchWidget()
	{
		if (this.resizeMe != null && this.widgetToMatch != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.resizeMe.cachedTransform, this.widgetToMatch.cachedTransform);
			Vector2 vector = new Vector2(bounds.max.x - bounds.min.x, bounds.max.y - bounds.min.y);
			this.ResizeToMatch(vector);
		}
	}

	// Token: 0x060019E3 RID: 6627 RVA: 0x000B274C File Offset: 0x000B094C
	private void ResizeToMatchLabel()
	{
		Vector2 labelTextSize = UIUtils.GetLabelTextSize(this.labelToMatch, true);
		this.ResizeToMatch(labelTextSize);
	}

	// Token: 0x060019E4 RID: 6628 RVA: 0x000B2770 File Offset: 0x000B0970
	private void ResizeToMatch(Vector2 targetSize)
	{
		if (this.matchDirection == MatchUIWidgetSize.MatchDirection.Vertical)
		{
			int num = Mathf.RoundToInt(targetSize.y);
			if (this.minSize > 0)
			{
				num = Mathf.Max(this.minSize, num);
			}
			if (this.maxSize > 0)
			{
				num = Mathf.Min(this.maxSize, num);
			}
			if (this.tileSize > 1)
			{
				num += this.tileSize - num % this.tileSize;
			}
			num += this.offset;
			int num2;
			if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
			{
				num2 = this.GetHeight(this.resizeMe);
			}
			else
			{
				num2 = Mathf.RoundToInt(base.transform.localScale.y);
			}
			if (num2 != num)
			{
				if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
				{
					Vector3 localScale = this.resizeMe.cachedTransform.localScale;
					localScale.y = (float)num;
					this.resizeMe.cachedTransform.localScale = localScale;
				}
				else
				{
					Vector3 localScale2 = base.transform.localScale;
					localScale2.y = (float)num;
					base.transform.localScale = localScale2;
				}
			}
		}
		else
		{
			int num3 = Mathf.RoundToInt(targetSize.x);
			if (this.minSize > 0)
			{
				num3 = Mathf.Max(this.minSize, num3);
			}
			if (this.maxSize > 0)
			{
				num3 = Mathf.Min(this.maxSize, num3);
			}
			if (this.tileSize > 1)
			{
				num3 += this.tileSize - num3 % this.tileSize;
			}
			num3 += this.offset;
			int num4;
			if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
			{
				num4 = this.GetWidth(this.resizeMe);
			}
			else
			{
				num4 = Mathf.RoundToInt(base.transform.localScale.x);
			}
			if (num4 != num3)
			{
				if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
				{
					Vector3 localScale3 = this.resizeMe.cachedTransform.localScale;
					localScale3.x = (float)num3;
					this.resizeMe.cachedTransform.localScale = localScale3;
				}
				else
				{
					Vector3 localScale4 = base.transform.localScale;
					localScale4.x = (float)num3;
					base.transform.localScale = localScale4;
				}
			}
		}
	}

	// Token: 0x04001AB1 RID: 6833
	public UIWidget widgetToMatch;

	// Token: 0x04001AB2 RID: 6834
	public MatchUIWidgetSize.MatchDirection matchDirection;

	// Token: 0x04001AB3 RID: 6835
	public MatchUIWidgetSize.WhatToResize whatToResize;

	// Token: 0x04001AB4 RID: 6836
	public int offset;

	// Token: 0x04001AB5 RID: 6837
	public int minSize;

	// Token: 0x04001AB6 RID: 6838
	public int maxSize;

	// Token: 0x04001AB7 RID: 6839
	public int tileSize;

	// Token: 0x04001AB8 RID: 6840
	private UIWidget prevWidgetToMatch;

	// Token: 0x04001AB9 RID: 6841
	private UILabel labelToMatch;

	// Token: 0x04001ABA RID: 6842
	private UIWidget resizeMe;

	// Token: 0x04001ABB RID: 6843
	private string lastMatchedText = string.Empty;

	// Token: 0x02000348 RID: 840
	public enum MatchDirection
	{
		// Token: 0x04001ABD RID: 6845
		Horizontal,
		// Token: 0x04001ABE RID: 6846
		Vertical
	}

	// Token: 0x02000349 RID: 841
	public enum WhatToResize
	{
		// Token: 0x04001AC0 RID: 6848
		UIWidget,
		// Token: 0x04001AC1 RID: 6849
		Transform
	}
}
