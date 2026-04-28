using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000159 RID: 345
[MenuItem(Path = "Conditions/Player Won Race")]
public class SequenceCondition_PlayerWonRace : Condition
{
	// Token: 0x06000749 RID: 1865 RVA: 0x0002BB7C File Offset: 0x00029D7C
	public override bool Update()
	{
		if (RaceManager.Instance.HasPlayerWon())
		{
			this.PlayerWon.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.PlayerLost.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000723 RID: 1827
	[Property]
	public bool _onlyTriggerOnce;

	// Token: 0x04000724 RID: 1828
	[Trigger(EditorName = "Player Won")]
	public Trigger PlayerWon = new Trigger();

	// Token: 0x04000725 RID: 1829
	[Trigger(EditorName = "Player Lost")]
	public Trigger PlayerLost = new Trigger();
}
