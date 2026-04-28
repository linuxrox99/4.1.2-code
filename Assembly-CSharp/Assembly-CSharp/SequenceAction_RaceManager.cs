using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EC RID: 236
[MenuItem(Path = "Actions/Race Manager")]
public class SequenceAction_RaceManager : EB.Sequence.Runtime.Action
{
	// Token: 0x06000622 RID: 1570 RVA: 0x00026158 File Offset: 0x00024358
	[Entry]
	public void StartRace()
	{
		RaceManager.Instance.StartRace();
		this.Activate();
		this.OnRaceStarted.Invoke();
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00026178 File Offset: 0x00024378
	[Entry]
	public void PlayerEndRace()
	{
		RaceManager.Instance.EndRace((GameObject)this._PlayerCar.Value);
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x00026194 File Offset: 0x00024394
	[Entry]
	public void AiEndRace()
	{
		RaceManager.Instance.EndRace((GameObject)this._AiCar.Value);
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x000261B0 File Offset: 0x000243B0
	[Entry]
	public void IncrementTotalGatesPassed()
	{
		RaceManager.Instance.IncrementTotalGatesPassed();
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x000261BC File Offset: 0x000243BC
	[Entry]
	public void ResetRace()
	{
		RaceManager.Instance.ResetRace();
		if (Setup.Instance.RestartRace)
		{
			this.OnRaceRestarted.Invoke();
		}
		else
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			RaceDB.RACE_MODE raceMode = raceDB.raceMode;
			if (raceMode != RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceManager.Instance.AiCarRecipe = null;
			}
			if (raceDB.PlayerCarType != RaceDB.CAR_TYPE.MANAGER)
			{
				RaceManager.Instance.PlayerCarRecipe = null;
			}
			RaceManager.Instance.AiName = string.Empty;
			this.OnRaceReset.Invoke();
		}
		Setup.Instance.Restarted();
	}

	// Token: 0x0400059A RID: 1434
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;

	// Token: 0x0400059B RID: 1435
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x0400059C RID: 1436
	[Trigger]
	public Trigger OnRaceStarted = new Trigger();

	// Token: 0x0400059D RID: 1437
	[Trigger]
	public Trigger OnRaceReset = new Trigger();

	// Token: 0x0400059E RID: 1438
	[Trigger]
	public Trigger OnRaceRestarted = new Trigger();
}
