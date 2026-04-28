using System;
using EB;
using UnityEngine;

// Token: 0x02000323 RID: 803
public class VisualUpgradeRimPaintItem : MonoBehaviour
{
	// Token: 0x06001903 RID: 6403 RVA: 0x000AC9C8 File Offset: 0x000AABC8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UITexture>(objectExactMatch);
		this._defaultIconTexturePosition = this._iconTexture.transform.localPosition;
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._ownedGameObj = Util.GetObjectExactMatch(base.gameObject, "OwnedIcon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Container");
		objectExactMatch2.transform.localScale = new Vector3(-objectExactMatch2.transform.localScale.x, objectExactMatch2.transform.localScale.y, objectExactMatch2.transform.localScale.z);
		this.ToggleOwned(false);
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06001904 RID: 6404 RVA: 0x000ACA94 File Offset: 0x000AAC94
	public CarDB.VisualUpgradeMetaData VisualUpgradeMetadata
	{
		get
		{
			return this._vuMetaData;
		}
	}

	// Token: 0x06001905 RID: 6405 RVA: 0x000ACA9C File Offset: 0x000AAC9C
	public void SetParameters(GameObject callbackGameObject, string callbackFunctionName, CarDB.VisualUpgradeMetaData metaData)
	{
		this._texutrePath = "ui_visualupgrade/" + metaData.visualUpgradeUIIconName;
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callbackFunctionName;
		this._vuMetaData = metaData;
		this.LoadTexture();
	}

	// Token: 0x06001906 RID: 6406 RVA: 0x000ACAD0 File Offset: 0x000AACD0
	public void SelectItemWithNoCallback()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this.ToggleItemSelected(true);
	}

	// Token: 0x06001907 RID: 6407 RVA: 0x000ACB08 File Offset: 0x000AAD08
	public virtual void OnScrollItemClicked()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this.ToggleItemSelected(true);
		this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuMetaData);
	}

	// Token: 0x06001908 RID: 6408 RVA: 0x000ACB54 File Offset: 0x000AAD54
	public void ToggleItemSelected(bool selected)
	{
		if (selected)
		{
			this._iconTexture.transform.localPosition = new Vector3(this._defaultIconTexturePosition.x, this._defaultIconTexturePosition.y + 20f, this._defaultIconTexturePosition.z);
		}
		else
		{
			this._iconTexture.transform.localPosition = this._defaultIconTexturePosition;
		}
	}

	// Token: 0x06001909 RID: 6409 RVA: 0x000ACBC0 File Offset: 0x000AADC0
	public void ToggleOwned(bool visible)
	{
		NGUITools.SetActive(this._ownedGameObj, visible);
	}

	// Token: 0x0600190A RID: 6410 RVA: 0x000ACBD0 File Offset: 0x000AADD0
	public Vector3 GetSize()
	{
		return this._boxCollider.size;
	}

	// Token: 0x0600190B RID: 6411 RVA: 0x000ACBE0 File Offset: 0x000AADE0
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._texutrePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x0600190C RID: 6412 RVA: 0x000ACC00 File Offset: 0x000AAE00
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._texutrePath);
	}

	// Token: 0x0600190D RID: 6413 RVA: 0x000ACC14 File Offset: 0x000AAE14
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x000ACC3C File Offset: 0x000AAE3C
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x040019A1 RID: 6561
	private UITexture _iconTexture;

	// Token: 0x040019A2 RID: 6562
	private Vector3 _defaultIconTexturePosition;

	// Token: 0x040019A3 RID: 6563
	private string _callbackFunctionName;

	// Token: 0x040019A4 RID: 6564
	private CarDB.VisualUpgradeMetaData _vuMetaData;

	// Token: 0x040019A5 RID: 6565
	private BoxCollider _boxCollider;

	// Token: 0x040019A6 RID: 6566
	private GameObject _callbackGameObject;

	// Token: 0x040019A7 RID: 6567
	private GameObject _ownedGameObj;

	// Token: 0x040019A8 RID: 6568
	private string _texutrePath;
}
