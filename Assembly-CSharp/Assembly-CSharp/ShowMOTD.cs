using System;
using EB.Sparx;

// Token: 0x020001E6 RID: 486
public class ShowMOTD : PopupShowConditions
{
	// Token: 0x06000C04 RID: 3076 RVA: 0x00048424 File Offset: 0x00046624
	public override bool CheckShowConditions()
	{
		return base.CheckShowConditions() && Hub.Instance.MOTDManager.Templates.Count > 0;
	}
}
