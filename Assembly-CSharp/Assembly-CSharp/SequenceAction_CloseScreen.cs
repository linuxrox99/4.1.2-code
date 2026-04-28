using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AF RID: 175
[MenuItem(Path = "Actions/Close Screen")]
public class SequenceAction_CloseScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x0600054C RID: 1356 RVA: 0x00021B10 File Offset: 0x0001FD10
	[Entry]
	public void Apply()
	{
		if (!string.IsNullOrEmpty(this.ScreenName) && ScreenManager.Instance.IsScreenOpen(this.ScreenName))
		{
			ScreenManager.Instance.CloseScreen(this.ScreenName);
		}
	}

	// Token: 0x040004E0 RID: 1248
	[Property]
	public string ScreenName = string.Empty;
}
