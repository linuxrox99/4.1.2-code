using System;
using EB;
using UnityEngine;

// Token: 0x02000265 RID: 613
public class BlockingOperationUI : MonoBehaviour
{
	// Token: 0x0600106F RID: 4207 RVA: 0x00061824 File Offset: 0x0005FA24
	public void SetParameters(string title, string description, bool displayFader = true, bool displayInfo = true)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelTitle", title);
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", description);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "fader");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, displayFader);
		}
		if (!displayInfo)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "bg");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelTitle");
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, displayInfo);
			}
			if (objectExactMatch3 != null)
			{
				NGUITools.SetActive(objectExactMatch3, displayInfo);
			}
			if (objectExactMatch4 != null)
			{
				objectExactMatch4.transform.localPosition = new Vector3(objectExactMatch4.transform.localPosition.x, 0f, objectExactMatch4.transform.localPosition.z);
			}
		}
	}
}
