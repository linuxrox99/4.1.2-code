using System;
using UnityEngine;

// Token: 0x0200024F RID: 591
[AddComponentMenu("NGUI/Interaction/Checkbox Controlled Object")]
public class UICheckboxControlledObject : MonoBehaviour
{
	// Token: 0x06001196 RID: 4502 RVA: 0x0004A4F8 File Offset: 0x000486F8
	private void OnEnable()
	{
		UICheckbox component = base.GetComponent<UICheckbox>();
		if (component != null)
		{
			this.OnActivate(component.isChecked);
		}
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x0004A524 File Offset: 0x00048724
	private void OnActivate(bool isActive)
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, (!this.inverse) ? isActive : (!isActive));
			UIPanel uipanel = NGUITools.FindInParents<UIPanel>(this.target);
			if (uipanel != null)
			{
				uipanel.Refresh();
			}
		}
	}

	// Token: 0x040009E1 RID: 2529
	public GameObject target;

	// Token: 0x040009E2 RID: 2530
	public bool inverse;
}
