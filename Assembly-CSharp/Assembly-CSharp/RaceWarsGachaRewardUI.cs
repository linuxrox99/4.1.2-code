using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002EC RID: 748
public class RaceWarsGachaRewardUI : MonoBehaviour
{
	// Token: 0x06001676 RID: 5750 RVA: 0x00094268 File Offset: 0x00092468
	private void Awake()
	{
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		switch (num)
		{
		case 18:
			this.GachaBoxTextureName = "Gacha_Box_2";
			break;
		default:
			if (num != 6)
			{
				if (num != 12)
				{
					this.GachaBoxTextureName = "Gacha_Box_0";
				}
				else
				{
					this.GachaBoxTextureName = "Gacha_Box_1";
				}
			}
			else
			{
				this.GachaBoxTextureName = "Gacha_Box_0";
			}
			break;
		case 21:
			this.GachaBoxTextureName = "Gacha_Box_3";
			break;
		}
		this._middleBox = Util.GetObjectExactMatch(base.gameObject, "MiddleBox");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._wonLabel = Util.GetObjectExactMatch(this._middleBox, "WonLabel").GetComponent<UILabel>();
		this._wonGlow = Util.GetObjectExactMatch(base.gameObject, "WonGlow");
		this._wonLabel.text = string.Empty;
		this._gachaIcon = Util.GetObjectExactMatch(base.gameObject, "GachaIcon").GetComponentInChildren<GachaIcon>();
		this._topBarUi = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		this._gachaBoxTexture = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<UITexture>();
		this._gachaBoxAnim = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<Animation>();
		this._gachaBoxAnim.Stop();
		NGUITools.SetActive(this._wonGlow, false);
		this._questionTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "QuestionTexture"));
		this._questionTexturePath = "ui_misc/question_mark_glow";
		this._openBoxHolder = Util.GetObjectExactMatch(base.gameObject, "BoxHolder");
		this._boxTopTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxTopTexture"));
		this._boxBottomTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxBottomTexture"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._middleBox, "RewardIcon");
		TexturePoolManager.Instance.LoadTexture("ui_gacha/" + this.GachaBoxTextureName, this, delegate(Texture2D t)
		{
			this._gachaBoxTexture.mainTexture = t;
		});
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		ScreenManager.Instance.EnableQueue = false;
		FastGachaManager.Instance.DoGachaPick("racewars", this.GetCurrentPayoutBox(), 0, "token", SafeAction.Wrap<FastGachaManager.GachaResult>(this, new global::EB.Action<FastGachaManager.GachaResult>(this.GachaResultCallback)));
		this._middleBox.SetActive(false);
		this._nextButton.SetActive(false);
		this._topBarUi.checkSoftCurrency = false;
		this._topBarUi.checkCarTokenCurrency = false;
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x0009451C File Offset: 0x0009271C
	private void GachaResultCallback(FastGachaManager.GachaResult result)
	{
		if (result == null)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", null);
			global::EB.Debug.LogError("Error did not get a result", new object[0]);
			base.StartCoroutine("AnimateOut");
			return;
		}
		this._reward = result;
		ScreenManager.Instance.EnableQueue = true;
		ScreenManager.Instance.HideBlockingOperationUI();
		this._middleBox.SetActive(true);
		this._nextButton.SetActive(true);
		global::EB.Debug.Log("My result is: " + result.rewardName + "; And my path is: " + result.GetGachaIconPath(), new object[0]);
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x000945CC File Offset: 0x000927CC
	private void Update()
	{
		if ((Input.GetMouseButtonDown(0) || Input.touchCount > 0) && this._reward != null)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x000945F8 File Offset: 0x000927F8
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._animFinished = true;
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x0009461C File Offset: 0x0009281C
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		this.SetBoxTextures();
		base.StartCoroutine("AnimateIn");
		yield return null;
		yield break;
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x00094638 File Offset: 0x00092838
	private IEnumerator AnimateOut()
	{
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._middleBox, this._nextButton })
		{
			global::EB.Action<EZAnimation> cb;
			if (obj == this._nextButton)
			{
				cb = new global::EB.Action<EZAnimation>(this.OnAnimOutComplete);
			}
			else
			{
				cb = null;
			}
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 newPos = currentPos + Vector3.right * 4000f;
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, newPos, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.4f, curDelay, null, cb);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00094654 File Offset: 0x00092854
	private IEnumerator AnimateIn()
	{
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._middleBox, this._nextButton })
		{
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 startPos = currentPos + Vector3.right * 4000f;
			obj.transform.localPosition = startPos;
			if (!(obj == this._nextButton))
			{
				global::EB.Action<EZAnimation> cb = ((!(obj == this._middleBox)) ? null : SafeAction.Wrap<EZAnimation>(this, new global::EB.Action<EZAnimation>(this.OnAnimInComplete)));
				AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, startPos, currentPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, cb);
				curDelay += delaySpacer;
			}
		}
		yield return new WaitForSeconds(curDelay);
		this._gachaBoxAnim.Play();
		yield return new WaitForSeconds(this._gachaBoxAnim.clip.length);
		while (this._gachaBoxAnim.isPlaying)
		{
			yield return null;
		}
		NGUITools.SetActive(this._gachaBoxTexture.gameObject, false);
		GameObject iconTextureHolder = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		Coroutines.Run(this.AnimateFlare());
		this._openBoxHolder.transform.localPosition = new Vector3(0f, 0f, -3f);
		NGUITools.SetActive(iconTextureHolder, false);
		NGUITools.SetActive(this._questionTexture.gameObject, true);
		this._questionTexture.transform.localPosition = this._questionTextureOriginalPosition;
		LerpAnimation questionAnim = Util.FindComponent<LerpAnimation>(this._questionTexture.gameObject);
		LerpScaleAnimation questionScaleAnim = Util.FindComponent<LerpScaleAnimation>(this._questionTexture.gameObject);
		questionAnim.BeginAnimation();
		questionScaleAnim.BeginAnimation();
		while (questionAnim.IsAnimating())
		{
			yield return null;
		}
		Coroutines.Run(this.AnimateFlare());
		NGUITools.SetActive(this._openBoxHolder, false);
		NGUITools.SetActive(this._questionTexture.gameObject, false);
		yield return new WaitForSeconds(0.5f);
		this.SpinToResult(Tuning.Instance.GachaSpinAnimFastTickIcons, SafeAction.Wrap(this, new global::EB.Action(this.OnGachaSpinComplete)));
		yield break;
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00094670 File Offset: 0x00092870
	private IEnumerator AnimateNextBtnIn()
	{
		Vector3 startPos = this._nextButton.transform.localPosition;
		Vector3 nextPos = startPos - Vector3.right * 4000f;
		AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, startPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, null);
		yield break;
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x0009468C File Offset: 0x0009288C
	private IEnumerator AnimateFlare()
	{
		GameObject flare = Util.GetObjectExactMatch(base.gameObject, "Flare");
		Vector3 flareOriginalScale = flare.transform.localScale;
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play();
		while (flareAnim.isPlaying)
		{
			yield return null;
		}
		flare.transform.localScale = flareOriginalScale;
		yield break;
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x000946A8 File Offset: 0x000928A8
	private void OnAnimInComplete(EZAnimation a)
	{
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x000946AC File Offset: 0x000928AC
	private void OnGachaSpinComplete()
	{
		string text = this._reward.rewardName;
		if (this._reward.rewardType.Contains("ecl_"))
		{
			text = "ID_UI_RACEWARS_PROMO_LICENSE";
		}
		string text2;
		if (this._reward.rewardCount > 1)
		{
			text2 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[]
			{
				this._reward.rewardCount,
				text
			});
		}
		else
		{
			text2 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_SINGLE", new object[] { text });
		}
		this._wonLabel.text = text2;
		NGUITools.SetActive(this._wonGlow, true);
		base.StartCoroutine("AnimateNextBtnIn");
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x0009475C File Offset: 0x0009295C
	private void OnAnimOutComplete(EZAnimation anim)
	{
		ScreenManager.Instance.CloseScreen("RaceWarsGachaRewardUI");
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x00094770 File Offset: 0x00092970
	private void OnNextClicked()
	{
		this._topBarUi.checkSoftCurrency = true;
		this._topBarUi.checkCarTokenCurrency = true;
		if (!this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x000947A4 File Offset: 0x000929A4
	private string GetCurrentPayoutBox()
	{
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		switch (num)
		{
		case 18:
			return "racewars_streak18";
		default:
			if (num == 6)
			{
				return "racewars_streak06";
			}
			if (num != 12)
			{
				return "racewars_streak6";
			}
			return "racewars_streak12";
		case 21:
			return "racewars_streak21";
		}
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x00094814 File Offset: 0x00092A14
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<string> list = GachaSpinner.GenerateAllIconPaths("racewars");
		List<GachaIcon.Icon> list2 = new List<GachaIcon.Icon>();
		int gachaSpinAnimFastTickIcons = Tuning.Instance.GachaSpinAnimFastTickIcons;
		int gachaSpinAnimSlowingTickIcons = Tuning.Instance.GachaSpinAnimSlowingTickIcons;
		float gachaSpinFastTickTime = Tuning.Instance.GachaSpinFastTickTime;
		float gachaSpinFadeTimeRatio = Tuning.Instance.GachaSpinFadeTimeRatio;
		float gachaSpinAnimSlowdownRatio = Tuning.Instance.GachaSpinAnimSlowdownRatio;
		List<string> list3 = GachaSpinner.RandomizeIcons(list, gachaSpinAnimFastTickIcons + gachaSpinAnimSlowingTickIcons);
		string gachaIconPath = this._reward.GetGachaIconPath();
		string carName = GachaSpinner.GetCarName(gachaIconPath, false);
		list2.Add(new GachaIcon.Icon(gachaIconPath, gachaSpinFastTickTime, gachaSpinFastTickTime * gachaSpinFadeTimeRatio, carName, !string.IsNullOrEmpty(carName), false));
		this._gachaIcon.DisplayIcons("racewars", list2, GachaIcon.Type.Spinner);
		this._gachaIcon.fadeOutLast = false;
		this._gachaIcon.playTickSounds = true;
		this._gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x000948EC File Offset: 0x00092AEC
	private void SetBoxTextures()
	{
		string text = "ui_gacha/";
		NGUITools.SetActive(this._openBoxHolder, true);
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		float num2;
		float num3;
		switch (num)
		{
		case 18:
			num2 = 18f;
			num3 = 42f;
			this._boxTopTexturePath = text + "Gacha_Box_2_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_2_Bottom";
			goto IL_0133;
		default:
			if (num == 6)
			{
				num2 = 0f;
				num3 = 44f;
				this._boxTopTexturePath = text + "Gacha_Box_0_Top";
				this._boxBottomTexturePath = text + "Gacha_Box_0_Bottom";
				goto IL_0133;
			}
			if (num == 12)
			{
				num2 = 0f;
				num3 = 54f;
				this._boxTopTexturePath = text + "Gacha_Box_1_Top";
				this._boxBottomTexturePath = text + "Gacha_Box_1_Bottom";
				goto IL_0133;
			}
			break;
		case 21:
			break;
		}
		num2 = 8f;
		num3 = 75f;
		this._boxTopTexturePath = text + "Gacha_Box_3_Top";
		this._boxBottomTexturePath = text + "Gacha_Box_3_Bottom";
		IL_0133:
		this._boxTopTexture.alpha = 1f;
		this._boxBottomTexture.alpha = 1f;
		this._boxTopTexture.transform.localPosition = new Vector3(num2, num3, this._boxTopTexture.transform.localPosition.z);
		if (this._questionTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture(this._questionTexturePath, this, new global::EB.Action<Texture2D>(this.OnQuestionTextureLoaded));
		}
		TexturePoolManager.Instance.LoadTexture(this._boxTopTexturePath, this, new global::EB.Action<Texture2D>(this.OnBoxTopTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(this._boxBottomTexturePath, this, new global::EB.Action<Texture2D>(this.OnBottomTextureLoaded));
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x00094AE4 File Offset: 0x00092CE4
	private void OnBoxTopTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxTopTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x00094B00 File Offset: 0x00092D00
	private void OnBottomTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxBottomTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x00094B1C File Offset: 0x00092D1C
	private void OnQuestionTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._questionTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x00094B38 File Offset: 0x00092D38
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._boxTopTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._boxBottomTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._questionTexturePath);
	}

	// Token: 0x04001669 RID: 5737
	private GameObject _middleBox;

	// Token: 0x0400166A RID: 5738
	private GameObject _nextButton;

	// Token: 0x0400166B RID: 5739
	private GameObject _wonGlow;

	// Token: 0x0400166C RID: 5740
	public string GachaBoxTextureName;

	// Token: 0x0400166D RID: 5741
	public float flareAnimDelay = 0.8f;

	// Token: 0x0400166E RID: 5742
	public float resultsPopUpDelay = 0.5f;

	// Token: 0x0400166F RID: 5743
	private UILabel _wonLabel;

	// Token: 0x04001670 RID: 5744
	private GachaIcon _gachaIcon;

	// Token: 0x04001671 RID: 5745
	private UITexture _gachaBoxTexture;

	// Token: 0x04001672 RID: 5746
	private FastGachaManager.GachaResult _reward;

	// Token: 0x04001673 RID: 5747
	private Animation _gachaBoxAnim;

	// Token: 0x04001674 RID: 5748
	private Vector3 _questionTextureOriginalPosition = new Vector3(0f, -128f, 0f);

	// Token: 0x04001675 RID: 5749
	private UITexture _questionTexture;

	// Token: 0x04001676 RID: 5750
	private string _questionTexturePath = string.Empty;

	// Token: 0x04001677 RID: 5751
	private GameObject _openBoxHolder;

	// Token: 0x04001678 RID: 5752
	private UITexture _boxTopTexture;

	// Token: 0x04001679 RID: 5753
	private UITexture _boxBottomTexture;

	// Token: 0x0400167A RID: 5754
	private bool _isHeroReward;

	// Token: 0x0400167B RID: 5755
	private string _boxTopTexturePath = string.Empty;

	// Token: 0x0400167C RID: 5756
	private string _boxBottomTexturePath = string.Empty;

	// Token: 0x0400167D RID: 5757
	private TopBarUI _topBarUi;

	// Token: 0x0400167E RID: 5758
	private bool _animationStarted;

	// Token: 0x0400167F RID: 5759
	private bool _animFinished;

	// Token: 0x04001680 RID: 5760
	private bool _animateTransitionStarted;
}
