using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200026A RID: 618
public class CarPurchasedUI : PopupScript
{
	// Token: 0x0600109B RID: 4251 RVA: 0x00062884 File Offset: 0x00060A84
	protected override void OnStart()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		this._frameCount = global::UnityEngine.Time.frameCount;
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x000628D8 File Offset: 0x00060AD8
	public void SetParamsPinkSlip(CarDB.CarMetaData carMetaData, string title, string sub, string desc, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		if (carMetaData != null)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", desc);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", title);
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", sub);
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			this._callback = callback;
		}
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x00062964 File Offset: 0x00060B64
	public void SetParams(CarDB.CarMetaData carMetaData)
	{
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DESC", new object[] { carMetaData.friendlyName });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_PURCHASE_CONFIRM_TITLE");
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", "ID_UI_PURCHASE_CONFIRM_SUB");
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x00062A08 File Offset: 0x00060C08
	protected override void OnUpdate()
	{
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x00062A0C File Offset: 0x00060C0C
	private void OnYes(GameObject caller)
	{
		if (global::UnityEngine.Time.frameCount > this._frameCount + 2)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
			base.ClosePopup();
		}
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x00062A4C File Offset: 0x00060C4C
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
			if (objectExactMatch2 != null)
			{
				AnimatePosition.Do(objectExactMatch2, EZAnimation.ANIM_MODE.By, new Vector3(-2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
			if (objectExactMatch3 != null)
			{
				AnimatePosition.Do(objectExactMatch3, EZAnimation.ANIM_MODE.By, new Vector3(2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
		}
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x00062B34 File Offset: 0x00060D34
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x00062B48 File Offset: 0x00060D48
	private new void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x04001090 RID: 4240
	private string _curTexturePath;

	// Token: 0x04001091 RID: 4241
	private int _frameCount;
}
