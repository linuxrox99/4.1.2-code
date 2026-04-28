using System;

namespace Facebook
{
	// Token: 0x020001C8 RID: 456
	public class EditorFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0003BAD8 File Offset: 0x00039CD8
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<EditorFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
