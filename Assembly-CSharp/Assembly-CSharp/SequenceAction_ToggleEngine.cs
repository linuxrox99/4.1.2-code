using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000110 RID: 272
[MenuItem(Path = "Actions/Toggle Car Engine")]
public class SequenceAction_ToggleEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000689 RID: 1673 RVA: 0x0002818C File Offset: 0x0002638C
	[Entry]
	public void TurnEngineOn()
	{
		this.ToggleEngine((GameObject)this._AiCar.Value, true);
		this.ToggleEngine((GameObject)this._PlayerCar.Value, true);
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x000281C8 File Offset: 0x000263C8
	[Entry]
	public void TurnEngineOff()
	{
		global::EB.Debug.Log("TURNING ENGINE OFF", new object[0]);
		this.ToggleEngine((GameObject)this._AiCar.Value, false);
		this.ToggleEngine((GameObject)this._PlayerCar.Value, false);
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x00028214 File Offset: 0x00026414
	private void ToggleEngine(GameObject carObj, bool turnEngineOn)
	{
		if (carObj == null)
		{
			return;
		}
		CarEngine component = carObj.GetComponent<CarEngine>();
		if (component != null)
		{
			component.ToggleEngineOn(turnEngineOn);
		}
	}

	// Token: 0x0400061C RID: 1564
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x0400061D RID: 1565
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;
}
