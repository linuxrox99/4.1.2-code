using System;

namespace EB.Sparx
{
	// Token: 0x0200014F RID: 335
	public enum LoginScreenFlags
	{
		// Token: 0x040005D7 RID: 1495
		None,
		// Token: 0x040005D8 RID: 1496
		AllowSkip,
		// Token: 0x040005D9 RID: 1497
		NameSelect,
		// Token: 0x040005DA RID: 1498
		AccountMerge = 4,
		// Token: 0x040005DB RID: 1499
		CreateAccount = 8,
		// Token: 0x040005DC RID: 1500
		InvalidCredential = 16,
		// Token: 0x040005DD RID: 1501
		ShowGuestSignin = 32,
		// Token: 0x040005DE RID: 1502
		AllowBackout = 64,
		// Token: 0x040005DF RID: 1503
		TermsOfService = 128
	}
}
