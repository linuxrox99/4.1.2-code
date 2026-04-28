using System;

// Token: 0x020001E9 RID: 489
public class ShowFlashSale : PopupShowConditions
{
	// Token: 0x06000C0A RID: 3082 RVA: 0x00048518 File Offset: 0x00046718
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		if (!FlashSaleManager.Instance.ActiveSale.IsActive)
		{
			base.SkipThisPopup = true;
			return false;
		}
		return true;
	}
}
