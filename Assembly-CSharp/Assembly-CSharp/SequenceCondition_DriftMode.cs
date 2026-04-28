using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000135 RID: 309
[MenuItem(Path = "Conditions/Drift Mode")]
public class SequenceCondition_DriftMode : Condition
{
	// Token: 0x060006F7 RID: 1783 RVA: 0x0002A2A4 File Offset: 0x000284A4
	public override bool Update()
	{
		if (this._playerController == null)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject != null)
			{
				this._playerController = gameObject.GetComponentInChildren<PlayerController>();
			}
		}
		if (this._playerController != null)
		{
			PlayerController.DRIFT_STATE driftState = this._playerController.DriftState;
			if (driftState != PlayerController.DRIFT_STATE.NONE)
			{
				if (driftState == PlayerController.DRIFT_STATE.DRIFTING)
				{
					this.Drifting.Invoke();
				}
			}
			else
			{
				this.None.Invoke();
			}
		}
		return false;
	}

	// Token: 0x0400069E RID: 1694
	[Trigger]
	public Trigger None = new Trigger();

	// Token: 0x0400069F RID: 1695
	[Trigger]
	public Trigger Drifting = new Trigger();

	// Token: 0x040006A0 RID: 1696
	private PlayerController _playerController;
}
