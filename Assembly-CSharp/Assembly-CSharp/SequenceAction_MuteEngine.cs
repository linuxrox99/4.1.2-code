using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DB RID: 219
[MenuItem(Path = "Actions/Mute Engine")]
public class SequenceAction_MuteEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005F8 RID: 1528 RVA: 0x00024D14 File Offset: 0x00022F14
	[Entry]
	public void DIE()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.ToggleEngineSoundOn(false);
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x00024D58 File Offset: 0x00022F58
	private void Initialize()
	{
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x0400056E RID: 1390
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400056F RID: 1391
	private CarEngine _carEngine;
}
