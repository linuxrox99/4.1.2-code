using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000BE RID: 190
[MenuItem(Path = "Actions/Force Wheel Blur")]
public class SequenceAction_ForceWheelBlur : EB.Sequence.Runtime.Action
{
	// Token: 0x06000575 RID: 1397 RVA: 0x0002265C File Offset: 0x0002085C
	[Entry]
	public void ForceWheelBlurOn()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.FORCE_ON);
		this.Out.Invoke();
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00022670 File Offset: 0x00020870
	[Entry]
	public void ForceWheelBlurOff()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.FORCE_OFF);
		this.Out.Invoke();
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00022684 File Offset: 0x00020884
	[Entry]
	public void ForceWheelBlurNone()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.NONE);
		this.Out.Invoke();
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00022698 File Offset: 0x00020898
	private void ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE wheelBlurState)
	{
		if (this._carController == null)
		{
			GameObject gameObject = (GameObject)this.CarGameObject.Value;
			if (gameObject != null)
			{
				this._carController = gameObject.GetComponent<CarController>();
			}
		}
		if (this._carController == null)
		{
			return;
		}
		this._carController.WheelBlurState = wheelBlurState;
	}

	// Token: 0x0400050C RID: 1292
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400050D RID: 1293
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x0400050E RID: 1294
	private CarController _carController;
}
