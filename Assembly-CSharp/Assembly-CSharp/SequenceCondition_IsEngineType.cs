using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013D RID: 317
[MenuItem(Path = "Conditions/Is Engine Type")]
public class SequenceCondition_IsEngineType : Condition
{
	// Token: 0x0600070A RID: 1802 RVA: 0x0002A7F0 File Offset: 0x000289F0
	public override bool Update()
	{
		if (RaceManager.Instance.PlayerCarRecipe != null)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceManager.Instance.PlayerCarRecipe.hash);
			if (carMetaData != null)
			{
				if (carMetaData.engineType == 0)
				{
					this.Import.Invoke();
				}
				else if (carMetaData.engineType == 1)
				{
					this.Muscle.Invoke();
				}
			}
			else
			{
				Debug.LogError("MetaData is null in SequenceCondition_IsEngineType", new object[0]);
			}
		}
		else
		{
			Debug.LogError("Canot retrieve PlayerCarRecipe from RaceManager for SequenceCondition_IsEngineType", new object[0]);
		}
		return false;
	}

	// Token: 0x040006BA RID: 1722
	[Trigger]
	public Trigger Import = new Trigger();

	// Token: 0x040006BB RID: 1723
	[Trigger]
	public Trigger Muscle = new Trigger();
}
