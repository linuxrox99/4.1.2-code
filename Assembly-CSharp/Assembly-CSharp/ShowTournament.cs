using System;

// Token: 0x020001E8 RID: 488
public class ShowTournament : PopupShowConditions
{
	// Token: 0x06000C08 RID: 3080 RVA: 0x000484EC File Offset: 0x000466EC
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		base.SkipThisPopup = true;
		return false;
	}
}
