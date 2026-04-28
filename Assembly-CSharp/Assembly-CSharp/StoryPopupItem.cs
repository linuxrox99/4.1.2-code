using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200030A RID: 778
public class StoryPopupItem : MonoBehaviour
{
	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x060017B7 RID: 6071 RVA: 0x000A1C90 File Offset: 0x0009FE90
	// (set) Token: 0x060017B8 RID: 6072 RVA: 0x000A1C98 File Offset: 0x0009FE98
	public Vector3 CurrentPosition
	{
		get
		{
			return this._currentPosition;
		}
		set
		{
			this._currentPosition = value;
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x060017B9 RID: 6073 RVA: 0x000A1CA4 File Offset: 0x0009FEA4
	// (set) Token: 0x060017BA RID: 6074 RVA: 0x000A1CAC File Offset: 0x0009FEAC
	public StoryPopupItem.STORY_POPUP_ANCHOR_TYPE CurrentAnchorType
	{
		get
		{
			return this._currentAnchor;
		}
		set
		{
			this._currentAnchor = value;
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x060017BB RID: 6075 RVA: 0x000A1CB8 File Offset: 0x0009FEB8
	public StoryPopupItem.StoryPopupInfo ScreenInfo
	{
		get
		{
			return this._storyPopupInfo;
		}
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x000A1CC0 File Offset: 0x0009FEC0
	public void Init(StoryPopupItem.StoryPopupInfo info)
	{
		this._isAnimating = false;
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this._storyPopupInfo = info;
		this._dialogue.text = info._text;
		this.LoadPortraitTexture();
		this._callbackScreen = info._callBackGameObj.GetComponent<StoryPopupUI>();
		this._uiAnchor = base.gameObject.GetComponent<UIAnchor>();
		if (!this._storyPopupInfo._size.ToLower().Equals("large"))
		{
			this._portrait.transform.localScale = new Vector3(256f, 256f, 1f);
		}
		else
		{
			this._CurrentRide.text = Localizer.GetString("ID_UI_STORY_INTRO_CURRENT_RIDE");
			this.LoadThumbnailTexture();
		}
		this._name.text = info._name.ToUpper();
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x000A1D9C File Offset: 0x0009FF9C
	public void SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE anchor, float relativeYOffset)
	{
		if (this._uiAnchor == null)
		{
			return;
		}
		this._currentAnchor = anchor;
		if (!this._storyPopupInfo._size.ToLower().Equals("large"))
		{
			if (anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
			{
				this._uiAnchor.uiCamera = Util.GetObjectExactMatch(GameObject.Find("UI Root (2D)"), "Camera").camera;
				this._uiAnchor.panelContainer = this._callbackScreen.GetComponent<UIPanel>();
				this._uiAnchor.side = UIAnchor.Side.TopLeft;
				this._uiAnchor.relativeOffset = new Vector2(0.0225f, relativeYOffset);
				this._dialogue.pivot = UIWidget.Pivot.TopLeft;
				this._name.pivot = UIWidget.Pivot.TopLeft;
				this._portrait.pivot = UIWidget.Pivot.Right;
				this._portraitOutline.depth = 10;
				this.SetNewScaleAndPosition(anchor);
			}
			else
			{
				this._uiAnchor.uiCamera = Util.GetObjectExactMatch(GameObject.Find("UI Root (2D)"), "Camera").camera;
				this._uiAnchor.panelContainer = this._callbackScreen.GetComponent<UIPanel>();
				this._uiAnchor.side = UIAnchor.Side.TopRight;
				this._uiAnchor.relativeOffset = new Vector2(-0.0225f, relativeYOffset);
				this._dialogue.pivot = UIWidget.Pivot.TopRight;
				this._name.pivot = UIWidget.Pivot.TopRight;
				this._portrait.pivot = UIWidget.Pivot.Right;
				this._portraitOutline.depth = 10;
				this.SetNewScaleAndPosition(anchor);
			}
			this._portrait.color = new Color(1f, 1f, 1f, 0f);
			this._portraitOutline.color = new Color(1f, 1f, 1f, 0f);
		}
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x000A1F5C File Offset: 0x000A015C
	public void SetYOffset(float offset)
	{
		this._uiAnchor.relativeOffset = new Vector2(this._uiAnchor.relativeOffset.x, offset);
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x000A1F80 File Offset: 0x000A0180
	private void SetNewScaleAndPosition(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE anchor)
	{
		if (anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
		{
			this._portraitObject.transform.parent = this._portraitAnchorLeft.transform;
			this._dialogueObject.transform.parent = Util.GetObjectExactMatch(this._portraitAnchorLeft, "DialogueAnchor").transform;
		}
		else
		{
			this._portraitObject.transform.parent = this._portraitAnchorRight.transform;
			this._dialogueObject.transform.parent = Util.GetObjectExactMatch(this._portraitAnchorRight, "DialogueAnchor").transform;
		}
		this._portraitObject.transform.localPosition = Vector3.zero;
		this._dialogueObject.transform.localPosition = Vector3.zero;
		float y = this._dialogue.relativeSize.y;
		global::EB.Debug.Log(y, new object[0]);
		bool flag = anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT;
		float num = 5.7f;
		if (y > num)
		{
			float num2 = y - num;
			float num3 = 300f + num2 * 30f;
			float num4 = -30f * num2;
			this._FrontBG.transform.localScale = new Vector3(1368f, num3, 0f);
			this._FrontBG.transform.localPosition = new Vector3(0f, num4, 1f);
			return;
		}
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x000A20E0 File Offset: 0x000A02E0
	public void ToggleVisible(bool visible)
	{
		NGUITools.SetActiveChildren(base.gameObject, visible);
		this._currentPosition = base.transform.localPosition;
		if (visible)
		{
			this._callbackScreen.ActivePopups.Add(this);
			this._isAnimating = true;
			if (this._storyPopupInfo._size.ToLower().Equals("large"))
			{
				this.AnimateInBig();
			}
			else
			{
				base.StartCoroutine("AnimateInSmall", 0f);
			}
		}
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x000A2168 File Offset: 0x000A0368
	public void ToggleVisible(bool visible, float delay)
	{
		NGUITools.SetActiveChildren(base.gameObject, visible);
		this._currentPosition = base.transform.localPosition;
		if (visible)
		{
			this._isAnimating = true;
			this._callbackScreen.ActivePopups.Add(this);
			if (this._storyPopupInfo._size.ToLower().Equals("large"))
			{
				this.AnimateInBig();
			}
			else
			{
				base.StartCoroutine(this.AnimateInSmall(delay));
			}
		}
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x000A21E8 File Offset: 0x000A03E8
	private void OnSlideBg(EZAnimation anim)
	{
		if (this._flareObject == null)
		{
			global::EB.Debug.LogWarning("StoryPopupUI.OnSlideBg : aborting on null reference detection", new object[0]);
			return;
		}
		NGUITools.SetActive(this._flareObject, true);
		AnimateScale.Do(this._flareObject, EZAnimation.ANIM_MODE.To, new Vector3(this._flareObject.transform.localScale.x * 100f, 0f, this._flareObject.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, new global::EB.Action<EZAnimation>(this.OnFlare));
		LerpAlphaAnimation component = this._flareObject.GetComponent<LerpAlphaAnimation>();
		component.animationDuration = this._flareDuration;
		component.BeginAnimation();
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x000A22B4 File Offset: 0x000A04B4
	private void OnFlare(EZAnimation anim)
	{
		if (this._animSmall)
		{
			if (this._FrontBG)
			{
				AnimateScale.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, new global::EB.Action<EZAnimation>(this.OnScaleSmallBg));
			}
		}
		else
		{
			this._portrait.gameObject.SetActive(true);
			UIPanel component = this._portraitObject.GetComponent<UIPanel>();
			if (component != null)
			{
				base.StartCoroutine(this.AnimateMask(component, new Vector4(0f, 0f, 0f, 20f), new Vector4(0f, 0f, 0f, 520f), this._scaleUpDuraton, this._scaleUpDelay));
			}
			AnimateScale.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, new global::EB.Action<EZAnimation>(this.OnScaleBigBg));
		}
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x000A23DC File Offset: 0x000A05DC
	private IEnumerator AnimateMask(UIPanel panel, Vector4 startClip, Vector4 endClip, float duration, float delay)
	{
		yield return new WaitForSeconds(delay);
		float time = 0f;
		while (time < duration)
		{
			panel.clipRange = Vector4.Lerp(startClip, endClip, time / duration);
			time += global::UnityEngine.Time.fixedDeltaTime;
			yield return new WaitForFixedUpdate();
		}
		panel.clipRange = endClip;
		yield break;
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x000A243C File Offset: 0x000A063C
	private void OnScaleSmallBg(EZAnimation anim)
	{
		if (this._StripBG != null)
		{
			Vector3 localPosition = this._StripBG.transform.localPosition;
			this._StripBG.transform.localPosition += Vector3.right * (float)Screen.width;
			NGUITools.SetActive(this._StripBG.gameObject, true);
			AnimatePosition.Do(this._StripBG.gameObject, EZAnimation.ANIM_MODE.FromTo, localPosition + new Vector3(1368f, 0f, 0f), localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, null);
		}
		if (this._portraitObject != null)
		{
			StampAnimation component = this._portraitObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, false);
			}
		}
		this._isAnimating = false;
		if (this._name != null && this._dialogue != null)
		{
			TypewriterEffect typewriterEffect = this._name.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			typewriterEffect = this._dialogue.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			if (this._dialogueObject != null)
			{
				NGUITools.SetActive(this._dialogueObject, true);
			}
		}
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x000A259C File Offset: 0x000A079C
	private void OnScaleBigBg(EZAnimation anim)
	{
		if (this._thumbnailObject != null && !string.IsNullOrEmpty(this._storyPopupInfo._thumbnailName))
		{
			StampAnimation component = this._thumbnailObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				global::EB.Debug.LogWarning("Start car thumbnail stamping", new object[0]);
				base.StartCoroutine(this.StartStamping(component, this._thumbnailStampDelay, this._portraitAudio));
			}
		}
		if (this._name != null)
		{
			StampAnimation component2 = this._name.gameObject.GetComponent<StampAnimation>();
			if (component2 != null)
			{
				global::EB.Debug.LogWarning("Start name stamping", new object[0]);
				base.StartCoroutine(this.StartStamping(component2, this._nameStampDelay, this._portraitAudio));
			}
		}
		base.StartCoroutine(this.StartDialogTyping());
	}

	// Token: 0x060017C7 RID: 6087 RVA: 0x000A2678 File Offset: 0x000A0878
	private IEnumerator StartStamping(StampAnimation stampAnim, float delay, AudioEvent e)
	{
		yield return new WaitForSeconds(delay);
		this._audioEmitter.Play(e);
		stampAnim.Begin(1f, false);
		yield break;
	}

	// Token: 0x060017C8 RID: 6088 RVA: 0x000A26C0 File Offset: 0x000A08C0
	private IEnumerator StartDialogTyping()
	{
		this._isAnimating = false;
		yield return new WaitForSeconds(this._dialogueTypingDelay);
		if (this._CurrentRide != null)
		{
			NGUITools.SetActive(this._CurrentRide.gameObject, true);
			TypewriterEffect typewriter = this._CurrentRide.gameObject.AddComponent<TypewriterEffect>();
			typewriter.charsPerSecond = 125;
			yield return new WaitForSeconds(0.1f);
		}
		if (this._dialogue != null)
		{
			NGUITools.SetActive(this._dialogue.gameObject, true);
			TypewriterEffect typewriter2 = this._dialogue.gameObject.AddComponent<TypewriterEffect>();
			typewriter2.charsPerSecond = 125;
			global::EB.Debug.LogWarning("Start typewriter effect", new object[0]);
		}
		yield break;
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x000A26DC File Offset: 0x000A08DC
	private IEnumerator AnimateInSmall(float delay)
	{
		global::EB.Debug.LogWarning("Start AnimateInSmall", new object[0]);
		this._audioEmitter.Play(this._in);
		this._animSmall = true;
		NGUITools.SetActive(this._dialogueObject, false);
		NGUITools.SetActive(this._portrait.gameObject, false);
		NGUITools.SetActive(this._StripBG.gameObject, false);
		NGUITools.SetActive(this._FrontBG.gameObject, false);
		NGUITools.SetActive(this._portraitOutline.gameObject, false);
		NGUITools.SetActive(this._flareObject, false);
		yield return new WaitForSeconds(0.2f + delay);
		if (this._uiAnchor.enabled)
		{
			this._uiAnchor.enabled = false;
		}
		this._portraitAnchorLeft.GetComponent<UIAnchor>().enabled = false;
		this._portraitAnchorRight.GetComponent<UIAnchor>().enabled = false;
		this._origBgScale = this._FrontBG.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.2f, this._origBgScale.z);
		this._FrontBG.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._FrontBG.gameObject, true);
		this._bgOrigPosition = this._FrontBG.transform.localPosition;
		global::EB.Debug.Log("_bgOriginalPosition is " + this._bgOrigPosition, new object[0]);
		AnimatePosition.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, new global::EB.Action<EZAnimation>(this.OnSlideBg));
		this._portraitOrigPosition = this._portraitObject.transform.localPosition;
		if (this._currentAnchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
		{
		}
		this._portrait.color = new Color(1f, 1f, 1f, 1f);
		this._portraitOutline.color = new Color(1f, 1f, 1f, 1f);
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForSeconds(0.2f);
		global::EB.Debug.LogWarning("End AnimateInSmall", new object[0]);
		yield break;
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x000A2708 File Offset: 0x000A0908
	private void AnimateInBig()
	{
		this._audioEmitter.Play(this._in);
		global::EB.Debug.LogWarning("AnimateInBig", new object[0]);
		this._animSmall = false;
		NGUITools.SetActive(this._dialogue.gameObject, false);
		NGUITools.SetActive(this._CurrentRide.gameObject, false);
		NGUITools.SetActive(this._portrait.gameObject, false);
		NGUITools.SetActive(this._flareObject, false);
		NGUITools.SetActive(this._FrontBG.gameObject, false);
		NGUITools.SetActive(this._name.gameObject, false);
		NGUITools.SetActive(this._thumbnailObject, false);
		this._origBgScale = this._FrontBG.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.1f, this._origBgScale.z);
		this._FrontBG.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._FrontBG.gameObject, true);
		this._bgOrigPosition = this._FrontBG.transform.localPosition;
		global::EB.Debug.Log("_bgOriginalPosition is " + this._bgOrigPosition, new object[0]);
		AnimatePosition.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, new global::EB.Action<EZAnimation>(this.OnSlideBg));
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x000A28B0 File Offset: 0x000A0AB0
	public void AnimateOutBig()
	{
		this._audioEmitter.Play(this._out);
		AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(base.transform.localScale.x, 0f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x000A2918 File Offset: 0x000A0B18
	private void LoadPortraitTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this.StoryPopupTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x000A2944 File Offset: 0x000A0B44
	private void LoadThumbnailTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this.StoryPopupThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x000A2970 File Offset: 0x000A0B70
	private void ReleaseTextures()
	{
		TexturePoolManager.Instance.ReleaseTexture(this.StoryPopupTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this.StoryPopupThumbnailTexturePath);
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x000A29A0 File Offset: 0x000A0BA0
	private void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x000A29BC File Offset: 0x000A0BBC
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._portrait.mainTexture = texture;
		}
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x060017D1 RID: 6097 RVA: 0x000A29D8 File Offset: 0x000A0BD8
	private string StoryPopupTexturePath
	{
		get
		{
			return "ui_portraits/" + this._storyPopupInfo._spriteName;
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x060017D2 RID: 6098 RVA: 0x000A29F0 File Offset: 0x000A0BF0
	private string StoryPopupThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this._storyPopupInfo._thumbnailName;
		}
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x000A2A08 File Offset: 0x000A0C08
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x0400180C RID: 6156
	private StoryPopupItem.STORY_POPUP_ANCHOR_TYPE _currentAnchor;

	// Token: 0x0400180D RID: 6157
	public UILabel _name;

	// Token: 0x0400180E RID: 6158
	public UILabel _dialogue;

	// Token: 0x0400180F RID: 6159
	public UILabel _CurrentRide;

	// Token: 0x04001810 RID: 6160
	public UITexture _portrait;

	// Token: 0x04001811 RID: 6161
	public UISprite _portraitOutline;

	// Token: 0x04001812 RID: 6162
	public GameObject _portraitObject;

	// Token: 0x04001813 RID: 6163
	public GameObject _dialogueObject;

	// Token: 0x04001814 RID: 6164
	public UISprite _FrontBG;

	// Token: 0x04001815 RID: 6165
	public UISprite _StripBG;

	// Token: 0x04001816 RID: 6166
	public GameObject _fader;

	// Token: 0x04001817 RID: 6167
	public UITexture _thumbnail;

	// Token: 0x04001818 RID: 6168
	public GameObject _thumbnailObject;

	// Token: 0x04001819 RID: 6169
	public GameObject _flareObject;

	// Token: 0x0400181A RID: 6170
	public GameObject _portraitAnchorLeft;

	// Token: 0x0400181B RID: 6171
	public GameObject _portraitAnchorRight;

	// Token: 0x0400181C RID: 6172
	private StoryPopupUI _callbackScreen;

	// Token: 0x0400181D RID: 6173
	private StoryPopupItem.StoryPopupInfo _storyPopupInfo;

	// Token: 0x0400181E RID: 6174
	private UIAnchor _uiAnchor;

	// Token: 0x0400181F RID: 6175
	private Vector2 _originalAnchorOffset;

	// Token: 0x04001820 RID: 6176
	private Vector3 _dialogueBGOrigScale;

	// Token: 0x04001821 RID: 6177
	private Vector3 _portraitOrigPosition;

	// Token: 0x04001822 RID: 6178
	private Vector3 _bgOrigPosition;

	// Token: 0x04001823 RID: 6179
	private Vector3 _currentPosition;

	// Token: 0x04001824 RID: 6180
	public bool HasMovedToPosition;

	// Token: 0x04001825 RID: 6181
	public bool AfterBigItem;

	// Token: 0x04001826 RID: 6182
	private Vector3 _origBgScale;

	// Token: 0x04001827 RID: 6183
	private Vector3 _startingBgScale;

	// Token: 0x04001828 RID: 6184
	private bool _animSmall;

	// Token: 0x04001829 RID: 6185
	public float _slideInDuration = 0.3f;

	// Token: 0x0400182A RID: 6186
	public float _slideInDelay;

	// Token: 0x0400182B RID: 6187
	public float _flareDuration = 0.75f;

	// Token: 0x0400182C RID: 6188
	public float _flareDelay;

	// Token: 0x0400182D RID: 6189
	public float _scaleUpDuraton = 0.3f;

	// Token: 0x0400182E RID: 6190
	public float _scaleUpDelay;

	// Token: 0x0400182F RID: 6191
	public float _thumbnailStampDelay = 1f;

	// Token: 0x04001830 RID: 6192
	public float _nameStampDelay;

	// Token: 0x04001831 RID: 6193
	public float _dialogueTypingDelay = 1.5f;

	// Token: 0x04001832 RID: 6194
	public AudioEvent _in;

	// Token: 0x04001833 RID: 6195
	public AudioEvent _whooshIn;

	// Token: 0x04001834 RID: 6196
	public AudioEvent _out;

	// Token: 0x04001835 RID: 6197
	public AudioEvent _portraitAudio;

	// Token: 0x04001836 RID: 6198
	public AudioEvent _nameAudio;

	// Token: 0x04001837 RID: 6199
	private AudioEmitter _audioEmitter;

	// Token: 0x04001838 RID: 6200
	public bool _isAnimating;

	// Token: 0x0200030B RID: 779
	public struct StoryPopupInfo
	{
		// Token: 0x04001839 RID: 6201
		public string _spriteName;

		// Token: 0x0400183A RID: 6202
		public string _text;

		// Token: 0x0400183B RID: 6203
		public string _size;

		// Token: 0x0400183C RID: 6204
		public string _name;

		// Token: 0x0400183D RID: 6205
		public string _thumbnailName;

		// Token: 0x0400183E RID: 6206
		public GameObject _callBackGameObj;
	}

	// Token: 0x0200030C RID: 780
	public enum STORY_POPUP_ANCHOR_TYPE
	{
		// Token: 0x04001840 RID: 6208
		LEFT,
		// Token: 0x04001841 RID: 6209
		RIGHT
	}
}
