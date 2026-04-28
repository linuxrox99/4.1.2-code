using System;
using EB;
using UnityEngine;

// Token: 0x02000357 RID: 855
public class ScrollListItemVisualUpgrade : ScrollListItem
{
	// Token: 0x06001A48 RID: 6728 RVA: 0x000B4788 File Offset: 0x000B2988
	protected override void Awake()
	{
		base.Awake();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelMessage");
		this._labelMessage = Util.FindComponent<UILabel>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UITexture>(objectExactMatch2);
		this._shadowObj = Util.GetObjectExactMatch(base.gameObject, "Shadow");
		this._shadowTexture = Util.FindComponent<UITexture>(this._shadowObj);
		NGUITools.SetActive(this._shadowObj, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "panelInnerBg");
		this._bgTexture = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this._ownedGameObj = Util.GetObjectExactMatch(base.gameObject, "Owned");
		this._saleGameObj = Util.GetObjectExactMatch(base.gameObject, "Sale");
		this.ToggleOwned(false);
		this.ToggleForSale(false);
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
		base.ShowTextureOnClick = true;
		this._defaultIconTexturePosition = this._iconTexture.transform.localPosition;
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06001A49 RID: 6729 RVA: 0x000B48AC File Offset: 0x000B2AAC
	public CarDB.VISUAL_UPGRADE_CATEGORY VisualUpgradeCategory
	{
		get
		{
			return this._vuCategory;
		}
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06001A4A RID: 6730 RVA: 0x000B48B4 File Offset: 0x000B2AB4
	public CarDB.VisualUpgradeMetaData VisualUpgradeMetadata
	{
		get
		{
			return this._vuMetaData;
		}
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06001A4B RID: 6731 RVA: 0x000B48BC File Offset: 0x000B2ABC
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._bgTexture.transform.localScale.x, this._bgTexture.transform.localScale.y);
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06001A4C RID: 6732 RVA: 0x000B4900 File Offset: 0x000B2B00
	// (set) Token: 0x06001A4D RID: 6733 RVA: 0x000B4908 File Offset: 0x000B2B08
	public bool MoveTextureUpOnSelection
	{
		get
		{
			return this._moveTextureUpOnSelection;
		}
		set
		{
			this._moveTextureUpOnSelection = value;
		}
	}

	// Token: 0x1700031B RID: 795
	// (set) Token: 0x06001A4E RID: 6734 RVA: 0x000B4914 File Offset: 0x000B2B14
	public bool ShowShadow
	{
		set
		{
			if (this._shadowObj != null)
			{
				NGUITools.SetActive(this._shadowObj, value);
			}
		}
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x000B4934 File Offset: 0x000B2B34
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		this._texutrePath = "ui_visualupgrade/" + spriteName;
		this._labelMessage.text = label;
		UIUtils.ResizeLabelForText(this._labelMessage);
		this._iconTexture.MakePixelPerfect();
		this._vuCategory = visualUpgradeCategory;
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this.LoadTexture();
	}

	// Token: 0x06001A50 RID: 6736 RVA: 0x000B4994 File Offset: 0x000B2B94
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VisualUpgradeMetaData metaData)
	{
		this._texutrePath = "ui_visualupgrade/" + spriteName;
		this._labelMessage.text = label;
		this._iconTexture.MakePixelPerfect();
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this._vuMetaData = metaData;
		this._vuCategory = metaData.VisualUpgradeCategory;
		this.LoadTexture();
		bool flag = this._vuMetaData.visualUpgradeSoftCurrencySale > 0f || this._vuMetaData.visualUpgradeHardCurrencySale > 0f;
		this.ToggleForSale(flag);
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x000B4A28 File Offset: 0x000B2C28
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._texutrePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		TexturePoolManager.Instance.LoadTexture("ui_visualupgrade/spheres_shadow", this, new global::EB.Action<Texture2D>(this.OnShadowLoaded));
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x000B4A70 File Offset: 0x000B2C70
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._texutrePath);
	}

