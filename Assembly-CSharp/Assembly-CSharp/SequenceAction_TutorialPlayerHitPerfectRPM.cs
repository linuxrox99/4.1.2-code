using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000125 RID: 293
[MenuItem(Path = "Actions/Tutorial Player Hit Perfectd RPM")]
public class SequenceAction_TutorialPlayerHitPerfectRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060006CD RID: 1741 RVA: 0x000299F0 File Offset: 0x00027BF0
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x00029A00 File Offset: 0x00027C00
	public override bool Update()
	{
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.9f && this._carEngine.RPM < this._carEngine.PerfectShiftRPM * 1.15f)
		{
			this.PerfectRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x00029A60 File Offset: 0x00027C60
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

	// Token: 0x04000670 RID: 1648
	private CarEngine _carEngine;

	// Token: 0x04000671 RID: 1649
	[Trigger(EditorName = "Perfect RPM Hit")]
	public Trigger PerfectRPMHit = new Trigger();
}
