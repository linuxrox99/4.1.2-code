using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000BD RID: 189
[MenuItem(Path = "Actions/Force Car Smoke")]
public class SequenceAction_ForceCarSmoke : EB.Sequence.Runtime.Action
{
	// Token: 0x06000571 RID: 1393 RVA: 0x000225AC File Offset: 0x000207AC
	[Entry]
	public void SmokeOn()
	{
		this.ToggleSmoke(true);
		this.Out.Invoke();
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x000225C0 File Offset: 0x000207C0
	[Entry]
	public void SmokeOff()
	{
		this.ToggleSmoke(false);
		this.Out.Invoke();
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x000225D4 File Offset: 0x000207D4
	private void ToggleSmoke(bool enable)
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
		this._carController.ForceSmokeOn = enable;
	}

	// Token: 0x04000509 RID: 1289
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400050A RID: 1290
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x0400050B RID: 1291
	private CarController _carController;
}
