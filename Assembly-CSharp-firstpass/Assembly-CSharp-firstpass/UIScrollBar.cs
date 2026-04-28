using System;
using UnityEngine;

// Token: 0x02000262 RID: 610
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Scroll Bar")]
public class UIScrollBar : MonoBehaviour
{
	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06001203 RID: 4611 RVA: 0x0004E1C4 File Offset: 0x0004C3C4
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06001204 RID: 4612 RVA: 0x0004E1EC File Offset: 0x0004C3EC
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = NGUITools.FindCameraForLayer(base.gameObject.layer);
			}
			return this.mCam;
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06001205 RID: 4613 RVA: 0x0004E21C File Offset: 0x0004C41C
	// (set) Token: 0x06001206 RID: 4614 RVA: 0x0004E224 File Offset: 0x0004C424
	public UISprite background
	{
		get
		{
			return this.mBG;
		}
		set
		{
			if (this.mBG != value)
			{
				this.mBG = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06001207 RID: 4615 RVA: 0x0004E248 File Offset: 0x0004C448
	// (set) Token: 0x06001208 RID: 4616 RVA: 0x0004E250 File Offset: 0x0004C450
	public UISprite foreground
	{
		get
		{
			return this.mFG;
		}
		set
		{
			if (this.mFG != value)
			{
				this.mFG = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06001209 RID: 4617 RVA: 0x0004E274 File Offset: 0x0004C474
	// (set) Token: 0x0600120A RID: 4618 RVA: 0x0004E27C File Offset: 0x0004C47C
	public UIScrollBar.Direction direction
	{
		get
		{
			return this.mDir;
		}
		set
		{
			if (this.mDir != value)
			{
				this.mDir = value;
				this.mIsDirty = true;
				if (this.mBG != null)
				{
					Transform cachedTransform = this.mBG.cachedTransform;
					Vector3 localScale = cachedTransform.localScale;
					if ((this.mDir == UIScrollBar.Direction.Vertical && localScale.x > localScale.y) || (this.mDir == UIScrollBar.Direction.Horizontal && localScale.x < localScale.y))
					{
						float x = localScale.x;
						localScale.x = localScale.y;
						localScale.y = x;
						cachedTransform.localScale = localScale;
						this.ForceUpdate();
						if (this.mBG.collider != null)
						{
							NGUITools.AddWidgetCollider(this.mBG.gameObject);
						}
						if (this.mFG.collider != null)
						{
							NGUITools.AddWidgetCollider(this.mFG.gameObject);
						}
					}
				}
			}
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x0600120B RID: 4619 RVA: 0x0004E380 File Offset: 0x0004C580
	// (set) Token: 0x0600120C RID: 4620 RVA: 0x0004E388 File Offset: 0x0004C588
	public bool inverted
	{
		get
		{
			return this.mInverted;
		}
		set
		{
			if (this.mInverted != value)
			{
				this.mInverted = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x0600120D RID: 4621 RVA: 0x0004E3A4 File Offset: 0x0004C5A4
	// (set) Token: 0x0600120E RID: 4622 RVA: 0x0004E3AC File Offset: 0x0004C5AC
	public float scrollValue
	{
		get
		{
			return this.mScroll;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mScroll != num)
			{
				this.mScroll = num;
				this.mIsDirty = true;
				if (this.onChange != null)
				{
					this.onChange(this);
				}
			}
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x0600120F RID: 4623 RVA: 0x0004E3F4 File Offset: 0x0004C5F4
	// (set) Token: 0x06001210 RID: 4624 RVA: 0x0004E3FC File Offset: 0x0004C5FC
	public float barSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mSize != num)
			{
				this.mSize = num;
				this.mIsDirty = true;
				if (this.onChange != null)
				{
					this.onChange(this);
				}
			}
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x06001211 RID: 4625 RVA: 0x0004E444 File Offset: 0x0004C644
	// (set) Token: 0x06001212 RID: 4626 RVA: 0x0004E490 File Offset: 0x0004C690
	public float alpha
	{
		get
		{
			if (this.mFG != null)
			{
				return this.mFG.alpha;
			}
			if (this.mBG != null)
			{
				return this.mBG.alpha;
			}
			return 0f;
		}
		set
		{
			if (this.mFG != null)
			{
				this.mFG.alpha = value;
				NGUITools.SetActiveSelf(this.mFG.gameObject, this.mFG.alpha > 0.001f);
			}
			if (this.mBG != null)
			{
				this.mBG.alpha = value;
				NGUITools.SetActiveSelf(this.mBG.gameObject, this.mBG.alpha > 0.001f);
			}
		}
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x0004E51C File Offset: 0x0004C71C
	private void CenterOnPos(Vector2 localPos)
	{
		if (this.mBG == null || this.mFG == null)
		{
			return;
		}
		Bounds bounds = NGUIMath.CalculateRelativeInnerBounds(this.cachedTransform, this.mBG);
		Bounds bounds2 = NGUIMath.CalculateRelativeInnerBounds(this.cachedTransform, this.mFG);
		if (this.mDir == UIScrollBar.Direction.Horizontal)
		{
			float num = bounds.size.x - bounds2.size.x;
			float num2 = num * 0.5f;
			float num3 = bounds.center.x - num2;
			float num4 = ((num <= 0f) ? 0f : ((localPos.x - num3) / num));
			this.scrollValue = ((!this.mInverted) ? num4 : (1f - num4));
		}
		else
		{
			float num5 = bounds.size.y - bounds2.size.y;
			float num6 = num5 * 0.5f;
			float num7 = bounds.center.y - num6;
			float num8 = ((num5 <= 0f) ? 0f : (1f - (localPos.y - num7) / num5));
			this.scrollValue = ((!this.mInverted) ? num8 : (1f - num8));
		}
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0004E690 File Offset: 0x0004C890
	private void Reposition(Vector2 screenPos)
	{
		Transform cachedTransform = this.cachedTransform;
		Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
		Ray ray = this.cachedCamera.ScreenPointToRay(screenPos);
		float num;
		if (!plane.Raycast(ray, out num))
		{
			return;
		}
		this.CenterOnPos(cachedTransform.InverseTransformPoint(ray.GetPoint(num)));
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x0004E6FC File Offset: 0x0004C8FC
	private void OnPressBackground(GameObject go, bool isPressed)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(UICamera.lastTouchPosition);
		if (!isPressed && this.onDragFinished != null)
		{
			this.onDragFinished();
		}
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x0004E73C File Offset: 0x0004C93C
	private void OnDragBackground(GameObject go, Vector2 delta)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(UICamera.lastTouchPosition);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x0004E754 File Offset: 0x0004C954
	private void OnPressForeground(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.mCam = UICamera.currentCamera;
			Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.mFG.cachedTransform);
			this.mScreenPos = this.mCam.WorldToScreenPoint(bounds.center);
		}
		else if (this.onDragFinished != null)
		{
			this.onDragFinished();
		}
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0004E7BC File Offset: 0x0004C9BC
	private void OnDragForeground(GameObject go, Vector2 delta)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(this.mScreenPos + UICamera.currentTouch.totalDelta);
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
	private void Start()
	{
		if (this.background != null && this.background.collider != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.background.gameObject);
			UIEventListener uieventListener2 = uieventListener;
			uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnPressBackground));
			UIEventListener uieventListener3 = uieventListener;
			uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDragBackground));
		}
		if (this.foreground != null && this.foreground.collider != null)
		{
			UIEventListener uieventListener4 = UIEventListener.Get(this.foreground.gameObject);
			UIEventListener uieventListener5 = uieventListener4;
			uieventListener5.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener5.onPress, new UIEventListener.BoolDelegate(this.OnPressForeground));
			UIEventListener uieventListener6 = uieventListener4;
			uieventListener6.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener6.onDrag, new UIEventListener.VectorDelegate(this.OnDragForeground));
		}
		this.ForceUpdate();
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x0004E8FC File Offset: 0x0004CAFC
	private void Update()
	{
		if (this.mIsDirty)
		{
			this.ForceUpdate();
		}
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x0004E910 File Offset: 0x0004CB10
	public void ForceUpdate()
	{
		this.mIsDirty = false;
		if (this.mBG != null && this.mFG != null)
		{
			this.mSize = Mathf.Clamp01(this.mSize);
			this.mScroll = Mathf.Clamp01(this.mScroll);
			Vector4 border = this.mBG.border;
			Vector4 border2 = this.mFG.border;
			Vector2 vector = new Vector2(Mathf.Max(0f, this.mBG.cachedTransform.localScale.x - border.x - border.z), Mathf.Max(0f, this.mBG.cachedTransform.localScale.y - border.y - border.w));
			float num = ((!this.mInverted) ? this.mScroll : (1f - this.mScroll));
			if (this.mDir == UIScrollBar.Direction.Horizontal)
			{
				Vector2 vector2 = new Vector2(vector.x * this.mSize, vector.y);
				this.mFG.pivot = UIWidget.Pivot.Left;
				this.mBG.pivot = UIWidget.Pivot.Left;
				this.mBG.cachedTransform.localPosition = Vector3.zero;
				this.mFG.cachedTransform.localPosition = new Vector3(border.x - border2.x + (vector.x - vector2.x) * num, 0f, 0f);
				this.mFG.cachedTransform.localScale = new Vector3(vector2.x + border2.x + border2.z, vector2.y + border2.y + border2.w, 1f);
				if (num < 0.999f && num > 0.001f)
				{
					this.mFG.MakePixelPerfect();
				}
			}
			else
			{
				Vector2 vector3 = new Vector2(vector.x, vector.y * this.mSize);
				this.mFG.pivot = UIWidget.Pivot.Top;
				this.mBG.pivot = UIWidget.Pivot.Top;
				this.mBG.cachedTransform.localPosition = Vector3.zero;
				this.mFG.cachedTransform.localPosition = new Vector3(0f, -border.y + border2.y - (vector.y - vector3.y) * num, 0f);
				this.mFG.cachedTransform.localScale = new Vector3(vector3.x + border2.x + border2.z, vector3.y + border2.y + border2.w, 1f);
				if (num < 0.999f && num > 0.001f)
				{
					this.mFG.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x04000A74 RID: 2676
	[SerializeField]
	[HideInInspector]
	private UISprite mBG;

	// Token: 0x04000A75 RID: 2677
	[HideInInspector]
	[SerializeField]
	private UISprite mFG;

	// Token: 0x04000A76 RID: 2678
	[SerializeField]
	[HideInInspector]
	private UIScrollBar.Direction mDir;

	// Token: 0x04000A77 RID: 2679
	[HideInInspector]
	[SerializeField]
	private bool mInverted;

	// Token: 0x04000A78 RID: 2680
	[HideInInspector]
	[SerializeField]
	private float mScroll;

	// Token: 0x04000A79 RID: 2681
	[SerializeField]
	[HideInInspector]
	private float mSize = 1f;

	// Token: 0x04000A7A RID: 2682
	private Transform mTrans;

	// Token: 0x04000A7B RID: 2683
	private bool mIsDirty;

	// Token: 0x04000A7C RID: 2684
	private Camera mCam;

	// Token: 0x04000A7D RID: 2685
	private Vector2 mScreenPos = Vector2.zero;

	// Token: 0x04000A7E RID: 2686
	public UIScrollBar.OnScrollBarChange onChange;

	// Token: 0x04000A7F RID: 2687
	public UIScrollBar.OnDragFinished onDragFinished;

	// Token: 0x02000263 RID: 611
	public enum Direction
	{
		// Token: 0x04000A81 RID: 2689
		Horizontal,
		// Token: 0x04000A82 RID: 2690
		Vertical
	}

	// Token: 0x0200033C RID: 828
	// (Invoke) Token: 0x06001806 RID: 6150
	public delegate void OnScrollBarChange(UIScrollBar sb);

	// Token: 0x0200033D RID: 829
	// (Invoke) Token: 0x0600180A RID: 6154
	public delegate void OnDragFinished();
}
