using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000266 RID: 614
public class BlownManifoldUI : MonoBehaviour
{
	// Token: 0x06001071 RID: 4209 RVA: 0x000619BC File Offset: 0x0005FBBC
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x000619D8 File Offset: 0x0005FBD8
	private void Start()
	{
		this.SetupMessage();
		this.ToggleLabels();
		this._dragDriftMessageLbl.text = "ID_UI_RESULTS_DRAG_WIN";
		this._colorBG.color = this._winColor;
		this._dragDriftMessageLbl.color = this._winColor;
		this._stripeBG.color = this._winColor;
		this._topBlur.color = this._winColor;
		this._bottomBlur.color = this._winColor;
		this._dropShadow.color = this._winColor;
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x00061A74 File Offset: 0x0005FC74
	private void ToggleLabels()
	{
		this._dragDriftMessageLbl.gameObject.SetActive(true);
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00061A88 File Offset: 0x0005FC88
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00061B00 File Offset: 0x0005FD00
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00061BA8 File Offset: 0x0005FDA8
	private IEnumerator DoStamp()
	{
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = this._stampDelay;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		NGUITools.SetActive(this._stampObj, true);
		StampAnimation stampAnim = this._stampObj.GetComponent<StampAnimation>();
		if (stampAnim != null)
		{
			stampAnim.Begin(this.TimeScale, false);
		}
		yield return new WaitForSeconds(this.TimeScale);
		this.GlowObject(this._dragDriftMessageLbl.gameObject);
		yield break;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00061BC4 File Offset: 0x0005FDC4
	private void GlowObject(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		float num = 0.4f;
		float num2 = 1f;
		float num3 = 1.5f;
		float num4 = 1f;
		float num5 = 0f;
		GameObject gameObject = global::UnityEngine.Object.Instantiate(obj) as GameObject;
		gameObject.name = obj.name + "GlowClone";
		gameObject.transform.parent = obj.transform.parent;
		gameObject.transform.localPosition = obj.transform.localPosition;
		gameObject.transform.localScale = obj.transform.localScale;
		gameObject.transform.localRotation = obj.transform.localRotation;
		UITweener[] components = gameObject.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
		tweenScale.from = gameObject.transform.localScale * num2;
		tweenScale.to = gameObject.transform.localScale * num3;
		tweenScale.duration = num;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = num4;
		tweenAlpha.to = num5;
		tweenAlpha.duration = num;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00061D54 File Offset: 0x0005FF54
	private IEnumerator AnimateFeedbackLbl()
	{
		global::EB.Debug.Log("TIME TO AnimateFeedbackLbl UI: " + global::UnityEngine.Time.time, new object[0]);
		float timeMultiplier = this.TimeScale;
		GameObject letterBox = Util.GetObjectExactMatch(base.gameObject, "letterbox_up");
		this.AnimateLetterBox(letterBox, Vector3.down);
		letterBox = Util.GetObjectExactMatch(base.gameObject, "letterbox_down");
		this.AnimateLetterBox(letterBox, Vector3.up);
		if (RaceManager.Instance.FlipCarFail)
		{
			float timer = 0f;
			while (timer < 3f)
			{
				if (global::UnityEngine.Time.timeScale != 0f)
				{
					timer += global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
				}
				else
				{
					timer += global::UnityEngine.Time.deltaTime;
				}
				yield return new WaitForEndOfFrame();
			}
		}
		base.StartCoroutine("DoStamp");
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, this._animateScale1OrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), this._animateScale1Duration * timeMultiplier, this._animateScale1Delay, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, this._animateScale2OrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), this._animateScale2Duration * timeMultiplier, this._animateScale2Delay, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 2f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = true;
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 7f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = false;
		base.StartCoroutine("AnimateOut");
		yield break;
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00061D70 File Offset: 0x0005FF70
	private IEnumerator AnimateOut()
	{
		float timeMultiplier = this.TimeScale;
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale1.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0f, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale2.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.1f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._stampObj, EZAnimation.ANIM_MODE.To, new Vector3(this._stampObj.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.2f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._greyBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._greyBG.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f * timeMultiplier, 0f, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 0.4f;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnBlowManifoldFinished", typeof(SequenceEvent_GameEvent));
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 1f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00061D8C File Offset: 0x0005FF8C
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x00061D98 File Offset: 0x0005FF98
	private void Update()
	{
		if ((Input.touchCount > 0 || Input.GetMouseButtonDown(0)) && this._canSkip && ScreenManager.Instance.GetScreen("PauseUI") == null)
		{
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StopCoroutine("DoStamp");
			base.StopCoroutine("DoGlowAnimation");
			base.StopCoroutine("AnimateBoxes");
			this._canSkip = false;
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x0600107C RID: 4220 RVA: 0x00061E20 File Offset: 0x00060020
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x0400104C RID: 4172
	public UILabel _dragDriftMessageLbl;

	// Token: 0x0400104D RID: 4173
	public UISprite _greyBG;

	// Token: 0x0400104E RID: 4174
	public UISprite _colorBG;

	// Token: 0x0400104F RID: 4175
	public UISprite _stripeBG;

	// Token: 0x04001050 RID: 4176
	public GameObject _discBG;

	// Token: 0x04001051 RID: 4177
	private Vector3 _animateScale1OrigScale;

	// Token: 0x04001052 RID: 4178
	private Vector3 _animateScale2OrigScale;

	// Token: 0x04001053 RID: 4179
	private Vector3 _messageLblOrigScale;

	// Token: 0x04001054 RID: 4180
	private Vector3 _greyBGOrigScale;

	// Token: 0x04001055 RID: 4181
	private bool _canSkip;

	// Token: 0x04001056 RID: 4182
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x04001057 RID: 4183
	public float _letterBoxSlideDelay;

	// Token: 0x04001058 RID: 4184
	public GameObject _animateScale1;

	// Token: 0x04001059 RID: 4185
	public GameObject _animateScale2;

	// Token: 0x0400105A RID: 4186
	public GameObject _stampObj;

	// Token: 0x0400105B RID: 4187
	public float _animateScale1Delay = 2f;

	// Token: 0x0400105C RID: 4188
	public float _animateScale1Duration = 0.5f;

	// Token: 0x0400105D RID: 4189
	public float _animateScale2Delay = 2.2f;

	// Token: 0x0400105E RID: 4190
	public float _animateScale2Duration = 0.5f;

	// Token: 0x0400105F RID: 4191
	public float _stampDelay = 2f;

	// Token: 0x04001060 RID: 4192
	public float _flameDelay = 4f;

	// Token: 0x04001061 RID: 4193
	public float _flameDuration = 0.5f;

	// Token: 0x04001062 RID: 4194
	public float _glowTranslationDelay = 3f;

	// Token: 0x04001063 RID: 4195
	public float _glowTranslationDuration = 1f;

	// Token: 0x04001064 RID: 4196
	public Color _failColor = Color.red;

	// Token: 0x04001065 RID: 4197
	public Color _winColor = Color.green;

	// Token: 0x04001066 RID: 4198
	public UISlicedSprite _topBlur;

	// Token: 0x04001067 RID: 4199
	public UISlicedSprite _bottomBlur;

	// Token: 0x04001068 RID: 4200
	public UISlicedSprite _dropShadow;

	// Token: 0x04001069 RID: 4201
	private float _timeScaleOverride;

	// Token: 0x0400106A RID: 4202
	private float _waitStartTime;

	// Token: 0x0400106B RID: 4203
	private float _waitTimeDuration;
}
