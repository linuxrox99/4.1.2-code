using System;
using UnityEngine;

// Token: 0x0200024E RID: 590
[AddComponentMenu("NGUI/Interaction/Checkbox Controlled Component")]
public class UICheckboxControlledComponent : MonoBehaviour
{
	// Token: 0x06001192 RID: 4498 RVA: 0x0004A444 File Offset: 0x00048644
	private void Start()
	{
		UICheckbox component = base.GetComponent<UICheckbox>();
		if (component != null)
		{
			this.mUsingDelegates = true;
			UICheckbox uicheckbox = component;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Combine(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.OnActivateDelegate));
		}
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0004A490 File Offset: 0x00048690
	private void OnActivateDelegate(bool isActive)
	{
		if (base.enabled && this.target != null)
		{
			this.target.enabled = ((!this.inverse) ? isActive : (!isActive));
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x0004A4DC File Offset: 0x000486DC
	private void OnActivate(bool isActive)
	{
		if (!this.mUsingDelegates)
		{
			this.OnActivateDelegate(isActive);
		}
	}

	// Token: 0x040009DE RID: 2526
	public MonoBehaviour target;

	// Token: 0x040009DF RID: 2527
	public bool inverse;

	// Token: 0x040009E0 RID: 2528
	private bool mUsingDelegates;
}
