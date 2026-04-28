using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D4 RID: 212
[MenuItem(Path = "Actions/Load Main Scene")]
public class SequenceAction_LoadMainScene : EB.Sequence.Runtime.Action
{
	// Token: 0x060005E6 RID: 1510 RVA: 0x00024B0C File Offset: 0x00022D0C
	[Entry]
	public void LoadMainScene()
	{
		Setup.Instance.LoadMainScene();
		this.Finished.Invoke();
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00024B24 File Offset: 0x00022D24
	[Entry]
	public void CancelRestartAndLoadMainScene()
	{
		Setup.Instance.CancelRestartAndLoadMainScene();
		this.Finished.Invoke();
	}

	// Token: 0x04000563 RID: 1379
	[Trigger]
	public Trigger Finished = new Trigger();
}
