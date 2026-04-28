using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200015A RID: 346
[MenuItem(Path = "Conditions/Player XP")]
public class SequenceCondition_PlayerXP : Condition
{
	// Token: 0x0600074B RID: 1867 RVA: 0x0002BC08 File Offset: 0x00029E08
	[Entry]
	public void CheckXP()
	{
		int xp = Profile.Instance.XP;
		Debug.Log("XP = " + xp, new object[0]);
		if ((float)xp == this._amount)
		{
			Debug.Log("Invoking Equals", new object[0]);
			this.Equal.Invoke();
		}
		else if ((float)xp < this._amount)
		{
			this.LessThanAmount.Invoke();
		}
		else if ((float)xp > this._amount)
		{
			this.GreaterThanAmount.Invoke();
		}
	}

	// Token: 0x04000726 RID: 1830
	[Property]
	public float _amount;

	// Token: 0x04000727 RID: 1831
	[Trigger]
	public Trigger Equal = new Trigger();

	// Token: 0x04000728 RID: 1832
	[Trigger]
	public Trigger GreaterThanAmount = new Trigger();

	// Token: 0x04000729 RID: 1833
	[Trigger]
	public Trigger LessThanAmount = new Trigger();
}
