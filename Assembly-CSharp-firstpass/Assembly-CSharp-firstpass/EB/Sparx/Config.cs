using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200013F RID: 319
	public class Config
	{
		// Token: 0x0400058D RID: 1421
		public string ApiEndpoint = string.Empty;

		// Token: 0x0400058E RID: 1422
		public Key ApiKey;

		// Token: 0x0400058F RID: 1423
		public int ApiKeepAlive = 60;

		// Token: 0x04000590 RID: 1424
		public Language Locale = Language.English;

		// Token: 0x04000591 RID: 1425
		public bool LoadLocalizer = true;

		// Token: 0x04000592 RID: 1426
		public bool BackgroundOnPause = true;

		// Token: 0x04000593 RID: 1427
		public bool UsePush = true;

		// Token: 0x04000594 RID: 1428
		public SaveLoadManagerConfig SaveLoadConfig = new SaveLoadManagerConfig();

		// Token: 0x04000595 RID: 1429
		public PushManagerConfig PushManagerConfig = new PushManagerConfig();

		// Token: 0x04000596 RID: 1430
		public LoginConfig LoginConfig = new LoginConfig();

		// Token: 0x04000597 RID: 1431
		public GameManagerConfig GameManagerConfig = new GameManagerConfig();

		// Token: 0x04000598 RID: 1432
		public InventoryConfig InventoryConfig = new InventoryConfig();

		// Token: 0x04000599 RID: 1433
		public WalletConfig WalletConfig = new WalletConfig();

		// Token: 0x0400059A RID: 1434
		public GameCenterConfig GameCenterConfig = new GameCenterConfig();

		// Token: 0x0400059B RID: 1435
		public FacebookConfig FacebookConfig = new FacebookConfig();

		// Token: 0x0400059C RID: 1436
		public AppiraterConfig AppiraterConfig = new AppiraterConfig();

		// Token: 0x0400059D RID: 1437
		public GachaConfig GachaConfig = new GachaConfig();

		// Token: 0x0400059E RID: 1438
		public MOTDConfig MOTDConfig = new MOTDConfig();

		// Token: 0x0400059F RID: 1439
		public EventsConfig EventsConfig = new EventsConfig();

		// Token: 0x040005A0 RID: 1440
		public PrizesConfig PrizesConfig = new PrizesConfig();

		// Token: 0x040005A1 RID: 1441
		public Type HubType = typeof(SparxHub);

		// Token: 0x040005A2 RID: 1442
		public List<Type> GameComponents = new List<Type>();

		// Token: 0x040005A3 RID: 1443
		public ApplicationPauseListener AppPauseListener;
	}
}
