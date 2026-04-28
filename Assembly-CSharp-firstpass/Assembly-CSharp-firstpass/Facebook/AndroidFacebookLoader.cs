using System;

namespace Facebook
{
	// Token: 0x020001C4 RID: 452
	public class AndroidFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0003B384 File Offset: 0x00039584
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<AndroidFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
