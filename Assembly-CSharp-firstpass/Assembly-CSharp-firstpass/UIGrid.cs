using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000259 RID: 601
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : MonoBehaviour
{
	// Token: 0x060011D7 RID: 4567 RVA: 0x0004C7DC File Offset: 0x0004A9DC
	private void Start()
	{
		this.mStarted = true;
		this.Reposition();
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x0004C7EC File Offset: 0x0004A9EC
	private void Update()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x0004C808 File Offset: 0x0004AA08
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x0004C81C File Offset: 0x0004AA1C
	public void Reposition()
	{
		if (!this.mStarted)
		{
			this.repositionNow = true;
			return;
		}
		Transform transform = base.transform;
		int num = 0;
		int num2 = 0;
		if (this.sorted)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child && (!this.hideInactive || NGUITools.GetActive(child.gameObject)))
				{
					list.Add(child);
				}
			}
			list.Sort(new Comparison<Transform>(UIGrid.SortByName));
			int j = 0;
			int count = list.Count;
			while (j < count)
			{
				Transform transform2 = list[j];
				if (NGUITools.GetActive(transform2.gameObject) || !this.hideInactive)
				{
					float z = transform2.localPosition.z;
					transform2.localPosition = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
				j++;
			}
		}
		else
		{
			for (int k = 0; k < transform.childCount; k++)
			{
				int num3 = ((!this.reverseOrder) ? k : (transform.childCount - k - 1));
				Transform child2 = transform.GetChild(num3);
				if (NGUITools.GetActive(child2.gameObject) || !this.hideInactive)
				{
					float z2 = child2.localPosition.z;
					child2.localPosition = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z2) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z2));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
			}
		}
		UIDraggablePanel uidraggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		if (uidraggablePanel != null)
		{
			uidraggablePanel.UpdateScrollbars(true);
		}
	}

	// Token: 0x04000A34 RID: 2612
	public UIGrid.Arrangement arrangement;

	// Token: 0x04000A35 RID: 2613
	public int maxPerLine;

	// Token: 0x04000A36 RID: 2614
	public float cellWidth = 200f;

	// Token: 0x04000A37 RID: 2615
	public float cellHeight = 200f;

	// Token: 0x04000A38 RID: 2616
	public bool repositionNow;

	// Token: 0x04000A39 RID: 2617
	public bool sorted;

	// Token: 0x04000A3A RID: 2618
	public bool hideInactive = true;

	// Token: 0x04000A3B RID: 2619
	public bool reverseOrder;

	// Token: 0x04000A3C RID: 2620
	private bool mStarted;

	// Token: 0x0200025A RID: 602
	public enum Arrangement
	{
		// Token: 0x04000A3E RID: 2622
		Horizontal,
		// Token: 0x04000A3F RID: 2623
		Vertical
	}
}
