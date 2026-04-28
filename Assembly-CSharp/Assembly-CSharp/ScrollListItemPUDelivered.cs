using System;
using UnityEngine;

// Token: 0x02000353 RID: 851
public class ScrollListItemPUDelivered : ScrollListItem
{
	// Token: 0x06001A2A RID: 6698 RVA: 0x000B3C78 File Offset: 0x000B1E78
	public void SetParameters(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int upgradeLevel)
	{
		if (this._iconTexture == null || this._upgradeName == null || this._previousUpgLvl == null || this._upgLvl == null)
		{
			return;
		}
		this._upgradeName.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
		this._previousUpgLvl.text = (upgradeLevel - 1).ToString();
		this._upgLvl.text = upgradeLevel.ToString();
		this._iconTexture.spriteName = engineUpgradeCategory.ToString().ToLower() + "_small";
		this._iconTexture.MakePixelPerfect();
		this._iconTexture.transform.localScale = this._iconTexture.transform.localScale * 0.5f;
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06001A2B RID: 6699 RVA: 0x000B3D6C File Offset: 0x000B1F6C
	public Vector2 Size
	{
		get
		{
			if (this._boxCollider == null)
			{
				return Vector2.zero;
			}
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x000B3DBC File Offset: 0x000B1FBC
	public override void OnScrollItemClicked()
	{
	}

	// Token: 0x04001AFF RID: 6911
	public UISprite _iconTexture;

	// Token: 0x04001B00 RID: 6912
	public UILabel _upgradeName;

	// Token: 0x04001B01 RID: 6913
	public UILabel _previousUpgLvl;

	// Token: 0x04001B02 RID: 6914
	public UILabel _upgLvl;

	// Token: 0x04001B03 RID: 6915
	public BoxCollider _boxCollider;
}
