using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C7 RID: 199
[MenuItem(Path = "Actions/Tutorial Get Shift Delay")]
public class SequenceAction_GetShiftDelay : EB.Sequence.Runtime.Action
{
	// Token: 0x0600058B RID: 1419 RVA: 0x00022C44 File Offset: 0x00020E44
	[Entry]
	public void In()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._carGear = gameObject.GetComponentInChildren<CarGear>();
		}
		if (this._carGear != null)
		{
			this._delay.Value = this._carGear.FlywheelShiftDelay;
		}
		this.Out.Invoke();
	}

	// Token: 0x0400052A RID: 1322
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _delay = new Variable();

	// Token: 0x0400052B RID: 1323
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x0400052C RID: 1324
	private CarGear _carGear;
}
