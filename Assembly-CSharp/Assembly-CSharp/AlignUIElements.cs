using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000326 RID: 806
[ExecuteInEditMode]
public class AlignUIElements : MonoBehaviour
{
	// Token: 0x06001921 RID: 6433 RVA: 0x000AD030 File Offset: 0x000AB230
	private void Awake()
	{
		this.Reposition();
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x000AD038 File Offset: 0x000AB238
	private void Update()
	{
		if (!Application.isPlaying)
		{
			this.Reposition();
		}
		else
		{
			bool flag = false;
			foreach (AlignUIElements.AlignedObject alignedObject in this.alignedObjects)
			{
				if (alignedObject.widget != null && alignedObject.widget.HasChanged())
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.Reposition();
			}
		}
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x000AD0E0 File Offset: 0x000AB2E0
	private float GetPixelSize(AlignUIElements.AlignedObject obj, AlignUIElements.Direction dir)
	{
		float num;
		if (obj.widget is UILabel)
		{
			UILabel uilabel = obj.widget as UILabel;
			Vector2 labelTextSize = UIUtils.GetLabelTextSize(uilabel, true);
			num = ((dir != AlignUIElements.Direction.Horizontal) ? labelTextSize.y : labelTextSize.x);
		}
		else
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(obj.container.transform, obj.widget.transform);
			float num2 = ((dir != AlignUIElements.Direction.Horizontal) ? bounds.min.y : bounds.min.x);
			float num3 = ((dir != AlignUIElements.Direction.Horizontal) ? bounds.max.y : bounds.max.x);
			num = Mathf.Abs(num3 - num2);
		}
		return num;
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x000AD1B8 File Offset: 0x000AB3B8
	public void Reposition()
	{
		if (this.alignedObjects == null)
		{
			return;
		}
		float num = 0f;
		foreach (AlignUIElements.AlignedObject alignedObject in this.alignedObjects)
		{
			if (alignedObject != null && alignedObject.widget != null && alignedObject.container != null && alignedObject.container.activeInHierarchy)
			{
				float pixelSize = this.GetPixelSize(alignedObject, this.alignmentDirection);
				num += pixelSize;
				num += ((!alignedObject.overrideOffset) ? this.defaultOffset : alignedObject.customOffset);
			}
		}
		float num2 = 1f;
		switch (this.alignment)
		{
		case AlignUIElements.Alignment.Decreasing:
			num2 = 1f;
			break;
		case AlignUIElements.Alignment.Centered:
			num2 = 0.5f;
			break;
		case AlignUIElements.Alignment.Increasing:
			num2 = 0f;
			break;
		default:
			global::EB.Debug.LogError("Unhandled Alignment!", new object[0]);
			break;
		}
		float num3 = ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (num * num2) : (-num * num2));
		foreach (AlignUIElements.AlignedObject alignedObject2 in this.alignedObjects)
		{
			if (alignedObject2 != null && alignedObject2.widget != null && alignedObject2.container != null && alignedObject2.container.activeInHierarchy)
			{
				Vector3 localPosition = alignedObject2.container.transform.localPosition;
				if (this.alignmentDirection == AlignUIElements.Direction.Horizontal)
				{
					localPosition.x = num3;
				}
				else
				{
					localPosition.y = num3;
				}
				alignedObject2.container.transform.localPosition = localPosition;
				float pixelSize2 = this.GetPixelSize(alignedObject2, this.alignmentDirection);
				num3 += ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (-pixelSize2) : pixelSize2);
				float num4 = ((!alignedObject2.overrideOffset) ? this.defaultOffset : alignedObject2.customOffset);
				num3 += ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (-num4) : num4);
			}
		}
	}

	// Token: 0x040019AF RID: 6575
	public AlignUIElements.Direction alignmentDirection;

	// Token: 0x040019B0 RID: 6576
	public AlignUIElements.Alignment alignment = AlignUIElements.Alignment.Centered;

	// Token: 0x040019B1 RID: 6577
	public List<AlignUIElements.AlignedObject> alignedObjects;

	// Token: 0x040019B2 RID: 6578
	public float defaultOffset;

	// Token: 0x02000327 RID: 807
	public enum Direction
	{
		// Token: 0x040019B4 RID: 6580
		Vertical,
		// Token: 0x040019B5 RID: 6581
		Horizontal
	}

	// Token: 0x02000328 RID: 808
	public enum Alignment
	{
		// Token: 0x040019B7 RID: 6583
		Decreasing,
		// Token: 0x040019B8 RID: 6584
		Centered,
		// Token: 0x040019B9 RID: 6585
		Increasing
	}

	// Token: 0x02000329 RID: 809
	[global::System.Serializable]
	public class AlignedObject
	{
		// Token: 0x040019BA RID: 6586
		public GameObject container;

		// Token: 0x040019BB RID: 6587
		public UIWidget widget;

		// Token: 0x040019BC RID: 6588
		public bool overrideOffset;

		// Token: 0x040019BD RID: 6589
		public float customOffset;
	}
}
