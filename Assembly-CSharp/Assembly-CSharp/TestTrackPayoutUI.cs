using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000310 RID: 784
public class TestTrackPayoutUI : MonoBehaviour
{
	// Token: 0x060017ED RID: 6125 RVA: 0x000A3C64 File Offset: 0x000A1E64
	private void Awake()
	{
		this._topInfo = Util.GetObjectExactMatch(base.gameObject, "TopInfo");
		this._middleBox = Util.GetObjectExactMatch(base.gameObject, "MiddleBox");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._wonLabel = Util.GetObjectExactMatch(this._middleBox, "WonLabel").GetComponent<UILabel>();
		this._wonGlow = Util.GetObjectExactMatch(base.gameObject, "WonGlow");
		this._wonLabel.text = string.Empty;
		this._gachaIcon = Util.FindComponent<GachaIcon>(base.gameObject);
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
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		ScreenManager.Instance.EnableQueue = false;
		this._prizeBox = TournamentCarUseTracker.Instance.GetPrizeForCarProgress(Profile.Instance.ActiveCarId, true);
		if (!string.IsNullOrEmpty(this._prizeBox))
		{
			FastGachaManager.Instance.DoGachaPick("trials", this._prizeBox, 0, "token", SafeAction.Wrap<FastGachaManager.GachaResult>(this, new global::EB.Action<FastGachaManager.GachaResult>(this.GachaResultCallback)));
		}
		else
		{
			this.OnAnimOutComplete(null);
		}
		string prizeBox = this._prizeBox;
		switch (prizeBox)
		{
		case "trials_tier1":
			this.GachaBoxTextureName = "Gacha_Box_0";
			goto IL_02D6;
		case "trials_tier2":
			this.GachaBoxTextureName = "Gacha_Box_1";
			goto IL_02D6;
		case "trials_tier3":
		case "trials_tier4":
			this.GachaBoxTextureName = "Gacha_Box_2";
			goto IL_02D6;
		case "trials_tier5":
		case "trials_tier6":
			this.GachaBoxTextureName = "Gacha_Box_3";
			goto IL_02D6;
		}
		this.GachaBoxTextureName = "Gacha_Box_0";
		IL_02D6:
		TexturePoolManager.Instance.LoadTexture("ui_gacha/" + this.GachaBoxTextureName, this, delegate(Texture2D t)
		{
			this._gachaBoxTexture.mainTexture = t;
		});
		this._topInfo.SetActive(false);
		this._middleBox.SetActive(false);
		this._nextButton.SetActive(false);
		this._topBarUi.checkSoftCurrency = false;
		this._topBarUi.checkCarTokenCurrency = false;
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x000A3FAC File Offset: 0x000A21AC
	private void GachaResultCallback(FastGachaManager.GachaResult result)
	{
		this._reward = result;
		ScreenManager.Instance.EnableQueue = true;
		ScreenManager.Instance.HideBlockingOperationUI();
		this._topInfo.SetActive(true);
		this._middleBox.SetActive(true);
		this._nextButton.SetActive(true);
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x000A4008 File Offset: 0x000A2208
	private void Update()
	{
		if ((Input.GetMouseButtonDown(0) || Input.touchCount > 0) && this._reward != null)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x000A4034 File Offset: 0x000A2234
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

	// Token: 0x060017F1 RID: 6129 RVA: 0x000A4058 File Offset: 0x000A2258
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		this.SetBoxTextures();
		base.StartCoroutine("AnimateIn");
		yield return null;
		yield break;
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x000A4074 File Offset: 0x000A2274
	private IEnumerator AnimateOut()
	{
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._topInfo, this._middleBox, this._nextButton })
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

	// Token: 0x060017F3 RID: 6131 RVA: 0x000A4090 File Offset: 0x000A2290
	private IEnumerator AnimateIn()
	{
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._topInfo, this._middleBox, this._nextButton })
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

	// Token: 0x060017F4 RID: 6132 RVA: 0x000A40AC File Offset: 0x000A22AC
	private IEnumerator AnimateNextBtnIn()
	{
		Vector3 startPos = this._nextButton.transform.localPosition;
		Vector3 nextPos = startPos - Vector3.right * 4000f;
		AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, startPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, null);
		yield break;
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000A40C8 File Offset: 0x000A22C8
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

	// Token: 0x060017F6 RID: 6134 RVA: 0x000A40E4 File Offset: 0x000A22E4
	private void OnAnimInComplete(EZAnimation a)
	{
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000A40E8 File Offset: 0x000A22E8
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

	// Token: 0x060017F8 RID: 6136 RVA: 0x000A4198 File Offset: 0x000A2398
	private void OnAnimOutComplete(EZAnimation anim)
	{
		ScreenManager.Instance.CloseScreen();
		base.StartCoroutine(ScreenManager.Instance.GetScreen("TestTrackResultsUI").GetComponent<TestTrackResultsUI>().AnimateIn());
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x000A41D0 File Offset: 0x000A23D0
	private void OnNextClicked()
	{
		this._topBarUi.checkSoftCurrency = true;
		this._topBarUi.checkCarTokenCurrency = true;
		if (!this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x000A4204 File Offset: 0x000A2404
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<string> list = GachaSpinner.GenerateAllIconPaths("trials");
		List<GachaIcon.Icon> list2 = new List<GachaIcon.Icon>();
		int gachaSpinAnimFastTickIcons = Tuning.Instance.GachaSpinAnimFastTickIcons;
		int gachaSpinAnimSlowingTickIcons = Tuning.Instance.GachaSpinAnimSlowingTickIcons;
		float gachaSpinFastTickTime = Tuning.Instance.GachaSpinFastTickTime;
		float gachaSpinFadeTimeRatio = Tuning.Instance.GachaSpinFadeTimeRatio;
		float gachaSpinAnimSlowdownRatio = Tuning.Instance.GachaSpinAnimSlowdownRatio;
		string gachaIconPath = this._reward.GetGachaIconPath();
		string carName = GachaSpinner.GetCarName(gachaIconPath, false);
		list2.Add(new GachaIcon.Icon(gachaIconPath, gachaSpinFastTickTime, gachaSpinFastTickTime * gachaSpinFadeTimeRatio, carName, !string.IsNullOrEmpty(carName), false));
		this._gachaIcon.DisplayIcons("trials", list2, GachaIcon.Type.Spinner);
		this._gachaIcon.fadeOutLast = false;
		this._gachaIcon.playTickSounds = true;
		this._gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x000A42D0 File Offset: 0x000A24D0
	private void SetBoxTextures()
	{
		string text = "ui_gacha/";
		NGUITools.SetActive(this._openBoxHolder, true);
		string prizeBox = this._prizeBox;
		float num2;
		float num3;
		switch (prizeBox)
		{
		case "trials_tier1":
			num2 = 0f;
			num3 = 44f;
			this._boxTopTexturePath = text + "Gacha_Box_0_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_0_Bottom";
			goto IL_01BF;
		case "trials_tier2":
			num2 = 0f;
			num3 = 54f;
			this._boxTopTexturePath = text + "Gacha_Box_1_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_1_Bottom";
			goto IL_01BF;
		case "trials_tier3":
		case "trials_tier4":
			num2 = 18f;
			num3 = 42f;
			this._boxTopTexturePath = text + "Gacha_Box_2_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_2_Bottom";
			goto IL_01BF;
		case "trials_tier5":
		case "trials_tier6":
			num2 = 8f;
			num3 = 75f;
			this._boxTopTexturePath = text + "Gacha_Box_3_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_3_Bottom";
			goto IL_01BF;
		}
		num2 = 0f;
		num3 = 44f;
		this._boxTopTexturePath = text + "Gacha_Box_0_Top";
		this._boxBottomTexturePath = text + "Gacha_Box_0_Bottom";
		IL_01BF:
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

	// Token: 0x060017FC RID: 6140 RVA: 0x000A4554 File Offset: 0x000A2754
	private void OnBoxTopTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxTopTexture.mainTexture = texture;
		}
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x000A4570 File Offset: 0x000A2770
	private void OnBottomTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxBottomTexture.mainTexture = texture;
		}
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x000A458C File Offset: 0x000A278C
	private void OnQuestionTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._questionTexture.mainTexture = texture;
		}
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x000A45A8 File Offset: 0x000A27A8
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this.GachaBoxTextureName);
		TexturePoolManager.Instance.ReleaseTexture(this._boxTopTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._boxBottomTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._questionTexturePath);
	}

	// Token: 0x04001857 RID: 6231
	public string GachaBoxTextureName;

	// Token: 0x04001858 RID: 6232
	private bool _animationStarted;

	// Token: 0x04001859 RID: 6233
	private bool _animFinished;

	// Token: 0x0400185A RID: 6234
	private bool _animateTransitionStarted;

	// Token: 0x0400185B RID: 6235
	private GameObject _topInfo;

	// Token: 0x0400185C RID: 6236
	private GameObject _middleBox;

	// Token: 0x0400185D RID: 6237
	private GameObject _nextButton;

	// Token: 0x0400185E RID: 6238
	private UILabel _wonLabel;

	// Token: 0x0400185F RID: 6239
	private GameObject _wonGlow;

	// Token: 0x04001860 RID: 6240
	private GachaIcon _gachaIcon;

	// Token: 0x04001861 RID: 6241
	private UITexture _gachaBoxTexture;

	// Token: 0x04001862 RID: 6242
	private FastGachaManager.GachaResult _reward;

	// Token: 0x04001863 RID: 6243
	private Animation _gachaBoxAnim;

	// Token: 0x04001864 RID: 6244
	private float flareAnimDelay = 0.8f;

	// Token: 0x04001865 RID: 6245
	public float resultsPopUpDelay = 0.5f;

	// Token: 0x04001866 RID: 6246
	private TopBarUI _topBarUi;

	// Token: 0x04001867 RID: 6247
	private Vector3 _questionTextureOriginalPosition = new Vector3(0f, -128f, 0f);

	// Token: 0x04001868 RID: 6248
	private UITexture _questionTexture;

	// Token: 0x04001869 RID: 6249
	private string _questionTexturePath = string.Empty;

	// Token: 0x0400186A RID: 6250
	private GameObject _openBoxHolder;

	// Token: 0x0400186B RID: 6251
	private UITexture _boxTopTexture;

	// Token: 0x0400186C RID: 6252
	private UITexture _boxBottomTexture;

	// Token: 0x0400186D RID: 6253
	private bool _isHeroReward;

	// Token: 0x0400186E RID: 6254
	private string _boxTopTexturePath = string.Empty;

	// Token: 0x0400186F RID: 6255
	private string _boxBottomTexturePath = string.Empty;

	// Token: 0x04001870 RID: 6256
	private string _prizeBox;
}
