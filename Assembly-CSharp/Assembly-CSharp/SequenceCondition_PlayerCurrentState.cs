using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000155 RID: 341
[MenuItem(Path = "Conditions/Player Current State")]
public class SequenceCondition_PlayerCurrentState : Condition
{
	// Token: 0x06000741 RID: 1857 RVA: 0x0002B9B8 File Offset: 0x00029BB8
	public override bool Update()
	{
		return false;
	}

	// Token: 0x04000714 RID: 1812
	[Trigger(EditorName = "Idle")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000715 RID: 1813
	[Trigger(EditorName = "Start")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000716 RID: 1814
	[Trigger(EditorName = "Accelerating")]
	public Trigger Check3 = new Trigger();

	// Token: 0x04000717 RID: 1815
	[Trigger(EditorName = "Drift Entrance")]
	public Trigger Check4 = new Trigger();

	// Token: 0x04000718 RID: 1816
	[Trigger(EditorName = "Drifting")]
	public Trigger Check5 = new Trigger();

	// Token: 0x04000719 RID: 1817
	[Trigger(EditorName = "Finish")]
	public Trigger Check6 = new Trigger();

	// Token: 0x0400071A RID: 1818
	[Trigger(EditorName = "Nitrous")]
	public Trigger Check7 = new Trigger();

	// Token: 0x0400071B RID: 1819
	[Trigger(EditorName = "No State")]
	public Trigger Check8 = new Trigger();
}
