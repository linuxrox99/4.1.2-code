using System;
using EB;
using UnityEngine;

// Token: 0x020002C6 RID: 710
public class ClassUnlockCarItem : MonoBehaviour
{
	// Token: 0x060014D3 RID: 5331 RVA: 0x00084A10 File Offset: 0x00082C10
	private void Awake()
	{
		this._thumbnailTexture = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "frameRegular");
		if (objectExactMatch != null)
		{
			this._bgSprite = objectExactMatch.GetComponent<UISprite>();
			if (this._bgSprite != null)
			{
				this._originalColor = this._bgSprite.color;
			}
		}
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x00084A84 File Offset: 0x00082C84
	public void Init(CarDB.CarMetaData metaData)
	{
		this.UpdateCarThumbnail(metaData);
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x00084A90 File Offset: 0x00082C90
	private void UpdateCarThumbnail(CarDB.CarMetaData metaData)
	{
		this._curTexturePath = "ui_thumbnails/" + metaData.name;
		TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x00084AC8 File Offset: 0x00082CC8
	public void OnTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("failed to load thumbnail: " + this._curTexturePath, new object[0]);
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x00084B0C File Offset: 0x00082D0C
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x00084B20 File Offset: 0x00082D20
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x040014CC RID: 5324
	private MyCarsUI parent;

	// Token: 0x040014CD RID: 5325
	private UITexture _thumbnailTexture;

	// Token: 0x040014CE RID: 5326
	private string _curTexturePath;

	// Token: 0x040014CF RID: 5327
	private UISprite _bgSprite;

	// Token: 0x040014D0 RID: 5328
	private Color _originalColor;
}
