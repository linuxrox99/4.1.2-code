using System;
using EB;
using UnityEngine;

// Token: 0x02000354 RID: 852
public class ScrollListItemPerformanceUpgrade : ScrollListItem
{
	// Token: 0x06001A2E RID: 6702 RVA: 0x000B3DC8 File Offset: 0x000B1FC8
	protected override void Awake()
	{
		base.Awake();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelMessage");
		this._labelMessage = Util.FindComponent<UILabel>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UISprite>(objectExactMatch2);
		this._fullyUpgradedIcon = Util.GetObjectExactMatch(base.gameObject, "FullyUpgradedIcon");
		this._canUpgradeArrow = Util.GetObjectExactMatch(base.gameObject, "UpgradeArrow");
		NGUITools.SetActive(this._canUpgradeArrow, false);
		this._clockIcon = Util.GetObjectExactMatch(base.gameObject, "ClockIcon");
		NGUITools.SetActive(this._clockIcon, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "panelInnerBg");
		this._bgTexture = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this._glowAnim = Util.FindComponent<AnimatedAlpha>(this._glow);
		NGUITools.SetActive(this._fullyUpgradedIcon, false);
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001A2F RID: 6703 RVA: 0x000B3EC8 File Offset: 0x000B20C8
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._bgTexture.transform.localScale.x, this._bgTexture.transform.localScale.y);
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06001A30 RID: 6704 RVA: 0x000B3F0C File Offset: 0x000B210C
	public CarDB.ENGINE_UPGRADE_CATEGORY EngineUpgradeCategory
	{
		get
		{
			return this._engineUpgradeCategory;
		}
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x000B3F14 File Offset: 0x000B2114
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, string textureName)
	{
		this._labelMessage.text = label;
		UIUtils.ResizeLabelForText(this._labelMessage);
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this._engineUpgradeCategory = engineUpgradeCategory;
		this._iconTexture.spriteName = textureName;
		this._iconTexture.MakePixelPerfect();
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x000B3F68 File Offset: 0x000B2168
	public override void OnScrollItemClicked()
	{
		base.OnScrollItemClicked();
		this._callbackGameObject.SendMessage(this._callbackFunctionName, this._engineUpgradeCategory);
		this.ToggleItemSelected(true);
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x000B3F94 File Offset: 0x000B2194
	public override void ToggleItemSelected(bool selected)
	{
		this._bgTexture.spriteName = ((!selected) ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
		base.ToggleItemSelected(selected);
		if (this._glowAnim != null)
		{
			UITexture component = this._glow.GetComponent<UITexture>();
			if (selected)
			{
				this._glowAnim.enabled = false;
				if (component != null)
				{
					component.alpha = 1f;
				}
			}
			else
			{
				this._glowAnim.enabled = true;
			}
		}
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x000B4020 File Offset: 0x000B2220
	public void ToggleFullyUpgradeIcon(bool enable)
	{
		if (this._fullyUpgradedIcon != null)
		{
			NGUITools.SetActive(this._fullyUpgradedIcon, enable);
		}
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000B4040 File Offset: 0x000B2240
	public void ToggleClockIcon(bool enable)
	{
		if (this._clockIcon != null)
		{
			NGUITools.SetActive(this._clockIcon, enable);
		}
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x000B4060 File Offset: 0x000B2260
	public void ToggleCanUpgradeIconAndGlow(bool enable)
	{
		if (this._glow != null)
		{
			UITexture component = this._glow.GetComponent<UITexture>();
			if (component != null)
			{
				component.color = ((!enable) ? this.NORMAL_GLOW : this.CAN_UPGRADE_GLOW);
			}
			NGUITools.SetActive(this._glow, false);
		}
		if (this._canUpgradeArrow != null)
		{
			NGUITools.SetActive(this._canUpgradeArrow, enable);
		}
	}

	// Token: 0x04001B04 RID: 6916
	private const string BG_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x04001B05 RID: 6917
	private const string BG_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x04001B06 RID: 6918
	public Color NORMAL_GLOW;

	// Token: 0x04001B07 RID: 6919
	public Color CAN_UPGRADE_GLOW;

	// Token: 0x04001B08 RID: 6920
	public Color CAN_UPGRADE_TINT;

	// Token: 0x04001B09 RID: 6921
	private UILabel _labelMessage;

	// Token: 0x04001B0A RID: 6922
	private UISprite _iconTexture;

	// Token: 0x04001B0B RID: 6923
	private UISlicedSprite _bgTexture;

	// Token: 0x04001B0C RID: 6924
	private GameObject _fullyUpgradedIcon;

	// Token: 0x04001B0D RID: 6925
	private GameObject _canUpgradeArrow;

	// Token: 0x04001B0E RID: 6926
	private GameObject _clockIcon;

	// Token: 0x04001B0F RID: 6927
	private GameObject _callbackGameObject;

	// Token: 0x04001B10 RID: 6928
	private string _callbackFunctionName;

	// Token: 0x04001B11 RID: 6929
	private CarDB.ENGINE_UPGRADE_CATEGORY _engineUpgradeCategory;

	// Token: 0x04001B12 RID: 6930
	private AnimatedAlpha _glowAnim;
}
