using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000148 RID: 328
[MenuItem(Path = "Conditions/Is Race Played")]
public class SequenceCondition_IsRacePlayed : Condition
{
	// Token: 0x06000725 RID: 1829 RVA: 0x0002B164 File Offset: 0x00029364
	public override bool Update()
	{
		if (Profile.Instance != null)
		{
			bool flag = false;
			if (this._raceIDs != null)
			{
				if (this._checkForAny)
				{
					flag = this.CheckForAny();
				}
				else
				{
					flag = this.CheckForAll();
				}
			}
			if (flag)
			{
				this.Played.Invoke();
			}
			else
			{
				this.NotPlayed.Invoke();
			}
			return false;
		}
		return true;
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0002B1D0 File Offset: 0x000293D0
	private bool CheckForAny()
	{
		for (int i = 0; i < this._raceIDs.Length; i++)
		{
			if (Profile.Instance.IsRacePlayed(this._raceIDs[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0002B210 File Offset: 0x00029410
	private bool CheckForAll()
	{
		for (int i = 0; i < this._raceIDs.Length; i++)
		{
			if (!Profile.Instance.IsRacePlayed(this._raceIDs[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006E8 RID: 1768
	[Property]
	public string[] _raceIDs;

	// Token: 0x040006E9 RID: 1769
	[Property]
	public bool _checkForAny;

	// Token: 0x040006EA RID: 1770
	[Trigger]
	public Trigger Played = new Trigger();

	// Token: 0x040006EB RID: 1771
	[Trigger]
	public Trigger NotPlayed = new Trigger();
}
