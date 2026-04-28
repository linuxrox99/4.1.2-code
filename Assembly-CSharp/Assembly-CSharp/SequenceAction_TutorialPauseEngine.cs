using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000124 RID: 292
[MenuItem(Path = "Actions/Tutorial Pause Engine")]
public class SequenceAction_TutorialPauseEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006C9 RID: 1737 RVA: 0x000298F8 File Offset: 0x00027AF8
	[Entry]
	public void EngineOn()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.ToggleEngineOn(true);
		this.EngineIsOn.Invoke();
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x00029944 File Offset: 0x00027B44
	[Entry]
	public void EngineOff()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.ToggleEngineOn(false);
		this.EngineIsOff.Invoke();
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x00029990 File Offset: 0x00027B90
	private void Initialize()
	{
		if (this.CarGameObject.Value == null)
		{
			return;
		}
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x0400066C RID: 1644
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400066D RID: 1645
	private CarEngine _carEngine;

	// Token: 0x0400066E RID: 1646
	[Trigger(EditorName = "Engine Off")]
	public Trigger EngineIsOff = new Trigger();

	// Token: 0x0400066F RID: 1647
	[Trigger(EditorName = "Engine On")]
	public Trigger EngineIsOn = new Trigger();
}
