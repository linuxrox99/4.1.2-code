using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EF RID: 239
[MenuItem(Path = "Actions/Run Intro Popup Sequence")]
public class SequenceAction_RunIntroPopupSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x06000633 RID: 1587 RVA: 0x00026914 File Offset: 0x00024B14
	[Entry]
	public void Run()
	{
		PopupSequenceManager.Instance.OnSequenceEnd = delegate
		{
			this.OnComplete.Invoke();
		};
		PopupSequenceManager.Instance.StartSequence();
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x00026944 File Offset: 0x00024B44
	[Entry]
	public void StopManager()
	{
		PopupSequenceManager.Instance.StopSequence();
	}

	// Token: 0x040005B5 RID: 1461
	[Trigger]
	public Trigger OnComplete = new Trigger();
}
