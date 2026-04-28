using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C3 RID: 195
[MenuItem(Path = "Actions/Get Player Car Class")]
public class SequenceAction_GetPlayerCarClass : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000583 RID: 1411 RVA: 0x00022A0C File Offset: 0x00020C0C
	[Entry]
	public void In()
	{
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		if (car != null)
		{
			this._class.Value = (float)car.recipe.CarClass;
			this.Out.Invoke();
		}
		else
		{
			Debug.LogWarning("Car record not found! This can happen if we were disconnected - do nothing until we log back in again", new object[0]);
		}
	}

	// Token: 0x0400051D RID: 1309
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _class = new Variable();

	// Token: 0x0400051E RID: 1310
	[Trigger]
	public Trigger Out = new Trigger();
}
