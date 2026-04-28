using System;

// Token: 0x020001EB RID: 491
public class ShowControlUI : PopupShowConditions
{
	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00048594 File Offset: 0x00046794
	public virtual EBGamepad.GAMEPAD_TYPE controlType
	{
		get
		{
			return (EBGamepad.GAMEPAD_TYPE)3;
		}
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x00048598 File Offset: 0x00046798
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		bool flag = (EBGamepad.Instance.GamepadType & this.controlType) != EBGamepad.GAMEPAD_TYPE.NONE;
		if (!Profile.Instance.ShowedControlsUI && flag)
		{
			Profile.Instance.ShowedControlsUI = true;
			Profile.Instance.Save();
			return true;
		}
		base.SkipThisPopup = true;
		return false;
	}
}
