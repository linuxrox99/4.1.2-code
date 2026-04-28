using System;
using UnityEngine;

// Token: 0x0200021A RID: 538
[AddComponentMenu("NGUI/Examples/UI Cursor")]
[RequireComponent(typeof(UISprite))]
public class UICursor : MonoBehaviour
{
	// Token: 0x060010BB RID: 4283 RVA: 0x00045CE4 File Offset: 0x00043EE4
	private void Awake()
	{
		UICursor.mInstance = this;
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00045CEC File Offset: 0x00043EEC
	private void OnDestroy()
	{
		UICursor.mInstance = null;
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00045CF4 File Offset: 0x00043EF4
	private void Start()
	{
		this.mTrans = base.transform;
		this.mSprite = base.GetComponentInChildren<UISprite>();
		this.mAtlas = this.mSprite.atlas;
		this.mSpriteName = this.mSprite.spriteName;
		this.mSprite.depth = 100;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00045D70 File Offset: 0x00043F70
	private void Update()
	{
		if (this.mSprite.atlas != null)
		{
			Vector3 mousePosition = Input.mousePosition;
			if (this.uiCamera != null)
			{
				mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
				mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(mousePosition);
				if (this.uiCamera.isOrthoGraphic)
				{
					this.mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(this.mTrans.localPosition, this.mTrans.localScale);
				}
			}
			else
			{
				mousePosition.x -= (float)Screen.width * 0.5f;
				mousePosition.y -= (float)Screen.height * 0.5f;
				this.mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(mousePosition, this.mTrans.localScale);
			}
		}
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00045E80 File Offset: 0x00044080
	public static void Clear()
	{
		UICursor.Set(UICursor.mInstance.mAtlas, UICursor.mInstance.mSpriteName);
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00045E9C File Offset: 0x0004409C
	public static void Set(UIAtlas atlas, string sprite)
	{
		if (UICursor.mInstance != null)
		{
			UICursor.mInstance.mSprite.atlas = atlas;
			UICursor.mInstance.mSprite.spriteName = sprite;
			UICursor.mInstance.mSprite.MakePixelPerfect();
			UICursor.mInstance.Update();
		}
	}

	// Token: 0x040008D6 RID: 2262
	private static UICursor mInstance;

	// Token: 0x040008D7 RID: 2263
	public Camera uiCamera;

	// Token: 0x040008D8 RID: 2264
	private Transform mTrans;

	// Token: 0x040008D9 RID: 2265
	private UISprite mSprite;

	// Token: 0x040008DA RID: 2266
	private UIAtlas mAtlas;

	// Token: 0x040008DB RID: 2267
	private string mSpriteName;
}
