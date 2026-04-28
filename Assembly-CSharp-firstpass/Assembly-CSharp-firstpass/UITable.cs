using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000268 RID: 616
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : MonoBehaviour
{
	// Token: 0x06001231 RID: 4657 RVA: 0x0004F524 File Offset: 0x0004D724
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06001232 RID: 4658 RVA: 0x0004F538 File Offset: 0x0004D738
	public List<Transform> children
	{
		get
		{
			if (this.mChildren.Count == 0)
			{
				Transform transform = base.transform;
				this.mChildren.Clear();
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (child && child.gameObject && (!this.hideInactive || NGUITools.GetActive(child.gameObject)))
					{
						this.mChildren.Add(child);
					}
				}
				if (this.sorted)
				{
					this.mChildren.Sort(new Comparison<Transform>(UITable.SortByName));
				}
			}
			return this.mChildren;
		}
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x0004F5F0 File Offset: 0x0004D7F0
	private void RepositionVariableSize(List<Transform> children)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = ((this.columns <= 0) ? 1 : (children.Count / this.columns + 1));
		int num4 = ((this.columns <= 0) ? children.Count : this.columns);
		Bounds[,] array = new Bounds[num3, num4];
		Bounds[] array2 = new Bounds[num4];
		Bounds[] array3 = new Bounds[num3];
		int num5 = 0;
		int num6 = 0;
		int i = 0;
		int count = children.Count;
		while (i < count)
		{
			Transform transform = children[i];
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform);
			Vector3 localScale = transform.localScale;
			bounds.min = Vector3.Scale(bounds.min, localScale);
			bounds.max = Vector3.Scale(bounds.max, localScale);
			array[num6, num5] = bounds;
			array2[num5].Encapsulate(bounds);
			array3[num6].Encapsulate(bounds);
			if (++num5 >= this.columns && this.columns > 0)
			{
				num5 = 0;
				num6++;
			}
			i++;
		}
		num5 = 0;
		num6 = 0;
		int j = 0;
		int count2 = children.Count;
		while (j < count2)
		{
			Transform transform2 = children[j];
			Bounds bounds2 = array[num6, num5];
			Bounds bounds3 = array2[num5];
			Bounds bounds4 = array3[num6];
			Vector3 localPosition = transform2.localPosition;
			localPosition.x = num + bounds2.extents.x - bounds2.center.x;
			localPosition.x += bounds2.min.x - bounds3.min.x + this.padding.x;
			if (this.direction == UITable.Direction.Down)
			{
				localPosition.y = -num2 - bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - this.padding.y;
			}
			else
			{
				localPosition.y = num2 + bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - this.padding.y;
			}
			num += bounds3.max.x - bounds3.min.x + this.padding.x * 2f;
			transform2.localPosition = localPosition;
			if (++num5 >= this.columns && this.columns > 0)
			{
				num5 = 0;
				num6++;
				num = 0f;
				num2 += bounds4.size.y + this.padding.y * 2f;
			}
			j++;
		}
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x0004F9A8 File Offset: 0x0004DBA8
	public void Reposition()
	{
		if (this.mStarted)
		{
			Transform transform = base.transform;
			this.mChildren.Clear();
			List<Transform> children = this.children;
			if (children.Count > 0)
			{
				this.RepositionVariableSize(children);
			}
			if (this.mDrag != null)
			{
				this.mDrag.UpdateScrollbars(true);
				this.mDrag.RestrictWithinBounds(true);
			}
			else if (this.mPanel != null)
			{
				this.mPanel.ConstrainTargetToBounds(transform, true);
			}
			if (this.onReposition != null)
			{
				this.onReposition();
			}
		}
		else
		{
			this.repositionNow = true;
		}
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x0004FA5C File Offset: 0x0004DC5C
	private void Start()
	{
		this.mStarted = true;
		if (this.keepWithinPanel)
		{
			this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
			this.mDrag = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		}
		this.Reposition();
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0004FAA4 File Offset: 0x0004DCA4
	private void LateUpdate()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x04000A9B RID: 2715
	public int columns;

	// Token: 0x04000A9C RID: 2716
	public UITable.Direction direction;

	// Token: 0x04000A9D RID: 2717
	public Vector2 padding = Vector2.zero;

	// Token: 0x04000A9E RID: 2718
	public bool sorted;

	// Token: 0x04000A9F RID: 2719
	public bool hideInactive = true;

	// Token: 0x04000AA0 RID: 2720
	public bool repositionNow;

	// Token: 0x04000AA1 RID: 2721
	public bool keepWithinPanel;

	// Token: 0x04000AA2 RID: 2722
	public UITable.OnReposition onReposition;

	// Token: 0x04000AA3 RID: 2723
	private UIPanel mPanel;

	// Token: 0x04000AA4 RID: 2724
	private UIDraggablePanel mDrag;

	// Token: 0x04000AA5 RID: 2725
	private bool mStarted;

	// Token: 0x04000AA6 RID: 2726
	private List<Transform> mChildren = new List<Transform>();

	// Token: 0x02000269 RID: 617
	public enum Direction
	{
		// Token: 0x04000AA8 RID: 2728
		Down,
		// Token: 0x04000AA9 RID: 2729
		Up
	}

	// Token: 0x0200033F RID: 831
	// (Invoke) Token: 0x06001812 RID: 6162
	public delegate void OnReposition();
}
