using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000269 RID: 617
public class CarAwardedUI : PopupScript
{
	// Token: 0x06001094 RID: 4244 RVA: 0x00062650 File Offset: 0x00060850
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

	// Token: 0x06001095 RID: 4245 RVA: 0x000626A4 File Offset: 0x000608A4
	public void SetParams(CarDB.CarMetaData carMetaData)
	{
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_CAR_REWARD_DELIVERY_DESC", new object[] { carMetaData.friendlyName });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_PURCHASE_CONFIRM_TITLE");
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", "ID_UI_CAR_REWARD_DELIVERY_SUB");
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00062748 File Offset: 0x00060948
	private void OnYes(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnCarAwardedUIYes", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x00062778 File Offset: 0x00060978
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

	// Token: 0x06001098 RID: 4248 RVA: 0x00062860 File Offset: 0x00060A60
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00062874 File Offset: 0x00060A74
	private new void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x0400108E RID: 4238
	private string _curTexturePath;

	// Token: 0x0400108F RID: 4239
	private int _frameCount;
}
