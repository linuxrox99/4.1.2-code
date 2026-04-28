using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011A RID: 282
[MenuItem(Path = "Actions/Toggle Screen")]
public class SequenceAction_ToggleScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006A8 RID: 1704 RVA: 0x000288E4 File Offset: 0x00026AE4
	[Entry]
	public void Open()
	{
		ScreenManager.Instance.OpenScreen(this.UIScreenName, this.ShowPreviousScreen);
		this.Out.Invoke();
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x00028914 File Offset: 0x00026B14
	[Entry]
	public void Close()
	{
		Debug.Log("Closing: " + this.UIScreenName + ", in : " + this.ToString(), new object[0]);
		ScreenManager.Instance.CloseScreen(this.UIScreenName);
		this.Out.Invoke();
	}

	// Token: 0x04000634 RID: 1588
	[Property]
	public string UIScreenName;

	// Token: 0x04000635 RID: 1589
	[Property]
	public bool ShowPreviousScreen;

	// Token: 0x04000636 RID: 1590
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
