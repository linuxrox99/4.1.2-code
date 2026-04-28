using System;
using UnityEngine;

// Token: 0x0200022F RID: 559
[AddComponentMenu("NGUI/Examples/Drag & Drop Surface")]
public class DragDropSurface : MonoBehaviour
{
	// Token: 0x06001109 RID: 4361 RVA: 0x00047638 File Offset: 0x00045838
	private void OnDrop(GameObject go)
	{
		DragDropItem component = go.GetComponent<DragDropItem>();
		if (component != null)
		{
			GameObject gameObject = NGUITools.AddChild(base.gameObject, component.prefab);
			Transform transform = gameObject.transform;
			transform.position = UICamera.lastHit.point;
			if (this.rotatePlacedObject)
			{
				transform.rotation = Quaternion.LookRotation(UICamera.lastHit.normal) * Quaternion.Euler(90f, 0f, 0f);
			}
			global::UnityEngine.Object.Destroy(go);
		}
	}

	// Token: 0x0400093F RID: 2367
	public bool rotatePlacedObject;
}
