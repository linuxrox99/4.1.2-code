using System;

namespace EB.Sparx
{
	// Token: 0x02000170 RID: 368
	public class LoginConfig
	{
		// Token: 0x04000662 RID: 1634
		public LoginListener Listener;

		// Token: 0x04000663 RID: 1635
		public bool RequireName;

		// Token: 0x04000664 RID: 1636
		public Type LoginManagerType = typeof(LoginManagerKabam);
	}
}
