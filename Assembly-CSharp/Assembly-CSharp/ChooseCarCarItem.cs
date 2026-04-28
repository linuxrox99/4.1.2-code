using System;
using EB;
using UnityEngine;

// Token: 0x020002C5 RID: 709
public class ChooseCarCarItem : MonoBehaviour
{
	// Token: 0x060014C6 RID: 5318 RVA: 0x00084754 File Offset: 0x00082954
	private void Awake()
	{
		this._thumbnailTexture = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		this._checkTexture = Util.GetObjectExactMatch(base.gameObject, "CheckTexture").GetComponent<UITexture>();
		this._piLabel = Util.GetObjectExactMatch(base.gameObject, "LabelPI").GetComponent<UILabel>();
		this._maxPiLabel = Util.GetObjectExactMatch(base.gameObject, "LabelMaxPI").GetComponent<UILabel>();
		this._nameLabel = Util.GetObjectExactMatch(base.gameObject, "NameLabel").GetComponent<UILabel>();
		this._logoIcon = Util.GetObjectExactMatch(base.gameObject, "LogoIcon").GetComponent<UISprite>();
		this._selectionHolder = Util.GetObjectExactMatch(base.gameObject, "SelectionHolder");
		this.Deselect();
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x00084820 File Offset: 0x00082A20
	public void Init(CarDB.CarMetaData metaData, int saleIndex = -1)
	{
		this._carMetaData = metaData;
		this._saleIndex = saleIndex;
		this._piLabel.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(CarDB.GetRecipe(metaData)).ToString();
		this._maxPiLabel.text = "/" + CarStatsDisplayHelper.Instance.GetMaxPiForDefaultClass(metaData).ToString();
		this._nameLabel.text = metaData.friendlyName;
		this._logoIcon.spriteName = metaData.logoSpriteName;
		this._logoIcon.MakePixelPerfect();
		this._logoIcon.transform.localScale *= 0.63f;
		TexturePoolManager.Instance.LoadTexture("ui_misc/checkmark", this, new global::EB.Action<Texture2D>(this.OnCheckmarkTextureLoaded));
		this.UpdateCarThumbnail(this._carMetaData);
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x000848FC File Offset: 0x00082AFC
	public void Select()
	{
		this._selectionHolder.SetActive(true);
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x0008490C File Offset: 0x00082B0C
	public void Deselect()
	{
		this._selectionHolder.SetActive(false);
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x0008491C File Offset: 0x00082B1C
	private void UpdateCarThumbnail(CarDB.CarMetaData metaData)
	{
		this._curTexturePath = "ui_thumbnails/" + metaData.name;
		TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x00084954 File Offset: 0x00082B54
	public void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("ChooseCarCarItem: failed to load thumbnail: " + this._curTexturePath, new object[0]);
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x00084998 File Offset: 0x00082B98
	public void OnCheckmarkTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("ChooseCarCarItem: failed to load checkmark texture!", new object[0]);
			return;
		}
		this._checkTexture.mainTexture = texture;
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x000849C4 File Offset: 0x00082BC4
	public void OnTextureFadeInComplete(UITweener tweener)
	{
		global::UnityEngine.Object.Destroy(tweener);
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x000849CC File Offset: 0x00082BCC
	private void ReleaseTextures()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
		TexturePoolManager.Instance.ReleaseTexture("ui_misc/checkmark");
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x000849F0 File Offset: 0x00082BF0
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x060014D0 RID: 5328 RVA: 0x000849F8 File Offset: 0x00082BF8
	public CarDB.CarMetaData CarMetaData
	{
		get
		{
			return this._carMetaData;
		}
	}

	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x060014D1 RID: 5329 RVA: 0x00084A00 File Offset: 0x00082C00
	public int SaleIndex
	{
		get
		{
			return this._saleIndex;
		}
	}

	// Token: 0x040014C2 RID: 5314
	private GameObject _selectionHolder;

	// Token: 0x040014C3 RID: 5315
	private string _curTexturePath;

	// Token: 0x040014C4 RID: 5316
	private UITexture _thumbnailTexture;

	// Token: 0x040014C5 RID: 5317
	private UITexture _checkTexture;

	// Token: 0x040014C6 RID: 5318
	private UISprite _logoIcon;

	// Token: 0x040014C7 RID: 5319
	private UILabel _piLabel;

	// Token: 0x040014C8 RID: 5320
	private UILabel _maxPiLabel;

	// Token: 0x040014C9 RID: 5321
	private UILabel _nameLabel;

	// Token: 0x040014CA RID: 5322
	private CarDB.CarMetaData _carMetaData;

	// Token: 0x040014CB RID: 5323
	private int _saleIndex = -1;
}