	// Token: 0x06001A53 RID: 6739 RVA: 0x000B4A84 File Offset: 0x000B2C84
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001A54 RID: 6740 RVA: 0x000B4ACC File Offset: 0x000B2CCC
	private void OnShadowLoaded(Texture2D texture)
	{
		if (texture != null && this._shadowTexture != null)
		{
			this._shadowTexture.mainTexture = texture;
			this._shadowTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001A55 RID: 6741 RVA: 0x000B4B10 File Offset: 0x000B2D10
	public override void OnScrollItemClicked()
	{
		base.OnScrollItemClicked();
		this.ToggleItemSelected(true);
		if (this._vuMetaData != null)
		{
			this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuMetaData);
		}
		else
		{
			this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuCategory);
		}
	}

	// Token: 0x06001A56 RID: 6742 RVA: 0x000B4B70 File Offset: 0x000B2D70
	public override void ToggleItemSelected(bool selected)
	{
		if (selected)
		{
			this._bgTexture.spriteName = "Customize_Tray_Button_Selected";
			if (this._moveTextureUpOnSelection)
			{
				this._iconTexture.transform.localPosition = new Vector3(this._defaultIconTexturePosition.x, this._defaultIconTexturePosition.y + 20f, this._defaultIconTexturePosition.z);
			}
		}
		else
		{
			this._bgTexture.spriteName = "Customize_Tray_Button";
			this._iconTexture.transform.localPosition = this._defaultIconTexturePosition;
		}
		base.ToggleItemSelected(selected);
	}

	// Token: 0x06001A57 RID: 6743 RVA: 0x000B4C0C File Offset: 0x000B2E0C
	public void ToggleOwned(bool visible)
	{
		NGUITools.SetActive(this._ownedGameObj, visible);
	}

	// Token: 0x06001A58 RID: 6744 RVA: 0x000B4C1C File Offset: 0x000B2E1C
	public void ToggleForSale(bool visible)
	{
		NGUITools.SetActive(this._saleGameObj, visible);
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x000B4C2C File Offset: 0x000B2E2C
	public Vector3 GetSize()
	{
		return this._boxCollider.size;
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x000B4C3C File Offset: 0x000B2E3C
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x04001B30 RID: 6960
	private const string BG_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x04001B31 RID: 6961
	private const string BG_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x04001B32 RID: 6962
	private UILabel _labelMessage;

	// Token: 0x04001B33 RID: 6963
	private UITexture _iconTexture;

	// Token: 0x04001B34 RID: 6964
	private UISlicedSprite _bgTexture;

	// Token: 0x04001B35 RID: 6965
	private GameObject _ownedGameObj;

	// Token: 0x04001B36 RID: 6966
	private GameObject _saleGameObj;

	// Token: 0x04001B37 RID: 6967
	private GameObject _callbackGameObject;

	// Token: 0x04001B38 RID: 6968
	private string _callbackFunctionName;

	// Token: 0x04001B39 RID: 6969
	private CarDB.VISUAL_UPGRADE_CATEGORY _vuCategory;

	// Token: 0x04001B3A RID: 6970
	private CarDB.VisualUpgradeMetaData _vuMetaData;

	// Token: 0x04001B3B RID: 6971
	private BoxCollider _boxCollider;

	// Token: 0x04001B3C RID: 6972
	private Vector3 _defaultIconTexturePosition;

	// Token: 0x04001B3D RID: 6973
	private string _texutrePath;

	// Token: 0x04001B3E RID: 6974
	private bool _moveTextureUpOnSelection;

	// Token: 0x04001B3F RID: 6975
	private GameObject _shadowObj;

	// Token: 0x04001B40 RID: 6976
	private UITexture _shadowTexture;

	// Token: 0x04001B41 RID: 6977
	private bool _showShadow;
}
