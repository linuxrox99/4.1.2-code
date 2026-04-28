using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000128 RID: 296
[MenuItem(Path = "Actions/Tutorial Player Shifts")]
public class SequenceAction_TutorialPlayerShifts : EB.Sequence.Runtime.Action
{
	// Token: 0x060006D9 RID: 1753 RVA: 0x00029C70 File Offset: 0x00027E70
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x00029C80 File Offset: 0x00027E80
	public override bool Update()
	{
		if (this.GearToCheckFor == 0)
		{
			if (this._prevGear != this._carEngine.Gear)
			{
				this._prevGear = this._carEngine.Gear;
				this.GearChanged.Invoke();
			}
		}
		else if (this._carEngine.Gear == this.GearToCheckFor)
		{
			this.GearChanged.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x00029CF4 File Offset: 0x00027EF4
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
			this._prevGear = this._carEngine.Gear;
		}
	}

	// Token: 0x04000678 RID: 1656
	[Property]
	public int GearToCheckFor;

	// Token: 0x04000679 RID: 1657
	[Trigger(EditorName = "Gear Changed")]
	public Trigger GearChanged = new Trigger();

	// Token: 0x0400067A RID: 1658
	private CarEngine _carEngine;

	// Token: 0x0400067B RID: 1659
	private int _prevGear;
}
