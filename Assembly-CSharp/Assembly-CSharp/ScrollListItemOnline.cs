using System;
using EB;
using UnityEngine;

// Token: 0x02000352 RID: 850
public class ScrollListItemOnline : MonoBehaviour
{
	// Token: 0x06001A21 RID: 6689 RVA: 0x000B3948 File Offset: 0x000B1B48
	private void Awake()
	{
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._separatorGameObj = Util.GetObjectExactMatch(base.gameObject, "Separator");
		this._wonLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconWon"));
		this._lostLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconLost"));
		this._softCurLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconCurrency"));
		this._respectLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconRespect"));
		this._iconTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "carTexture"));
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000B3A24 File Offset: 0x000B1C24
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x000B3A5C File Offset: 0x000B1C5C
	public void ToggleSeparator(bool enable)
	{
		NGUITools.SetActive(this._separatorGameObj, enable);
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x000B3A6C File Offset: 0x000B1C6C
	public void SetParameters(float won, float lost, float currencyReward, float respect, string userTexturePath, string userOldTexturePath, string textureName)
	{
		this._wonLabel.text = string.Format("{0:0}", won);
		this._lostLabel.text = string.Format("{0:0}", lost);
		this._softCurLabel.text = string.Format("{0:0}", currencyReward);
		this._respectLabel.text = string.Format("{0:0}", respect);
		this._userTexturePath = userTexturePath;
		this._userOldTexturePath = userOldTexturePath;
		this._stockTexturePath = "ui_thumbnails/" + textureName;
		TexturePoolManager.Instance.LoadTexture(this._userTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x000B3B28 File Offset: 0x000B1D28
	private void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._userOldTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserOldTextureLoaded));
		}
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x000B3B88 File Offset: 0x000B1D88
	private void OnUserOldTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x000B3BE8 File Offset: 0x000B1DE8
	private void OnStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x000B3C30 File Offset: 0x000B1E30
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._userTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._userOldTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._stockTexturePath);
	}

	// Token: 0x04001AF5 RID: 6901
	private UILabel _wonLabel;

	// Token: 0x04001AF6 RID: 6902
	private UILabel _lostLabel;

	// Token: 0x04001AF7 RID: 6903
	private UILabel _softCurLabel;

	// Token: 0x04001AF8 RID: 6904
	private UILabel _respectLabel;

	// Token: 0x04001AF9 RID: 6905
	private GameObject _separatorGameObj;

	// Token: 0x04001AFA RID: 6906
	private UITexture _iconTexture;

	// Token: 0x04001AFB RID: 6907
	private BoxCollider _boxCollider;

	// Token: 0x04001AFC RID: 6908
	private string _userTexturePath;

	// Token: 0x04001AFD RID: 6909
	private string _userOldTexturePath;

	// Token: 0x04001AFE RID: 6910
	private string _stockTexturePath;
}
