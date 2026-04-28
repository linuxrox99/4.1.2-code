using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000FA RID: 250
[MenuItem(Path = "Actions/Set Map Race Difficulty")]
public class SequenceAction_SetMapRaceDifficulty : EB.Sequence.Runtime.Action
{
	// Token: 0x0600064D RID: 1613 RVA: 0x00026F90 File Offset: 0x00025190
	[Entry]
	public void Set()
	{
		if (MapUI.Instance != null)
		{
			MapUI.Instance.SetDifficulty(this._difficulty);
		}
		this.Out.Invoke();
	}

	// Token: 0x040005D5 RID: 1493
	[Property]
	public int _difficulty;

	// Token: 0x040005D6 RID: 1494
	[Trigger]
	public Trigger Out = new Trigger();
}
