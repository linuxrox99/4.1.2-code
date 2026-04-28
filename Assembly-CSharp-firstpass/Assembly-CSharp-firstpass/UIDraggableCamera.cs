using System;
using EB;
using UnityEngine;

// Token: 0x02000254 RID: 596
[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent(typeof(Camera))]
public class UIDraggableCamera : IgnoreTimeScale
{
	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x060011AA RID: 4522 RVA: 0x0004AE98 File Offset: 0x00049098
	// (set) Token: 0x060011AB RID: 4523 RVA: 0x0004AEA0 File Offset: 0x000490A0
	public Vector2 currentMomentum
	{
		get
		{
			return this.mMomentum;
		}
		set
		{
			this.mMomentum = value;
		}
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x0004AEAC File Offset: 0x000490AC
	private void Awake()
	{
		this.mCam = base.camera;
		this.mTrans = base.transform;
		if (this.rootForBounds == null)
		{
			global::EB.Debug.LogError(NGUITools.GetHierarchy(base.gameObject) + " needs the 'Root For Bounds' parameter to be set", new object[] { this });
			base.enabled = false;
		}
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x0004AF10 File Offset: 0x00049110
	private void Start()
	{
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0004AF24 File Offset: 0x00049124
	private Vector3 CalculateConstrainOffset()
	{
		if (this.rootForBounds == null || this.rootForBounds.childCount == 0)
		{
			return Vector3.zero;
		}
		Vector3 vector = new Vector3(this.mCam.rect.xMin * (float)Screen.width, this.mCam.rect.yMin * (float)Screen.height, 0f);
		Vector3 vector2 = new Vector3(this.mCam.rect.xMax * (float)Screen.width, this.mCam.rect.yMax * (float)Screen.height, 0f);
		vector = this.mCam.ScreenToWorldPoint(vector);
		vector2 = this.mCam.ScreenToWorldPoint(vector2);
		Vector2 vector3 = new Vector2(this.mBounds.min.x, this.mBounds.min.y);
		Vector2 vector4 = new Vector2(this.mBounds.max.x, this.mBounds.max.y);
		return NGUIMath.ConstrainRect(vector3, vector4, vector, vector2);
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0004B06C File Offset: 0x0004926C
	public bool ConstrainToBounds(bool immediate)
	{
		if (this.mTrans != null && this.rootForBounds != null)
		{
			Vector3 vector = this.CalculateConstrainOffset();
			if (vector.magnitude > 0f)
			{
				if (immediate)
				{
					this.mTrans.position -= vector;
				}
				else
				{
					SpringPosition springPosition = SpringPosition.Begin(base.gameObject, this.mTrans.position - vector, 13f);
					springPosition.ignoreTimeScale = true;
					springPosition.worldSpace = true;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x0004B108 File Offset: 0x00049308
	public void Press(bool isPressed)
	{
		if (isPressed)
		{
			this.mDragStarted = false;
		}
		if (this.rootForBounds != null)
		{
			this.mPressed = isPressed;
			if (isPressed)
			{
				this.mBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.rootForBounds);
				this.mMomentum = Vector2.zero;
				this.mScroll = 0f;
				SpringPosition component = base.GetComponent<SpringPosition>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			else if (this.dragEffect == UIDragObject.DragEffect.MomentumAndSpring)
			{
				this.ConstrainToBounds(false);
			}
		}
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x0004B19C File Offset: 0x0004939C
	public void Drag(Vector2 delta)
	{
		if (this.smoothDragStart && !this.mDragStarted)
		{
			this.mDragStarted = true;
			return;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
		if (this.mRoot != null)
		{
			delta *= this.mRoot.pixelSizeAdjustment;
		}
		Vector2 vector = Vector2.Scale(delta, -this.scale);
		this.mTrans.localPosition += vector;
		this.mMomentum = Vector2.Lerp(this.mMomentum, this.mMomentum + vector * (0.01f * this.momentumAmount), 0.67f);
		if (this.dragEffect != UIDragObject.DragEffect.MomentumAndSpring && this.ConstrainToBounds(true))
		{
			this.mMomentum = Vector2.zero;
			this.mScroll = 0f;
		}
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x0004B288 File Offset: 0x00049488
	public void Scroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (Mathf.Sign(this.mScroll) != Mathf.Sign(delta))
			{
				this.mScroll = 0f;
			}
			this.mScroll += delta * this.scrollWheelFactor;
		}
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x0004B2E8 File Offset: 0x000494E8
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		if (this.mPressed)
		{
			SpringPosition component = base.GetComponent<SpringPosition>();
			if (component != null)
			{
				component.enabled = false;
			}
			this.mScroll = 0f;
		}
		else
		{
			this.mMomentum += this.scale * (this.mScroll * 20f);
			this.mScroll = NGUIMath.SpringLerp(this.mScroll, 0f, 20f, num);
			if (this.mMomentum.magnitude > 0.01f)
			{
				this.mTrans.localPosition += NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
				this.mBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.rootForBounds);
				if (!this.ConstrainToBounds(this.dragEffect == UIDragObject.DragEffect.None))
				{
					SpringPosition component2 = base.GetComponent<SpringPosition>();
					if (component2 != null)
					{
						component2.enabled = false;
					}
				}
				return;
			}
			this.mScroll = 0f;
		}
		NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
	}

	// Token: 0x040009F8 RID: 2552
	public Transform rootForBounds;

	// Token: 0x040009F9 RID: 2553
	public Vector2 scale = Vector2.one;

	// Token: 0x040009FA RID: 2554
	public float scrollWheelFactor;

	// Token: 0x040009FB RID: 2555
	public UIDragObject.DragEffect dragEffect = UIDragObject.DragEffect.MomentumAndSpring;

	// Token: 0x040009FC RID: 2556
	public bool smoothDragStart = true;

	// Token: 0x040009FD RID: 2557
	public float momentumAmount = 35f;

	// Token: 0x040009FE RID: 2558
	private Camera mCam;

	// Token: 0x040009FF RID: 2559
	private Transform mTrans;

	// Token: 0x04000A00 RID: 2560
	private bool mPressed;

	// Token: 0x04000A01 RID: 2561
	private Vector2 mMomentum = Vector2.zero;

	// Token: 0x04000A02 RID: 2562
	private Bounds mBounds;

	// Token: 0x04000A03 RID: 2563
	private float mScroll;

	// Token: 0x04000A04 RID: 2564
	private UIRoot mRoot;

	// Token: 0x04000A05 RID: 2565
	private bool mDragStarted;
}
