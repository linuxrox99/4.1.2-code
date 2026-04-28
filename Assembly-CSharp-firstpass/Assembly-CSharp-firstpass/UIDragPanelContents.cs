using System;
using UnityEngine;

// Token: 0x02000253 RID: 595
[AddComponentMenu("NGUI/Interaction/Drag Panel Contents")]
[ExecuteInEditMode]
public class UIDragPanelContents : MonoBehaviour
{
	// Token: 0x060011A4 RID: 4516 RVA: 0x0004ACE8 File Offset: 0x00048EE8
	private void Awake()
	{
		if (this.panel != null)
		{
			if (this.draggablePanel == null)
			{
				this.draggablePanel = this.panel.GetComponent<UIDraggablePanel>();
				if (this.draggablePanel == null)
				{
					this.draggablePanel = this.panel.gameObject.AddComponent<UIDraggablePanel>();
				}
			}
			this.panel = null;
		}
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x0004AD58 File Offset: 0x00048F58
	private void Start()
	{
		if (this.draggablePanel == null)
		{
			this.draggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		}
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x0004AD88 File Offset: 0x00048F88
	private void OnPress(bool pressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Press(pressed);
		}
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x0004ADD0 File Offset: 0x00048FD0
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Drag(delta);
		}
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x0004AE18 File Offset: 0x00049018
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x040009F6 RID: 2550
	public UIDraggablePanel draggablePanel;

	// Token: 0x040009F7 RID: 2551
	[HideInInspector]
	[SerializeField]
	private UIPanel panel;
}
