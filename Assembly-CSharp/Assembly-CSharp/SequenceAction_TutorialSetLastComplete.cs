using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200012B RID: 299
[MenuItem(Path = "Actions/Tutorial Set Last Complete")]
public class SequenceAction_TutorialSetLastComplete : EB.Sequence.Runtime.Action
{
	// Token: 0x060006E1 RID: 1761 RVA: 0x00029E20 File Offset: 0x00028020
	[Entry]
	public void In()
	{
		this._tutorialId = Mathf.Clamp(this._tutorialId, 0, 17);
		Profile.Instance.LastCompletedTutorialId = this._tutorialId;
		this.Out.Invoke();
	}

	// Token: 0x04000681 RID: 1665
	[Property]
	public int _tutorialId;

	// Token: 0x04000682 RID: 1666
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
