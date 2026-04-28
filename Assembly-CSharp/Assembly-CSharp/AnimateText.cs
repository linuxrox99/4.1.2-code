using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000337 RID: 823
public class AnimateText : MonoBehaviour
{
	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06001984 RID: 6532 RVA: 0x000B0A28 File Offset: 0x000AEC28
	// (set) Token: 0x06001985 RID: 6533 RVA: 0x000B0A30 File Offset: 0x000AEC30
	public global::EB.Action<UILabel> OnAnimationFinishedDelegate
	{
		get
		{
			return this._onAnimationFinishedDelegate;
		}
		set
		{
			this._onAnimationFinishedDelegate = value;
		}
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x000B0A3C File Offset: 0x000AEC3C
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string stringId, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		return AnimateText.Do(label, startValue, endValue, null, null, stringId, formatting, duration, delay, del, emitter);
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x000B0A60 File Offset: 0x000AEC60
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string prefix, string suffix, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		return AnimateText.Do(label, startValue, endValue, prefix, suffix, null, formatting, duration, delay, del, emitter);
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x000B0A84 File Offset: 0x000AEC84
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string prefix, string suffix, string stringId, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		if (AnimateText._animateTextGameObject == null)
		{
			AnimateText._animateTextGameObject = new GameObject("TextAnimation");
			AnimateText._animateTextGameObject.AddComponent<AnimateText>();
		}
		AnimateText.TextAnimation textAnimation = new AnimateText.TextAnimation();
		textAnimation.label = label;
		textAnimation.startValue = startValue;
		textAnimation.currentValue = startValue;
		textAnimation.endValue = endValue;
		textAnimation.startTime = global::UnityEngine.Time.time + delay;
		textAnimation.endTime = textAnimation.startTime + duration;
		textAnimation.OnAnimationFinishedDelegate = del;
		textAnimation.suffix = suffix;
		textAnimation.formatting = formatting;
		textAnimation.emitter = emitter;
		textAnimation.stringId = stringId;
		if (prefix != null)
		{
			textAnimation.prefix = prefix;
		}
		else
		{
			textAnimation.prefix = string.Empty;
		}
		if (suffix != null)
		{
			textAnimation.suffix = suffix;
		}
		else
		{
			textAnimation.suffix = string.Empty;
		}
		AnimateText.animationList.Add(textAnimation);
		return textAnimation;
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x000B0B6C File Offset: 0x000AED6C
	private void Update()
	{
		foreach (object obj in AnimateText.animationList)
		{
			AnimateText.TextAnimation textAnimation = (AnimateText.TextAnimation)obj;
			if (textAnimation != null)
			{
				if (textAnimation.label == null)
				{
					AnimateText.animationList.Remove(textAnimation);
					textAnimation.OnFinish();
					break;
				}
				if (global::UnityEngine.Time.time > textAnimation.endTime)
				{
					textAnimation.currentValue = textAnimation.endValue;
					AnimateText.UpdateLabel(textAnimation);
					AnimateText.animationList.Remove(textAnimation);
					textAnimation.OnFinish();
					break;
				}
				if (global::UnityEngine.Time.time > textAnimation.startTime)
				{
					textAnimation.OnAnimationUpdate();
					float num = (global::UnityEngine.Time.time - textAnimation.startTime) / (textAnimation.endTime - textAnimation.startTime);
					textAnimation.currentValue = textAnimation.startValue * (1f - num) + textAnimation.endValue * num;
					AnimateText.UpdateLabel(textAnimation);
					if (textAnimation.emitter != null && !textAnimation.emitter.GetIsPlaying())
					{
						textAnimation.emitter.m_AudioEvent.m_Loop = true;
						textAnimation.emitter.Play();
					}
				}
			}
		}
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x000B0CCC File Offset: 0x000AEECC
	private static void UpdateLabel(AnimateText.TextAnimation theAnim)
	{
		switch (theAnim.formatting)
		{
		case AnimateText.Formatting.Int:
			theAnim.label.text = theAnim.prefix + Localizer.FormatNumber(theAnim.currentValue, true) + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsOneDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.0") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsTwoDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.00") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsThreeDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.000") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.MinutesOneDecimal:
		{
			int num = (int)(theAnim.currentValue / 60f);
			float num2 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num.ToString("0"),
				":",
				num2.ToString("00.0"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.MinutesTwoDecimal:
		{
			int num3 = (int)(theAnim.currentValue / 60f);
			float num4 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num3.ToString("0"),
				":",
				num4.ToString("00.00"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.MinutesThreeDecimal:
		{
			int num5 = (int)(theAnim.currentValue / 60f);
			float num6 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num5.ToString("0"),
				":",
				num6.ToString("00.000"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.CustomFormat:
			theAnim.label.text = string.Format(theAnim.prefix, theAnim.currentValue);
			return;
		}
		global::EB.Debug.LogError("Unsupported format: {0}", new object[] { theAnim.formatting });
	}

	// Token: 0x04001A39 RID: 6713
	public static ArrayList animationList = new ArrayList();

	// Token: 0x04001A3A RID: 6714
	private static GameObject _animateTextGameObject;

	// Token: 0x04001A3B RID: 6715
	private global::EB.Action<UILabel> _onAnimationFinishedDelegate;

	// Token: 0x02000338 RID: 824
	public enum Formatting
	{
		// Token: 0x04001A3D RID: 6717
		Int,
		// Token: 0x04001A3E RID: 6718
		OneDecimal,
		// Token: 0x04001A3F RID: 6719
		TwoDecimal,
		// Token: 0x04001A40 RID: 6720
		ThreeDecimal,
		// Token: 0x04001A41 RID: 6721
		SecondsOneDecimal,
		// Token: 0x04001A42 RID: 6722
		SecondsTwoDecimal,
		// Token: 0x04001A43 RID: 6723
		SecondsThreeDecimal,
		// Token: 0x04001A44 RID: 6724
		MinutesOneDecimal,
		// Token: 0x04001A45 RID: 6725
		MinutesTwoDecimal,
		// Token: 0x04001A46 RID: 6726
		MinutesThreeDecimal,
		// Token: 0x04001A47 RID: 6727
		CustomFormat
	}

	// Token: 0x02000339 RID: 825
	public class TextAnimation
	{
		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600198C RID: 6540 RVA: 0x000B133C File Offset: 0x000AF53C
		// (set) Token: 0x0600198D RID: 6541 RVA: 0x000B1344 File Offset: 0x000AF544
		public global::EB.Action<UILabel> OnAnimationFinishedDelegate
		{
			get
			{
				return this._onAnimationFinishedDelegate;
			}
			set
			{
				this._onAnimationFinishedDelegate = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x000B1350 File Offset: 0x000AF550
		// (set) Token: 0x0600198F RID: 6543 RVA: 0x000B1358 File Offset: 0x000AF558
		public global::EB.Action<UILabel> OnAnimationStartedDelegate
		{
			get
			{
				return this._onAnimationStartedDelegate;
			}
			set
			{
				this._onAnimationStartedDelegate = value;
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000B1364 File Offset: 0x000AF564
		public void End()
		{
			this.currentValue = this.endValue;
			AnimateText.UpdateLabel(this);
			AnimateText.animationList.Remove(this);
			this.OnFinish();
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x000B138C File Offset: 0x000AF58C
		public void OnFinish()
		{
			if (this.OnAnimationFinishedDelegate != null)
			{
				this.OnAnimationFinishedDelegate(this.label);
			}
			if (this.emitter != null)
			{
				this.emitter.Stop();
			}
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x000B13D4 File Offset: 0x000AF5D4
		public void OnAnimationUpdate()
		{
			if (!this.animationStarted)
			{
				this.animationStarted = true;
				if (this.OnAnimationStartedDelegate != null)
				{
					this.OnAnimationStartedDelegate(this.label);
				}
			}
		}

		// Token: 0x04001A48 RID: 6728
		public UILabel label;

		// Token: 0x04001A49 RID: 6729
		public float startValue;

		// Token: 0x04001A4A RID: 6730
		public float currentValue;

		// Token: 0x04001A4B RID: 6731
		public float endValue;

		// Token: 0x04001A4C RID: 6732
		public float startTime;

		// Token: 0x04001A4D RID: 6733
		public float currentTime;

		// Token: 0x04001A4E RID: 6734
		public float endTime;

		// Token: 0x04001A4F RID: 6735
		public string prefix;

		// Token: 0x04001A50 RID: 6736
		public string suffix;

		// Token: 0x04001A51 RID: 6737
		public string stringId;

		// Token: 0x04001A52 RID: 6738
		public AnimateText.Formatting formatting;

		// Token: 0x04001A53 RID: 6739
		private bool animationStarted;

		// Token: 0x04001A54 RID: 6740
		private global::EB.Action<UILabel> _onAnimationFinishedDelegate;

		// Token: 0x04001A55 RID: 6741
		private global::EB.Action<UILabel> _onAnimationStartedDelegate;

		// Token: 0x04001A56 RID: 6742
		public AudioEmitter emitter;
	}
}
