using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000291 RID: 657
public class GachaRewardsUI : MonoBehaviour
{
	// Token: 0x0600121E RID: 4638 RVA: 0x0006DB54 File Offset: 0x0006BD54
	private void Awake()
	{
		this._boxTexture = Util.GetObjectExactMatch(base.gameObject, "Texture_Box").GetComponent<UITexture>();
		this._boxAlphaAnim = Util.GetObjectExactMatch(base.gameObject, "Texture_Box").GetComponent<TweenAlpha>();
		this._boxScaleAnim = Util.GetObjectExactMatch(base.gameObject, "Texture_Box").GetComponent<TweenScale>();
		this._openBoxTexture = Util.GetObjectExactMatch(base.gameObject, "Texture_BoxOpen").GetComponent<UITexture>();
		this._openBoxAlphaAnim = Util.GetObjectExactMatch(base.gameObject, "Texture_BoxOpen").GetComponent<TweenAlpha>();
		this._openBoxScaleAnim = Util.GetObjectExactMatch(base.gameObject, "Texture_BoxOpen").GetComponent<TweenScale>();
		this._bgAnim = Util.GetObjectExactMatch(base.gameObject, "Sprite_Bg").GetComponent<TweenAlpha>();
		this._faderAlphaAnim = Util.GetObjectExactMatch(base.gameObject, "Sprite_Fader").GetComponent<TweenAlpha>();
		this._faderScaleAnim = Util.GetObjectExactMatch(base.gameObject, "Sprite_Fader").GetComponent<TweenScale>();
		this._descriptionAnim = Util.GetObjectExactMatch(base.gameObject, "Holder_Description").GetComponent<TweenScale>();
		this._titleAnim = Util.GetObjectExactMatch(base.gameObject, "Label_Title").GetComponent<TweenPosition>();
		this._collectAnim = Util.GetObjectExactMatch(base.gameObject, "Label_Collect").GetComponent<TweenPosition>();
		this._garageBtnAnim = Util.GetObjectExactMatch(base.gameObject, "Button_Garage").GetComponent<TweenPosition>();
		this._continueBtnAnim = Util.GetObjectExactMatch(base.gameObject, "Button_Continue").GetComponent<TweenPosition>();
		this._audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		NGUITools.SetActive(this._faderAlphaAnim.gameObject, false);
		NGUITools.SetActive(this._descriptionAnim.gameObject, false);
		NGUITools.SetActive(this._bgAnim.gameObject, false);
		NGUITools.SetActive(this._boxTexture.gameObject, false);
		NGUITools.SetActive(this._openBoxTexture.gameObject, false);
		this._titleAnim.transform.localPosition += Vector3.right * 2000f;
		this._collectAnim.transform.localPosition += Vector3.right * 2000f;
		this._garageBtnAnim.transform.localPosition += Vector3.right * 2000f;
		this._continueBtnAnim.transform.localPosition += Vector3.right * 2000f;
		UILabel uilabel = Util.GetObjectExactMatch(base.gameObject, "Label_Continue").GetComponent<UILabel>();
		uilabel.text = "ID_UI_CONTINUE";
		uilabel = Util.GetObjectExactMatch(base.gameObject, "Label_Garage").GetComponent<UILabel>();
		uilabel.text = "ID_UI_GARAGE";
		uilabel = Util.GetObjectExactMatch(base.gameObject, "Label_Collect").GetComponent<UILabel>();
		uilabel.text = "ID_UI_GACHA_COLLECT";
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x0006DE4C File Offset: 0x0006C04C
	public void Init(GachaPickResult result, GachaBox box)
	{
		this._result = result;
		TexturePoolManager.Instance.LoadTexture(this.GetClosedBoxIconPath(box), this, new global::EB.Action<Texture2D>(this.OnBoxClosedTextureLoaded));
		this._boxTextures.Add(box.ClosedImage);
		TexturePoolManager.Instance.LoadTexture(this.GetOpenBoxIconPath(box), this, new global::EB.Action<Texture2D>(this.OnBoxOpenTextureLoaded));
		this._boxTextures.Add(box.OpenImage);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Holder_Prizes");
		foreach (RedeemerItem redeemerItem in result.Items)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate(this._rewardItemPrefab) as GameObject;
			gameObject.transform.parent = objectExactMatch.transform;
			gameObject.transform.localScale = gameObject.transform.parent.localScale;
			gameObject.transform.localPosition = gameObject.transform.parent.localPosition + Vector3.back * 5f;
			gameObject.transform.rotation = gameObject.transform.parent.rotation;
			if (gameObject != null)
			{
				GachaRewardItem component = gameObject.GetComponent<GachaRewardItem>();
				component.Init(redeemerItem, this);
				this._rewardItems.Add(component);
				NGUITools.SetActive(component._globalHolder, false);
			}
			if (redeemerItem.Type == "car" || redeemerItem.Type == "elite")
			{
				this._awardingCar = true;
			}
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < this._rewardItems.Count; i++)
		{
			bool flag = this._rewardItems[i]._info.Type == "car" || this._rewardItems[i]._info.Type == "elite";
			float num3 = ((!flag) ? 256f : 512f);
			float num4 = 16f;
			if (i == 0)
			{
				num3 *= 0.5f;
				num4 = 0f;
				num2 = num3;
			}
			num += num3 + num4;
			this._rewardItems[i].transform.localPosition = this._rewardItems[i].transform.localPosition + Vector3.right * num;
		}
		objectExactMatch.transform.localPosition = objectExactMatch.transform.localPosition + Vector3.left * num * 0.5f + Vector3.left * num2 * 0.5f;
		base.StartCoroutine(this.DoPreRevealAnimations());
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x0006E168 File Offset: 0x0006C368
	private IEnumerator DoPreRevealAnimations()
	{
		NGUITools.SetActive(this._bgAnim.gameObject, true);
		this._bgAnim.Play(true);
		yield return new WaitForSeconds(this._bgAnim.duration);
		NGUITools.SetActive(this._boxTexture.gameObject, true);
		this._boxAlphaAnim.Play(true);
		this._boxScaleAnim.Play(true);
		yield return new WaitForSeconds(this._boxScaleAnim.duration);
		this._boxAlphaAnim.duration = 0.1f;
		this._boxAlphaAnim.Toggle();
		ParticleSystem particles = Util.GetObjectExactMatch(base.gameObject, "fx_p_reward").GetComponent<ParticleSystem>();
		NGUITools.SetActive(particles.gameObject, true);
		particles.Play();
		this.PlayAudioEvent(this._boxOpenAudioEvent);
		NGUITools.SetActive(this._openBoxTexture.gameObject, true);
		this._openBoxAlphaAnim.Play(true);
		this._openBoxScaleAnim.Play(true);
		yield return new WaitForSeconds(this._openBoxScaleAnim.duration);
		this._openBoxScaleAnim.Toggle();
		this._openBoxAlphaAnim.Toggle();
		yield return new WaitForSeconds(0.1f);
		NGUITools.SetActive(this._faderAlphaAnim.gameObject, true);
		this._faderAlphaAnim.Play(true);
		this._faderScaleAnim.Play(true);
		yield return new WaitForSeconds(this._faderAlphaAnim.duration);
		NGUITools.SetActive(this._descriptionAnim.gameObject, true);
		this._descriptionAnim.Play(true);
		this._titleAnim.Play(true);
		this._collectAnim.Play(true);
		foreach (GachaRewardItem reward in this._rewardItems)
		{
			base.StartCoroutine(reward.DoIntroAnimation());
			yield return new WaitForSeconds(this._prizeAnimDelay);
		}
		while (this.ReadyCount < this._rewardItems.Count)
		{
			yield return null;
		}
		this._allowInput = true;
		yield break;
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x0006E184 File Offset: 0x0006C384
	private IEnumerator ReavealItems()
	{
		this._allowInput = false;
		this._collectAnim.from = this._collectAnim.transform.localPosition;
		this._collectAnim.to = this._collectAnim.transform.localPosition + Vector3.left * 2000f;
		this._collectAnim.Reset();
		this._collectAnim.Play(true);
		if (this._awardingCar)
		{
			this.PlayAudioEvent(this._revealCarAudioEvent);
		}
		else
		{
			this.PlayAudioEvent(this._revealPrizeAudioEvent);
		}
		foreach (GachaRewardItem reward in this._rewardItems)
		{
			base.StartCoroutine(reward.DoReveal());
			yield return new WaitForSeconds(this._prizeAnimDelay);
		}
		while (this.RevealedCount < this._rewardItems.Count)
		{
			yield return null;
		}
		base.StartCoroutine(this.DoPostRevealAnimations());
		yield break;
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x0006E1A0 File Offset: 0x0006C3A0
	private void SetCarInfo(RedeemerItem item)
	{
		string text = Dot.String("_id", item.Source, string.Empty);
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData("car_attribute_" + item.Data);
		CarManager.CarRecord car = CarManager.Instance.GetCar(text, carMetaData.hash);
		this._carInfo = new MyCarsCarItem.MyCarInfo();
		this._carInfo.carMetaData = carMetaData;
		this._carInfo.state = MyCarsCarItem.MyCarInfo.CarState.Owned;
		this._carInfo.record = car;
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x0006E21C File Offset: 0x0006C41C
	private IEnumerator DoPostRevealAnimations()
	{
		if (this._awardingCar)
		{
			this._garageBtnAnim.Play(true);
		}
		else
		{
			this._continueBtnAnim.to = new Vector3(0f, this._continueBtnAnim.transform.localPosition.y, this._continueBtnAnim.transform.localPosition.z);
		}
		this._continueBtnAnim.Play(true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnItemRevealed", typeof(SequenceEvent_GameEvent));
		yield return new WaitForSeconds(this._garageBtnAnim.duration);
		this._allowInput = true;
		this._prizeCollected = true;
		yield break;
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x0006E238 File Offset: 0x0006C438
	private IEnumerator DoCloseAnimations(bool goToGarage = false)
	{
		this._titleAnim.Toggle();
		this._faderAlphaAnim.Toggle();
		this._faderScaleAnim.Toggle();
		this._bgAnim.Toggle();
		foreach (GachaRewardItem item in this._rewardItems)
		{
			NGUITools.SetActive(item.gameObject, false);
		}
		NGUITools.SetActive(this._descriptionAnim.gameObject, false);
		NGUITools.SetActive(this._continueBtnAnim.gameObject, false);
		NGUITools.SetActive(this._garageBtnAnim.gameObject, false);
		yield return new WaitForSeconds(this._bgAnim.duration);
		base.StartCoroutine(this.OnClose(goToGarage));
		yield break;
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x0006E264 File Offset: 0x0006C464
	private void PlayAudioEvent(AudioEvent audioEvent)
	{
		if (this._audioEmitter != null && audioEvent != null)
		{
			this._audioEmitter.Play(audioEvent);
		}
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x0006E29C File Offset: 0x0006C49C
	public void OnRevealClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		BoxCollider component = caller.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = false;
		}
		base.StartCoroutine(this.ReavealItems());
		Hub.Instance.InventoryManager.Async("sync", null);
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x0006E2F4 File Offset: 0x0006C4F4
	private void OnGarageClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		base.StartCoroutine(this.DoCloseAnimations(true));
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x0006E310 File Offset: 0x0006C510
	private void OnBackClicked()
	{
		this.OnContinueClicked();
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x0006E318 File Offset: 0x0006C518
	private void OnContinueClicked()
	{
		if (!this._allowInput || !this._prizeCollected)
		{
			return;
		}
		base.StartCoroutine(this.DoCloseAnimations(false));
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x0006E340 File Offset: 0x0006C540
	private IEnumerator OnClose(bool goToGarage = false)
	{
		foreach (string tex in this._boxTextures)
		{
			if (!string.IsNullOrEmpty(tex))
			{
				TexturePoolManager.Instance.ReleaseTexture(tex);
			}
		}
		yield return new WaitForEndOfFrame();
		if (goToGarage)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			yield return CarManager.Instance.RefreshCars();
			ScreenManager.Instance.HideBlockingOperationUI();
			foreach (GachaRewardItem reward in this._rewardItems)
			{
				if (reward._info.Type == "car" || reward._info.Type == "elite")
				{
					this.SetCarInfo(reward._info);
					break;
				}
			}
			if (this._carInfo != null && this._carInfo.record != null)
			{
				CarSwapper.Instance.SwapCar(this._carInfo.record.recipe, true);
				GameObject screenObj = ScreenManager.Instance.OpenScreen("CarDetailsUI", false);
				CarDetailsUI carDetailsUI = screenObj.GetComponent<CarDetailsUI>();
				carDetailsUI.Init(this._carInfo);
			}
			else
			{
				this._gachaUI.AllowInput = true;
			}
		}
		else if (this._gachaUI != null)
		{
			this._gachaUI.AllowInput = true;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "GachaRewardsClosed", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.ClosePopup("GachaRewardsUI");
		yield break;
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x0006E36C File Offset: 0x0006C56C
	private string GetClosedBoxIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.ClosedImage))
		{
			return box.ClosedImage;
		}
		if (box.Set == "events")
		{
			return "ui_gacha/Gacha_Box_0";
		}
		return "ui_gacha/Gacha_Box_" + box.Index;
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0006E3C0 File Offset: 0x0006C5C0
	private string GetOpenBoxIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.ClosedImage))
		{
			return box.OpenImage;
		}
		if (box.Set == "events")
		{
			return "ui_gacha/Gacha_Box_opened_0";
		}
		return "ui_gacha/Gacha_Box_opened_" + box.Index;
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x0006E414 File Offset: 0x0006C614
	private void OnBoxClosedTextureLoaded(Texture2D texture)
	{
		if (texture == null || this._boxTexture == null)
		{
			return;
		}
		this._boxTexture.mainTexture = texture;
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x0006E44C File Offset: 0x0006C64C
	private void OnBoxOpenTextureLoaded(Texture2D texture)
	{
		if (texture == null || this._openBoxTexture == null)
		{
			return;
		}
		this._openBoxTexture.mainTexture = texture;
	}

	// Token: 0x04001208 RID: 4616
	private const float _carPrizeWidth = 512f;

	// Token: 0x04001209 RID: 4617
	private const float _normalPrizeWidth = 256f;

	// Token: 0x0400120A RID: 4618
	private GachaPickResult _result;

	// Token: 0x0400120B RID: 4619
	public GameObject _rewardItemPrefab;

	// Token: 0x0400120C RID: 4620
	public int _numRewards = 3;

	// Token: 0x0400120D RID: 4621
	public float _prizeAnimDelay = 0.25f;

	// Token: 0x0400120E RID: 4622
	public AudioEvent _boxOpenAudioEvent;

	// Token: 0x0400120F RID: 4623
	public AudioEvent _revealPrizeAudioEvent;

	// Token: 0x04001210 RID: 4624
	public AudioEvent _revealCarAudioEvent;

	// Token: 0x04001211 RID: 4625
	private AudioEmitter _audioEmitter;

	// Token: 0x04001212 RID: 4626
	private List<GachaRewardItem> _rewardItems = new List<GachaRewardItem>();

	// Token: 0x04001213 RID: 4627
	private UITexture _boxTexture;

	// Token: 0x04001214 RID: 4628
	private TweenAlpha _boxAlphaAnim;

	// Token: 0x04001215 RID: 4629
	private TweenScale _boxScaleAnim;

	// Token: 0x04001216 RID: 4630
	private UITexture _openBoxTexture;

	// Token: 0x04001217 RID: 4631
	private TweenAlpha _openBoxAlphaAnim;

	// Token: 0x04001218 RID: 4632
	private TweenScale _openBoxScaleAnim;

	// Token: 0x04001219 RID: 4633
	private TweenAlpha _bgAnim;

	// Token: 0x0400121A RID: 4634
	private TweenAlpha _faderAlphaAnim;

	// Token: 0x0400121B RID: 4635
	private TweenScale _faderScaleAnim;

	// Token: 0x0400121C RID: 4636
	private TweenScale _descriptionAnim;

	// Token: 0x0400121D RID: 4637
	private TweenPosition _titleAnim;

	// Token: 0x0400121E RID: 4638
	private TweenPosition _collectAnim;

	// Token: 0x0400121F RID: 4639
	private TweenPosition _garageBtnAnim;

	// Token: 0x04001220 RID: 4640
	private TweenPosition _continueBtnAnim;

	// Token: 0x04001221 RID: 4641
	private List<string> _boxTextures = new List<string>();

	// Token: 0x04001222 RID: 4642
	public int ReadyCount;

	// Token: 0x04001223 RID: 4643
	public int RevealedCount;

	// Token: 0x04001224 RID: 4644
	public NewGachaUI _gachaUI;

	// Token: 0x04001225 RID: 4645
	private MyCarsCarItem.MyCarInfo _carInfo;

	// Token: 0x04001226 RID: 4646
	private bool _allowInput;

	// Token: 0x04001227 RID: 4647
	private bool _prizeCollected;

	// Token: 0x04001228 RID: 4648
	private bool _awardingCar;
}
