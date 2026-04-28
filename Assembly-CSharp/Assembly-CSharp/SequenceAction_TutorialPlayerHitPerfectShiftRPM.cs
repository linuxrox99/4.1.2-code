using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000126 RID: 294
[MenuItem(Path = "Actions/Tutorial Player Hit Perfectd Shift RPM")]
public class SequenceAction_TutorialPlayerHitPerfectShiftRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060006D1 RID: 1745 RVA: 0x00029AB8 File Offset: 0x00027CB8
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x00029AC8 File Offset: 0x00027CC8
	public override bool Update()
	{
		if (this.GearToCheckFor != 0 && this._carEngine.Gear != this.GearToCheckFor - 1)
		{
			return true;
		}
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.975f && this._carEngine.RPM < this._carEngine.PerfectShiftRPM * 1.025f)
		{
			this.PerfectShiftRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x00029B4C File Offset: 0x00027D4C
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

	// Token: 0x04000672 RID: 1650
	[Property]
	public int GearToCheckFor;

	// Token: 0x04000673 RID: 1651
	[Trigger(EditorName = "Perfect RPM Hit")]
	public Trigger PerfectShiftRPMHit = new Trigger();

	// Token: 0x04000674 RID: 1652
	private CarEngine _carEngine;
}
