using System;
using UnityEngine;

// Token: 0x0200022D RID: 557
[AddComponentMenu("NGUI/Examples/Drag & Drop Item")]
public class DragDropItem : MonoBehaviour
{
	// Token: 0x06001101 RID: 4353 RVA: 0x00047444 File Offset: 0x00045644
	private void UpdateTable()
	{
		UITable uitable = NGUITools.FindInParents<UITable>(base.gameObject);
		if (uitable != null)
		{
			uitable.repositionNow = true;
		}
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x00047470 File Offset: 0x00045670
	private void Drop()
	{
		Collider collider = UICamera.lastHit.collider;
		DragDropContainer dragDropContainer = ((!(collider != null)) ? null : collider.gameObject.GetComponent<DragDropContainer>());
		if (dragDropContainer != null)
		{
			this.mTrans.parent = dragDropContainer.transform;
			Vector3 localPosition = this.mTrans.localPosition;
			localPosition.z = 0f;
			this.mTrans.localPosition = localPosition;
		}
		else
		{
			this.mTrans.parent = this.mParent;
		}
		this.UpdateTable();
		base.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x00047510 File Offset: 0x00045710
	private void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x00047520 File Offset: 0x00045720
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && UICamera.currentTouchID > -2)
		{
			if (!this.mIsDragging)
			{
				this.mIsDragging = true;
				this.mParent = this.mTrans.parent;
				this.mTrans.parent = DragDropRoot.root;
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.z = 0f;
				this.mTrans.localPosition = localPosition;
				this.mTrans.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				this.mTrans.localPosition += delta;
			}
		}
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x000475D0 File Offset: 0x000457D0
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			this.mIsDragging = false;
			Collider collider = base.collider;
			if (collider != null)
			{
				collider.enabled = !isPressed;
			}
			if (!isPressed)
			{
				this.Drop();
			}
		}
	}

	// Token: 0x0400093A RID: 2362
	public GameObject prefab;

	// Token: 0x0400093B RID: 2363
	private Transform mTrans;

	// Token: 0x0400093C RID: 2364
	private bool mIsDragging;

	// Token: 0x0400093D RID: 2365
	private Transform mParent;
}
