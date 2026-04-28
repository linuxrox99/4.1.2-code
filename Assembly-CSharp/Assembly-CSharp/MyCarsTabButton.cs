using System;
using EB;
using UnityEngine;

// Token: 0x020002CC RID: 716
public class MyCarsTabButton : MonoBehaviour
{
	// Token: 0x06001501 RID: 5377 RVA: 0x0008641C File Offset: 0x0008461C
	private void Awake()
	{
		this._selected = Util.GetObjectExactMatch(base.gameObject, "selected");
		this._unselected = Util.GetObjectExactMatch(base.gameObject, "unselected");
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x00086458 File Offset: 0x00084658
	public void Disable()
	{
		this.Deselect();
		if (base.collider != null)
		{
			base.collider.enabled = false;
		}
		foreach (UIWidget uiwidget in base.GetComponentsInChildren<UIWidget>())
		{
			uiwidget.color = new Color(uiwidget.color.r, uiwidget.color.g, uiwidget.color.b, 0.15f);
		}
		this._enabled = false;
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x000864EC File Offset: 0x000846EC
	public void Enable()
	{
		this.Deselect();
		if (base.collider != null)
		{
			base.collider.enabled = true;
		}
		foreach (UIWidget uiwidget in base.GetComponentsInChildren<UIWidget>())
		{
			uiwidget.color = new Color(uiwidget.color.r, uiwidget.color.g, uiwidget.color.b, 1f);
		}
		this._enabled = true;
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x00086580 File Offset: 0x00084780
	public void Select()
	{
		if (this._enabled)
		{
			NGUITools.SetActive(this._selected, true);
			NGUITools.SetActive(this._unselected, false);
		}
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x000865A8 File Offset: 0x000847A8
	public void Deselect()
	{
		if (this._enabled)
		{
			NGUITools.SetActive(this._selected, false);
			NGUITools.SetActive(this._unselected, true);
		}
	}

	// Token: 0x04001507 RID: 5383
	private GameObject _selected;

	// Token: 0x04001508 RID: 5384
	private GameObject _unselected;

	// Token: 0x04001509 RID: 5385
	private bool _enabled = true;
}
