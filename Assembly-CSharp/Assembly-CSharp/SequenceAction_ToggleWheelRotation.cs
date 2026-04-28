using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000120 RID: 288
[MenuItem(Path = "Actions/Toggle Wheel Rotation")]
public class SequenceAction_ToggleWheelRotation : EB.Sequence.Runtime.Action
{
	// Token: 0x060006BB RID: 1723 RVA: 0x00028E10 File Offset: 0x00027010
	[Entry]
	public void DisableFrontWheelRotation()
	{
		this.ToggleWheelRotation(false);
		this.Out.Invoke();
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x00028E24 File Offset: 0x00027024
	[Entry]
	public void EnableFrontWheelRotation()
	{
		this.ToggleWheelRotation(true);
		this.Out.Invoke();
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x00028E38 File Offset: 0x00027038
	private void ToggleWheelRotation(bool enable)
	{
		if (this._carEngine == null)
		{
			GameObject gameObject = (GameObject)this.CarGameObject.Value;
			if (gameObject != null)
			{
				this._carEngine = gameObject.GetComponent<CarEngine>();
			}
		}
		if (this._carEngine == null)
		{
			return;
		}
		this._carEngine.ToggleFrontWheelRotation(enable);
	}

	// Token: 0x0400064E RID: 1614
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400064F RID: 1615
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x04000650 RID: 1616
	private CarEngine _carEngine;
}
