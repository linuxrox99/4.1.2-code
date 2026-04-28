using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B8 RID: 184
[MenuItem(Path = "Actions/Set Engine Volume")]
public class SequenceAction_SetEngineVolume : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000565 RID: 1381 RVA: 0x00022380 File Offset: 0x00020580
	[Entry]
	public void DIE()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.GeneralModulateEngineVolume = this._volumeFactor;
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x000223BC File Offset: 0x000205BC
	private void Initialize()
	{
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x040004FD RID: 1277
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x040004FE RID: 1278
	[Property]
	public float _volumeFactor = 1f;

	// Token: 0x040004FF RID: 1279
	private CarEngine _carEngine;
}
