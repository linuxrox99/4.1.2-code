using System;
using AnimationOrTween;
using EB;
using UnityEngine;

// Token: 0x02000290 RID: 656
public abstract class UITweener : IgnoreTimeScale
{
	// Token: 0x17000325 RID: 805
	// (get) Token: 0x06001378 RID: 4984 RVA: 0x00056248 File Offset: 0x00054448
	public float amountPerDelta
	{
		get
		{
			if (this.mDuration != this.duration)
			{
				this.mDuration = this.duration;
				this.mAmountPerDelta = Mathf.Abs((this.duration <= 0f) ? 1000f : (1f / this.duration));
			}
			return this.mAmountPerDelta;
		}
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x06001379 RID: 4985 RVA: 0x000562AC File Offset: 0x000544AC
	public float tweenFactor
	{
		get
		{
			return this.mFactor;
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x0600137A RID: 4986 RVA: 0x000562B4 File Offset: 0x000544B4
	public Direction direction
	{
		get
		{
			return (this.mAmountPerDelta >= 0f) ? Direction.Forward : Direction.Reverse;
		}
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x000562D0 File Offset: 0x000544D0
	protected override void OnEnable()
	{
		base.OnEnable();
		this.mStartTime = global::UnityEngine.Time.realtimeSinceStartup + this.delay;
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x000562EC File Offset: 0x000544EC
	private void Start()
	{
		this.mStartTime = global::UnityEngine.Time.realtimeSinceStartup + this.delay;
		this.Update();
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00056308 File Offset: 0x00054508
	private void Update()
	{
		float num = ((!this.ignoreTimeScale) ? global::UnityEngine.Time.deltaTime : base.UpdateRealTimeDelta());
		if (global::UnityEngine.Time.realtimeSinceStartup < this.mStartTime)
		{
			return;
		}
		this.mFactor += this.amountPerDelta * num;
		if (this.style == UITweener.Style.Loop)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor -= Mathf.Floor(this.mFactor);
			}
		}
		else if (this.style == UITweener.Style.PingPong)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor = 1f - (this.mFactor - Mathf.Floor(this.mFactor));
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
			else if (this.mFactor < 0f)
			{
				this.mFactor = -this.mFactor;
				this.mFactor -= Mathf.Floor(this.mFactor);
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
		}
		if (this.style == UITweener.Style.Once && (this.mFactor > 1f || this.mFactor < 0f))
		{
			this.mFactor = Mathf.Clamp01(this.mFactor);
			this.Sample(this.mFactor, true);
			if (this.onFinished != null)
			{
				this.onFinished(this);
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
			}
			if ((this.mFactor == 1f && this.mAmountPerDelta > 0f) || (this.mFactor == 0f && this.mAmountPerDelta < 0f))
			{
				base.enabled = false;
			}
		}
		else
		{
			this.Sample(this.mFactor, false);
		}
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x0005650C File Offset: 0x0005470C
	public void Sample(float factor, bool isFinished)
	{
		float num = Mathf.Clamp01(factor);
		if (this.method == UITweener.Method.EaseIn)
		{
			num = 1f - Mathf.Sin(1.57079637f * (1f - num));
			if (this.steeperCurves)
			{
				num *= num;
			}
		}
		else if (this.method == UITweener.Method.EaseOut)
		{
			num = Mathf.Sin(1.57079637f * num);
			if (this.steeperCurves)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (this.method == UITweener.Method.EaseInOut)
		{
			num -= Mathf.Sin(num * 6.28318548f) / 6.28318548f;
			if (this.steeperCurves)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (this.method == UITweener.Method.BounceIn)
		{
			num = this.BounceLogic(num);
		}
		else if (this.method == UITweener.Method.BounceOut)
		{
			num = 1f - this.BounceLogic(1f - num);
		}
		this.OnUpdate((this.animationCurve == null) ? num : this.animationCurve.Evaluate(num), isFinished);
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x00056660 File Offset: 0x00054860
	private float BounceLogic(float val)
	{
		if (val < 0.363636f)
		{
			val = 7.5685f * val * val;
		}
		else if (val < 0.727272f)
		{
			val = 7.5625f * (val -= 0.545454f) * val + 0.75f;
		}
		else if (val < 0.90909f)
		{
			val = 7.5625f * (val -= 0.818181f) * val + 0.9375f;
		}
		else
		{
			val = 7.5625f * (val -= 0.9545454f) * val + 0.984375f;
		}
		return val;
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x000566F8 File Offset: 0x000548F8
	public void Play(bool forward)
	{
		this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		if (!forward)
		{
			this.mAmountPerDelta = -this.mAmountPerDelta;
		}
		base.enabled = true;
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x00056728 File Offset: 0x00054928
	public void Reset()
	{
		this.mFactor = ((this.mAmountPerDelta >= 0f) ? 0f : 1f);
		this.Sample(this.mFactor, false);
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x00056768 File Offset: 0x00054968
	public void Toggle()
	{
		if (this.mFactor > 0f)
		{
			this.mAmountPerDelta = -this.amountPerDelta;
		}
		else
		{
			this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		}
		base.enabled = true;
	}

	// Token: 0x06001383 RID: 4995
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x06001384 RID: 4996 RVA: 0x000567B0 File Offset: 0x000549B0
	public static T Begin<T>(GameObject go, float duration) where T : UITweener
	{
		T t = go.GetComponent<T>();
		if (t == null)
		{
			t = go.AddComponent<T>();
		}
		t.duration = duration;
		t.mFactor = 0f;
		t.mAmountPerDelta = Mathf.Abs(t.mAmountPerDelta);
		t.style = UITweener.Style.Once;
		t.animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 0f, 1f),
			new Keyframe(1f, 1f, 1f, 0f)
		});
		t.eventReceiver = null;
		t.callWhenFinished = null;
		t.onFinished = null;
		t.enabled = true;
		return t;
	}

	// Token: 0x04000B8F RID: 2959
	public global::EB.Action<UITweener> onFinished;

	// Token: 0x04000B90 RID: 2960
	public UITweener.Method method;

	// Token: 0x04000B91 RID: 2961
	public UITweener.Style style;

	// Token: 0x04000B92 RID: 2962
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x04000B93 RID: 2963
	public bool ignoreTimeScale = true;

	// Token: 0x04000B94 RID: 2964
	public float delay;

	// Token: 0x04000B95 RID: 2965
	public float duration = 1f;

	// Token: 0x04000B96 RID: 2966
	public bool steeperCurves;

	// Token: 0x04000B97 RID: 2967
	public int tweenGroup;

	// Token: 0x04000B98 RID: 2968
	public GameObject eventReceiver;

	// Token: 0x04000B99 RID: 2969
	public string callWhenFinished;

	// Token: 0x04000B9A RID: 2970
	private float mStartTime;

	// Token: 0x04000B9B RID: 2971
	private float mDuration;

	// Token: 0x04000B9C RID: 2972
	private float mAmountPerDelta = 1f;

	// Token: 0x04000B9D RID: 2973
	private float mFactor;

	// Token: 0x02000291 RID: 657
	public enum Method
	{
		// Token: 0x04000B9F RID: 2975
		Linear,
		// Token: 0x04000BA0 RID: 2976
		EaseIn,
		// Token: 0x04000BA1 RID: 2977
		EaseOut,
		// Token: 0x04000BA2 RID: 2978
		EaseInOut,
		// Token: 0x04000BA3 RID: 2979
		BounceIn,
		// Token: 0x04000BA4 RID: 2980
		BounceOut
	}

	// Token: 0x02000292 RID: 658
	public enum Style
	{
		// Token: 0x04000BA6 RID: 2982
		Once,
		// Token: 0x04000BA7 RID: 2983
		Loop,
		// Token: 0x04000BA8 RID: 2984
		PingPong
	}
}
