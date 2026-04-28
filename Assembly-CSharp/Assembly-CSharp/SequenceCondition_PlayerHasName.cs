using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x02000157 RID: 343
[MenuItem(Path = "Conditions/Player Has Name")]
public class SequenceCondition_PlayerHasName : Condition
{
	// Token: 0x06000745 RID: 1861 RVA: 0x0002BA54 File Offset: 0x00029C54
	public override bool Update()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Named.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.Unnamed.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400071E RID: 1822
	[Trigger(EditorName = "Named")]
	public Trigger Named = new Trigger();

	// Token: 0x0400071F RID: 1823
	[Trigger(EditorName = "Unnamed")]
	public Trigger Unnamed = new Trigger();

	// Token: 0x04000720 RID: 1824
	[Property]
	public bool onlyTriggerOnce;
}
