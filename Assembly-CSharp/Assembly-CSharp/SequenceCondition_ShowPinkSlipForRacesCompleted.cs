using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200015E RID: 350
[MenuItem(Path = "Conditions/Show Pink Slip for Races Completed")]
public class SequenceCondition_ShowPinkSlipForRacesCompleted : Condition
{
	// Token: 0x06000753 RID: 1875 RVA: 0x0002C020 File Offset: 0x0002A220
	public override bool Update()
	{
		int num = Profile.Instance.GetPinkSlipRaceCounter();
		string[] array = Tuning.Instance.PinkSlipProbabilityByNumRaces.Split(new char[] { ',' });
		if (num >= array.Length)
		{
			num = array.Length - 1;
		}
		if (num >= 0)
		{
			string text = array[num];
			float num2 = 0f;
			if (float.TryParse(text, out num2))
			{
				float num3 = global::UnityEngine.Random.Range(0f, 1f);
				global::EB.Debug.LogWarning(string.Concat(new object[]
				{
					"numRaces = ",
					num,
					", probabilities = ",
					Tuning.Instance.PinkSlipProbabilityByNumRaces,
					", random = ",
					num3
				}), new object[0]);
				if (num3 < num2)
				{
					this.Show.Invoke();
				}
				else
				{
					this.DontShow.Invoke();
				}
				if (this.onlyTriggerOnce)
				{
					this.AutoCheck = false;
					return false;
				}
				return true;
			}
		}
		global::EB.Debug.LogError(string.Concat(new object[]
		{
			"numRaces = ",
			num,
			", probabilities = ",
			Tuning.Instance.PinkSlipProbabilityByNumRaces
		}), new object[0]);
		this.DontShow.Invoke();
		return false;
	}

	// Token: 0x0400073D RID: 1853
	[Trigger(EditorName = "Show")]
	public Trigger Show = new Trigger();

	// Token: 0x0400073E RID: 1854
	[Trigger(EditorName = "Dont Show")]
	public Trigger DontShow = new Trigger();

	// Token: 0x0400073F RID: 1855
	[Property]
	public bool onlyTriggerOnce = true;

	// Token: 0x04000740 RID: 1856
	[Property(MapTo = typeof(CarClass.CAR_CLASS))]
	public int _carClass = 1;
}
