using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000127 RID: 295
[MenuItem(Path = "Actions/Tutorial Player Hit Warning RPM")]
public class SequenceAction_TutorialPlayerHitWarningRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060006D5 RID: 1749 RVA: 0x00029BA4 File Offset: 0x00027DA4
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x00029BB4 File Offset: 0x00027DB4
	public override bool Update()
	{
		if (this.GearToCheckFor != 0 && this._carEngine.Gear != this.GearToCheckFor - 1)
		{
			return true;
		}
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.775f)
		{
			this.WarningRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x00029C18 File Offset: 0x00027E18
	private void Initialize()
	{
		if (this._carEngine != null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._carEngine = gameObject.GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x04000675 RID: 1653
	[Property]
	public int GearToCheckFor;

	// Token: 0x04000676 RID: 1654
	[Trigger(EditorName = "Warning RPM Hit")]
	public Trigger WarningRPMHit = new Trigger();

	// Token: 0x04000677 RID: 1655
	private CarEngine _carEngine;
}
