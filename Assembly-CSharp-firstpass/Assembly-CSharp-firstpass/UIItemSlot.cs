using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021C RID: 540
public abstract class UIItemSlot : MonoBehaviour
{
	// Token: 0x170002CA RID: 714
	// (get) Token: 0x060010C5 RID: 4293
	protected abstract InvGameItem observedItem { get; }

	// Token: 0x060010C6 RID: 4294
	protected abstract InvGameItem Replace(InvGameItem item);

	// Token: 0x060010C7 RID: 4295 RVA: 0x00045F74 File Offset: 0x00044174
	private void OnTooltip(bool show)
	{
		InvGameItem invGameItem = ((!show) ? null : this.mItem);
		if (invGameItem != null)
		{
			InvBaseItem baseItem = invGameItem.baseItem;
			if (baseItem != null)
			{
				string text = string.Concat(new string[]
				{
					"[",
					NGUITools.EncodeColor(invGameItem.color),
					"]",
					invGameItem.name,
					"[-]\n"
				});
				string text2 = text;
				text = string.Concat(new object[] { text2, "[AFAFAF]Level ", invGameItem.itemLevel, " ", baseItem.slot });
				List<InvStat> list = invGameItem.CalculateStats();
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					InvStat invStat = list[i];
					if (invStat.amount != 0)
					{
						if (invStat.amount < 0)
						{
							text = text + "\n[FF0000]" + invStat.amount;
						}
						else
						{
							text = text + "\n[00FF00]+" + invStat.amount;
						}
						if (invStat.modifier == InvStat.Modifier.Percent)
						{
							text += "%";
						}
						text = text + " " + invStat.id;
						text += "[-]";
					}
					i++;
				}
				if (!string.IsNullOrEmpty(baseItem.description))
				{
					text = text + "\n[FF9900]" + baseItem.description;
				}
				UITooltip.ShowText(text);
				return;
			}
		}
		UITooltip.ShowText(null);
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00046114 File Offset: 0x00044314
	private void OnClick()
	{
		if (UIItemSlot.mDraggedItem != null)
		{
			this.OnDrop(null);
		}
		else if (this.mItem != null)
		{
			UIItemSlot.mDraggedItem = this.Replace(null);
			if (UIItemSlot.mDraggedItem != null)
			{
				NGUITools.PlaySound(this.grabSound);
			}
			this.UpdateCursor();
		}
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0004616C File Offset: 0x0004436C
	private void OnDrag(Vector2 delta)
	{
		if (UIItemSlot.mDraggedItem == null && this.mItem != null)
		{
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
			UIItemSlot.mDraggedItem = this.Replace(null);
			NGUITools.PlaySound(this.grabSound);
			this.UpdateCursor();
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x000461B8 File Offset: 0x000443B8
	private void OnDrop(GameObject go)
	{
		InvGameItem invGameItem = this.Replace(UIItemSlot.mDraggedItem);
		if (UIItemSlot.mDraggedItem == invGameItem)
		{
			NGUITools.PlaySound(this.errorSound);
		}
		else if (invGameItem != null)
		{
			NGUITools.PlaySound(this.grabSound);
		}
		else
		{
			NGUITools.PlaySound(this.placeSound);
		}
		UIItemSlot.mDraggedItem = invGameItem;
		this.UpdateCursor();
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x0004621C File Offset: 0x0004441C
	private void UpdateCursor()
	{
		if (UIItemSlot.mDraggedItem != null && UIItemSlot.mDraggedItem.baseItem != null)
		{
			UICursor.Set(UIItemSlot.mDraggedItem.baseItem.iconAtlas, UIItemSlot.mDraggedItem.baseItem.iconName);
		}
		else
		{
			UICursor.Clear();
		}
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x00046270 File Offset: 0x00044470
	private void Update()
	{
		InvGameItem observedItem = this.observedItem;
		if (this.mItem != observedItem)
		{
			this.mItem = observedItem;
			InvBaseItem invBaseItem = ((observedItem == null) ? null : observedItem.baseItem);
			if (this.label != null)
			{
				string text = ((observedItem == null) ? null : observedItem.name);
				if (string.IsNullOrEmpty(this.mText))
				{
					this.mText = this.label.text;
				}
				this.label.text = ((text == null) ? this.mText : text);
			}
			if (this.icon != null)
			{
				if (invBaseItem == null || invBaseItem.iconAtlas == null)
				{
					this.icon.enabled = false;
				}
				else
				{
					this.icon.atlas = invBaseItem.iconAtlas;
					this.icon.spriteName = invBaseItem.iconName;
					this.icon.enabled = true;
					this.icon.MakePixelPerfect();
				}
			}
			if (this.background != null)
			{
				this.background.color = ((observedItem == null) ? Color.white : observedItem.color);
			}
		}
	}

	// Token: 0x040008DE RID: 2270
	public UISprite icon;

	// Token: 0x040008DF RID: 2271
	public UIWidget background;

	// Token: 0x040008E0 RID: 2272
	public UILabel label;

	// Token: 0x040008E1 RID: 2273
	public AudioClip grabSound;

	// Token: 0x040008E2 RID: 2274
	public AudioClip placeSound;

	// Token: 0x040008E3 RID: 2275
	public AudioClip errorSound;

	// Token: 0x040008E4 RID: 2276
	private InvGameItem mItem;

	// Token: 0x040008E5 RID: 2277
	private string mText = string.Empty;

	// Token: 0x040008E6 RID: 2278
	private static InvGameItem mDraggedItem;
}
