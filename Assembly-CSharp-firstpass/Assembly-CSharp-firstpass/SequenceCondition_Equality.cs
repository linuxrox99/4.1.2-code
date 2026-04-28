using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F5 RID: 245
[MenuItem(Path = "Conditions/Equality")]
public class SequenceCondition_Equality : Condition
{
	// Token: 0x0600073D RID: 1853 RVA: 0x000252D0 File Offset: 0x000234D0
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			float num = (float)value;
			float num2 = (float)value2;
			if (num == num2)
			{
				this.Check1.Invoke();
			}
			if (num > num2)
			{
				this.Check2.Invoke();
			}
			if (num < num2)
			{
				this.Check3.Invoke();
			}
			if (num >= num2)
			{
				this.Check4.Invoke();
			}
			if (num <= num2)
			{
				this.Check5.Invoke();
			}
			if (num != num2)
			{
				this.Check6.Invoke();
			}
		}
		else
		{
			Debug.Log("Equality test failed, item A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return false;
	}

	// Token: 0x0400048E RID: 1166
	[Variable(ExpectedType = typeof(float))]
	public Variable A = Variable.Null;

	// Token: 0x0400048F RID: 1167
	[Variable(ExpectedType = typeof(float))]
	public Variable B = Variable.Null;

	// Token: 0x04000490 RID: 1168
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000491 RID: 1169
	[Trigger(EditorName = "A > B")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000492 RID: 1170
	[Trigger(EditorName = "A < B")]
	public Trigger Check3 = new Trigger();

	// Token: 0x04000493 RID: 1171
	[Trigger(EditorName = "A >= B")]
	public Trigger Check4 = new Trigger();

	// Token: 0x04000494 RID: 1172
	[Trigger(EditorName = "A <= B")]
	public Trigger Check5 = new Trigger();

	// Token: 0x04000495 RID: 1173
	[Trigger(EditorName = "A != B")]
	public Trigger Check6 = new Trigger();
}
