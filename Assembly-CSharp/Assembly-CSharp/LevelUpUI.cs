using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B0 RID: 688
public class LevelUpUI : MonoBehaviour
{
	// Token: 0x06001378 RID: 4984 RVA: 0x0007860C File Offset: 0x0007680C
	private void Awake()
	{
		this._title = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		this._subtitle = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle").GetComponent<UILabel>();
		this._bg = Util.GetObjectExactMatch(base.gameObject, "bg_front");
		this._whiteBar = Util.GetObjectExactMatch(base.gameObject, "bg_strip");
		this._levelCircleContainer = Util.GetObjectExactMatch(base.gameObject, "LevelCircle");
		this._levelLabel = this._levelCircleContainer.GetComponentInChildren<UILabel>();
		this._levelBGGradient = Util.GetObjectExactMatch(base.gameObject, "Gradient");
		this._levelBG = Util.GetObjectExactMatch(base.gameObject, "levelBG");
		this._levelBGStrips = Util.GetObjects(Util.GetObjectExactMatch(base.gameObject, "levelBGStrips"), "strip");
		Array.Sort<GameObject>(this._levelBGStrips, (GameObject go1, GameObject go2) => go1.name.CompareTo(go2.name));
		this._rewardInfo = Util.GetObjectExactMatch(base.gameObject, "RewardInfo");
		this._rewardValueLabel = Util.GetObjectExactMatch(this._rewardInfo, "LabelRewardVal").GetComponent<UILabel>();
		this._tokenRewardValueLabel = Util.GetObjectExactMatch(this._rewardInfo, "LabelTokenRewardVal").GetComponent<UILabel>();
		this._buttonShare = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
		this._buttonClaim = Util.GetObjectExactMatch(base.gameObject, "ButtonClaim");
		this.InitButtons();
		this._audioEmitter = base.gameObject.GetComponent<AudioEmitter>();
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x000787A8 File Offset: 0x000769A8
	private void InitButtons()
	{
		NGUITools.SetActive(this._buttonShare, true);
		NGUITools.SetActive(this._buttonClaim, true);
		this._buttonShare.transform.localPosition = new Vector3(-237f, -170f, -1f);
		this._buttonClaim.transform.localPosition = new Vector3(237f, -170f, -1f);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._buttonClaim, "Background");
		objectExactMatch.transform.localScale = new Vector3(490f, 95f, 1f);
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x00078848 File Offset: 0x00076A48
	private void Start()
	{
		UIUtils.ResizeLabelForText(this._title);
		int num = Profile.Instance.Level;
		this.numOfLevels = Profile.Instance.NumOfLevelUpPopups;
		this.numOfLevels--;
		num -= this.numOfLevels;
		this._levelLabel.text = num.ToString();
		if (num >= 1000)
		{
			this._levelLabel.gameObject.transform.localScale = new Vector3(this.fontScale4Digit, this.fontScale4Digit, 1f);
		}
		else if (num >= 100)
		{
			this._levelLabel.gameObject.transform.localScale = new Vector3(this.fontScale3Digit, this.fontScale3Digit, 1f);
		}
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		int num2 = num - 1;
		if (num2 >= 0 && num2 < levels.Length)
		{
			this._rewardValue = levels[num2].Reward;
			this._rewardValueLabel.text = this._rewardValue.ToString();
			this._tokenRewardValue = levels[num2].CarTokenReward;
			this._tokenRewardValueLabel.text = this._tokenRewardValue.ToString();
		}
		Hub.Instance.LeaderboardManager.ReportScore(1, string.Empty, string.Empty, global::EB.Sparx.LeaderboardManager.UpdateType.Set, num, new string[0]);
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["reward"] = this._rewardValue;
		hashtable["tokenReward"] = this._tokenRewardValue;
		Telemetry.UserLevel = num;
		Telemetry.Event("levelup", 1, hashtable);
		Telemetry.Flush();
		this.SetupAnimations();
		this.GrantReward();
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x00078A1C File Offset: 0x00076C1C
	private void GrantReward()
	{
		string text = "lvl" + this._levelLabel.text;
		if (!UnlocksManager.Instance.IsUnlocked(text))
		{
			UnlocksManager.Instance.Unlock(text);
			Hub.Instance.WalletManager.Credit(this._rewardValue, "reward_level_" + this._levelLabel.text);
			Hashtable hashtable = new Hashtable();
			hashtable["value"] = this._rewardValue;
			hashtable["source"] = "levelup";
			Telemetry.Event("grant_hard", this._rewardValue, hashtable);
			Hub.Instance.InventoryManager.AddItem("ct", this._tokenRewardValue);
			hashtable = new Hashtable();
			hashtable["value"] = this._tokenRewardValue;
			hashtable["source"] = "levelup";
			Telemetry.Event("grant_tokens", this._tokenRewardValue, hashtable);
			Profile.Instance.RefillEnergy();
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x00078B28 File Offset: 0x00076D28
	private void SetupAnimations()
	{
		this._originalTransformVectors.Add(this._bg, new LevelUpUI.AnimTargetState
		{
			scale = this._bg.transform.localScale
		});
		this._bg.transform.localScale = new Vector3(this._bg.transform.localScale.x, 0f, this._bg.transform.localScale.z);
		this._originalTransformVectors.Add(this._title.gameObject, new LevelUpUI.AnimTargetState
		{
			alpha = this._title.alpha
		});
		this._title.alpha = 0f;
		this._originalTransformVectors.Add(this._levelCircleContainer, new LevelUpUI.AnimTargetState
		{
			rotation = this._levelCircleContainer.transform.localRotation
		});
		this._levelCircleContainer.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		this._originalTransformVectors.Add(this._levelBG, new LevelUpUI.AnimTargetState
		{
			scale = this._levelBG.transform.localScale
		});
		this._levelBG.transform.localScale = new Vector3(0f, this._levelBG.transform.localScale.y, this._levelBG.transform.localScale.z);
		this._originalTransformVectors.Add(this._levelBGStrips[0], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[0].transform.localPosition
		});
		this._levelBGStrips[0].transform.localPosition = Vector3.zero;
		this._levelBGStrips[0].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[1], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[1].transform.localPosition
		});
		this._levelBGStrips[1].transform.localPosition = Vector3.zero;
		this._levelBGStrips[1].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[2], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[2].transform.localPosition
		});
		this._levelBGStrips[2].transform.localPosition = this._originalTransformVectors[this._levelBGStrips[0]].position;
		this._levelBGStrips[2].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[3], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[3].transform.localPosition
		});
		this._levelBGStrips[3].transform.localPosition = this._originalTransformVectors[this._levelBGStrips[1]].position;
		this._levelBGStrips[3].SetActive(false);
		this._originalTransformVectors.Add(this._whiteBar, new LevelUpUI.AnimTargetState
		{
			position = this._whiteBar.transform.localPosition
		});
		this._whiteBar.transform.localPosition = this._whiteBar.transform.localPosition + new Vector3(-3000f, 0f, 0f);
		this._originalTransformVectors.Add(this._levelBGGradient, new LevelUpUI.AnimTargetState
		{
			alpha = this._levelBGGradient.GetComponent<UISlicedSprite>().alpha
		});
		this._levelBGGradient.GetComponent<UISlicedSprite>().alpha = 0f;
		this._subtitle.gameObject.SetActive(false);
		this.CaptureOriginalAndSetAlpha(this._rewardInfo, 0f);
		this._originalTransformVectors.Add(this._buttonShare, new LevelUpUI.AnimTargetState
		{
			position = this._buttonShare.transform.localPosition
		});
		this._buttonShare.transform.localPosition = this._buttonShare.transform.localPosition + new Vector3(3000f, 0f, 0f);
		this._originalTransformVectors.Add(this._buttonClaim, new LevelUpUI.AnimTargetState
		{
			position = this._buttonClaim.transform.localPosition
		});
		this._buttonClaim.transform.localPosition = this._buttonClaim.transform.localPosition + new Vector3(3000f, 0f, 0f);
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00079018 File Offset: 0x00077218
	private IEnumerator AnimateIn()
	{
		yield return new WaitForSeconds(0.35f);
		while (ScreenManager.Instance.GetActivePopup() != base.gameObject)
		{
			yield return 0;
		}
		this.PlayAudioEvent(this._levelUpAudioEvent);
		float curDelay = this.BGAnimDelay;
		this._screenAnims.Add(AnimateScale.Do(this._bg, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._bg].scale, new EZAnimation.Interpolator(EZAnimation.linear), this.BGAnimDuration, curDelay, null, null));
		curDelay += this.BGAnimDuration;
		foreach (TweenAlpha a in this.DoAlphaAnimation(this._title.gameObject, this.TitleAnimDuration, curDelay))
		{
			this._alphaTweens.Add(a);
		}
		this._screenAnims.Add(AnimateRotation.Do(this._levelCircleContainer, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelCircleContainer].rotation.eulerAngles, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelCircleAnimDuration, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._levelBGStrips[0].SetActive(true);
			this._levelBGStrips[1].SetActive(true);
		})));
		curDelay += Mathf.Max(this.BGAnimDuration, this.LevelCircleAnimDuration + this.LevelCircleAnimDelay);
		this._screenAnims.Add(AnimateScale.Do(this._levelBG, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBG].scale, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGAnimDuration, curDelay, null, null));
		curDelay += this.LevelBGAnimDuration;
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[0], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[0]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration, curDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[1], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[1]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._levelBGStrips[2].SetActive(true);
			this._levelBGStrips[3].SetActive(true);
		})));
		float staggeredDelay = curDelay + this.LevelBGStripAnimationDuration + this.LevelBGStripStaggerTime;
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[2], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[2]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration / 2.5f, staggeredDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[3], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[3]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration / 2.5f, staggeredDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._whiteBar, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._whiteBar].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.WhiteBarAnimDuration, curDelay, null, null));
		curDelay += Mathf.Max(this.LevelBGStripAnimationDuration + this.LevelBGStripStaggerTime, this.WhiteBarAnimDuration);
		foreach (TweenAlpha a2 in this.DoAlphaAnimation(this._levelBGGradient, this.LevelBGGradientAnimation, curDelay))
		{
			this._alphaTweens.Add(a2);
		}
		base.StartCoroutine("DoSubtitleTypewriteEffect", curDelay);
		foreach (TweenAlpha a3 in this.DoAlphaAnimation(this._rewardInfo, this.MessageTextAnimDuration, curDelay))
		{
			this._alphaTweens.Add(a3);
		}
		this._screenAnims.Add(AnimatePosition.Do(this._buttonShare, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._buttonShare].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.ButtonAnimDuration, curDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._buttonClaim, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._buttonClaim].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.ButtonAnimDuration, curDelay, null, null));
		yield return new WaitForFixedUpdate();
		this._animsRegistered = true;
		yield break;
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x00079034 File Offset: 0x00077234
	private void OnOpenScreen()
	{
		ScreenManager.Instance.BroadcastMessage("OnOpenLevelUpUI", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x00079048 File Offset: 0x00077248
	private void OnCloseScreen()
	{
		ScreenManager.Instance.BroadcastMessage("OnCloseLevelUpUI", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x0007905C File Offset: 0x0007725C
	private void Update()
	{
		if (this._animsRegistered && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
		{
			this.FinishAnimations();
		}
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x00079088 File Offset: 0x00077288
	private void FinishAnimations()
	{
		base.StopCoroutine("DoSubtitleTypewriteEffect");
		TypewriterEffect component = this._subtitle.gameObject.GetComponent<TypewriterEffect>();
		if (null != component)
		{
			component.Complete();
		}
		else
		{
			this._subtitle.gameObject.SetActive(true);
		}
		foreach (EZAnimation ezanimation in this._screenAnims)
		{
			ezanimation.End();
		}
		foreach (TweenAlpha tweenAlpha in this._alphaTweens)
		{
			tweenAlpha.enabled = false;
			tweenAlpha.alpha = this._originalTransformVectors[tweenAlpha.gameObject].alpha;
		}
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x000791A8 File Offset: 0x000773A8
	private void PlayAudioEvent(AudioEvent audioEvent)
	{
		if (this._audioEmitter != null && audioEvent != null)
		{
			this._audioEmitter.Play(audioEvent);
		}
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x000791E0 File Offset: 0x000773E0
	private IEnumerator DoSubtitleTypewriteEffect(float delay)
	{
		yield return new WaitForSeconds(delay);
		GameObject go = this._subtitle.gameObject;
		go.SetActive(true);
		TypewriterEffect te = go.AddComponent<TypewriterEffect>();
		te.charsPerSecond = this.SubtitleTextTypingSpeed;
		te.enabled = true;
		yield break;
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x0007920C File Offset: 0x0007740C
	private void CaptureOriginalAndSetAlpha(GameObject obj, float newAlpha)
	{
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			this._originalTransformVectors.Add(uiwidget.gameObject, new LevelUpUI.AnimTargetState
			{
				alpha = uiwidget.alpha
			});
			uiwidget.alpha = newAlpha;
		}
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x00079268 File Offset: 0x00077468
	private List<TweenAlpha> DoAlphaAnimation(GameObject obj, float duration, float delay)
	{
		List<TweenAlpha> list = new List<TweenAlpha>();
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			TweenAlpha tweenAlpha = uiwidget.gameObject.AddComponent<TweenAlpha>();
			tweenAlpha.duration = duration;
			tweenAlpha.delay = delay;
			tweenAlpha.from = 0f;
			tweenAlpha.to = this._originalTransformVectors[uiwidget.gameObject].alpha;
			tweenAlpha.enabled = true;
			tweenAlpha.onFinished = delegate(UITweener tween)
			{
				global::UnityEngine.Object.Destroy(tween);
				this._alphaTweens.Remove(tween as TweenAlpha);
			};
			list.Add(tweenAlpha);
		}
		return list;
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x00079308 File Offset: 0x00077508
	private void Claim(GameObject caller)
	{
		global::EB.Debug.Log("LevelUpUI: Claim " + this._rewardValue, new object[0]);
		if (this._doShare)
		{
			return;
		}
		if (!this._claimed)
		{
			this._claimed = true;
			Profile.Instance.StartCoroutine(Profile.Instance.TimesLeveledUp());
		}
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x00079368 File Offset: 0x00077568
	private void Share(GameObject caller)
	{
		if (this._claimed)
		{
			return;
		}
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			this._doShare = true;
			base.StartCoroutine(this.DoShare());
		}
		else
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			if (gameObject != null)
			{
				ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
				if (component != null)
				{
					component.SetParametersFB("ID_UI_LOGIN_FACEBOOK_TITLE", "ID_UI_LOGIN_FACEBOOK_WARNING_LONG", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
				}
			}
		}
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x00079410 File Offset: 0x00077610
	private void ComingSoon(GameObject caller)
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x00079420 File Offset: 0x00077620
	private IEnumerator DoShare()
	{
		while (Hub.Instance.FacebookManager.State == SubSystemState.Connecting)
		{
			yield return new WaitForFixedUpdate();
		}
		this._doShare = false;
		string title = Localizer.Format("ID_UI_LEVELUP_SHARE_TITLE", new object[0]);
		string subtitle = Localizer.Format("ID_UI_LEVELUP_SHARE_SUB", new object[0]);
		string desc = Localizer.Format("ID_UI_LEVELUP_SHARE_DESC", new object[]
		{
			Hub.Instance.FacebookManager.LocalUser.FirstName,
			this._levelLabel.text
		});
		string imageUrl = "https://s3-us-west-2.amazonaws.com/ffsix/fb_levelup_" + Misc.GetLocaleSuffix() + ".jpg";
		string linkUrl = "https://www.facebook.com/appcenter/ff-six-the-game";
		Hub.Instance.FacebookManager.SDK.StreamPost(title, subtitle, desc, imageUrl, linkUrl);
		ScreenManager.Instance.HideBlockingOperationUI();
		yield break;
	}

	// Token: 0x0400138D RID: 5005
	public float fontScale3Digit = 50f;

	// Token: 0x0400138E RID: 5006
	public float fontScale4Digit = 35f;

	// Token: 0x0400138F RID: 5007
	public float BGAnimDuration = 0.3f;

	// Token: 0x04001390 RID: 5008
	public float BGAnimDelay;

	// Token: 0x04001391 RID: 5009
	public float TitleAnimDuration = 0.5f;

	// Token: 0x04001392 RID: 5010
	public float LevelCircleAnimDuration = 0.5f;

	// Token: 0x04001393 RID: 5011
	public float LevelCircleAnimDelay;

	// Token: 0x04001394 RID: 5012
	public float LevelBGGradientAnimation = 0.5f;

	// Token: 0x04001395 RID: 5013
	public float LevelBGAnimDuration = 0.5f;

	// Token: 0x04001396 RID: 5014
	public float LevelBGStripAnimationDuration = 0.5f;

	// Token: 0x04001397 RID: 5015
	public float LevelBGStripStaggerTime = 0.2f;

	// Token: 0x04001398 RID: 5016
	public int SubtitleTextTypingSpeed = 40;

	// Token: 0x04001399 RID: 5017
	public float WhiteBarAnimDuration = 0.5f;

	// Token: 0x0400139A RID: 5018
	public float WhiteBarTextAnimDuration = 0.5f;

	// Token: 0x0400139B RID: 5019
	public float MessageTextAnimDuration = 0.5f;

	// Token: 0x0400139C RID: 5020
	public float ButtonAnimDuration = 0.5f;

	// Token: 0x0400139D RID: 5021
	public float ButtonAnimStaggerTime = 0.25f;

	// Token: 0x0400139E RID: 5022
	private int _rewardValue;

	// Token: 0x0400139F RID: 5023
	private int _tokenRewardValue;

	// Token: 0x040013A0 RID: 5024
	private bool _doShare;

	// Token: 0x040013A1 RID: 5025
	private bool _animsRegistered;

	// Token: 0x040013A2 RID: 5026
	public int numOfLevels;

	// Token: 0x040013A3 RID: 5027
	private UILabel _title;

	// Token: 0x040013A4 RID: 5028
	private UILabel _subtitle;

	// Token: 0x040013A5 RID: 5029
	private GameObject _bg;

	// Token: 0x040013A6 RID: 5030
	private GameObject _whiteBar;

	// Token: 0x040013A7 RID: 5031
	private GameObject _levelCircleContainer;

	// Token: 0x040013A8 RID: 5032
	private UILabel _levelLabel;

	// Token: 0x040013A9 RID: 5033
	private GameObject _levelBGGradient;

	// Token: 0x040013AA RID: 5034
	private GameObject _levelBG;

	// Token: 0x040013AB RID: 5035
	private GameObject[] _levelBGStrips;

	// Token: 0x040013AC RID: 5036
	private GameObject _rewardInfo;

	// Token: 0x040013AD RID: 5037
	private UILabel _rewardValueLabel;

	// Token: 0x040013AE RID: 5038
	private UILabel _tokenRewardValueLabel;

	// Token: 0x040013AF RID: 5039
	private GameObject _buttonShare;

	// Token: 0x040013B0 RID: 5040
	private GameObject _buttonClaim;

	// Token: 0x040013B1 RID: 5041
	private Dictionary<GameObject, LevelUpUI.AnimTargetState> _originalTransformVectors = new Dictionary<GameObject, LevelUpUI.AnimTargetState>();

	// Token: 0x040013B2 RID: 5042
	private List<EZAnimation> _screenAnims = new List<EZAnimation>();

	// Token: 0x040013B3 RID: 5043
	private List<TweenAlpha> _alphaTweens = new List<TweenAlpha>();

	// Token: 0x040013B4 RID: 5044
	public AudioEvent _levelUpAudioEvent;

	// Token: 0x040013B5 RID: 5045
	private AudioEmitter _audioEmitter;

	// Token: 0x040013B6 RID: 5046
	private bool _claimed;

	// Token: 0x020002B1 RID: 689
	private struct AnimTargetState
	{
		// Token: 0x040013B8 RID: 5048
		public Vector3 position;

		// Token: 0x040013B9 RID: 5049
		public Vector3 scale;

		// Token: 0x040013BA RID: 5050
		public Quaternion rotation;

		// Token: 0x040013BB RID: 5051
		public float alpha;
	}
}
