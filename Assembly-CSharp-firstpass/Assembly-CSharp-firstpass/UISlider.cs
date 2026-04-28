using System;
using EB;
using UnityEngine;

// Token: 0x02000264 RID: 612
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Slider")]
public class UISlider : IgnoreTimeScale
{
	// Token: 0x170002EC RID: 748
	// (get) Token: 0x0600121D RID: 4637 RVA: 0x0004EC48 File Offset: 0x0004CE48
	// (set) Token: 0x0600121E RID: 4638 RVA: 0x0004EC50 File Offset: 0x0004CE50
	public float sliderValue
	{
		get
		{
			return this.mStepValue;
		}
		set
		{
			this.Set(value, false);
		}
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x0004EC5C File Offset: 0x0004CE5C
	private void Init()
	{
		this.mInitDone = true;
		if (this.foreground != null)
		{
			this.mFGWidget = this.foreground.GetComponent<UIWidget>();
			this.mFGFilled = ((!(this.mFGWidget != null)) ? null : (this.mFGWidget as UIFilledSprite));
			this.mFGTrans = this.foreground.transform;
			if (this.fullSize == Vector2.zero)
			{
				this.fullSize = this.foreground.localScale;
			}
		}
		else if (this.mCol != null)
		{
			if (this.fullSize == Vector2.zero)
			{
				this.fullSize = this.mCol.size;
			}
		}
		else
		{
			global::EB.Debug.LogWarning("UISlider expected to find a foreground object or a box collider to work with", new object[] { this });
		}
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x0004ED50 File Offset: 0x0004CF50
	private void Awake()
	{
		this.mTrans = base.transform;
		this.mCol = base.collider as BoxCollider;
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x0004ED70 File Offset: 0x0004CF70
	private void Start()
	{
		this.Init();
		if (Application.isPlaying && this.thumb != null && this.thumb.collider != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.thumb.gameObject);
			UIEventListener uieventListener2 = uieventListener;
			uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnPressThumb));
			UIEventListener uieventListener3 = uieventListener;
			uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDragThumb));
		}
		this.Set(this.rawValue, true);
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x0004EE18 File Offset: 0x0004D018
	private void OnPress(bool pressed)
	{
		if (pressed && UICamera.currentTouchID != -100)
		{
			this.UpdateDrag();
		}
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x0004EE34 File Offset: 0x0004D034
	private void OnDrag(Vector2 delta)
	{
		this.UpdateDrag();
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x0004EE3C File Offset: 0x0004D03C
	private void OnPressThumb(GameObject go, bool pressed)
	{
		if (pressed)
		{
			this.UpdateDrag();
		}
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x0004EE4C File Offset: 0x0004D04C
	private void OnDragThumb(GameObject go, Vector2 delta)
	{
		this.UpdateDrag();
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x0004EE54 File Offset: 0x0004D054
	private void OnKey(KeyCode key)
	{
		float num = (((float)this.numberOfSteps <= 1f) ? 0.125f : (1f / (float)(this.numberOfSteps - 1)));
		if (this.direction == UISlider.Direction.Horizontal)
		{
			if (key == KeyCode.LeftArrow)
			{
				this.Set(this.rawValue - num, false);
			}
			else if (key == KeyCode.RightArrow)
			{
				this.Set(this.rawValue + num, false);
			}
		}
		else if (key == KeyCode.DownArrow)
		{
			this.Set(this.rawValue - num, false);
		}
		else if (key == KeyCode.UpArrow)
		{
			this.Set(this.rawValue + num, false);
		}
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x0004EF10 File Offset: 0x0004D110
	private void UpdateDrag()
	{
		if (this.mCol == null || UICamera.currentCamera == null || UICamera.currentTouch == null)
		{
			return;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos);
		Plane plane = new Plane(this.mTrans.rotation * Vector3.back, this.mTrans.position);
		float num;
		if (!plane.Raycast(ray, out num))
		{
			return;
		}
		Vector3 vector = this.mTrans.localPosition + this.mCol.center - this.mCol.extents;
		Vector3 vector2 = this.mTrans.localPosition - vector;
		Vector3 vector3 = this.mTrans.InverseTransformPoint(ray.GetPoint(num));
		Vector3 vector4 = vector3 + vector2;
		this.Set((this.direction != UISlider.Direction.Horizontal) ? (vector4.y / this.mCol.size.y) : (vector4.x / this.mCol.size.x), false);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x0004F054 File Offset: 0x0004D254
	private void Set(float input, bool force)
	{
		if (!this.mInitDone)
		{
			this.Init();
		}
		float num = Mathf.Clamp01(input);
		if (num < 0.001f)
		{
			num = 0f;
		}
		this.rawValue = num;
		if (this.numberOfSteps > 1)
		{
			num = Mathf.Round(num * (float)(this.numberOfSteps - 1)) / (float)(this.numberOfSteps - 1);
		}
		if (force || this.mStepValue != num)
		{
			this.mStepValue = num;
			Vector3 vector = this.fullSize;
			if (this.direction == UISlider.Direction.Horizontal)
			{
				vector.x *= this.mStepValue;
			}
			else
			{
				vector.y *= this.mStepValue;
			}
			if (this.mFGFilled != null)
			{
				this.mFGFilled.fillAmount = this.mStepValue;
			}
			else if (this.foreground != null)
			{
				this.mFGTrans.localScale = vector;
				if (this.mFGWidget != null)
				{
					if (num > 0.001f)
					{
						this.mFGWidget.enabled = true;
						this.mFGWidget.MarkAsChanged();
					}
					else
					{
						this.mFGWidget.enabled = false;
					}
				}
			}
			if (this.thumb != null)
			{
				Vector3 localPosition = this.thumb.localPosition;
				if (this.mFGFilled != null)
				{
					if (this.mFGFilled.fillDirection == UIFilledSprite.FillDirection.Horizontal)
					{
						localPosition.x = ((!this.mFGFilled.invert) ? vector.x : (this.fullSize.x - vector.x));
					}
					else if (this.mFGFilled.fillDirection == UIFilledSprite.FillDirection.Vertical)
					{
						localPosition.y = ((!this.mFGFilled.invert) ? vector.y : (this.fullSize.y - vector.y));
					}
					else
					{
						global::EB.Debug.LogWarning("Slider thumb is only supported with Horizontal or Vertical fill direction", new object[] { this });
					}
				}
				else if (this.direction == UISlider.Direction.Horizontal)
				{
					localPosition.x = vector.x;
				}
				else
				{
					localPosition.y = vector.y;
				}
				this.thumb.localPosition = localPosition;
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName) && Application.isPlaying)
			{
				UISlider.current = this;
				this.eventReceiver.SendMessage(this.functionName, this.mStepValue, SendMessageOptions.DontRequireReceiver);
				UISlider.current = null;
			}
			if (this.onValueChange != null)
			{
				this.onValueChange(this.mStepValue);
			}
		}
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x0004F324 File Offset: 0x0004D524
	public void ForceUpdate()
	{
		this.Set(this.rawValue, true);
	}

	// Token: 0x04000A83 RID: 2691
	public static UISlider current;

	// Token: 0x04000A84 RID: 2692
	public Transform foreground;

	// Token: 0x04000A85 RID: 2693
	public Transform thumb;

	// Token: 0x04000A86 RID: 2694
	public UISlider.Direction direction;

	// Token: 0x04000A87 RID: 2695
	public Vector2 fullSize = Vector2.zero;

	// Token: 0x04000A88 RID: 2696
	public GameObject eventReceiver;

	// Token: 0x04000A89 RID: 2697
	public string functionName = "OnSliderChange";

	// Token: 0x04000A8A RID: 2698
	public UISlider.OnValueChange onValueChange;

	// Token: 0x04000A8B RID: 2699
	public int numberOfSteps;

	// Token: 0x04000A8C RID: 2700
	[HideInInspector]
	[SerializeField]
	private float rawValue = 1f;

	// Token: 0x04000A8D RID: 2701
	private float mStepValue = 1f;

	// Token: 0x04000A8E RID: 2702
	private BoxCollider mCol;

	// Token: 0x04000A8F RID: 2703
	private Transform mTrans;

	// Token: 0x04000A90 RID: 2704
	private Transform mFGTrans;

	// Token: 0x04000A91 RID: 2705
	private UIWidget mFGWidget;

	// Token: 0x04000A92 RID: 2706
	private UIFilledSprite mFGFilled;

	// Token: 0x04000A93 RID: 2707
	private bool mInitDone;

	// Token: 0x02000265 RID: 613
	public enum Direction
	{
		// Token: 0x04000A95 RID: 2709
		Horizontal,
		// Token: 0x04000A96 RID: 2710
		Vertical
	}

	// Token: 0x0200033E RID: 830
	// (Invoke) Token: 0x0600180E RID: 6158
	public delegate void OnValueChange(float val);
}
