using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000150 RID: 336
[MenuItem(Path = "Conditions/Is Unlocked")]
public class SequenceCondition_IsUnlocked : Condition
{
	// Token: 0x06000737 RID: 1847 RVA: 0x0002B6A8 File Offset: 0x000298A8
	public override bool Update()
	{
		if (UnlocksManager.Instance.IsUnlocked(this.unlock))
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x04000701 RID: 1793
	[Trigger(EditorName = "True")]
	public Trigger True = new Trigger();

	// Token: 0x04000702 RID: 1794
	[Trigger(EditorName = "False")]
	public Trigger False = new Trigger();

	// Token: 0x04000703 RID: 1795
	[Property]
	public string unlock = string.Empty;
}
