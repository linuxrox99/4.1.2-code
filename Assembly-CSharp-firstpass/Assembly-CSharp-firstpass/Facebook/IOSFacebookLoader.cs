using System;

namespace Facebook
{
	// Token: 0x020001D9 RID: 473
	public class IOSFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0003CA6C File Offset: 0x0003AC6C
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<IOSFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
