using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000118 RID: 280
[MenuItem(Path = "Actions/Toggle Popup")]
public class SequenceAction_TogglePopup : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006A1 RID: 1697 RVA: 0x000287C4 File Offset: 0x000269C4
	[Entry]
	public void Open()
	{
		ScreenManager.Instance.OpenPopup(this.UIPopupName, this.EnableBlocker);
		this.Out.Invoke();
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x000287F4 File Offset: 0x000269F4
	[Entry]
	public void Close()
	{
		Debug.Log("Closing: " + this.UIPopupName + ", in : " + this.ToString(), new object[0]);
		ScreenManager.Instance.ClosePopup(this.UIPopupName);
		this.Out.Invoke();
	}

	// Token: 0x0400062E RID: 1582
	[Property]
	public string UIPopupName;

	// Token: 0x0400062F RID: 1583
	[Property]
	public bool EnableBlocker;

	// Token: 0x04000630 RID: 1584
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
