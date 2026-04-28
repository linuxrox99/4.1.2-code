using System;

// Token: 0x020001EA RID: 490
public class ShowLevelUp : PopupShowConditions
{
	// Token: 0x06000C0C RID: 3084 RVA: 0x00048558 File Offset: 0x00046758
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		if (Profile.Instance.NumOfLevelUpPopups <= 0)
		{
			base.SkipThisPopup = true;
			return false;
		}
		return true;
	}
}
