using System;
using UnityEngine;

// Token: 0x0200023F RID: 575
[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	// Token: 0x0600113F RID: 4415 RVA: 0x00048910 File Offset: 0x00046B10
	private void OnClick()
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, this.state);
		}
	}

	// Token: 0x04000977 RID: 2423
	public GameObject target;

	// Token: 0x04000978 RID: 2424
	public bool state = true;
}
