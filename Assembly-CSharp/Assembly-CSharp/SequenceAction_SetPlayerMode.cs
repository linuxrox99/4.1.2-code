using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FC RID: 252
[MenuItem(Path = "Actions/Set Player Mode")]
public class SequenceAction_SetPlayerMode : EB.Sequence.Runtime.Action
{
	// Token: 0x06000651 RID: 1617 RVA: 0x00027090 File Offset: 0x00025290
	[Entry]
	public void SetShiftMode()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				componentInChildren.CurrentGameMode = PlayerController.GAME_MODE.SHIFTING;
				this.Check1.Invoke();
			}
		}
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x000270DC File Offset: 0x000252DC
	[Entry]
	public void SetDriftMode()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				componentInChildren.CurrentGameMode = PlayerController.GAME_MODE.DRIFTING;
				this.Check1.Invoke();
			}
		}
	}

	// Token: 0x040005DA RID: 1498
	[Trigger(EditorName = "Out")]
	public Trigger Check1 = new Trigger();
}
