using System;
using UnityEngine;

// Token: 0x0200021F RID: 543
[AddComponentMenu("NGUI/Examples/Item Attachment Point")]
public class InvAttachmentPoint : MonoBehaviour
{
	// Token: 0x060010D6 RID: 4310 RVA: 0x00046670 File Offset: 0x00044870
	public GameObject Attach(GameObject prefab)
	{
		if (this.mPrefab != prefab)
		{
			this.mPrefab = prefab;
			if (this.mChild != null)
			{
				global::UnityEngine.Object.Destroy(this.mChild);
			}
			if (this.mPrefab != null)
			{
				Transform transform = base.transform;
				this.mChild = global::UnityEngine.Object.Instantiate(this.mPrefab, transform.position, transform.rotation) as GameObject;
				Transform transform2 = this.mChild.transform;
				transform2.parent = transform;
				transform2.localPosition = Vector3.zero;
				transform2.localRotation = Quaternion.identity;
				transform2.localScale = Vector3.one;
			}
		}
		return this.mChild;
	}

	// Token: 0x040008F1 RID: 2289
	public InvBaseItem.Slot slot;

	// Token: 0x040008F2 RID: 2290
	private GameObject mPrefab;

	// Token: 0x040008F3 RID: 2291
	private GameObject mChild;
}
