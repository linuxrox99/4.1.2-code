using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000290 RID: 656
public class GachaRewardItem : MonoBehaviour
{
	// Token: 0x06001211 RID: 4625 RVA: 0x0006D3B4 File Offset: 0x0006B5B4
	private void Awake()
	{
		this._globalHolder = Util.GetObjectExactMatch(base.gameObject, "Holder_Global");
		this._descriptionLabel = Util.GetObjectExactMatch(base.gameObject, "Label_Description").GetComponent<UILabel>();
		this._prizeNameLabel = Util.GetObjectExactMatch(base.gameObject, "Label_PrizeName").GetComponent<UILabel>();
		this._carPILabel = Util.GetObjectExactMatch(this._carMode, "Label_PI").GetComponent<UILabel>();
		this._carMaxPILabel = Util.GetObjectExactMatch(this._carMode, "Label_MaxPI").GetComponent<UILabel>();
		this._carTierLabel = Util.GetObjectExactMatch(this._carMode, "Label_Tier").GetComponent<UILabel>();
		this._carTierBanner = Util.GetObjectExactMatch(this._carMode, "Sprite_TierBanner").GetComponent<UISlicedSprite>();
		this._spritePI = Util.GetObjectExactMatch(this._carMode, "Sprite_PI").GetComponent<UISprite>();
		this._prizeTexture = Util.GetObjectExactMatch(this._prizeMode, "Texture_Prize").GetComponent<UITexture>();
		this._carTexture = Util.GetObjectExactMatch(this._carMode, "Texture_Car").GetComponent<UITexture>();
		this._carOutlineTexture = Util.GetObjectExactMatch(this._carMode, "Texture_CarOutline").GetComponent<UITexture>();
		this._carKeysTexture = Util.GetObjectExactMatch(this._carMode, "Texture_CarKeys").GetComponent<UITexture>();
		this._carInfoHolder = Util.GetObjectExactMatch(this._carMode, "Holder_CarInfo");
		this._descriptionLabel.transform.localPosition += Vector3.right * 4000f;
		this._prizeNameLabel.transform.localPosition += Vector3.right * 4000f;
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x0006D56C File Offset: 0x0006B76C
	public void Init(RedeemerItem info, GachaRewardsUI parentScreen)
	{
		if (info == null)
		{
			return;
		}
		this._parentScreen = parentScreen;
		this._info = info;
		if (this._info.Type == "car" || this._info.Type == "elite")
		{
			this._activeMode = this._carMode;
			NGUITools.SetActive(this._prizeMode, false);
			string textureName = Hub.Instance.RedeemerManager.GetTextureName(info, true);
			TexturePoolManager.Instance.LoadTexture(textureName, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			this._loadedTextures.Add(textureName);
			string text = "ui_gacha/car_outline";
			this._loadedTextures.Add(text);
			TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnCarOutlineTextureLoaded));
			string text2 = "ui_gacha/car_keys";
			this._loadedTextures.Add(text2);
			TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnCarKeysTextureLoaded));
			string text3 = "car_attribute_" + this._info.Data;
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text3);
			this._carPILabel.text = CarStatsDisplayHelper.Instance.GetStockPI(text3).ToString() + "/";
			this._carMaxPILabel.text = CarStatsDisplayHelper.Instance.GetMaxPiForDefaultClass(carMetaData).ToString();
			this._carTierLabel.text = (carMetaData.carClass + 1).ToString();
			this._carTierBanner.color = MapManager.Instance.GetColorFromClass(MapManager.GetRaceClassFromCarClass((CarClass.CAR_CLASS)carMetaData.carClass));
			this._spritePI.color = MapManager.Instance.GetColorFromClass(MapManager.GetRaceClassFromCarClass((CarClass.CAR_CLASS)carMetaData.carClass));
			this._prizeNameLabel.text = Hub.Instance.RedeemerManager.GetLabel(this._info);
			this._descriptionLabel.text = Localizer.Format("ID_UI_GACHA_PRIZE_CAR_DESCRIPTION", new object[] { carMetaData.carClass + 1 });
			NGUITools.SetActive(this._carTexture.gameObject, false);
			NGUITools.SetActive(this._carKeysTexture.gameObject, false);
			NGUITools.SetActive(this._carInfoHolder, false);
		}
		else
		{
			this._activeMode = this._prizeMode;
			NGUITools.SetActive(this._carMode, false);
			this._prizeNameLabel.text = this._info.Quantity.ToString() + " " + Hub.Instance.RedeemerManager.GetLabel(this._info);
			this._prizeNameLabel.lineWidth = 256;
			this._prizeNameLabel.maxLineCount = 2;
			this._descriptionLabel.text = string.Empty;
			string textureName2 = Hub.Instance.RedeemerManager.GetTextureName(info, false);
			this._loadedTextures.Add(textureName2);
			TexturePoolManager.Instance.LoadTexture(textureName2, this, new global::EB.Action<Texture2D>(this.OnPrizeTextureLoaded));
			NGUITools.SetActive(this._prizeTexture.gameObject, false);
		}
		this._preRevealHolder = Util.GetObjectExactMatch(this._activeMode, "Panel_PreReveal");
		this._questionMarkTexture = Util.GetObjectExactMatch(this._preRevealHolder, "Texture_QestionMark").GetComponent<UITexture>();
		string text4 = "ui_misc/question_mark_glow";
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnQuestionMarkTextureLoaded));
		this._alphaPanel = this._activeMode.GetComponent<UIPanelAlpha>();
		this._alphaPanel.alpha = 0f;
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x0006D8F0 File Offset: 0x0006BAF0
	public IEnumerator DoIntroAnimation()
	{
		NGUITools.SetActive(this._globalHolder, true);
		StampAnimation initialStampAnim = this._activeMode.GetComponent<StampAnimation>();
		initialStampAnim.Begin(1f, true);
		yield return base.StartCoroutine(this.DoAlphaAnimation(0.5f, 0f, 0f, 1f));
		this._parentScreen.ReadyCount++;
		yield break;
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0006D90C File Offset: 0x0006BB0C
	private IEnumerator DoAlphaAnimation(float duration, float delay, float from, float to)
	{
		float timer = 0f;
		float alphaDelta = to - from;
		yield return new WaitForSeconds(delay);
		while (timer < duration)
		{
			timer += global::UnityEngine.Time.deltaTime;
			this._alphaPanel.alpha = from + alphaDelta * timer / duration;
			yield return 0;
		}
		yield break;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x0006D964 File Offset: 0x0006BB64
	public IEnumerator DoReveal()
	{
		TweenScale revealScaleAnim = this._activeMode.GetComponent<TweenScale>();
		revealScaleAnim.Play(true);
		yield return new WaitForSeconds(revealScaleAnim.duration);
		NGUITools.SetActive(this._preRevealHolder, false);
		if (this._info.Type == "car" || this._info.Type == "elite")
		{
			NGUITools.SetActive(this._carTexture.gameObject, true);
			NGUITools.SetActive(this._carInfoHolder, true);
		}
		else
		{
			NGUITools.SetActive(this._prizeTexture.gameObject, true);
		}
		revealScaleAnim.Toggle();
		ParticleSystem particles = Util.GetObjectExactMatch(base.gameObject, "fx_p_racewars").GetComponent<ParticleSystem>();
		NGUITools.SetActive(particles.gameObject, true);
		particles.Play();
		yield return new WaitForSeconds(revealScaleAnim.duration);
		if (this._info.Type == "car" || this._info.Type == "elite")
		{
			NGUITools.SetActive(this._carKeysTexture.gameObject, true);
			TweenScale keyScale = this._carKeysTexture.gameObject.GetComponent<TweenScale>();
			TweenAlpha keyAlpha = this._carKeysTexture.gameObject.GetComponent<TweenAlpha>();
			keyScale.Play(true);
			keyAlpha.Play(true);
		}
		GameObject shineHolder = Util.GetObjectExactMatch(this._activeMode, "Panel_Shine");
		TweenAlpha shineAlpha = shineHolder.GetComponent<TweenAlpha>();
		shineAlpha.Play(true);
		foreach (TweenPosition shinePosAnim in shineHolder.GetComponentsInChildren<TweenPosition>())
		{
			shinePosAnim.Play(true);
		}
		this._descriptionLabel.GetComponent<TweenPosition>().Play(true);
		this._prizeNameLabel.GetComponent<TweenPosition>().Play(true);
		this._parentScreen.RevealedCount++;
		yield break;
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x0006D980 File Offset: 0x0006BB80
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x0006D988 File Offset: 0x0006BB88
	private void ReleaseTextures()
	{
		foreach (string text in this._loadedTextures)
		{
			if (!string.IsNullOrEmpty(text))
			{
				TexturePoolManager.Instance.ReleaseTexture(text);
			}
		}
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0006DA00 File Offset: 0x0006BC00
	private void OnQuestionMarkTextureLoaded(Texture texture)
	{
		if (texture == null || this._questionMarkTexture == null)
		{
			return;
		}
		this._questionMarkTexture.mainTexture = texture;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0006DA38 File Offset: 0x0006BC38
	private void OnCarKeysTextureLoaded(Texture texture)
	{
		if (texture == null || this._carKeysTexture == null)
		{
			return;
		}
		this._carKeysTexture.mainTexture = texture;
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x0006DA70 File Offset: 0x0006BC70
	private void OnCarOutlineTextureLoaded(Texture texture)
	{
		if (texture == null || this._carOutlineTexture == null)
		{
			return;
		}
		this._carOutlineTexture.mainTexture = texture;
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x0006DAA8 File Offset: 0x0006BCA8
	private void OnCarTextureLoaded(Texture texture)
	{
		if (texture == null || this._carTexture == null)
		{
			return;
		}
		this._carTexture.mainTexture = texture;
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x0006DAE0 File Offset: 0x0006BCE0
	private void OnPrizeTextureLoaded(Texture2D texture)
	{
		if (texture == null || this._prizeTexture == null)
		{
			return;
		}
		this._prizeTexture.mainTexture = texture;
	}

	// Token: 0x040011F2 RID: 4594
	public GameObject _globalHolder;

	// Token: 0x040011F3 RID: 4595
	public GameObject _carMode;

	// Token: 0x040011F4 RID: 4596
	public GameObject _prizeMode;

	// Token: 0x040011F5 RID: 4597
	public RedeemerItem _info;

	// Token: 0x040011F6 RID: 4598
	private GameObject _activeMode;

	// Token: 0x040011F7 RID: 4599
	private GameObject _carInfoHolder;

	// Token: 0x040011F8 RID: 4600
	private GameObject _preRevealHolder;

	// Token: 0x040011F9 RID: 4601
	private GachaRewardsUI _parentScreen;

	// Token: 0x040011FA RID: 4602
	private UIPanelAlpha _alphaPanel;

	// Token: 0x040011FB RID: 4603
	private UILabel _descriptionLabel;

	// Token: 0x040011FC RID: 4604
	private UILabel _prizeNameLabel;

	// Token: 0x040011FD RID: 4605
	private UILabel _carPILabel;

	// Token: 0x040011FE RID: 4606
	private UILabel _carMaxPILabel;

	// Token: 0x040011FF RID: 4607
	private UILabel _carTierLabel;

	// Token: 0x04001200 RID: 4608
	private UISlicedSprite _carTierBanner;

	// Token: 0x04001201 RID: 4609
	private UISprite _spritePI;

	// Token: 0x04001202 RID: 4610
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x04001203 RID: 4611
	private UITexture _prizeTexture;

	// Token: 0x04001204 RID: 4612
	private UITexture _carTexture;

	// Token: 0x04001205 RID: 4613
	private UITexture _carOutlineTexture;

	// Token: 0x04001206 RID: 4614
	private UITexture _carKeysTexture;

	// Token: 0x04001207 RID: 4615
	private UITexture _questionMarkTexture;
}
