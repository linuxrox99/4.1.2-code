using System;
using UnityEngine;

// Token: 0x020002B0 RID: 688
[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	// Token: 0x0600149E RID: 5278 RVA: 0x00060F90 File Offset: 0x0005F190
	private void Awake()
	{
		this.mAnim = base.animation;
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x00060FA0 File Offset: 0x0005F1A0
	private void Start()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x00060FE8 File Offset: 0x0005F1E8
	private void Update()
	{
		if (this.mAnim != null && this.mAnim.isPlaying)
		{
			return;
		}
		if (this.style != UIStretch.Style.None)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			Rect rect = default(Rect);
			if (this.panelContainer != null)
			{
				if (this.panelContainer.clipping == UIDrawCall.Clipping.None)
				{
					rect.xMin = (float)(-(float)Screen.width) * 0.5f;
					rect.yMin = (float)(-(float)Screen.height) * 0.5f;
					rect.xMax = -rect.xMin;
					rect.yMax = -rect.yMin;
				}
				else
				{
					Vector4 clipRange = this.panelContainer.clipRange;
					rect.x = clipRange.x - clipRange.z * 0.5f;
					rect.y = clipRange.y - clipRange.w * 0.5f;
					rect.width = clipRange.z;
					rect.height = clipRange.w;
				}
			}
			else if (this.widgetContainer != null)
			{
				Transform cachedTransform = this.widgetContainer.cachedTransform;
				Vector3 localScale = cachedTransform.localScale;
				Vector3 localPosition = cachedTransform.localPosition;
				Vector3 vector = this.widgetContainer.relativeSize;
				Vector3 vector2 = this.widgetContainer.pivotOffset;
				vector2.y -= 1f;
				vector2.x *= this.widgetContainer.relativeSize.x * localScale.x;
				vector2.y *= this.widgetContainer.relativeSize.y * localScale.y;
				rect.x = localPosition.x + vector2.x;
				rect.y = localPosition.y + vector2.y;
				rect.width = vector.x * localScale.x;
				rect.height = vector.y * localScale.y;
			}
			else
			{
				if (!(this.uiCamera != null))
				{
					return;
				}
				rect = this.uiCamera.pixelRect;
			}
			float num = rect.width;
			float num2 = rect.height;
			float num3 = ((!(this.mRoot != null)) ? 1f : this.mRoot.pixelSizeAdjustment);
			if (num3 != 1f && num2 > 1f)
			{
				float num4 = (float)this.mRoot.activeHeight / num2;
				num *= num4;
				num2 *= num4;
			}
			Vector3 localScale2 = this.mTrans.localScale;
			if (this.style == UIStretch.Style.BasedOnHeight)
			{
				localScale2.x = this.relativeSize.x * num2;
				localScale2.y = this.relativeSize.y * num2;
			}
			else
			{
				if (this.style == UIStretch.Style.Both || this.style == UIStretch.Style.Horizontal)
				{
					localScale2.x = this.relativeSize.x * num;
				}
				if (this.style == UIStretch.Style.Both || this.style == UIStretch.Style.Vertical)
				{
					localScale2.y = this.relativeSize.y * num2;
				}
			}
			if (this.mTrans.localScale != localScale2)
			{
				this.mTrans.localScale = localScale2;
			}
		}
	}

	// Token: 0x04000CB8 RID: 3256
	public Camera uiCamera;

	// Token: 0x04000CB9 RID: 3257
	public UIWidget widgetContainer;

	// Token: 0x04000CBA RID: 3258
	public UIPanel panelContainer;

	// Token: 0x04000CBB RID: 3259
	public UIStretch.Style style;

	// Token: 0x04000CBC RID: 3260
	public Vector2 relativeSize = Vector2.one;

	// Token: 0x04000CBD RID: 3261
	private Transform mTrans;

	// Token: 0x04000CBE RID: 3262
	private UIRoot mRoot;

	// Token: 0x04000CBF RID: 3263
	private Animation mAnim;

	// Token: 0x020002B1 RID: 689
	public enum Style
	{
		// Token: 0x04000CC1 RID: 3265
		None,
		// Token: 0x04000CC2 RID: 3266
		Horizontal,
		// Token: 0x04000CC3 RID: 3267
		Vertical,
		// Token: 0x04000CC4 RID: 3268
		Both,
		// Token: 0x04000CC5 RID: 3269
		BasedOnHeight
	}
}
