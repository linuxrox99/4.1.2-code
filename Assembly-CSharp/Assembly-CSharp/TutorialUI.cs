using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200031B RID: 795
public class TutorialUI : MonoBehaviour
{
	// Token: 0x06001874 RID: 6260 RVA: 0x000A7F3C File Offset: 0x000A613C
	private void Awake()
	{
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.BG, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "BlackBG")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.PERFECT_RPM_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Perfect_RPM_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.PERFECT_SHIFT_RPM_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Perfect_Shift_RPM_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Tutorial_Message")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.GEAR_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Gear_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.NOS_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "NOS_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Prompt_Message")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Tutorial_Welcome")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Tutorial_Instruction")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.BLOCKER_BG, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "BlockerBG")));
		this._messageLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Dialogue_MSG").GetComponent<UILabel>();
		this._promptLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._gameObject, "text").GetComponent<UILabel>();
		this._nameLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Name").GetComponent<UILabel>();
		this._portraitTexture = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Portrait_Image").GetComponent<UITexture>();
		this._promptObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._gameObject, "Prompt_Message");
		this._dialogueObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Dialogue");
		this._portraitObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Portrait");
		this._stripObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "bg_strip");
		this._messageBgObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "bg_front");
		this._flareObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "flare_texture");
		this._msgTapLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Label_Tap");
		this._welcomeDialogueObj = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Dialogue");
		this._welcomeBgObj = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "bg_front");
		this._welcomeFlareObj = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "flare_texture");
		this._welcomeLabel1 = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_01");
		this._welcomeLabel2 = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_02");
		this._welcomeLabel3 = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_03");
		this._welcomeTapLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_Tap");
		this._origBgScale = this._messageBgObject.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.2f, this._origBgScale.z);
		this._emitter = base.GetComponent<AudioEmitter>();
		this._animateInMsgComplete = false;
		this.HideAll();
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x000A83A0 File Offset: 0x000A65A0
	private void Start()
	{
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
		}
		AudioControl.Pause(true);
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x000A83C8 File Offset: 0x000A65C8
	private void Update()
	{
		if (TutorialManager.Instance.GamePadSkippingAllowed && FastGamepad.ActivateButtonPressed())
		{
			this.DisplayNextItem();
		}
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x000A83EC File Offset: 0x000A65EC
	public void SetMessage(string stringId)
	{
		if (stringId.Equals(string.Empty))
		{
			return;
		}
		string[] array = stringId.Split(new char[] { '&' });
		this._messageList.Clear();
		foreach (string text in array)
		{
			this._messageList.Add(text);
		}
		if (stringId == "ID_UI_TUTORIAL_MESSAGE_INTRODUCTION|how_to_launch")
		{
			Util.GetObjectExactMatch(base.gameObject, "Label_Launch").GetComponent<UILabel>().enabled = true;
		}
		else
		{
			Util.GetObjectExactMatch(base.gameObject, "Label_Launch").GetComponent<UILabel>().enabled = false;
		}
		this.DisplayNextMessage();
	}

	// Token: 0x06001878 RID: 6264 RVA: 0x000A84A0 File Offset: 0x000A66A0
	private void OnClick()
	{
		TutorialUI.TutorialElement tutorialElement = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.BG];
		TutorialUI.TutorialElement tutorialElement2 = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.BLOCKER_BG];
		if (tutorialElement._active || tutorialElement2._active)
		{
			this.DisplayNextItem();
		}
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x000A84E8 File Offset: 0x000A66E8
	private bool DisplayNextMessage()
	{
		TypewriterEffect[] componentsInChildren = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject.GetComponentsInChildren<TypewriterEffect>();
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			foreach (TypewriterEffect typewriterEffect in componentsInChildren)
			{
				typewriterEffect.Complete();
			}
			return true;
		}
		TypewriterEffect[] componentsInChildren2 = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._gameObject.GetComponentsInChildren<TypewriterEffect>();
		if (componentsInChildren2 != null && componentsInChildren2.Length > 0)
		{
			foreach (TypewriterEffect typewriterEffect2 in componentsInChildren2)
			{
				typewriterEffect2.Complete();
			}
			return true;
		}
		if (this._messageList.Count == 0)
		{
			return false;
		}
		string[] array3 = this._messageList[0].Split(new char[] { '|' });
		if (array3.Length == 0)
		{
			return false;
		}
		string text = Localizer.Format(array3[0], new object[] { Hub.Instance.LoginManager.LocalUser.Name });
		if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active || this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._active)
		{
			GameObject gameObject = ((!this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active) ? this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._gameObject : this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject);
			this._dialogueObject = Util.GetObjectExactMatch(gameObject, "Dialogue");
			this._portraitObject = Util.GetObjectExactMatch(gameObject, "Portrait");
			this._stripObject = Util.GetObjectExactMatch(gameObject, "bg_strip");
			this._messageBgObject = Util.GetObjectExactMatch(gameObject, "bg_front");
			this._flareObject = Util.GetObjectExactMatch(gameObject, "flare_texture");
			this._msgTapLabel = Util.GetObjectExactMatch(gameObject, "Label_Tap");
			this._messageLabel = Util.GetObjectExactMatch(gameObject, "Dialogue_MSG").GetComponent<UILabel>();
			this._nameLabel = Util.GetObjectExactMatch(gameObject, "Name").GetComponent<UILabel>();
			this._portraitTexture = Util.GetObjectExactMatch(gameObject, "Portrait_Image").GetComponent<UITexture>();
			this._messageLabel.text = text;
			if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active)
			{
				float y = this._messageLabel.relativeSize.y;
				int num = 6;
				if (y > (float)num)
				{
					float num2 = y - (float)num;
					float num3 = 300f + num2 * 30f;
					float num4 = -30f * num2;
					this._origBgScale = new Vector3(1368f, num3, 0f);
					this._messageBgObject.transform.localPosition = new Vector3(0f, num4, 1f);
				}
			}
		}
		else if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._active)
		{
			this._msgTapLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._gameObject, "Label_Tap");
			this._promptLabel.text = text;
		}
		if (array3.Length > 1)
		{
			string text2 = array3[1];
			string text3;
			bool @string = Localizer.GetString("ID_UI_TUTORIAL_INSTRUCTION_TITLE_" + text2.ToUpper(), out text3);
			this._portraitTextureName = "ui_portraits/story_actorpopup_small_" + text2;
			this._nameLabel.text = ((!@string) ? text2.Replace("_", " ").ToUpper() : text3);
			this.LoadPortraitTexture();
		}
		else
		{
			this._nameLabel.text = string.Empty;
			NGUITools.SetActive(this._portraitObject, false);
		}
		this._messageList.RemoveAt(0);
		this._animateInMsgComplete = false;
		if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._active)
		{
			base.StartCoroutine(this.AnimateInWelcome(0f));
		}
		else
		{
			base.StartCoroutine(this.AnimateInMsg(0f));
		}
		return true;
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x000A8910 File Offset: 0x000A6B10
	public void ToggleTutorialElement(TutorialManager.TUTORIAL_UI_ELEMENTS elementType, Vector3 offset, string parentName, bool enable)
	{
		if (elementType == TutorialManager.TUTORIAL_UI_ELEMENTS.None)
		{
			return;
		}
		TutorialUI.TutorialElement tutorialElement = this._tutorialElementList[elementType];
		NGUITools.SetActive(tutorialElement._gameObject, enable);
		tutorialElement._active = enable;
		Vector3 vector = offset;
		if (!string.IsNullOrEmpty(parentName))
		{
			GameObject gameObject = GameObject.Find(parentName);
			if (gameObject != null)
			{
				vector += gameObject.transform.localPosition;
			}
		}
		tutorialElement._gameObject.transform.localPosition = vector;
		this._tutorialElementList[elementType] = tutorialElement;
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x000A899C File Offset: 0x000A6B9C
	private void HideAll()
	{
		for (int i = 0; i < 0; i++)
		{
			TutorialUI.TutorialElement tutorialElement = this._tutorialElementList[(TutorialManager.TUTORIAL_UI_ELEMENTS)i];
			NGUITools.SetActive(tutorialElement._gameObject, false);
			tutorialElement._active = false;
			this._tutorialElementList[(TutorialManager.TUTORIAL_UI_ELEMENTS)i] = tutorialElement;
		}
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x000A89EC File Offset: 0x000A6BEC
	private void DisplayNextItem()
	{
		if ((this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active || this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._active) && (!this._animateInMsgComplete || this.DisplayNextMessage()))
		{
			return;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTutorialScreenTouchedToClose", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x000A8A60 File Offset: 0x000A6C60
	private void LoadPortraitTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._portraitTextureName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x000A8A80 File Offset: 0x000A6C80
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._portraitTextureName);
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x000A8A94 File Offset: 0x000A6C94
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._portraitTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001880 RID: 6272 RVA: 0x000A8AB0 File Offset: 0x000A6CB0
	private void OnDestroy()
	{
		if (Camera.mainCamera != null && this._enableInputOnDestroy)
		{
			Camera.mainCamera.SendMessage("EnableInput");
		}
		this.ReleaseTexture();
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x000A8AF0 File Offset: 0x000A6CF0
	private IEnumerator AnimateInWelcome(float delay)
	{
		global::EB.Debug.LogWarning("AnimateInWelcome", new object[0]);
		this._emitter.Play(this._whooshIn);
		NGUITools.SetActive(this._welcomeBgObj, false);
		NGUITools.SetActive(this._welcomeDialogueObj, false);
		NGUITools.SetActive(this._welcomeFlareObj, false);
		NGUITools.SetActive(this._welcomeLabel1, false);
		NGUITools.SetActive(this._welcomeLabel2, false);
		NGUITools.SetActive(this._welcomeLabel3, false);
		NGUITools.SetActive(this._welcomeTapLabel, false);
		yield return new WaitForSeconds(0.2f + delay);
		GameObject tutorialObj = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject;
		if (tutorialObj != null)
		{
			UIAnchor uiAnchor = tutorialObj.GetComponent<UIAnchor>();
			if (uiAnchor != null && uiAnchor.enabled)
			{
				uiAnchor.enabled = false;
			}
		}
		this._welcomeBgObj.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._welcomeBgObj, true);
		this._bgOrigPosition = this._welcomeBgObj.transform.localPosition;
		global::EB.Action<EZAnimation> cb = new global::EB.Action<EZAnimation>(this.OnSlideWelcomeBg);
		AnimatePosition.Do(this._welcomeBgObj, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, SafeAction.Wrap<EZAnimation>(this, cb));
		yield break;
	}

	// Token: 0x06001882 RID: 6274 RVA: 0x000A8B1C File Offset: 0x000A6D1C
	private IEnumerator AnimateInMsg(float delay)
	{
		global::EB.Debug.LogWarning("AnimateInMsg", new object[0]);
		this._emitter.Play(this._standardIn);
		NGUITools.SetActive(this._dialogueObject, false);
		NGUITools.SetActive(this._portraitObject, false);
		NGUITools.SetActive(this._stripObject, false);
		NGUITools.SetActive(this._messageBgObject, false);
		NGUITools.SetActive(this._flareObject, false);
		NGUITools.SetActive(this._msgTapLabel, false);
		yield return new WaitForSeconds(0.2f + delay);
		GameObject tutorialObj = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject;
		if (tutorialObj != null)
		{
			UIAnchor uiAnchor = tutorialObj.GetComponent<UIAnchor>();
			if (uiAnchor != null && uiAnchor.enabled)
			{
				uiAnchor.enabled = false;
			}
		}
		this._messageBgObject.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._messageBgObject, true);
		this._bgOrigPosition = this._messageBgObject.transform.localPosition;
		global::EB.Action<EZAnimation> cb = new global::EB.Action<EZAnimation>(this.OnSlideBg);
		AnimatePosition.Do(this._messageBgObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, SafeAction.Wrap<EZAnimation>(this, cb));
		yield break;
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x000A8B48 File Offset: 0x000A6D48
	private void OnSlideWelcomeBg(EZAnimation anim)
	{
		global::EB.Debug.Log("Slide WelcomeBG!", new object[0]);
		if (this._welcomeFlareObj != null)
		{
			NGUITools.SetActive(this._welcomeFlareObj, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnWelcomeFlare);
			AnimateScale.Do(this._welcomeFlareObj, EZAnimation.ANIM_MODE.To, new Vector3(this._welcomeFlareObj.transform.localScale.x * 100f, 0f, this._welcomeFlareObj.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
			LerpAlphaAnimation component = this._welcomeFlareObj.GetComponent<LerpAlphaAnimation>();
			component.animationDuration = this._flareDuration;
			component.BeginAnimation();
		}
		if (this._emitter != null)
		{
			this._emitter.Play(this._whooshIn);
		}
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x000A8C40 File Offset: 0x000A6E40
	private void OnSlideBg(EZAnimation anim)
	{
		global::EB.Debug.Log("SlideBG!", new object[0]);
		if (this._flareObject != null)
		{
			NGUITools.SetActive(this._flareObject, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnFlare);
			AnimateScale.Do(this._flareObject, EZAnimation.ANIM_MODE.To, new Vector3(this._flareObject.transform.localScale.x * 100f, 0f, this._flareObject.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
			LerpAlphaAnimation component = this._flareObject.GetComponent<LerpAlphaAnimation>();
			component.animationDuration = this._flareDuration;
			component.BeginAnimation();
		}
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x000A8D14 File Offset: 0x000A6F14
	private void OnWelcomeFlare(EZAnimation anim)
	{
		if (this._welcomeBgObj != null)
		{
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnScaleWelcomeBg);
			AnimateScale.Do(this._welcomeBgObj, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x000A8D78 File Offset: 0x000A6F78
	private void OnFlare(EZAnimation anim)
	{
		if (this._messageBgObject != null)
		{
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnScaleSmallBg);
			AnimateScale.Do(this._messageBgObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x000A8DDC File Offset: 0x000A6FDC
	private void OnScaleWelcomeBg(EZAnimation anim)
	{
		NGUITools.SetActive(this._welcomeDialogueObj, true);
		NGUITools.SetActive(this._welcomeLabel2, false);
		NGUITools.SetActive(this._welcomeLabel3, false);
		Vector3 localPosition = this._welcomeLabel1.transform.localPosition;
		Vector3 vector = localPosition + Vector3.right * (float)Screen.width;
		this._welcomeLabel1.transform.localPosition = vector;
		NGUITools.SetActive(this._welcomeLabel1, true);
		global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnWelcomeLabel1);
		AnimatePosition.Do(this._welcomeLabel1, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._welcomeLabelTranslationDuration, this._welcomeLabelTranslationDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x000A8E90 File Offset: 0x000A7090
	private void OnWelcomeLabel1(EZAnimation anim)
	{
		this._emitter.Play(this._whooshIn);
		Vector3 localPosition = this._welcomeLabel2.transform.localPosition;
		Vector3 vector = localPosition + Vector3.left * (float)Screen.width;
		this._welcomeLabel2.transform.localPosition = vector;
		NGUITools.SetActive(this._welcomeLabel2, true);
		global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnWelcomeLabel2);
		AnimatePosition.Do(this._welcomeLabel2, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._welcomeLabelTranslationDuration, this._welcomeLabelTranslationDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x000A8F30 File Offset: 0x000A7130
	private void OnWelcomeLabel2(EZAnimation anim)
	{
		base.StartCoroutine("DoFadeScaleWelcomeLabel");
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x000A8F40 File Offset: 0x000A7140
	private IEnumerator DoFadeScaleWelcomeLabel()
	{
		yield return new WaitForSeconds(this._welcomeLabel2FadeScaleDelay);
		TweenScale ts = this._welcomeLabel2.AddComponent<TweenScale>();
		ts.from = this._welcomeLabel2.transform.localScale * this._welcomeLabelOutroScaleStart;
		ts.to = this._welcomeLabel2.transform.localScale * this._welcomeLabelOutroScaleEnd;
		ts.duration = this._welcomeLabelOutroDuration;
		ts.eventReceiver = base.gameObject;
		ts.callWhenFinished = "StampWelcomeLabel";
		ts.enabled = true;
		TweenAlpha ta = this._welcomeLabel2.AddComponent<TweenAlpha>();
		ta.from = this._welcomeLabelOutroAlphaStart;
		ta.to = this._welcomeLabelOutroAlphaEnd;
		ta.duration = this._welcomeLabelOutroDuration;
		ta.enabled = true;
		ta = this._welcomeLabel1.AddComponent<TweenAlpha>();
		ta.from = this._welcomeLabelOutroAlphaStart;
		ta.to = this._welcomeLabelOutroAlphaEnd;
		ta.duration = this._welcomeLabelOutroDuration;
		ta.enabled = true;
		yield break;
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x000A8F5C File Offset: 0x000A715C
	private void StampWelcomeLabel()
	{
		base.StartCoroutine("DoStampWelcomeLabel");
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x000A8F6C File Offset: 0x000A716C
	private IEnumerator DoStampWelcomeLabel()
	{
		global::EB.Debug.Log("Do Stamp Welcome label", new object[0]);
		this._emitter.Play(this._whooshIn);
		yield return new WaitForSeconds(this._welcomeLabel3Delay);
		NGUITools.SetActive(this._welcomeLabel3, true);
		StampAnimation stampAnim = this._welcomeLabel3.GetComponent<StampAnimation>();
		stampAnim.Begin(1f, false);
		if (this._tapWelcomeEnabled)
		{
			yield return new WaitForSeconds(stampAnim._downScaleDuration + stampAnim._bounceDuration + this._tapWelcomeDelay);
			NGUITools.SetActive(this._welcomeTapLabel, true);
		}
		yield return new WaitForSeconds(0.6f);
		UILabel label = Util.FindComponent<UILabel>(this._welcomeLabel3);
		this.GlowText(label);
		yield break;
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x000A8F88 File Offset: 0x000A7188
	private void GlowText(UILabel label)
	{
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
		tweenScale.from = gameObject2.transform.localScale * this.textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * this.textGlowScaleEnd;
		tweenScale.duration = this.textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = this.textGlowAlphaStart;
		tweenAlpha.to = this.textGlowAlphaEnd;
		tweenAlpha.duration = this.textGlowDurationSecs;
		tweenAlpha.enabled = true;
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x000A90D4 File Offset: 0x000A72D4
	private void OnScaleSmallBg(EZAnimation anim)
	{
		if (this._stripObject != null)
		{
			Vector3 localPosition = this._stripObject.transform.localPosition;
			this._stripObject.transform.localPosition += Vector3.right * (float)Screen.width;
			NGUITools.SetActive(this._stripObject, true);
			AnimatePosition.Do(this._stripObject, EZAnimation.ANIM_MODE.FromTo, localPosition + new Vector3(1368f, 0f, 0f), localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, null);
		}
		if (this._portraitObject != null && !string.IsNullOrEmpty(this._portraitTextureName))
		{
			NGUITools.SetActive(this._portraitObject, true);
			NGUITools.SetActive(this._portraitTexture.gameObject, true);
			StampAnimation component = this._portraitObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, false);
			}
		}
		if (this._nameLabel != null && this._messageLabel != null)
		{
			TypewriterEffect typewriterEffect = this._nameLabel.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			typewriterEffect = this._messageLabel.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			if (this._dialogueObject != null)
			{
				NGUITools.SetActive(this._dialogueObject, true);
			}
		}
		this._animateInMsgComplete = true;
		if (this != null)
		{
			base.StartCoroutine(this.DoShowTapMsgLabel());
		}
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x000A9270 File Offset: 0x000A7470
	private IEnumerator DoShowTapMsgLabel()
	{
		bool bgActive = this.TutorialElementIsActive(TutorialManager.TUTORIAL_UI_ELEMENTS.BG) || this.TutorialElementIsActive(TutorialManager.TUTORIAL_UI_ELEMENTS.BLOCKER_BG);
		if (this._tapMsgEnabled && bgActive)
		{
			yield return new WaitForSeconds(this._tapMsgDelay);
			NGUITools.SetActive(this._msgTapLabel, true);
		}
		yield break;
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x000A928C File Offset: 0x000A748C
	private bool TutorialElementIsActive(TutorialManager.TUTORIAL_UI_ELEMENTS element)
	{
		bool flag = false;
		TutorialUI.TutorialElement tutorialElement = new TutorialUI.TutorialElement(base.gameObject);
		if (this._tutorialElementList.TryGetValue(element, out tutorialElement))
		{
			flag = tutorialElement._active;
		}
		return flag;
	}

	// Token: 0x04001906 RID: 6406
	private UILabel _messageLabel;

	// Token: 0x04001907 RID: 6407
	private UILabel _promptLabel;

	// Token: 0x04001908 RID: 6408
	private UILabel _nameLabel;

	// Token: 0x04001909 RID: 6409
	private UITexture _portraitTexture;

	// Token: 0x0400190A RID: 6410
	private string _portraitTextureName;

	// Token: 0x0400190B RID: 6411
	private GameObject _promptObject;

	// Token: 0x0400190C RID: 6412
	private GameObject _dialogueObject;

	// Token: 0x0400190D RID: 6413
	private GameObject _portraitObject;

	// Token: 0x0400190E RID: 6414
	private GameObject _stripObject;

	// Token: 0x0400190F RID: 6415
	private GameObject _messageBgObject;

	// Token: 0x04001910 RID: 6416
	private GameObject _flareObject;

	// Token: 0x04001911 RID: 6417
	private Vector3 _bgOrigPosition;

	// Token: 0x04001912 RID: 6418
	private Vector3 _origBgScale;

	// Token: 0x04001913 RID: 6419
	private Vector3 _startingBgScale;

	// Token: 0x04001914 RID: 6420
	public float _slideInDuration = 0.3f;

	// Token: 0x04001915 RID: 6421
	public float _slideInDelay;

	// Token: 0x04001916 RID: 6422
	public float _flareDuration = 0.75f;

	// Token: 0x04001917 RID: 6423
	public float _flareDelay;

	// Token: 0x04001918 RID: 6424
	public float _scaleUpDuraton = 0.3f;

	// Token: 0x04001919 RID: 6425
	public float _scaleUpDelay;

	// Token: 0x0400191A RID: 6426
	private GameObject _welcomeDialogueObj;

	// Token: 0x0400191B RID: 6427
	private GameObject _welcomeFlareObj;

	// Token: 0x0400191C RID: 6428
	private GameObject _welcomeBgObj;

	// Token: 0x0400191D RID: 6429
	private GameObject _welcomeLabel1;

	// Token: 0x0400191E RID: 6430
	private GameObject _welcomeLabel2;

	// Token: 0x0400191F RID: 6431
	private GameObject _welcomeLabel3;

	// Token: 0x04001920 RID: 6432
	public float _welcomeLabelTranslationDuration = 0.5f;

	// Token: 0x04001921 RID: 6433
	public float _welcomeLabelTranslationDelay;

	// Token: 0x04001922 RID: 6434
	public float _welcomeLabelOutroScaleStart = 1f;

	// Token: 0x04001923 RID: 6435
	public float _welcomeLabelOutroScaleEnd = 1.3f;

	// Token: 0x04001924 RID: 6436
	public float _welcomeLabelOutroDuration = 0.2f;

	// Token: 0x04001925 RID: 6437
	public float _welcomeLabelOutroAlphaStart = 1f;

	// Token: 0x04001926 RID: 6438
	public float _welcomeLabelOutroAlphaEnd;

	// Token: 0x04001927 RID: 6439
	public float _welcomeLabel2FadeScaleDelay = 1.5f;

	// Token: 0x04001928 RID: 6440
	public float _welcomeLabel3Delay = 0.5f;

	// Token: 0x04001929 RID: 6441
	private GameObject _msgTapLabel;

	// Token: 0x0400192A RID: 6442
	private GameObject _welcomeTapLabel;

	// Token: 0x0400192B RID: 6443
	public float _tapMsgDelay = 3f;

	// Token: 0x0400192C RID: 6444
	public float _tapWelcomeDelay = 1f;

	// Token: 0x0400192D RID: 6445
	public bool _tapMsgEnabled;

	// Token: 0x0400192E RID: 6446
	public bool _tapWelcomeEnabled;

	// Token: 0x0400192F RID: 6447
	public bool _enableInputOnDestroy = true;

	// Token: 0x04001930 RID: 6448
	private Dictionary<TutorialManager.TUTORIAL_UI_ELEMENTS, TutorialUI.TutorialElement> _tutorialElementList = new Dictionary<TutorialManager.TUTORIAL_UI_ELEMENTS, TutorialUI.TutorialElement>();

	// Token: 0x04001931 RID: 6449
	private List<string> _messageList = new List<string>();

	// Token: 0x04001932 RID: 6450
	public float textGlowDurationSecs = 0.3f;

	// Token: 0x04001933 RID: 6451
	public float textGlowScaleStart = 1f;

	// Token: 0x04001934 RID: 6452
	public float textGlowScaleEnd = 2f;

	// Token: 0x04001935 RID: 6453
	public float textGlowAlphaStart = 1f;

	// Token: 0x04001936 RID: 6454
	public float textGlowAlphaEnd;

	// Token: 0x04001937 RID: 6455
	private Color LabelColor;

	// Token: 0x04001938 RID: 6456
	public AudioEvent _whooshIn;

	// Token: 0x04001939 RID: 6457
	public AudioEvent _standardIn;

	// Token: 0x0400193A RID: 6458
	public AudioEvent _out;

	// Token: 0x0400193B RID: 6459
	private AudioEmitter _emitter;

	// Token: 0x0400193C RID: 6460
	private bool _animateInMsgComplete;

	// Token: 0x0400193D RID: 6461
	private string[] _webPlayerSpecificMessages = new string[]
	{
		"ID_UI_TUTORIAL_MESSAGE_INTRODUCTION", "ID_UI_TUTORIAL_MESSAGE_SHIFT_TO_START", "ID_UI_TUTORIAL_MESSAGE_SHIFT_INSTRUCTIONS", "ID_UI_TUTORIAL_MESSAGE_NOS_INSTRUCTIONS", "ID_UI_TUTORIAL_MESSAGE_TRY_AGAIN", "ID_UI_TUTORIAL_MESSAGE_TAP_TO_RACE", "ID_UI_TUTORIAL_MESSAGE_TAP_TO_OPEN_MAP", "ID_UI_TUTORIAL_MESSAGE_DRIFT_WARNING", "ID_UI_TUTORIAl_MESSAGE_DRIFT_ENTER", "ID_UI_TUTORIAL_MESSAGE_TAP_TO_OPEN_UPGRADES",
		"ID_UI_TUTORIAL_MESSAGE_TAP_TO_BUY_UPGRADE", "ID_UI_TUTORIAL_MESSAGE_TAP_TO_GO_BACK", "ID_UI_TUTORIAL_MESSAGE_TAP_TO_CONTINUE", "ID_UI_GACHA_DIALOGUE_01", "ID_UI_RACEWARS_TRIAL_TUT_01B"
	};

	// Token: 0x0200031C RID: 796
	private struct TutorialElement
	{
		// Token: 0x06001891 RID: 6289 RVA: 0x000A92C4 File Offset: 0x000A74C4
		public TutorialElement(GameObject gameObject)
		{
			this._gameObject = gameObject;
			this._active = false;
		}

		// Token: 0x0400193E RID: 6462
		public GameObject _gameObject;

		// Token: 0x0400193F RID: 6463
		public bool _active;
	}
}
