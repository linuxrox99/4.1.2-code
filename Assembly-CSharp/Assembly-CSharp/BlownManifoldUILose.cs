using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000267 RID: 615
public class BlownManifoldUILose : MonoBehaviour
{
	// Token: 0x0600107F RID: 4223 RVA: 0x00061EEC File Offset: 0x000600EC
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00061F08 File Offset: 0x00060108
	private void Start()
	{
		this.SetupMessage();
		this.ToggleLabels();
		this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_LOSE";
		this._colorBG.color = this._failColor;
		this._dragDriftMessageLbl.color = this._failColor;
		this._stripeBG.color = this._failColor;
		this._topBlur.color = this._failColor;
		this._bottomBlur.color = this._failColor;
		this._dropShadow.color = this._failColor;
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00061FA4 File Offset: 0x000601A4
	private void ToggleLabels()
	{
		this._dragDriftMessageLbl.gameObject.SetActive(true);
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x00061FB8 File Offset: 0x000601B8
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00062030 File Offset: 0x00060230
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x000620D8 File Offset: 0x000602D8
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

	// Token: 0x06001085 RID: 4229 RVA: 0x000620F4 File Offset: 0x000602F4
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

	// Token: 0x06001086 RID: 4230 RVA: 0x00062284 File Offset: 0x00060484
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

	// Token: 0x06001087 RID: 4231 RVA: 0x000622A0 File Offset: 0x000604A0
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

	// Token: 0x06001088 RID: 4232 RVA: 0x000622BC File Offset: 0x000604BC
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x000622C8 File Offset: 0x000604C8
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

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x0600108A RID: 4234 RVA: 0x00062350 File Offset: 0x00060550
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x0400106D RID: 4205
	public UILabel _dragDriftMessageLbl;

	// Token: 0x0400106E RID: 4206
	public UISprite _greyBG;

	// Token: 0x0400106F RID: 4207
	public UISprite _colorBG;

	// Token: 0x04001070 RID: 4208
	public UISprite _stripeBG;

	// Token: 0x04001071 RID: 4209
	public GameObject _discBG;

	// Token: 0x04001072 RID: 4210
	private Vector3 _animateScale1OrigScale;

	// Token: 0x04001073 RID: 4211
	private Vector3 _animateScale2OrigScale;

	// Token: 0x04001074 RID: 4212
	private Vector3 _messageLblOrigScale;

	// Token: 0x04001075 RID: 4213
	private Vector3 _greyBGOrigScale;

	// Token: 0x04001076 RID: 4214
	private bool _canSkip;

	// Token: 0x04001077 RID: 4215
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x04001078 RID: 4216
	public float _letterBoxSlideDelay;

	// Token: 0x04001079 RID: 4217
	public GameObject _animateScale1;

	// Token: 0x0400107A RID: 4218
	public GameObject _animateScale2;

	// Token: 0x0400107B RID: 4219
	public GameObject _stampObj;

	// Token: 0x0400107C RID: 4220
	public float _animateScale1Delay = 2f;

	// Token: 0x0400107D RID: 4221
	public float _animateScale1Duration = 0.5f;

	// Token: 0x0400107E RID: 4222
	public float _animateScale2Delay = 2.2f;

	// Token: 0x0400107F RID: 4223
	public float _animateScale2Duration = 0.5f;

	// Token: 0x04001080 RID: 4224
	public float _stampDelay = 2f;

	// Token: 0x04001081 RID: 4225
	public float _flameDelay = 4f;

	// Token: 0x04001082 RID: 4226
	public float _flameDuration = 0.5f;

	// Token: 0x04001083 RID: 4227
	public float _glowTranslationDelay = 3f;

	// Token: 0x04001084 RID: 4228
	public float _glowTranslationDuration = 1f;

	// Token: 0x04001085 RID: 4229
	public Color _failColor = Color.red;

	// Token: 0x04001086 RID: 4230
	public UISlicedSprite _topBlur;

	// Token: 0x04001087 RID: 4231
	public UISlicedSprite _bottomBlur;

	// Token: 0x04001088 RID: 4232
	public UISlicedSprite _dropShadow;

	// Token: 0x04001089 RID: 4233
	private float _timeScaleOverride;

	// Token: 0x0400108A RID: 4234
	private float _waitStartTime;

	// Token: 0x0400108B RID: 4235
	private float _waitTimeDuration;
}
