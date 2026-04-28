using System;
using EB.Sparx;

// Token: 0x02000235 RID: 565
public class AppiraterListener : EB.Sparx.AppiraterListener
{
	// Token: 0x06000ECC RID: 3788 RVA: 0x00057D94 File Offset: 0x00055F94
	public void OnDisplay()
	{
		Telemetry.Event("rate_display", 1, null);
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x00057DA4 File Offset: 0x00055FA4
	public void OnRated()
	{
		Telemetry.Event("rate_rated", 1, null);
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x00057DB4 File Offset: 0x00055FB4
	public void OnDeclined()
	{
		Telemetry.Event("rate_declined", 1, null);
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x00057DC4 File Offset: 0x00055FC4
	public void OnRemind()
	{
		Telemetry.Event("rate_remind", 1, null);
	}
}
