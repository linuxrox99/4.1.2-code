using System;

namespace EB.Sparx
{
	// Token: 0x02000153 RID: 339
	public class AppiraterConfig
	{
		// Token: 0x040005E4 RID: 1508
		public string AppId = string.Empty;

		// Token: 0x040005E5 RID: 1509
		public double DaysUntilPrompt = 1.0;

		// Token: 0x040005E6 RID: 1510
		public int UsesUntilPrompt = 10;

		// Token: 0x040005E7 RID: 1511
		public int SignificantEventsUntilPrompt = 3;

		// Token: 0x040005E8 RID: 1512
		public double TimeBeforeReminding = 86400.0;

		// Token: 0x040005E9 RID: 1513
		public bool CanPromptOnLaunched;

		// Token: 0x040005EA RID: 1514
		public bool CanPromptOnUse;

		// Token: 0x040005EB RID: 1515
		public bool CanPromptOnEvent;

		// Token: 0x040005EC RID: 1516
		public string Title = string.Empty;

		// Token: 0x040005ED RID: 1517
		public string Message = string.Empty;

		// Token: 0x040005EE RID: 1518
		public string RateButton = string.Empty;

		// Token: 0x040005EF RID: 1519
		public string CancelButton = string.Empty;

		// Token: 0x040005F0 RID: 1520
		public string RemindButton = string.Empty;

		// Token: 0x040005F1 RID: 1521
		public AppiraterListener Listener;
	}
}
