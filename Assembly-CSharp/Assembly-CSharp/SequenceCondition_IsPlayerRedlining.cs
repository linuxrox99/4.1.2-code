using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000143 RID: 323
[MenuItem(Path = "Conditions/Is Player Redlining")]
public class SequenceCondition_IsPlayerRedlining : Condition
{
	// Token: 0x06000717 RID: 1815 RVA: 0x0002AD40 File Offset: 0x00028F40
	[Entry]
	public void Start()
	{
		this._doCheck = true;
		this.Activate();
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0002AD50 File Offset: 0x00028F50
	[Entry]
	public void End()
	{
		this._doCheck = false;
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0002AD5C File Offset: 0x00028F5C
	public override bool Update()
	{
		if (this._playerEngine == null)
		{
			return false;
		}
		if (this.PlayerStartedRace() && this._playerEngine.RPM > this._playerEngine.PerfectShiftRPM && this._playerEngine.Gear < this._playerEngine.CarGear.GetTotalGears())
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return this._doCheck;
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0002ADE4 File Offset: 0x00028FE4
	public override bool Activate()
	{
		this._playerEngine = null;
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerEngine = gameObject.GetComponentInChildren<CarEngine>();
		}
		if (this._playerEngine == null)
		{
			global::EB.Debug.LogError("IsPlayerRedlining: Cannot find Player Car Engine!", new object[0]);
			return false;
		}
		return base.Activate();
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x0002AE44 File Offset: 0x00029044
	private bool PlayerStartedRace()
	{
		return RaceManager.Instance != null && RaceManager.Instance.LocalPlayerController != null && RaceManager.Instance.LocalPlayerController.RaceState == PlayerController.RACE_STATE.STARTED;
	}

	// Token: 0x040006D3 RID: 1747
	[Trigger(EditorName = "True")]
	public Trigger True = new Trigger();

	// Token: 0x040006D4 RID: 1748
	[Trigger(EditorName = "False")]
	public Trigger False = new Trigger();

	// Token: 0x040006D5 RID: 1749
	private bool _doCheck;

	// Token: 0x040006D6 RID: 1750
	private CarEngine _playerEngine;
}
