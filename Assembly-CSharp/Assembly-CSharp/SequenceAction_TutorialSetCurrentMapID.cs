using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012A RID: 298
[MenuItem(Path = "Actions/Tutorial Set Current Map ID")]
public class SequenceAction_TutorialSetCurrentMapID : EB.Sequence.Runtime.Action
{
	// Token: 0x060006DF RID: 1759 RVA: 0x00029DCC File Offset: 0x00027FCC
	[Entry]
	public void SetMapID()
	{
		if (this._mapID != string.Empty)
		{
			Profile.Instance.CurrentMapId = this._mapID;
		}
		this.Done.Invoke();
	}

	// Token: 0x0400067F RID: 1663
	[Trigger(EditorName = "Done")]
	public Trigger Done = new Trigger();

	// Token: 0x04000680 RID: 1664
	[Property]
	public string _mapID = string.Empty;
}
