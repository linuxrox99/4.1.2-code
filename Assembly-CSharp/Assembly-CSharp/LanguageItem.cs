using System;
using EB;
using UnityEngine;

// Token: 0x02000302 RID: 770
public class LanguageItem : MonoBehaviour
{
	// Token: 0x06001774 RID: 6004 RVA: 0x0009FE58 File Offset: 0x0009E058
	private void Awake()
	{
		this._background = Util.GetObjectExactMatch(base.gameObject, "Background").GetComponent<UISlicedSprite>();
		this._background_dropShadow = Util.GetObjectExactMatch(base.gameObject, "BG_Dropshadow").GetComponent<UISlicedSprite>();
		this._iconTexture = Util.GetObjectExactMatch(base.gameObject, "Icon").GetComponent<UITexture>();
		this._curLanCheckMark = Util.GetObjectExactMatch(base.gameObject, "CurLanCheckMark");
		NGUITools.SetActive(this._curLanCheckMark, false);
		if (this._language == Language.English)
		{
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/English_US", this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/English_UK", this, new global::EB.Action<Texture2D>(this.OnSecondaryTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/" + this._language, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x0009FF50 File Offset: 0x0009E150
	public void Select()
	{
		this.OnClicked();
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x0009FF58 File Offset: 0x0009E158
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x0009FFA0 File Offset: 0x0009E1A0
	private void OnSecondaryTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "Icon2").GetComponent<UITexture>();
			component.mainTexture = texture;
			component.MakePixelPerfect();
			component.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x0009FFF0 File Offset: 0x0009E1F0
	private void OnClicked()
	{
		base.transform.parent.BroadcastMessage("OnLanguageItemClicked", this._language);
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x000A0020 File Offset: 0x0009E220
	private void OnLanguageItemClicked(Language language)
	{
		if (this._language == language)
		{
			this._background.color = new Color(1f, 1f, 1f, 0.15f);
			NGUITools.SetActive(this._background_dropShadow.gameObject, true);
			NGUITools.SetActive(this._curLanCheckMark, true);
		}
		else
		{
			this._background.color = new Color(1f, 1f, 1f, 1f);
			NGUITools.SetActive(this._background_dropShadow.gameObject, false);
			NGUITools.SetActive(this._curLanCheckMark, false);
		}
	}

	// Token: 0x040017D7 RID: 6103
	public Language _language;

	// Token: 0x040017D8 RID: 6104
	private UISlicedSprite _background;

	// Token: 0x040017D9 RID: 6105
	private UISlicedSprite _background_dropShadow;

	// Token: 0x040017DA RID: 6106
	private UITexture _iconTexture;

	// Token: 0x040017DB RID: 6107
	private GameObject _curLanCheckMark;
}
